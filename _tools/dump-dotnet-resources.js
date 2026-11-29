#!/usr/bin/env node
// Read-only extractor for CLR embedded managed resources (System.Resources .resources blobs)
// from BijoyBayanno.exe. Evidence: ev_2f1f298861f6e3538a0d428f9354be682a5c24fd76bf7a49cba5ea4288b128ed
// (managed-artifact.json, normalized_result.resources + normalized_result.pe.cli.resources_rva)
// and ev_ca7315c7d9782b37afa271d9b78b8499e9e65e5d28100bac7cc403bb70dcd616 (PE section table).
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');

const EXE = 'C:\\Program Files (x86)\\Ananda Computers\\Bijoy_Bayanno\\BijoyBayanno.exe';
const EVID = 'C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\managed-artifact.json';
const OUT = 'C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\managed-resources';

const ev = JSON.parse(fs.readFileSync(EVID, 'utf8'));
const res = ev.normalized_result.resources;
const rva = ev.normalized_result.pe.cli.resources_rva;
const pe = fs.readFileSync(EXE);
const elfanew = pe.readUInt32LE(0x3c);
const coff = elfanew + 4;
const nsec = pe.readUInt16LE(coff + 2);
const optsz = pe.readUInt16LE(coff + 16);
const secTab = coff + 20 + optsz;
let resFileOffset = null;
for (let i = 0; i < nsec; i++) {
  const s = secTab + i * 40;
  const va = pe.readUInt32LE(s + 12), vs = pe.readUInt32LE(s + 8);
  const rp = pe.readUInt32LE(s + 20), rs = pe.readUInt32LE(s + 16);
  if (rva >= va && rva < va + Math.max(vs, rs)) { resFileOffset = rp + (rva - va); break; }
}
if (resFileOffset === null) throw new Error('cannot map CLI resources RVA to file offset');
fs.mkdirSync(OUT, { recursive: true });
const index = [];
for (const r of res) {
  const off = resFileOffset + r.declared_offset;
  const prefix = pe.readUInt32LE(off);
  if (prefix !== r.data_length) throw new Error('length prefix mismatch for ' + r.name);
  const blob = Buffer.from(pe.subarray(off + 4, off + 4 + r.data_length));
  const sha = crypto.createHash('sha256').update(blob).digest('hex');
  if (sha !== r.data_sha256) throw new Error('SHA-256 mismatch for ' + r.name);
  const file = path.join(OUT, r.name + '.resources');
  fs.writeFileSync(file, blob);
  index.push({ name: r.name, pe_file_offset_of_length_prefix: off, file_offset_of_data: off + 4, declared_offset: r.declared_offset, length: r.data_length, sha256: sha, output: file, header_magic: blob.subarray(4, 8).toString('hex') });
  console.log(r.name.padEnd(42), 'fileOffset=' + off, 'len=' + r.data_length, 'sha256=' + sha.slice(0, 16));
}
fs.writeFileSync(path.join(OUT, '_index.json'), JSON.stringify({ source: EXE, source_sha256: ev.subject.digest.sha256, cli_resources_rva: rva, cli_resources_file_offset: resFileOffset, resources: index }, null, 2));
console.log('Wrote ' + index.length + ' .resources blobs to ' + OUT);

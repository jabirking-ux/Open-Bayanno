#!/usr/bin/env node
// Read-only CIL disassembler for BijoyBayanno.exe using REA managed-members evidence
// (ev_50fede1c6a08e59b7cb6d9cf8d6f130d062a53ecd5946fb8e3643cb4bc8161f4) for method body
// offsets/sizes, token->name maps and user-string literals. Never executes the target.
const fs = require('fs');
const path = require('path');
const EXE = 'C:\\Program Files (x86)\\Ananda Computers\\Bijoy_Bayanno\\BijoyBayanno.exe';
const BASE = 'C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\';
const OPS_RAW = JSON.parse(fs.readFileSync('C:\\Users\\User\\Documents\\Open Bayanno\\_tools\\opcodes.json', 'utf8'));
const OPS = {};
for (const k of Object.keys(OPS_RAW)) OPS[k.toLowerCase()] = OPS_RAW[k];
const M = JSON.parse(fs.readFileSync(BASE + 'managed-members.json', 'utf8')).normalized_result;
const pe = fs.readFileSync(EXE);

const map = {};
for (const x of M.methods) map[x.token.toLowerCase()] = x.declaring_type + '::' + x.name;
for (const x of M.member_refs) map[x.token.toLowerCase()] = x.parent_name + '::' + x.name;
for (const x of M.fields) map[x.token.toLowerCase()] = x.declaring_type + '::' + x.name + ' [field]';
for (const x of M.types) map[x.token.toLowerCase()] = x.full_name + ' [type]';
for (const x of M.user_strings.literals) map[x.token.toLowerCase()] = JSON.stringify(x.value);

const operandSize = {
  InlineNone: 0, ShortInlineVar: 1, InlineVar: 2, ShortInlineI: 1, InlineI: 4,
  InlineI8: 8, ShortInlineR: 4, InlineR: 8, InlineMethod: 4, InlineField: 4,
  InlineType: 4, InlineTok: 4, InlineString: 4, InlineSig: 4, InlineBrTarget: 4,
  ShortInlineBrTarget: 1, InlineSwitch: -1, InlinePhi: 0
};

function resolve(op, raw) {
  if (raw === null) return '';
  if (op === 'ldstr') return (map['0x' + raw.toString(16).padStart(8, '0')] || ('str:' + raw.toString(16)));
  if (['call','callvirt','newobj','ldftn','ldvirtftn','jmp','calli'].includes(op)) {
    const t = '0x' + raw.toString(16).padStart(8, '0');
    return (map[t] || ('token:' + t));
  }
  if (['ldfld','stfld','ldsfld','stsfld','ldflda'].includes(op)) {
    const t = '0x' + raw.toString(16).padStart(8, '0');
    return (map[t] || ('field:' + t));
  }
  if (['ldtoken','castclass','isinst','box','unbox','unbox.any','newarr','initobj','sizeof','cpobj','ldobj','stobj','mkrefany','refanyval'].includes(op)) {
    const t = '0x' + raw.toString(16).padStart(8, '0');
    return (map[t] || ('type:' + t));
  }
  return String(raw);
}

function formatOperand(operandKind, buf, pos) {
  switch (operandKind) {
    case 'InlineNone': return { raw: null, size: 0 };
    case 'ShortInlineVar': return { raw: buf.readUInt8(pos), size: 1 };
    case 'InlineVar': return { raw: buf.readUInt16LE(pos), size: 2 };
    case 'ShortInlineI': return { raw: buf.readInt8(pos), size: 1 };
    case 'InlineI': return { raw: buf.readInt32LE(pos), size: 4 };
    case 'InlineI8': return { raw: buf.readBigInt64LE(pos).toString(), size: 8 };
    case 'ShortInlineR': return { raw: buf.readFloatLE(pos), size: 4 };
    case 'InlineR': return { raw: buf.readDoubleLE(pos), size: 8 };
    case 'ShortInlineBrTarget': { const d = buf.readInt8(pos); return { raw: (pos + 1 + d), size: 1 }; }
    case 'InlineBrTarget': { const d = buf.readInt32LE(pos); return { raw: (pos + 4 + d), size: 4 }; }
    case 'InlineSwitch': {
      const n = buf.readUInt32LE(pos); const size = 4 + n * 4;
      return { raw: 'switch(' + n + ')', size: size };
    }
    default: {
      const v = buf.readUInt32LE(pos);
      return { raw: v, size: 4 };
    }
  }
}

function disasm(method) {
  const b = method.body;
  if (!b || b.status !== 'present') return null;
  // REA body.file_offset points at the method HEADER; IL bytes start after the header.
  const flagsSize = pe.readUInt16LE(b.file_offset);
  const headerBytes = (flagsSize & 0x3) === 0x3 ? (((flagsSize >> 12) & 0xF) * 4) : 1;
  const ilStart = b.file_offset + headerBytes;
  const buf = pe.subarray(ilStart, ilStart + b.il_size);
  const lines = [];
  let pos = 0;
  while (pos < buf.length) {
    const il = pos;
    let key = buf[pos].toString(16).padStart(2, '0');
    let op;
    let size = 1;
    if (buf[pos] === 0xFE) {
      key = 'fe' + buf[pos + 1].toString(16).padStart(2, '0');
      op = OPS[key]; size = 2;
    } else {
      op = OPS[key];
    }
    if (!op) { lines.push({ il, opcode: 'DBG_' + buf[pos].toString(16), operand: '', resolved: '' }); pos += 1; continue; }
    if (pos + size + Math.max(0, (operandSize[op.operand] === undefined ? 4 : operandSize[op.operand])) > buf.length) {
      lines.push({ il, opcode: 'TRUNC_' + op.name + '(' + op.operand + ')', operand: '', resolved: '' });
      break;
    }
    pos += size;
    let val = { raw: null, size: 0 };
    if (op.operand === 'InlineSwitch') {
      const n = buf.readUInt32LE(pos); val = { raw: 'switch(' + n + ')', size: 4 + n * 4 };
    } else if (operandSize[op.operand] !== undefined && operandSize[op.operand] > 0) {
      val = formatOperand(op.operand, buf, pos);
    } else if (operandSize[op.operand] === 0) {
      val = { raw: null, size: 0 };
    } else {
      val = { raw: buf.readUInt32LE(pos), size: 4 };
    }
    pos += val.size;
    lines.push({ il, opcode: op.name, operand: val.raw, resolved: resolve(op.name, val.raw) });
  }
  return lines;
}

const filter = process.argv[2] ? new RegExp(process.argv[2], 'i') : null;
const outDir = 'C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\il';
fs.mkdirSync(outDir, { recursive: true });
let count = 0;
for (const m of M.methods) {
  const full = m.declaring_type + '::' + m.name;
  if (filter && !filter.test(full)) continue;
  const lines = disasm(m);
  if (!lines) continue;
  count++;
  const txt = lines.map(l => {
    const tok = (typeof l.operand === 'number' && l.operand >= 0x01000000) ? '  [0x' + l.operand.toString(16).toUpperCase().padStart(8, '0') + ']' : '';
    return l.il.toString().padStart(5, ' ') + ': ' + l.opcode.padEnd(14) + ' ' + (l.operand === null ? '' : String(l.operand)) + (l.resolved ? '  ; ' + l.resolved : '') + tok;
  }).join('\n');
  const name = full.replace(/[^A-Za-z0-9_.-]/g, '_') + '.il.txt';
  fs.writeFileSync(path.join(outDir, name), full + '\n' + 'rva=' + m.rva + ' fileOffset=' + m.body.file_offset + ' ilSize=' + m.body.il_size + '\n' + txt + '\n');
}
console.log('disassembled ' + count + ' methods to ' + outDir);

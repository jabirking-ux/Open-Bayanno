#!/usr/bin/env node
// Extracts VB WithEvents / Handles event wiring from disassembled IL.
const fs = require('fs');
const path = require('path');
const ILDIR = 'C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\il';
const OUT = 'C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\ui\\events.txt';
const files = fs.readdirSync(ILDIR).filter(f => f.endsWith('.il.txt'));
const rows = [];
for (const f of files) {
  const txt = fs.readFileSync(path.join(ILDIR, f), 'utf8');
  const m = txt.match(/^(.+?)::(.+?)\nrva=/);
  if (!m) continue;
  const [, type, method] = m;
  const lines = txt.split(/\r?\n/).slice(2);
  const locals = {};
  const stack = [];
  let pending = null;
  for (const l of lines) {
    const mm = l.match(/^\s*\d+:\s+(\S+)\s*(.*?)\s*(?:;\s*(.*?))?\s*$/);
    if (!mm) continue;
    const op = mm[1], res = mm[3] || '';
    if (op === 'ldvirtftn' || op === 'ldftn') { pending = res.split('::').pop(); continue; }
    if (op === 'newobj' && /EventHandler::\.ctor/.test(res)) { stack.push(pending || '?'); pending = null; continue; }
    if (/^stloc/.test(op)) {
      const n = /^stloc\.\d$/.test(op) ? +op.slice(-1) : +mm[2];
      if (stack.length) locals[n] = stack.pop();
      continue;
    }
    if (/^ldloc/.test(op) && stack.length === 0) {
      const n = /^ldloc\.\d$/.test(op) ? +op.slice(-1) : +mm[2];
      if (locals[n]) stack.push(locals[n]);
      continue;
    }
    const add = res.match(/::add_(\w+)/);
    if (add && /call/.test(op)) {
      const handler = stack.pop() || Object.values(locals).pop() || '?';
      const target = method.startsWith('set_') ? method.slice(4) : type.split('.').pop();
      rows.push({ type, method, target, event: add[1], handler, il: l.trim().split(':')[0].trim() });
      stack.length = 0;
    }
  }
}
let txt = 'target | event | handler | defined-in\n';
for (const r of rows) txt += [r.target, r.event, r.handler, r.type + '::' + r.method].join(' | ') + '\n';
fs.writeFileSync(OUT, txt);
console.log('wrote ' + rows.length + ' event wirings to ' + OUT);

#!/usr/bin/env node
// Symbolic CIL evaluator: reconstructs WinForms property assignments / event wiring
// from the raw IL produced by il-disasm.js. Read-only; no target execution.
const fs = require('fs');
const path = require('path');
const M = JSON.parse(fs.readFileSync('C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\managed-members.json', 'utf8')).normalized_result;
const ILDIR = 'C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\il';
const OUT = 'C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\ui';
fs.mkdirSync(OUT, { recursive: true });

const sig = {};
const noThis = {};
for (const x of M.methods) { sig[x.token.toLowerCase()] = x.signature.parameter_count; if (!/has-this/.test(x.signature.calling_convention || '')) noThis[x.token.toLowerCase()] = true; }
for (const x of M.member_refs) { sig[x.token.toLowerCase()] = x.signature.parameter_count; if (!/has-this/.test(x.signature.calling_convention || '')) noThis[x.token.toLowerCase()] = true; }
const nameSig = {};
for (const x of M.member_refs) if (nameSig[x.parent_name + '::' + x.name] === undefined) nameSig[x.parent_name + '::' + x.name] = x.signature.parameter_count;
for (const x of M.methods) if (nameSig[x.declaring_type + '::' + x.name] === undefined) nameSig[x.declaring_type + '::' + x.name] = x.signature.parameter_count;

function parse(file) {
  const lines = fs.readFileSync(file, 'utf8').split(/\r?\n/).slice(2).filter(Boolean);
  const ins = lines.map(l => {
    const m = l.match(/^\s*(\d+):\s+(\S+)\s*(.*?)\s*(?:;\s*(.*?))?\s*(?:\[(0x[0-9A-Fa-f]{8})\])?\s*$/);
    if (!m) return null;
    return { il: +m[1], op: m[2], operand: m[3], resolved: m[4] || '', token: m[5] || null };
  }).filter(Boolean);
  const stack = [];
  const locals = {};
  const out = { assignments: [], events: [], fields: [], creations: [], unknownCalls: [] };
  const show = v => {
    if (!v) return '<?>';
    if (v.k === 'str') return JSON.stringify(v.v);
    if (v.k === 'int' || v.k === 'float') return String(v.v);
    if (v.k === 'field' || v.k === 'obj') return v.v;
    if (v.k === 'local') return 'local' + v.v;
    return v.k;
  };
  for (const i of ins) {
    switch (i.op) {
      case 'nop': case 'break': break;
      case 'ldarg.0': stack.push({ k: 'this' }); break;
      case 'ldnull': stack.push({ k: 'int', v: 'null' }); break;
      case 'ldstr': stack.push({ k: 'str', v: i.resolved.replace(/^"|"$/g, '') }); break;
      case 'ldc.i4.m1': stack.push({ k: 'int', v: -1 }); break;
      case 'ldc.i4.0': case 'ldc.i4.1': case 'ldc.i4.2': case 'ldc.i4.3':
      case 'ldc.i4.4': case 'ldc.i4.5': case 'ldc.i4.6': case 'ldc.i4.7': case 'ldc.i4.8':
        stack.push({ k: 'int', v: +i.op.slice(-1) }); break;
      case 'ldc.i4.s': case 'ldc.i4': stack.push({ k: 'int', v: +i.operand }); break;
      case 'ldc.r4': case 'ldc.r8': stack.push({ k: 'float', v: +i.operand }); break;
      case 'ldfld': case 'ldsfld': {
        const obj = stack.pop();
        stack.push({ k: 'field', v: (obj && obj.k === 'this' ? '' : show(obj) + '.') + short(i.resolved) });
        break;
      }
      case 'stfld': {
        const v = stack.pop(); const obj = stack.pop();
        out.fields.push({ il: i.il, target: show(obj), field: short(i.resolved), value: show(v) });
        break;
      }
      case 'ldloc.0': case 'ldloc.1': case 'ldloc.2': case 'ldloc.3': {
        const n = +i.op.slice(-1); stack.push(locals[n] ? Object.assign({}, locals[n]) : { k: 'local', v: n }); break;
      }
      case 'ldloc.s': case 'ldloc': {
        const n = +i.operand; stack.push(locals[n] ? Object.assign({}, locals[n]) : { k: 'local', v: n }); break;
      }
      case 'ldloca.s': case 'ldloca': stack.push({ k: 'localaddr', v: +i.operand }); break;
      case 'stloc.0': case 'stloc.1': case 'stloc.2': case 'stloc.3': locals[+i.op.slice(-1)] = stack.pop(); break;
      case 'stloc.s': case 'stloc': locals[+i.operand] = stack.pop(); break;
      case 'castclass': case 'isinst': break;
      case 'box': { stack.pop(); stack.push({ k: 'obj', v: 'boxed' }); break; }
      case 'unbox.any': break;
      case 'ldtoken': stack.push({ k: 'token', v: i.resolved }); break;
      case 'ldftn': stack.push({ k: 'handler', v: short(i.resolved) }); break;
      case 'dup': stack.push(Object.assign({}, stack[stack.length - 1])); break;
      case 'pop': stack.pop(); break;
      case 'newobj': {
        const tok = i.token ? i.token.toLowerCase() : null;
        let n = (tok && sig[tok] !== undefined) ? sig[tok] : (nameSig[i.resolved] || 0);
        if (/EventHandler::\.ctor|EventHandler\`?/.test(i.resolved)) n = 1;
        const args = [];
        for (let k = 0; k < n; k++) args.unshift(stack.pop());
        const name = short(i.resolved);
        if (/EventHandler::\.ctor/.test(i.resolved)) {
          stack.push({ k: 'handler', v: args[0] ? show(args[0]) : '?' });
        } else {
          stack.push({ k: 'obj', v: name + '(' + args.map(show).join(', ') + ')' });
        }
        out.creations.push({ il: i.il, type: name, args: args.map(show) });
        break;
      }
      case 'call': case 'callvirt': {
        const tok = i.token ? i.token.toLowerCase() : null;
        let n = (tok && sig[tok] !== undefined) ? sig[tok] : (nameSig[i.resolved] || 0);
        const args = [];
        for (let k = 0; k < n; k++) args.unshift(stack.pop());
        const target = (i.op === 'call' && i.token && noThis[i.token.toLowerCase()]) ? { k: 'this' } : stack.pop();
        const name = i.resolved;
        const shortName = name.split('::')[1] || name;
        if (/::set_/.test(name) || /::add_/.test(name) || /::remove_/.test(name)) {
          const prop = shortName.replace(/^(set_|add_|remove_)/, '');
          const rec = { il: i.il, target: show(target), property: prop, value: args.map(show).join(', ') };
          if (/::add_/.test(name)) out.events.push(rec); else out.assignments.push(rec);
        } else if (/::get_/.test(name)) {
          const p = shortName.replace(/^get_/, '');
          stack.push({ k: 'obj', v: p });
        } else if (shortName === '.ctor') {
          // instance ctor called on a managed pointer (ldloca): writes into the local, returns void
          if (target && target.k === 'localaddr') locals[target.v] = { k: 'obj', v: (name.split('::')[0].split('.').pop()) + '(' + args.map(show).join(', ') + ')' };
        } else {
          stack.push({ k: 'obj', v: shortName + '(' + args.map(show).join(', ') + ')' });
        }
        break;
      }
      case 'ret': break;
      default:
        out.unknownCalls.push({ il: i.il, op: i.op, operand: i.operand, resolved: i.resolved });
        break;
    }
  }
  return out;
}
function short(s) {
  if (!s) return '';
  const p = s.split('::');
  return p.length > 1 ? p[p.length - 1] : s;
}

const files = fs.readdirSync(ILDIR).filter(f => f.endsWith('.il.txt') && /InitializeComponent/.test(f));
for (const f of files) {
  const p = path.join(ILDIR, f);
  const result = parse(p);
  const name = f.replace('.il.txt', '');
  fs.writeFileSync(path.join(OUT, name + '.json'), JSON.stringify(result, null, 2));
  let txt = '';
  for (const a of result.assignments) txt += a.il.toString().padStart(5) + '  ' + a.target.padEnd(38) + '.' + a.property.padEnd(24) + '= ' + a.value + '\n';
  txt += '\n--- EVENTS ---\n';
  for (const a of result.events) txt += a.il.toString().padStart(5) + '  ' + a.target.padEnd(38) + '.' + a.property.padEnd(24) + '+= ' + a.value + '\n';
  txt += '\n--- FIELD STORES ---\n';
  for (const a of result.fields) txt += a.il.toString().padStart(5) + '  ' + a.field.padEnd(30) + '= ' + a.value + '\n';
  fs.writeFileSync(path.join(OUT, name + '.txt'), txt);
  console.log(name, 'assignments=' + result.assignments.length, 'events=' + result.events.length, 'fields=' + result.fields.length);
}

const fs = require('fs');
const base = 'C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\';
const m = JSON.parse(fs.readFileSync(base + 'managed-members.json', 'utf8'));
const nr = m.normalized_result;
const mode = process.argv[2] || 'types';
if (mode === 'types') {
  for (const t of nr.types) console.log([t.token, t.full_name, 'extends=' + (t.extends_token||''), 'fields=' + t.field_list.count, 'methods=' + t.method_list.count].join(' | '));
} else if (mode === 'fields') {
  const pat = process.argv[3] ? new RegExp(process.argv[3], 'i') : /.*/;
  for (const f of nr.fields) if (pat.test(f.declaring_type + ' :: ' + f.name)) console.log([f.token, f.declaring_type, f.name, f.signature.field_type, 'flags=' + f.flags, 'off=' + f.row_offset].join(' | '));
} else if (mode === 'methods') {
  const pat = process.argv[3] ? new RegExp(process.argv[3], 'i') : /.*/;
  for (const x of nr.methods) if (pat.test(x.declaring_type + ' :: ' + x.name)) console.log([x.token, x.declaring_type, x.name, 'rva=' + x.rva, 'il=' + (x.body && x.body.il_size), 'anchors=' + (x.body && x.body.instruction_count), x.signature.return_type + '(' + x.signature.parameter_types.join(',') + ')'].join(' | '));
} else if (mode === 'strings') {
  const u = nr.user_strings;
  console.log('state', JSON.stringify(u.state));
  console.log('lit keys', Object.keys(u.literals));
  const pat = process.argv[3] ? new RegExp(process.argv[3], 'i') : null;
  const items = Array.isArray(u.literals) ? u.literals : Object.entries(u.literals).map(([k,v])=>({token:k,value:v}));
  console.log('literal count', items.length);
  console.log(JSON.stringify(items.slice(0,3),null,1).slice(0,2000));
  for (const it of items) { const s = JSON.stringify(it); if (!pat || pat.test(s)) console.log(s); }
}

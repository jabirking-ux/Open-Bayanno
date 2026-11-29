const fs = require('fs');
const base = 'C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\';
const m = JSON.parse(fs.readFileSync(base + 'managed-members.json', 'utf8'));
const nr = m.normalized_result;
for (const k of ['types','fields','methods','member_refs','call_edges','field_accesses','user_strings','selection','coverage','limitations']) {
  const v = nr[k];
  console.log('=== ' + k + ' ===', Array.isArray(v) ? 'len=' + v.length : typeof v);
  if (Array.isArray(v) && v.length) console.log(JSON.stringify(v[0], null, 1).slice(0, 2500));
  else if (v && typeof v === 'object') console.log(Object.keys(v).slice(0,30).join(', '));
}

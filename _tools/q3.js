const fs=require('fs');
const m=JSON.parse(fs.readFileSync('C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\managed-members.json','utf8'));
const rr=m.raw_result;
console.log('raw_result keys:',Object.keys(rr));
const s=JSON.stringify(rr);
console.log('raw_result JSON length:',s.length);
for(const k of Object.keys(rr)){const v=rr[k];console.log(' ',k, Array.isArray(v)?'array '+v.length:typeof v, (v&&typeof v==='object')?Object.keys(v).slice(0,20).join(','):'');}
console.log('--- user strings state ---');
console.log(JSON.stringify(m.normalized_result.user_strings).slice(0,1500));

const fs=require('fs');
const base='C:\\Users\\User\\Documents\\Open Bayanno\\_rea\\';
const m=JSON.parse(fs.readFileSync(base+'managed-members.json','utf8'));
const nr=m.normalized_result;
const tok=process.argv[2];
const x=nr.methods.find(z=>z.token.toLowerCase()===tok.toLowerCase());
if(!x){console.log('not found');process.exit(1);}
console.log(JSON.stringify(x,null,1).slice(0,30000));

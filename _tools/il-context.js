const fs=require('fs');
const f=process.argv[2];
const targets=process.argv.slice(3).map(Number);
const lines=fs.readFileSync(f,'utf8').split(/\r?\n/);
for(const t of targets){
  console.log('=== around '+t+' ===');
  const idx=lines.findIndex(l=>l.trim().startsWith(t+':'));
  if(idx<0){console.log('not found');continue;}
  console.log(lines.slice(Math.max(0,idx-6),idx+3).join('\n'));
}

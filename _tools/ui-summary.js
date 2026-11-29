const fs=require('fs');
const dir='C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\ui';
const ildir='C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\il';
const form=process.argv[2]||'BijoyBayanno.frmLayoutCreator';
const j=JSON.parse(fs.readFileSync(dir+'\\'+form+'__InitializeComponent.json','utf8'));
const il=fs.readFileSync(ildir+'\\'+form+'__InitializeComponent.il.txt','utf8').split(/\r?\n/);
const types={};
for(let k=0;k<il.length;k++){
  const m=il[k].match(/^\s*\d+:\s+newobj\s+\d+\s*;\s*([\w.]+)::\.ctor/);
  if(!m)continue;
  for(let d=1;d<=5;d++){
    const s=il[k+d]; if(!s)break;
    const c=s.match(/callvirt\s+\d+\s*;\s*[\w.]+\.frm\w+::set_(\w+)/);
    if(c){types[c[1]]=m[1];break;}
    if(/newobj|callvirt|ldarg\.0/.test(s)&&!/set_/.test(s))continue;
  }
}
const controls={};
for(const a of j.assignments){
  const t=a.target;
  if(!controls[t])controls[t]={};
  controls[t][a.property]=a.value;
}
let out='=== CONTROL TYPES ===\n';
for(const k of Object.keys(types).sort())out+=k.padEnd(24)+types[k]+'\n';
out+='\n=== CONTROL PROPERTIES (selected) ===\n';
const keys=['Name','Text','Location','Size','TabIndex','Anchor','Dock','Font','BackColor','ForeColor','Enabled','AutoSize','Image','Tag','NormalKey','ShiftKey','ShiftState','ImeMode','Visible'];
for(const k of Object.keys(controls).sort()){
  const c=controls[k];
  const parts=[];
  for(const p of keys)if(c[p]!==undefined)parts.push(p+'='+c[p]);
  out+=(types[k]||'?').padEnd(30)+k.padEnd(24)+parts.join('; ')+'\n';
}
fs.writeFileSync(dir+'\\'+form+'__summary.txt',out);
console.log('wrote',out.length,'bytes; controls',Object.keys(controls).length,'types',Object.keys(types).length);

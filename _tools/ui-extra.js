const fs=require('fs');
const crypto=require('crypto');
const ildir='C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\il';
const uidir='C:\\Users\\User\\Documents\\Open Bayanno\\_assets\\raw\\ui';
const forms=['frmDictionary','frmDlg','frmLayoutCreator','frmMain','frmOptions','frmRegistration','frmSplash','myButton'];
let out='=== Z-ORDER (Controls.Add call order from InitializeComponent IL; first = topmost, verified via WinForms index/BringToFront) ===\n';
for(const f of forms){
  const p=ildir+'\\BijoyBayanno.'+f+'__InitializeComponent.il.txt';
  if(!fs.existsSync(p))continue;
  const lines=fs.readFileSync(p,'utf8').split(/\r?\n/);
  const adds=[];
  for(let k=0;k<lines.length;k++){
    const m=lines[k].match(/callvirt\s+\d+\s*;\s*(?:System\.Windows\.Forms\.Control(?:\.ControlCollection)?::|ControlCollection::)Add\b/);
    if(!m)continue;
    let name='?';
    for(let d=k-1;d>=Math.max(0,k-8);d--){
      const g=lines[d].match(new RegExp('callvirt\\s+\\d+\\s*;\\s*BijoyBayanno\\.'+f+'::get_(\\w+)'));
      if(g){name=g[1];break;}
      const gf=lines[d].match(new RegExp('ldfld\\s+\\d+\\s*;\\s*BijoyBayanno\\.'+f+'::_?(\\w+)'));
      if(gf){name=gf[1];break;}
    }
    adds.push(lines[k].trim().split(':')[0].trim()+':'+name);
  }
  out+=f+' ('+adds.length+'): '+adds.join(', ')+'\n';
}
out+='\n=== FONT / COLOR / ENUM ASSIGNMENTS ===\n';
for(const f of forms){
  const p=uidir+'\\BijoyBayanno.'+f+'__InitializeComponent.json';
  if(!fs.existsSync(p))continue;
  const j=JSON.parse(fs.readFileSync(p,'utf8'));
  out+='--- '+f+' ---\n';
  for(const a of j.assignments){
    if(/Font|BackColor|ForeColor|Anchor|Dock|FlatStyle|TextAlign|ImageAlign|SizeMode|DialogResult|FormBorderStyle|StartPosition|BackgroundImageLayout|ImeMode|TextImageRelation|AutoScaleMode|CharacterCasing|BalloonTipIcon|ToolTipIcon|Cursor|SizeGripStyle/.test(a.property))
      out+=a.il.toString().padStart(5)+' '+a.target.padEnd(24)+'.'+a.property.padEnd(22)+'= '+a.value+'\n';
  }
}
fs.writeFileSync(uidir+'\\ui-extra.txt',out);
console.log('wrote',out.length,'bytes');

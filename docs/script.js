const b=document.querySelectorAll('.blob');
document.addEventListener('pointermove',e=>{
  const x=(e.clientX/innerWidth-.5)*26, y=(e.clientY/innerHeight-.5)*18;
  b.forEach((o,i)=>o.style.transform='translate('+(x*(i+1)*.5)+'px,'+(y*(i+1)*.5)+'px)');
});
document.querySelectorAll('.glass').forEach(el=>{
  el.addEventListener('pointermove',e=>{
    const r=el.getBoundingClientRect();
    const px=(e.clientX-r.left)/r.width-.5, py=(e.clientY-r.top)/r.height-.5;
    el.style.setProperty('--lx',(px*10).toFixed(1)+'px');
    el.style.setProperty('--ly',(py*10).toFixed(1)+'px');
  });
  el.addEventListener('pointerleave',()=>{el.style.removeProperty('--lx');el.style.removeProperty('--ly')});
});

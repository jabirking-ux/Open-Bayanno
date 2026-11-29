const hero=document.querySelector('.hero-visual');
document.addEventListener('pointermove',e=>{
  const x=(e.clientX/window.innerWidth-.5)*16;
  const y=(e.clientY/window.innerHeight-.5)*12;
  document.querySelectorAll('.orb').forEach((o,i)=>{o.style.transform='translate('+(x*(i+1)*.4)+'px,'+(y*(i+1)*.4)+'px)'});
  if(hero) hero.style.transform='perspective(1100px) rotateY('+x*.25+'deg) rotateX('+(-y*.25)+'deg)';
});
document.querySelectorAll('.card').forEach((c,i)=>{c.style.transitionDelay=(i*60)+'ms'});

(()=>{'use strict';
const $=id=>document.getElementById(id), L=window.PBO_LESSONS||[], chapter=Number(document.body.dataset.chapter);
const read=(key,fallback)=>{try{return JSON.parse(localStorage.getItem(key)||'null')??fallback}catch{return fallback}};
const put=(key,value)=>{try{localStorage.setItem(key,JSON.stringify(value));return true}catch{return false}};
const raw=(key,fallback='')=>{try{return localStorage.getItem(key)??fallback}catch{return fallback}};
const saveRaw=(key,value)=>{try{localStorage.setItem(key,value);return true}catch{return false}};
const root=chapter?'../':'./', progressKey='ruang-kelas-pbo2-progress-v1', marksKey='pbo-academy-bookmarks-v1';
const make=(tag,value,cls)=>{const el=document.createElement(tag);if(value!==undefined)el.textContent=value;if(cls)el.className=cls;return el};
const link=(text,href)=>{const el=make('a',text);el.href=href;return el};
const bind=(id,fn)=>{const el=$(id);if(el)el.addEventListener('click',fn)};
const books=()=>{const v=read(marksKey,[]);return Array.isArray(v)?v.filter(n=>L.some(x=>x.chapter===n)):[]};
const chapterList=$('academy-chapters');
if(chapterList){for(const l of L){const d=make('details',undefined,'chapter-group academy-nav-chapter'),s=make('summary'),num=make('span',String(l.chapter).padStart(2,'0'),'summary-index'),names=make('span');names.append(make('strong','Bab '+l.chapter),make('small',l.title));s.append(num,names,make('span','⌄','summary-arrow'));d.append(s,link('Ikhtisar bab','./bab-'+l.chapter+'/'),link('Praktikum','./bab-'+l.chapter+'/#praktikum'),link('Evaluasi','./bab-'+l.chapter+'/#latihan-mandiri'),link('C# Studio ↗','./playground/?bab='+l.chapter));chapterList.append(d)}}
const searchInput=$('academy-search')||$('search-input'),results=$('academy-search-results');
if(searchInput&&results){
  let searchIndex=null,seq=0;
  const normalize=v=>String(v??'').toLocaleLowerCase('id').normalize('NFKD');
  const loadIndex=()=>searchIndex||(searchIndex=Promise.all(L.map(async l=>{
    try{const res=await fetch(root+'content/chapters/chapter-'+l.chapter+'.json');if(!res.ok)throw Error('HTTP '+res.status);const data=await res.json();return {l,full:normalize(JSON.stringify(data))}}
    catch{return {l,full:''}}
  })));
  searchInput.addEventListener('input',async()=>{
    const q=normalize(searchInput.value.trim()),id=++seq;results.replaceChildren();results.hidden=!q;if(!q)return;
    results.append(make('p','Mencari materi…'));
    const entries=await loadIndex();if(id!==seq)return;
    const found=entries.filter(({l,full})=>normalize(l.title+' '+l.summary+' '+l.topics.join(' ')+' bab '+l.chapter).includes(q)||full.includes(q));
    results.replaceChildren();if(!found.length){results.append(make('p','Tidak ada hasil.'));return}
    for(const {l} of found){const a=link('Bab '+l.chapter+' · '+l.title,root+'bab-'+l.chapter+'/');results.append(a)}
  });
  if(chapter)document.addEventListener('keydown',e=>{if(e.key==='/'&&!['INPUT','TEXTAREA','SELECT'].includes(document.activeElement.tagName)&&!document.activeElement.isContentEditable){e.preventDefault();searchInput.focus()}});
}
let reading=Number(raw('pbo-academy-reading','0'));if(![-1,0,1,2].includes(reading))reading=0;document.documentElement.dataset.reading=reading;
document.querySelectorAll('[data-reading]').forEach(b=>b.onclick=()=>{const n=Number(b.dataset.reading);reading=n===0?0:Math.max(-1,Math.min(2,reading+n));document.documentElement.dataset.reading=reading;saveRaw('pbo-academy-reading',String(reading))});
function updateBookmark(){const b=$('academy-bookmark-this');if(b){const saved=books().includes(chapter);b.textContent=saved?'★ Bab tersimpan':'☆ Simpan bab';b.setAttribute('aria-pressed',String(saved))}}
bind('academy-bookmark-this',()=>{const a=books();put(marksKey,a.includes(chapter)?a.filter(n=>n!==chapter):[...a,chapter]);updateBookmark()});updateBookmark();
if(!$('academy-scores'))return;
const fillOptions=id=>{const el=$(id);for(const l of L){const o=make('option','Bab '+l.chapter+' — '+l.title);o.value=String(l.chapter);el.append(o)}};
fillOptions('academy-note-chapter');fillOptions('academy-bookmark-chapter');
const score=(n,p)=>{const s=read('pbo-mcq-v1:'+n+':'+p,null);return s&&Number.isInteger(s.score)&&Number.isInteger(s.total)&&s.total>0&&s.score>=0&&s.score<=s.total?s:null};
const activity=n=>read('pbo-practice-v2:'+n,null);
function updateDashboard(){const table=$('academy-scores');table.replaceChildren();let attempts=0,perfect=0,practiced=0;const done=read(progressKey,[]);for(const l of L){const n=l.chapter,tr=make('tr');const pre=score(n,'pretest'),post=score(n,'posttest'),act=activity(n);for(const v of [pre,post])if(v){attempts++;if(v.score===v.total)perfect++}if(act?.mode)practiced++;
for(const v of ['Bab '+n+' · '+l.title,pre?pre.score+'/'+pre.total:'—',post?post.score+'/'+post.total:'—',act?.mode||'Belum tercatat'])tr.append(make('td',v));const td=make('td');td.append(link('Buka latihan','./bab-'+n+'/#latihan-mandiri'));tr.append(td);table.append(tr)}
const target=$('academy-achievements');target.replaceChildren();for(const [title,desc,yes] of [['Langkah pertama','Selesaikan 1 bab',Array.isArray(done)&&done.length>=1],['Fondasi OOP','Selesaikan Bab 1–5',[1,2,3,4,5].every(n=>Array.isArray(done)&&done.includes(n))],['Code Runner','Catat 1 eksekusi praktikum',practiced>=1],['Praktisi','Catat aktivitas pada '+L.length+' bab',practiced>=L.length],['Quiz Explorer','Kerjakan 1 set pilihan ganda',attempts>=1],['Perfect Score','Raih satu skor penuh',perfect>=1],['PBO Finisher','Selesaikan seluruh '+L.length+' bab',Array.isArray(done)&&L.every(l=>done.includes(l.chapter))]]){const card=make('article',undefined,'academy-card'+(yes?' academy-achieved':''));card.append(make('h3',(yes?'✓ ':'☆ ')+title),make('p',desc),make('span',yes?'Terbuka':'Terkunci','academy-badge'));target.append(card)}}
function renderBooks(){const list=$('academy-bookmarks');list.replaceChildren();const b=books();if(!b.length)list.append(make('p','Belum ada bab tersimpan.'));for(const n of b){const l=L.find(x=>x.chapter===n),row=make('div',undefined,'academy-bookmark'),remove=make('button','Hapus','button button-quiet');remove.type='button';remove.onclick=()=>{put(marksKey,books().filter(x=>x!==n));renderBooks()};row.append(link('Bab '+n+' · '+l.title,'./bab-'+n+'/'),remove);list.append(row)}}
bind('academy-bookmark-add',()=>{const n=Number($('academy-bookmark-chapter').value);if(L.some(l=>l.chapter===n))put(marksKey,[...new Set([...books(),n])]);renderBooks()});
const noteKey=()=> 'pbo-notes-v2:'+$('academy-note-chapter').value;const loadNote=()=>{$('academy-note').value=raw(noteKey());$('academy-note-status').textContent=''};
$('academy-note-chapter').onchange=loadNote;bind('academy-note-save',()=>{$('academy-note-status').textContent=saveRaw(noteKey(),$('academy-note').value)?'Catatan disimpan.':'Gagal menyimpan.'});
const goalKey='pbo-academy-goal-v1', sessionKey='pbo-academy-sessions-v1';$('academy-goal').value=read(goalKey,30);
const day=()=>new Date().toDateString();
function stats(){const all=read(sessionKey,{}),minutes=Math.max(0,Number(all[day()])||0);$('academy-session-total').textContent='Fokus hari ini: '+minutes+' / '+read(goalKey,30)+' menit.'}
bind('academy-goal-save',()=>{const n=Number($('academy-goal').value);$('academy-goal-status').textContent=Number.isInteger(n)&&n>=5&&n<=480&&put(goalKey,n)?'Target disimpan.':'Masukkan 5–480 menit.';stats()});
let left=1500,end=0,active=false,duration=25;
function paint(){if(active){left=Math.max(0,Math.ceil((end-Date.now())/1000));if(left===0){active=false;const all=read(sessionKey,{});all[day()]=(Number(all[day()])||0)+duration;put(sessionKey,all);$('academy-timer-status').textContent='Sesi selesai!';stats()}}$('academy-clock').textContent=String(Math.floor(left/60)).padStart(2,'0')+':'+String(left%60).padStart(2,'0')}
$('academy-minutes').onchange=()=>{if(!active){const n=Number($('academy-minutes').value);if(Number.isInteger(n)&&n>=1&&n<=120){duration=n;left=n*60;paint()}}};
bind('academy-start',()=>{if(active)return;if(left<=0)left=duration*60;end=Date.now()+left*1000;active=true;$('academy-minutes').disabled=true;$('academy-timer-status').textContent='Sedang fokus';paint()});
bind('academy-pause',()=>{if(!active)return;paint();active=false;$('academy-timer-status').textContent='Dijeda'});
bind('academy-reset',()=>{active=false;$('academy-minutes').disabled=false;const n=Number($('academy-minutes').value);duration=Number.isInteger(n)&&n>=1&&n<=120?n:25;left=duration*60;$('academy-timer-status').textContent='Siap mulai';paint()});
setInterval(()=>{paint();if(!active&&left===0)$('academy-minutes').disabled=false},500);
const allow=k=>[progressKey,marksKey,goalKey,sessionKey,'pbo-academy-reading'].includes(k)||/^pbo-(?:mcq-v1:(?:[1-9]|1[01]):(?:pretest|posttest)|notes-v2:(?:[1-9]|1[01])|practice-v2:(?:[1-9]|1[01]))$/.test(k);
bind('academy-backup',()=>{try{const data={};for(let i=0;i<localStorage.length;i++){const k=localStorage.key(i);if(allow(k))data[k]=localStorage.getItem(k)}const url=URL.createObjectURL(new Blob([JSON.stringify({schema:'pbo-academy-v1',data},null,2)],{type:'application/json'}));const a=link('backup',url);a.download='pbo-study-backup.json';a.click();setTimeout(()=>URL.revokeObjectURL(url),1000);$('academy-backup-status').textContent='Backup dibuat.'}catch{$('academy-backup-status').textContent='Backup gagal.'}});
$('academy-restore').onchange=async e=>{try{const file=e.target.files[0];if(!file||file.size>1000000)throw Error('File harus di bawah 1 MB.');const obj=JSON.parse(await file.text());if(obj?.schema!=='pbo-academy-v1'||!obj.data||typeof obj.data!=='object'||Array.isArray(obj.data))throw Error('Format backup tidak valid.');const entries=Object.entries(obj.data);if(entries.some(([k,v])=>!allow(k)||typeof v!=='string'||v.length>200000))throw Error('Backup berisi data yang tidak diizinkan.');if(!confirm('Pulihkan data belajar dari backup?'))return;for(const [k,v] of entries)if(!saveRaw(k,v))throw Error('Penyimpanan penuh; sebagian data mungkin telah berubah.');location.reload()}catch(err){$('academy-backup-status').textContent=err.message}finally{e.target.value=''}};
let item={name:'Karton',stock:12};function objectView(){$('cx-object').textContent='Barang {\n  Nama: '+JSON.stringify(item.name)+',\n  Stok: '+item.stock+'\n}'}
bind('cx-create',()=>{const n=Number($('cx-stock').value),name=$('cx-name').value.trim();if(!name||!Number.isInteger(n)||n<0||n>100000){$('cx-object').textContent='Nama wajib diisi, stok 0–100000.';return}item={name,stock:n};objectView()});
bind('cx-update',()=>{const n=Number($('cx-new-stock').value);if(!Number.isInteger(n)||n<0||n>100000){$('cx-enc').textContent='ArgumentException: stok tidak valid.\nStok tetap '+item.stock;return}item.stock=n;objectView();$('cx-enc').textContent='Setter berhasil. Stok: '+n});
bind('cx-poly',()=>{const k=$('cx-kind').value;const suffix=k==='elektronik'?', Daya: 24 W':k==='makanan'?', Kedaluwarsa: 2027-04-30':'';$('cx-poly-out').textContent='TampilkanInfo() → '+item.name+', Stok: '+item.stock+suffix});
const dictionary=new Map();function dict(msg=''){$('cx-dict').textContent=msg+'\n'+JSON.stringify(Object.fromEntries(dictionary),null,2)}
bind('cx-add',()=>{const k=$('cx-key').value.trim();if(!k)return dict('Kode wajib diisi.');if(dictionary.has(k))return dict('KodeDuplikatException: '+k);if(dictionary.size>=30)return dict('Batas latihan 30 barang.');dictionary.set(k,{...item});dict('Barang ditambahkan.')});bind('cx-clear',()=>{dictionary.clear();dict('Dictionary kosong.')});
function diagram(){const map={inherit:['Barang (base)','↑ : base','BarangElektronik (derived)','Pewarisan: kelas turunan menggunakan field dan method induk.'],interface:['IPeriksaKadaluarsa','↑ implements','BarangMakanan','Interface menetapkan kontrak method.'],mvc:['Controller','↓ mengolah Model → View','Model / View','MVC memisahkan data, logika request, dan presentasi.']};const x=map[$('cx-uml').value];$('cx-diagram').replaceChildren(make('span',x[0]),make('b',x[1]),make('span',x[2]));$('cx-diagram-note').textContent=x[3]}
$('cx-uml').onchange=diagram;
bind('cx-api',()=>{const m=$('cx-method').value;const status={GET:'200 OK',POST:'201 Created',PUT:'204 No Content',DELETE:'204 No Content'}[m];$('cx-api-out').textContent=m+' /api/barangapi'+(['PUT','DELETE'].includes(m)?'/1':'')+'\n→ Routing\n→ Controller\n→ EF Core / SQLite\n→ '+status+' (contoh respons; bukan request HTTP)'});
updateDashboard();renderBooks();loadNote();stats();objectView();dict();diagram();window.addEventListener('focus',()=>{updateDashboard();renderBooks();stats()});window.addEventListener('storage',()=>{updateDashboard();renderBooks();stats()});
})();
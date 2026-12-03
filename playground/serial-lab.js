'use strict';
window.PBOSerialLab = {
  open(container, record) {
    container.innerHTML = '<h2>GudangMonitorApp · Serial simulator</h2><p>Simulasi browser; tidak menjalankan C# WinForms atau mengakses ESP32 fisik. Data sintetis saja. Dataset bertahan selama tab terbuka; ekspor CSV sebelum refresh. Ambang 40°C merupakan contoh latihan.</p><div class="toolbar"><label>Port virtual <select id="serial-port"><option>COM3</option><option>COM4</option></select></label><label>Baud aplikasi <select id="serial-baud"><option>9600</option><option>115200</option></select></label><button id="serial-connect">Connect</button><button id="serial-log" disabled>Start Logging</button></div><p id="serial-status" role="status">Terputus</p><h3 id="serial-value">-- °C</h3><div class="toolbar"><label>Suhu simulasi °C <input id="serial-temp" type="number" min="-50" max="150" step="0.1" value="36.2"></label><label>Ambang contoh °C <input id="serial-threshold" type="number" min="-50" max="150" step="0.1" value="40"></label><button id="serial-send" disabled>Kirim data</button><button id="serial-invalid" disabled>Uji format rusak</button><button id="serial-auto" disabled>Auto 2 detik</button></div><pre id="serial-output" role="log" style="max-height:220px;overflow:auto;white-space:pre-wrap"></pre><p id="serial-count">0 baris CSV</p><div class="toolbar"><button id="serial-export" disabled>Unduh CSV</button><button id="serial-clear">Bersihkan log dan dataset</button></div><p><a href="esp32.html">ESP32 Live Lab · Web Serial, grafik &amp; ML</a> · <a href="../praktikum/bab-12/">Unduh project Windows dan sketch ESP32</a></p>';
    container.hidden=false;
    const q=id=>container.querySelector('#'+id);
    let connected=false, logging=false, timer=null, rows=[];
    // Dataset remains in memory for this page session, even if the lab is closed.
    if(Array.isArray(window.PBOSerialLab.rows))rows=window.PBOSerialLab.rows;
    function saveRows(){window.PBOSerialLab.rows=rows;}
    const controls=()=>{
      q('serial-connect').textContent=connected?'Disconnect':'Connect';
      q('serial-log').textContent=logging?'Stop Logging':'Start Logging';
      q('serial-auto').textContent=timer?'Stop auto':'Auto 2 detik';
      for(const id of ['serial-log','serial-send','serial-invalid','serial-auto'])q(id).disabled=!connected;
      for(const id of ['serial-port','serial-baud'])q(id).disabled=connected;
      q('serial-export').disabled=!rows.length;
      q('serial-count').textContent=rows.length+' baris CSV';
    };
    function log(text){const el=q('serial-output');el.textContent=(el.textContent+text+'\n').slice(-24000);el.scrollTop=el.scrollHeight;}
    function stopAuto(){clearInterval(timer);timer=null;}
    function receive(invalid=false){
      if(!connected)return;
      if(q('serial-baud').value!=='9600'){log('RX: data tidak terbaca (baud ESP32 virtual 9600 tidak cocok)');q('serial-status').textContent='Baud tidak cocok';return;}
      const t=q('serial-temp'), a=q('serial-threshold');
      if(invalid||!t.checkValidity()||!a.checkValidity()||t.value===''||a.value===''){log('RX: format / nilai tidak valid, data ditolak');q('serial-status').textContent='Data ditolak';return;}
      const temp=Number(t.value),threshold=Number(a.value);
      if(!Number.isFinite(temp)||!Number.isFinite(threshold))return;
      const label=temp>=threshold?'bahaya':'normal', stamp=new Date().toISOString();
      q('serial-value').textContent=temp.toFixed(1)+' °C · '+label.toUpperCase();
      q('serial-status').textContent='Terhubung · '+q('serial-port').value;
      log(stamp+' RX: Suhu: '+temp.toFixed(1)+' | '+label+(logging?' [CSV]':''));
      if(logging){if(rows.length<10000)rows.push([stamp,temp.toFixed(1),label,threshold,'simulasi']);else{logging=false;log('Batas 10.000 baris; ekspor lalu bersihkan dataset.');}}
      saveRows();record();controls();
    }
    q('serial-connect').onclick=()=>{connected=!connected;if(!connected){stopAuto();logging=false;q('serial-value').textContent='-- °C';}q('serial-status').textContent=connected?'Terhubung · '+q('serial-port').value:'Terputus';controls();};
    q('serial-log').onclick=()=>{logging=!logging;controls();};
    q('serial-send').onclick=()=>receive();q('serial-invalid').onclick=()=>receive(true);
    q('serial-auto').onclick=()=>{if(timer)stopAuto();else{receive();timer=setInterval(receive,2000);}controls();};
    q('serial-clear').onclick=()=>{if(rows.length&&!confirm('Hapus seluruh dataset simulasi pada sesi ini?'))return;rows=[];saveRows();q('serial-output').textContent='';controls();};
    q('serial-export').onclick=()=>{const csv=['timestamp,suhu_celsius,label,ambang_celsius,sumber',...rows.map(r=>r.join(','))].join('\r\n')+'\r\n';const url=URL.createObjectURL(new Blob([csv],{type:'text/csv;charset=utf-8'}));const a=document.createElement('a');a.href=url;a.download='data_suhu_simulasi.csv';a.click();setTimeout(()=>URL.revokeObjectURL(url),2000);};
    controls();
    return {dispose(){stopAuto();container.replaceChildren();container.hidden=true;}};
  }
};

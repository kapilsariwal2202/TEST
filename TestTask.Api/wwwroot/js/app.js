(function () {
  function el(id) { return document.getElementById(id); }
  function show(screenId) {
    document.querySelectorAll('.screen').forEach(s => s.classList.remove('active'));
    el(screenId).classList.add('active');
  }
  function esc(s) { const d = document.createElement('div'); d.textContent = s; return d.innerHTML; }

  function home() { show('home'); }
  function search() {
    show('search');
    el('msg').innerHTML = '';
    el('results').innerHTML = '';
    doSearch();
  }
  function doSearch() {
    el('results').innerHTML = '<tr><td colspan="6">Loading...</td></tr>';
    fetch('/api/items/search', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        title: el('txtTitle').value.trim() || null,
        category: el('txtCategory').value.trim() || null,
        author: el('txtAuthor').value.trim() || null,
        year: el('txtYear').value.trim() ? parseInt(el('txtYear').value, 10) : null
      })
    })
    .then(r => r.json())
    .then(data => {
      if (!data.length) { el('results').innerHTML = '<tr><td colspan="6">No results.</td></tr>'; return; }
      el('results').innerHTML = data.map(i =>
        '<tr><td>' + i.id + '</td><td>' + esc(i.title) + '</td><td>' + esc(i.category) + '</td><td>' + esc(i.author) + '</td><td>' + i.year + '</td><td><a href="#" data-id="' + i.id + '">View</a></td></tr>'
      ).join('');
      el('results').querySelectorAll('a[data-id]').forEach(a => a.onclick = function (e) { e.preventDefault(); details(parseInt(this.dataset.id, 10)); });
    })
    .catch(() => { el('results').innerHTML = '<tr><td colspan="6">Error</td></tr>'; });
  }
  function details(id) {
    show('details');
    el('detailContent').innerHTML = 'Loading...';
    el('detailMsg').innerHTML = '';
    fetch('/api/items/' + id)
    .then(r => { if (r.status === 404) throw new Error('Not found'); return r.json(); })
    .then(item => {
      el('detailContent').innerHTML = '<div class="card"><h3>' + esc(item.title) + '</h3><p>' + esc(item.category) + ' · ' + esc(item.author) + ' · ' + item.year + '</p><p>' + esc(item.description) + '</p></div>';
    })
    .catch(() => { el('detailContent').innerHTML = ''; el('detailMsg').innerHTML = 'Not found'; });
  }

  el('lnkHome').onclick = e => { e.preventDefault(); home(); };
  el('lnkSearch').onclick = el('lnkGoSearch').onclick = e => { e.preventDefault(); search(); };
  el('btnSearch').onclick = e => { e.preventDefault(); doSearch(); };
  el('btnBack').onclick = e => { e.preventDefault(); search(); };
  home();
})();

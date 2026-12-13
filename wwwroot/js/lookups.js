let lookupPage = 1;
let lookupModal;

async function loadLookup(type, page = 1) {
    lookupPage = Math.max(1, page);
    const search = document.getElementById('lookup-query')?.value || '';
    const host = document.getElementById('lookup-list');
    host.innerHTML = '<div class="text-center text-secondary py-4">Loading...</div>';
    const response = await fetch(`/Lookup/List?type=${encodeURIComponent(type)}&search=${encodeURIComponent(search)}&page=${lookupPage}`);
    if (!response.ok) { host.innerHTML = '<div class="alert alert-danger">Could not load records.</div>'; return; }
    host.innerHTML = await response.text();
}
function searchLookup(event, type) { event.preventDefault(); loadLookup(type, 1); return false; }
function resetLookup(type) { document.getElementById('lookup-query').value = ''; loadLookup(type, 1); }

async function openLookupForm(type, id, mode) {
    const response = await fetch(`/Lookup/Form?type=${type}&id=${id || ''}&mode=${mode}`);
    document.getElementById('lookup-modal-content').innerHTML = await response.text();
    lookupModal = bootstrap.Modal.getOrCreateInstance(document.getElementById('lookupModal'));
    lookupModal.show();
}
async function showLookupDetails(type, id) {
    const response = await fetch(`/Lookup/Details?type=${type}&id=${id}`);
    document.getElementById('lookup-modal-content').innerHTML = await response.text();
    lookupModal = bootstrap.Modal.getOrCreateInstance(document.getElementById('lookupModal'));
    lookupModal.show();
}
async function submitLookup(event, type, action) {
    event.preventDefault();
    const form = event.target;
    const button = form.querySelector('button[type="submit"]');
    button.disabled = true; button.textContent = 'Saving...';
    const token = form.querySelector('input[name="__RequestVerificationToken"]').value;
    const body = new FormData(form);
    try {
        const response = await fetch(`/Lookup/${action}`, {
            method: 'POST', body,
            headers: { 'RequestVerificationToken': token }
        });
        const contentType = response.headers.get('content-type') || '';
        if (response.ok && contentType.includes('application/json')) {
            const result = await response.json();
            if (result.success) { lookupModal.hide(); await loadLookup(type, lookupPage); return false; }
        }
        const html = await response.text();
        document.getElementById('lookup-modal-content').innerHTML = html;
    } catch { document.getElementById('form-error').textContent = 'A network error occurred. Please try again.'; }
    finally {
        const current = document.querySelector('#lookup-form button[type="submit"]');
        if (current) { current.disabled = false; current.textContent = 'Save'; }
    }
    return false;
}
async function deleteLookup(type, id) {
    if (!confirm('Are you sure you want to delete this record?')) return;
    const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const data = new FormData(); data.append('type', type); data.append('id', id);
    // A token is generated in the page-level hidden form below.
    data.append('__RequestVerificationToken', token || '');
    const response = await fetch('/Lookup/Delete', { method: 'POST', body: data, headers: { 'RequestVerificationToken': token || '' } });
    if (response.ok) await loadLookup(type, lookupPage);
    else { const result = await response.json().catch(() => null); alert(result?.message || 'Unable to delete this record.'); }
}

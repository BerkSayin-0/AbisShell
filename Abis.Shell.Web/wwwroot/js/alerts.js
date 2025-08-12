// SweetAlert2 - ortak yardımcılar
const toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 2500,
    timerProgressBar: true
});

function toastSuccess(msg) { toast.fire({ icon: 'success', title: msg || 'İşlem başarılı' }); }
function toastError(msg) { toast.fire({ icon: 'error', title: msg || 'Bir hata oluştu' }); }

async function confirmDanger(opts) {
    const res = await Swal.fire({
        title: opts?.title || 'Emin misiniz?',
        text: opts?.text || 'Bu işlem geri alınamaz.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: opts?.confirmText || 'Evet',
        cancelButtonText: opts?.cancelText || 'Vazgeç'
    });
    return res.isConfirmed;
}

// TempData üzerinden mesaj yakalama
document.addEventListener('DOMContentLoaded', () => {
    const ok = document.getElementById('tmp-success')?.value;
    const err = document.getElementById('tmp-error')?.value;
    if (ok) toastSuccess(ok);
    if (err) toastError(err);
});

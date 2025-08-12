// Türkçe dil
const trLang = {
    decimal: ",", thousands: ".",
    emptyTable: "Tabloda herhangi bir veri mevcut değil",
    info: "_TOTAL_ kayıttan _START_ - _END_ arası gösteriliyor",
    infoEmpty: "Kayıt yok", infoFiltered: "(_MAX_ kayıt içerisinden filtrelendi)",
    lengthMenu: "Sayfada _MENU_ kayıt göster",
    loadingRecords: "Yükleniyor...", processing: "İşleniyor...",
    search: "Ara:", zeroRecords: "Eşleşen kayıt bulunamadı",
    paginate: { first: "İlk", last: "Son", next: "Sonraki", previous: "Önceki" },
    aria: { sortAscending: ": artan", sortDescending: ": azalan" },
    buttons: { print: "Yazdır", copy: "Kopyala", excel: "Excel", csv: "CSV", colvis: "Kolon" }
};

function initDataTable(selector) {
    const el = document.querySelector(selector);
    if (!el) return null;

    // .no-export sütunu indeksleri
    const noExportIdx = [];
    el.querySelectorAll('thead th').forEach((th, i) => {
        if (th.classList.contains('no-export')) noExportIdx.push(i);
    });

    return new DataTable(el, {
        responsive: true,
        fixedHeader: true,
        language: trLang,
        pageLength: 10,
        lengthMenu: [10, 25, 50, 100],
        stateSave: true,
        stateDuration: 0, // kalıcı (localStorage)
        order: [[1, 'asc']], // Name (EN)
        columnDefs: [
            { targets: noExportIdx, orderable: false, searchable: false }
        ],
        layout: {
            topStart: {
                buttons: [
                    { extend: 'excelHtml5', exportOptions: { columns: ':visible:not(.no-export)' } },
                    { extend: 'csvHtml5', exportOptions: { columns: ':visible:not(.no-export)' } },
                    { extend: 'print', exportOptions: { columns: ':visible:not(.no-export)' } },
                    { extend: 'colvis' }
                    // { extend: 'pdfHtml5' } // pdfmake eklenirse aç
                ]
            }
        }
    });
}

document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('table.dt-table').forEach(t => initDataTable('#' + t.id));
});

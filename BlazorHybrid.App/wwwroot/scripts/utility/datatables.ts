// Core
import DataTable from 'datatables.net';

import 'datatables.net-buttons';
import 'datatables.net-responsive';
import 'datatables.net-select';

// Initialize
document.addEventListener('DOMContentLoaded', () => {
    const dataTables = document.querySelectorAll("[data-datatable]") as NodeListOf<HTMLElement>;
    dataTables.forEach(dataTable => {
        new DataTable('#myTable', {
            responsive: true,
            buttons: true,
            select: true,
        });
    });
});

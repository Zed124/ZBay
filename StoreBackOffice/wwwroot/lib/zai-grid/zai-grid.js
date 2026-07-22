'use strict';

__setActivePage(config.activePage);

//#region variables... 
const DEFAULT_OPTIONS = {
    pageSize: 5,
    allowedSizes: [5, 15, 20, 50, 100, 200]
};

const GLOBALS = {
    ...DEFAULT_OPTIONS,
    ...(window.globalZaiOptions || {})
};

const state = {
    currentPage: 1,
    pageSize: GLOBALS.pageSize,
    currentSearch: '',
    currentColumn: '',
    isAsc: true
};
//#endregion

//#region fn's...

function getDataFromServer(config) {
    __showLoadingMask();

    $.ajax({
        url: config.url,
        type: 'post',
        contentType: 'application/json',
        data: JSON.stringify({
            Search: state.currentSearch,
            Page: state.currentPage,
            PageSize: state.pageSize,
            ColumnName: state.currentColumn,
            IsAsc: state.isAsc
        }),
        success: function (response) {
            buildBody(response.data, config);
            buildPagination(response.totalPages);
            updateSortUI();

            __hideLoadingMask();
        },
        error: function (error) {
            __hideLoadingMask();
        },
    });
}

function buildControls(config) {

    let optionsHtml = '';

    GLOBALS.allowedSizes.forEach(size => {

        optionsHtml += `
            <option value="${size}"
                ${size === state.pageSize ? 'selected' : ''}>
                ${size}
            </option>
        `;
    });

    let html = `
        <div class="d-flex justify-content-between align-items-center mb-3">

            <form class="d-flex" role="search">
                <input id="search"
                       class="form-control me-2"
                       type="search"
                       placeholder="Search"
                       aria-label="Search" />

                <a id="reset" class="btn btn-outline-danger">
                    Reset
                </a>
            </form>

            <div class="d-flex align-items-center gap-2">
                <label>Show</label>

                <select id="pageSize" class="form-select w-auto">
                    ${optionsHtml}
                </select>
            </div>

        </div>
    `;

    document.querySelector(`${config.html_id} .zai-grid`)
        .insertAdjacentHTML('afterbegin', html);
}

function buildPaginationContainer(config) {

    let html = `
        <nav aria-label="Page navigation example">
            <ul class="pagination justify-content-center">
            </ul>
        </nav>
    `;

    document.querySelector(`${config.html_id} .zai-grid`)
        .insertAdjacentHTML('beforeend', html);
}

function buildHeader(config) {
    let html = '<tr><th>Actions</th>';
    config.columns.forEach(column => {
        html += `
            <th class="sortable" data-column="${column.sortKey}">
                ${column.title}
                <span class="sort-asc d-none">
                    <svg viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg"><g id="SVGRepo_bgCarrier" stroke-width="0"></g><g id="SVGRepo_tracerCarrier" stroke-linecap="round" stroke-linejoin="round"></g><g id="SVGRepo_iconCarrier"> <path d="M4 8H13" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round"></path> <path d="M6 13H13" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round"></path> <path d="M8 18H13" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round"></path> <path d="M17 20V4L20 8" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path> </g></svg>
                </span>
                <span class="sort-desc d-none">
                    <svg viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg"><g id="SVGRepo_bgCarrier" stroke-width="0"></g><g id="SVGRepo_tracerCarrier" stroke-linecap="round" stroke-linejoin="round"></g><g id="SVGRepo_iconCarrier"> <path d="M4 16L13 16" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round"></path> <path d="M6 11H13" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round"></path> <path d="M8 6L13 6" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round"></path> <path d="M17 4L17 20L20 16" stroke="#1C274C" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path> </g></svg>
                </span>
            </th>
        `;
    });
    html += '</tr>';
    document.querySelector(`${config.html_id} table thead`).innerHTML = html;
}

function buildBody(data, config) {
    let html = '';

    // loop through data
    data.forEach(item => {
        let viewButton = "";

        if (config.html_id === "#product-index") {
            viewButton = `
        <a href="#" class="btn btn-info" data-bs-toggle="modal" data-bs-target="#imageModal${item.id}">
            <svg viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                <g id="SVGRepo_iconCarrier">
                    <path d="M15.7955 15.8111L21 21M18 10.5C18 14.6421 14.6421 18 10.5 18C6.35786 18 3 14.6421 3 10.5C3 6.35786 6.35786 3 10.5 3C14.6421 3 18 6.35786 18 10.5Z" stroke="#000000" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    </path>
                </g>
            </svg>
            <span class="d-none d-lg-inline">View</span>
        </a>
    `;
        }

        html += `
<tr>
    <td>
        <a class="btn btn-warning" href="${config.urls.editUrl}?Id=${item.id}">
            <svg viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg"><g id="SVGRepo_bgCarrier" stroke-width="0"></g><g id="SVGRepo_tracerCarrier" stroke-linecap="round" stroke-linejoin="round"></g><g id="SVGRepo_iconCarrier"> <path d="M21.2799 6.40005L11.7399 15.94C10.7899 16.89 7.96987 17.33 7.33987 16.7C6.70987 16.07 7.13987 13.25 8.08987 12.3L17.6399 2.75002C17.8754 2.49308 18.1605 2.28654 18.4781 2.14284C18.7956 1.99914 19.139 1.92124 19.4875 1.9139C19.8359 1.90657 20.1823 1.96991 20.5056 2.10012C20.8289 2.23033 21.1225 2.42473 21.3686 2.67153C21.6147 2.91833 21.8083 3.21243 21.9376 3.53609C22.0669 3.85976 22.1294 4.20626 22.1211 4.55471C22.1128 4.90316 22.0339 5.24635 21.8894 5.5635C21.7448 5.88065 21.5375 6.16524 21.2799 6.40005V6.40005Z" stroke="#000000" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path> <path d="M11 4H6C4.93913 4 3.92178 4.42142 3.17163 5.17157C2.42149 5.92172 2 6.93913 2 8V18C2 19.0609 2.42149 20.0783 3.17163 20.8284C3.92178 21.5786 4.93913 22 6 22H17C19.21 22 20 20.2 20 18V13" stroke="#000000" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path> </g></svg>
            <span class="d-none d-lg-inline">Edit</span>
        </a>

        ${viewButton}

        <a href="#"
                class="btn btn-danger"
                data-bs-toggle="modal"
                data-bs-target="#deleteModal${item.id}">
            <svg viewBox="-0.5 0 25 25" fill="none" xmlns="http://www.w3.org/2000/svg">
                <g id="SVGRepo_iconCarrier">
                    <path d="M4 8.78998V18.56C4 19.6209 4.42149 20.6383 5.17163 21.3884C5.92178 22.1386 6.93913 22.56 8 22.56H16C17.0609 22.56 18.0783 22.1386 18.8284 21.3884C19.5786 20.6383 20 19.6209 20 18.56V8.78003" stroke="#000000" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path>
                    <path d="M9 13.56H15" stroke="#000000" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path>
                    <path d="M22 6.56C22 5.49913 21.5786 4.48171 20.8284 3.73157C20.0783 2.98142 19.0609 2.56 18 2.56H6C4.93913 2.56 3.92178 2.98142 3.17163 3.73157C2.42149 4.48171 2 5.49913 2 6.56C2 7.09043 2.21074 7.59917 2.58582 7.97424C2.96089 8.34932 3.46957 8.56 4 8.56H20C20.5304 8.56 21.0392 8.34932 21.4142 7.97424C21.7893 7.59917 22 7.09043 22 6.56Z" stroke="#000000" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"></path>
                </g>
            </svg>
            <span class="d-none d-lg-inline">Delete</span>
        </a>

        <!-- Delete Modal -->
        <div class="modal fade" id="deleteModal${item.id}" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">
                            Confirm Delete
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal">
                        </button>
                    </div>
                    <div class="modal-body">
                        Are you sure you want to delete this user?
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                            Cancel
                        </button>
                        <a class="btn btn-danger" href="${config.urls.deleteUrl}?Id=${item.id}">
                            Confirm Delete
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Image Modal -->
        <div class="modal fade" id="imageModal${item.id}" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">
                            ${item.productName}
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal">
                        </button>
                    </div>
                    <div class="modal-body text-center">
                        <img src="${item.imagePath}" class="img-fluid rounded" alt="${item.productName}" />        
                    </div>
                </div>
            </div>
        </div>
    </td>    `;

        config.columns.forEach(column => {
            let value = item[column.key];

            if (typeof value === 'boolean') {
                value = value ? 'Yes' : 'No';
            }

            if (typeof value === 'string' && value.includes('T00:00:00')) {
                value = value.split('T')[0];
            }

            html += `<td>${value}</td>`;
        });
        html += '</tr>';
    });

    let pageTable = document.querySelector(`${config.html_id} table tbody`);
    pageTable.innerHTML = html;
}

function buildPagination(totalPages) {

    let html = '';

    let startPage = state.currentPage - 2;
    let endPage = state.currentPage + 2;

    if (startPage < 1) {
        startPage = 1;
    }

    if (endPage > totalPages) {
        endPage = totalPages;
    }

    // First Page
    if (startPage > 1) {

        html += `
            <li class="page-item">
                <a class="page-link"
                   href="#"
                   onclick="changePage(1)">
                    1
                </a>
            </li>
        `;

        // dots ...
        if (startPage > 2) {
            html += `
                <li class="page-item disabled">
                    <span class="page-link">...</span>
                </li>
            `;
        }
    }

    // Middle Page
    for (let i = startPage; i <= endPage; i++) {
        html += `
            <li class="page-item ${i === state.currentPage ? 'active' : ''}">
                <a class="page-link"
                   href="#"
                   onclick="changePage(${i})">
                    ${i}
                </a>
            </li>
        `;
    }

    // Last Page
    if (endPage < totalPages) {

        // dots ...
        if (endPage < totalPages - 1) {
            html += `
                <li class="page-item disabled">
                    <span class="page-link">...</span>
                </li>
            `;
        }

        html += `
            <li class="page-item">
                <a class="page-link"
                   href="#"
                   onclick="changePage(${totalPages})">
                    ${totalPages}
                </a>
            </li>
        `;
    }

    document.querySelector(`${config.html_id} .pagination`).innerHTML = html;
}

function changePage(page) {
    state.currentPage = page;
    getDataFromServer(config);
}

function sortBy(columnName) {

    if (state.currentColumn === columnName) {

        state.isAsc = !state.isAsc;
    }
    else {

        state.currentColumn = columnName;

        state.isAsc = true;
    }

    state.currentPage = 1;

    getDataFromServer(config);
}

function updateSortUI() {

    document.querySelectorAll('.sortable')
        .forEach(header => {
            header.classList.remove('table-active');
            header.querySelector('.sort-asc')?.classList.add('d-none');
            header.querySelector('.sort-desc')?.classList.add('d-none');
        });

    let activeHeader = document.querySelector(`[data-column="${state.currentColumn}"]`);
    if (!activeHeader) {
        return;
    }

    activeHeader.classList.add('table-active');
    if (state.isAsc) {
        activeHeader.querySelector('.sort-asc')?.classList.remove('d-none');
    }
    else {
        activeHeader.querySelector('.sort-desc')?.classList.remove('d-none');
    }
}

//#endregion

//#region events...
$(document).ready(function () {

    let savedPageSize = __getCookie('pageSize');
    if (savedPageSize != null) {
        state.pageSize = parseInt(savedPageSize);
    }

    buildControls(config);
    buildPaginationContainer(config);
    buildHeader(config);
    getDataFromServer(config);

    document.getElementById("search").addEventListener("input", function () {
        state.currentSearch = this.value;
        state.currentPage = 1;
        getDataFromServer(config);
    });

    document.getElementById("reset").addEventListener("click", function () {
        document.getElementById("search").value = '';
        state.currentSearch = '';
        state.currentPage = 1;
        getDataFromServer(config);
    });

    document.getElementById("pageSize").addEventListener("change", function () {
        state.pageSize = parseInt(this.value);
        __setCookie('pageSize', state.pageSize, 30);
        state.currentPage = 1;
        getDataFromServer(config);
    });
});
$(document).on('click', '.sortable', function () {
    sortBy(this.dataset.column)
});

//#endregion
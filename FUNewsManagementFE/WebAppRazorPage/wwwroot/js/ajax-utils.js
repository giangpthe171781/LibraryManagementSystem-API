/**
 * AJAX Utilities for FU News Management System
 * Chuyển đổi toàn bộ dự án sang sử dụng AJAX
 */

class AjaxUtils {
    constructor() {
        this.baseUrl = window.location.origin;
        this.init();
    }

    init() {
        this.setupGlobalErrorHandler();
        this.setupLoadingIndicator();
        this.setupToastNotifications();
    }

    // ========== LOADING INDICATOR ==========
    setupLoadingIndicator() {
        // Tạo loading overlay
        const loadingHtml = `
            <div id="loadingOverlay" class="loading-overlay" style="display: none;">
                <div class="loading-spinner">
                    <div class="spinner-border text-primary" role="status">
                        <span class="visually-hidden">Loading...</span>
                    </div>
                    <div class="mt-2">Đang xử lý...</div>
                </div>
            </div>
        `;
        document.body.insertAdjacentHTML('beforeend', loadingHtml);

        // CSS cho loading
        const style = document.createElement('style');
        style.textContent = `
            .loading-overlay {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background: rgba(0, 0, 0, 0.5);
                display: flex;
                justify-content: center;
                align-items: center;
                z-index: 9999;
                flex-direction: column;
            }
            .loading-spinner {
                background: white;
                padding: 20px;
                border-radius: 10px;
                text-align: center;
            }
        `;
        document.head.appendChild(style);
    }

    showLoading() {
        document.getElementById('loadingOverlay').style.display = 'flex';
    }

    hideLoading() {
        document.getElementById('loadingOverlay').style.display = 'none';
    }

    // ========== TOAST NOTIFICATIONS ==========
    setupToastNotifications() {
        const toastContainer = `
            <div id="toastContainer" class="toast-container position-fixed top-0 end-0 p-3" style="z-index: 10000;">
            </div>
        `;
        document.body.insertAdjacentHTML('beforeend', toastContainer);
    }

    showToast(message, type = 'success') {
        const toastId = 'toast_' + Date.now();
        const iconMap = {
            success: '✅',
            error: '❌',
            warning: '⚠️',
            info: 'ℹ️'
        };

        const toastHtml = `
            <div id="${toastId}" class="toast align-items-center text-bg-${type} border-0" role="alert">
                <div class="d-flex">
                    <div class="toast-body">
                        ${iconMap[type]} ${message}
                    </div>
                    <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
                </div>
            </div>
        `;

        document.getElementById('toastContainer').insertAdjacentHTML('beforeend', toastHtml);
        const toast = new bootstrap.Toast(document.getElementById(toastId));
        toast.show();

        // Auto remove after hide
        document.getElementById(toastId).addEventListener('hidden.bs.toast', function() {
            this.remove();
        });
    }

    // ========== AJAX HELPERS ==========
    async makeRequest(url, options = {}) {
        const defaultOptions = {
            method: 'GET',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'X-Requested-With': 'XMLHttpRequest'
            },
            credentials: 'include' // Đảm bảo gửi cookies authentication
        };

        const finalOptions = { ...defaultOptions, ...options };

        // Add CSRF token if it's a POST request
        if (finalOptions.method === 'POST') {
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;
            if (token) {
                finalOptions.headers['RequestVerificationToken'] = token;
            }
        }

        try {
            this.showLoading();
            const response = await fetch(url, finalOptions);
            
            // Xử lý redirect (có thể là do unauthorized)
            if (response.redirected) {
                window.location.href = response.url;
                return null;
            }

            // Xử lý lỗi authorization
            if (response.status === 401) {
                this.showToast('Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.', 'warning');
                setTimeout(() => {
                    window.location.href = '/SystemAccounts/Login';
                }, 2000);
                return null;
            }

            if (response.status === 403) {
                this.showToast('Bạn không có quyền thực hiện hành động này.', 'error');
                return null;
            }

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const contentType = response.headers.get('content-type');
            if (contentType && contentType.includes('application/json')) {
                return await response.json();
            } else {
                return await response.text();
            }
        } catch (error) {
            console.error('AJAX Error:', error);
            this.showToast('Có lỗi xảy ra: ' + error.message, 'error');
            throw error;
        } finally {
            this.hideLoading();
        }
    }

    // ========== FORM HELPERS ==========
    serializeForm(form) {
        const formData = new FormData(form);
        return new URLSearchParams(formData).toString();
    }

    // ========== DEBOUNCE HELPER ==========
    debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }

    // ========== ERROR HANDLER ==========
    setupGlobalErrorHandler() {
        window.addEventListener('unhandledrejection', (event) => {
            console.error('Unhandled promise rejection:', event.reason);
            this.showToast('Có lỗi không mong muốn xảy ra', 'error');
        });
    }

    // ========== TABLE UPDATE HELPERS ==========
    updateTableRow(tableSelector, rowData, rowId) {
        const table = document.querySelector(tableSelector);
        const existingRow = table.querySelector(`tr[data-id="${rowId}"]`);
        
        if (existingRow) {
            // Update existing row
            existingRow.outerHTML = rowData;
        } else {
            // Add new row
            table.querySelector('tbody').insertAdjacentHTML('beforeend', rowData);
        }
    }

    removeTableRow(tableSelector, rowId) {
        const row = document.querySelector(`${tableSelector} tr[data-id="${rowId}"]`);
        if (row) {
            row.remove();
        }
    }

    // ========== MODAL HELPERS ==========
    loadModalContent(modalId, url) {
        return this.makeRequest(url)
            .then(html => {
                const modalContent = document.querySelector(`#${modalId} .modal-body`);
                if (modalContent) {
                    modalContent.innerHTML = html;
                }
                return html;
            });
    }

    closeModal(modalId) {
        const modal = bootstrap.Modal.getInstance(document.getElementById(modalId));
        if (modal) {
            modal.hide();
        }
    }
}

// Initialize global AJAX utilities
window.ajaxUtils = new AjaxUtils();

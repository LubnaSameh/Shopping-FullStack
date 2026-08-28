// ==========================================================================
// Next-Gen 2026 E-Commerce Interactivity & UI Engine
// ==========================================================================

document.addEventListener('DOMContentLoaded', () => {
    // 1. Initialize Quick Add to Cart via AJAX
    initAddToCartButtons();

    // 2. Initial Cart Count Sync
    fetchCartCount();

    // 3. Global Keyboard Shortcuts (e.g. '/' or 'Ctrl+K' to focus search)
    initKeyboardShortcuts();

    // 4. Quantity Increment/Decrement Steppers
    initQuantitySteppers();

    // 5. Tooltips and Popovers
    initBootstrapComponents();
});

function initAddToCartButtons() {
    document.querySelectorAll('.btn-add-to-cart-ajax').forEach(btn => {
        btn.addEventListener('click', async (e) => {
            e.preventDefault();
            const productId = btn.getAttribute('data-product-id');
            const qtyInput = document.querySelector(`#qty-${productId}`) || document.querySelector('#product-detail-qty');
            const quantity = qtyInput ? parseInt(qtyInput.value) || 1 : 1;

            const originalContent = btn.innerHTML;
            btn.disabled = true;
            btn.innerHTML = '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Adding...';

            try {
                const formData = new FormData();
                formData.append('productId', productId);
                formData.append('quantity', quantity);
                formData.append('isAjax', 'true');

                const response = await fetch('/Cart/AddToCart', {
                    method: 'POST',
                    body: formData,
                    headers: {
                        'X-Requested-With': 'XMLHttpRequest'
                    }
                });

                if (response.ok) {
                    const result = await response.json();
                    if (result.success) {
                        updateCartBadges(result.count);
                        showToast(result.message || 'Product successfully added to cart!', 'success');
                        
                        // Button success animation
                        btn.innerHTML = '<i class="bi bi-check-lg"></i> Added!';
                        btn.classList.add('btn-success');
                        setTimeout(() => {
                            btn.innerHTML = originalContent;
                            btn.classList.remove('btn-success');
                            btn.disabled = false;
                        }, 1800);
                        return;
                    }
                }
                showToast('Failed to add product to cart.', 'danger');
            } catch (err) {
                console.error('Add to Cart Error:', err);
                showToast('Unable to connect to server. Please try again.', 'danger');
            } finally {
                if (btn.innerHTML.includes('Adding...')) {
                    btn.disabled = false;
                    btn.innerHTML = originalContent;
                }
            }
        });
    });
}

function initQuantitySteppers() {
    document.querySelectorAll('.qty-btn-decrease').forEach(btn => {
        btn.addEventListener('click', () => {
            const input = btn.closest('.input-group')?.querySelector('.qty-input') || btn.nextElementSibling;
            if (input && parseInt(input.value) > 1) {
                input.value = parseInt(input.value) - 1;
                input.dispatchEvent(new Event('change'));
            }
        });
    });

    document.querySelectorAll('.qty-btn-increase').forEach(btn => {
        btn.addEventListener('click', () => {
            const input = btn.closest('.input-group')?.querySelector('.qty-input') || btn.previousElementSibling;
            if (input) {
                const max = parseInt(input.getAttribute('max')) || 99;
                if (parseInt(input.value) < max) {
                    input.value = parseInt(input.value) + 1;
                    input.dispatchEvent(new Event('change'));
                }
            }
        });
    });
}

function initKeyboardShortcuts() {
    document.addEventListener('keydown', (e) => {
        // Focus search input on Ctrl+K or '/'
        if ((e.ctrlKey && e.key === 'k') || (e.key === '/' && document.activeElement.tagName !== 'INPUT' && document.activeElement.tagName !== 'TEXTAREA')) {
            const searchInput = document.querySelector('input[name="SearchTerm"]') || document.querySelector('.global-search-input');
            if (searchInput) {
                e.preventDefault();
                searchInput.focus();
                searchInput.select();
            }
        }
    });
}

function initBootstrapComponents() {
    if (typeof bootstrap !== 'undefined') {
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(el => new bootstrap.Tooltip(el));
    }
}

async function fetchCartCount() {
    try {
        const response = await fetch('/Cart/GetCartCount');
        if (response.ok) {
            const data = await response.json();
            updateCartBadges(data.count);
        }
    } catch (e) {
        console.error('Error fetching cart count:', e);
    }
}

function updateCartBadges(count) {
    document.querySelectorAll('.cart-badge-count').forEach(el => {
        el.textContent = count;
        if (count > 0) {
            el.classList.remove('d-none');
            el.classList.add('badge-pulse');
            setTimeout(() => el.classList.remove('badge-pulse'), 1000);
        } else {
            el.classList.add('d-none');
        }
    });
}

function showToast(message, type = 'success') {
    const toastContainer = document.getElementById('toastContainer') || createToastContainer();
    
    let bgGradient = 'linear-gradient(135deg, #10b981 0%, #059669 100%)';
    let iconClass = 'bi-check2-circle';
    let title = 'Success';

    if (type === 'danger' || type === 'error') {
        bgGradient = 'linear-gradient(135deg, #ef4444 0%, #b91c1c 100%)';
        iconClass = 'bi-exclamation-octagon';
        title = 'Error';
    } else if (type === 'warning') {
        bgGradient = 'linear-gradient(135deg, #f59e0b 0%, #d97706 100%)';
        iconClass = 'bi-exclamation-triangle';
        title = 'Notice';
    } else if (type === 'info') {
        bgGradient = 'linear-gradient(135deg, #6366f1 0%, #4f46e5 100%)';
        iconClass = 'bi-info-circle';
        title = 'Information';
    }

    const toastEl = document.createElement('div');
    toastEl.className = 'toast align-items-center text-white border-0 shadow-lg mb-3 rounded-4 overflow-hidden';
    toastEl.style.background = bgGradient;
    toastEl.style.backdropFilter = 'blur(16px)';
    toastEl.setAttribute('role', 'alert');
    toastEl.setAttribute('aria-live', 'assertive');
    toastEl.setAttribute('aria-atomic', 'true');
    toastEl.innerHTML = `
        <div class="d-flex align-items-center p-3">
            <div class="rounded-circle bg-white bg-opacity-25 p-2 me-3 d-flex align-items-center justify-content-center" style="width: 38px; height: 38px; min-width: 38px;">
                <i class="bi ${iconClass} fs-5 text-white"></i>
            </div>
            <div class="toast-body p-0 flex-grow-1">
                <div class="fw-bold small opacity-90 mb-0">${title}</div>
                <div class="fw-semibold small">${message}</div>
            </div>
            <button type="button" class="btn-close btn-close-white ms-3 me-1" data-bs-dismiss="toast" aria-label="Close"></button>
        </div>
    `;

    toastContainer.appendChild(toastEl);
    if (typeof bootstrap !== 'undefined') {
        const toast = new bootstrap.Toast(toastEl, { delay: 4000 });
        toast.show();
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    } else {
        setTimeout(() => toastEl.remove(), 4000);
    }
}

function createToastContainer() {
    const container = document.createElement('div');
    container.id = 'toastContainer';
    container.className = 'toast-container position-fixed bottom-0 end-0 p-3 p-md-4';
    container.style.zIndex = '99999';
    document.body.appendChild(container);
    return container;
}

// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Ẩn hiện mật khẩu đăng nhập và đăng ký
document.querySelectorAll(".toggle-password")
    .forEach(function (button) {

        button.addEventListener("click", function () {

            const input = document.getElementById(
                button.dataset.target
            );

            const icon = button.querySelector("i");

            if (!input || !icon) return;

            const isPassword = input.type === "password";

            input.type = isPassword ? "text" : "password";

            icon.classList.toggle("bi-eye", !isPassword);
            icon.classList.toggle("bi-eye-slash", isPassword);

            button.setAttribute(
                "aria-label",
                isPassword ? "Ẩn mật khẩu" : "Hiện mật khẩu"
            );
        });
    });
// =====================================
// DONG MO MENU ADMIN
// =====================================

document.addEventListener("DOMContentLoaded", function () {

    const adminToggle =
        document.getElementById("adminToggle");

    const adminSidebar =
        document.getElementById("adminSidebar");

    if (adminToggle && adminSidebar) {

        adminToggle.addEventListener("click", function () {

            const collapsed =
                adminSidebar.classList.toggle("collapsed");

            adminToggle.setAttribute(
                "aria-expanded",
                String(!collapsed)
            );

        });

    }

});
// ==========================================
// XEM TRUOC HINH ANH DANH MUC
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const input = document.getElementById("categoryImage");
    const preview = document.getElementById("categoryPreview");

    if (!input || !preview) return;

    const originalSrc = preview.getAttribute("src");
    const originalHidden = preview.hidden;

    let previewUrl = null;

    input.addEventListener("change", function () {

        if (previewUrl) {
            URL.revokeObjectURL(previewUrl);
            previewUrl = null;
        }

        const file = input.files[0];

        if (!file) {

            if (originalSrc) {
                preview.src = originalSrc;
            } else {
                preview.removeAttribute("src");
            }

            preview.hidden = originalHidden;

            return;
        }

        const allowedTypes = [
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        if (!allowedTypes.includes(file.type)) {

            alert("Vui lòng chọn ảnh JPG, PNG hoặc WEBP.");

            input.value = "";
            input.dispatchEvent(new Event("change"));

            return;
        }

        if (file.size > 5 * 1024 * 1024) {

            alert("Hình ảnh không được vượt quá 5MB.");

            input.value = "";
            input.dispatchEvent(new Event("change"));

            return;
        }

        previewUrl = URL.createObjectURL(file);

        preview.src = previewUrl;
        preview.hidden = false;

    });

});
// ==========================================
// XEM TRUOC HINH ANH SAN PHAM
// ==========================================

function previewProductImage(input, previewId, placeholderId) {

    const preview = document.getElementById(previewId);

    const placeholder =
        document.getElementById(placeholderId);

    if (!input.files || !input.files[0]) {
        return;
    }

    const file = input.files[0];

    // Kiểm tra định dạng

    const allowedTypes = [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    if (!allowedTypes.includes(file.type)) {

        alert("Chỉ chấp nhận ảnh JPG, JPEG, PNG và WEBP.");

        input.value = "";

        return;
    }

    // Kiểm tra dung lượng

    if (file.size > 5 * 1024 * 1024) {

        alert("Hình ảnh không được vượt quá 5MB.");

        input.value = "";

        return;
    }

    // Đọc và hiển thị hình ảnh

    const reader = new FileReader();

    reader.onload = function (event) {

        preview.src = event.target.result;

        preview.hidden = false;

        if (placeholder) {
            placeholder.hidden = true;
        }
    };

    reader.onerror = function () {

        alert("Không thể đọc hình ảnh.");

        input.value = "";
    };

    reader.readAsDataURL(file);
}
// ==========================================
// ADMIN - QUAN LY TON KHO
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const stockInputs = document.querySelectorAll(
        "input[data-stock-input]"
    );

    stockInputs.forEach(function (input) {

        // KIEM TRA KIEU DU LIEU
        if (!(input instanceof HTMLInputElement)) {
            return;
        }

        function updateStockPreview() {

            const mode = input.getAttribute("data-stock-input");

            const currentStock = Number(
                input.getAttribute("data-current") || "0"
            );

            const resultId = input.getAttribute("data-result");

            const descriptionId = input.getAttribute(
                "data-description"
            );

            if (!resultId || !descriptionId) {
                return;
            }

            const result = document.getElementById(resultId);

            const description = document.getElementById(
                descriptionId
            );

            if (!result || !description) {
                return;
            }

            const rawValue = input.value.trim();

            const quantity = Number(rawValue);

            const maxValue = 2147483647;

            let error = "";

            // KIEM TRA DU LIEU

            if (
                rawValue === "" ||
                !Number.isInteger(quantity)
            ) {
                error = "Vui lòng nhập số nguyên hợp lệ.";

            } else if (quantity < 0) {

                error = "Số lượng không được âm.";

            } else if (mode === "add" && quantity === 0) {

                error = "Số lượng nhập phải lớn hơn 0.";

            } else if (
                quantity > maxValue ||
                (
                    mode === "add" &&
                    currentStock + quantity > maxValue
                )
            ) {

                error = "Số lượng vượt quá giới hạn.";

            }

            // HIEN THI LOI

            if (error !== "") {

                input.setCustomValidity(error);

                result.textContent = "—";

                result.style.color = "#dc2626";

                description.textContent = error;

                return;
            }

            input.setCustomValidity("");

            // NHAP THEM HANG

            if (mode === "add") {

                const total = currentStock + quantity;

                result.textContent =
                    total.toLocaleString("vi-VN");

                result.style.color = "#15803d";

                description.textContent =
                    currentStock.toLocaleString("vi-VN")
                    + " + "
                    + quantity.toLocaleString("vi-VN")
                    + " sản phẩm";
            }

            // DIEU CHINH TON KHO

            if (mode === "edit") {

                const difference = quantity - currentStock;

                result.textContent =
                    quantity.toLocaleString("vi-VN");

                if (difference > 0) {

                    result.style.color = "#15803d";

                    description.textContent =
                        "Tăng "
                        + difference.toLocaleString("vi-VN")
                        + " sản phẩm";

                } else if (difference < 0) {

                    result.style.color = "#dc2626";

                    description.textContent =
                        "Giảm "
                        + Math.abs(difference)
                            .toLocaleString("vi-VN")
                        + " sản phẩm";

                } else {

                    result.style.color = "#15803d";

                    description.textContent =
                        "Số lượng tồn kho không thay đổi.";
                }
            }
        }

        input.addEventListener(
            "input",
            updateStockPreview
        );

        updateStockPreview();

    });

});
// ==========================================
// ADMIN - QUAN LY KHACH HANG
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const customerForms = document.querySelectorAll(
        ".kh-toggle-form"
    );

    customerForms.forEach(function (form) {

        // KIEM TRA KIEU DU LIEU

        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        form.addEventListener("submit", function (event) {

            // LAY THONG TIN KHACH HANG

            const customerName =
                form.getAttribute("data-customer-name")
                || "khách hàng";

            const isActive =
                form.getAttribute("data-active") === "true";

            let message = "";

            // XAC NHAN KHOA TAI KHOAN

            if (isActive) {

                message =
                    'Bạn có chắc chắn muốn khóa tài khoản "' +
                    customerName +
                    '" không?\n\n' +
                    "Khách hàng sẽ không thể đăng nhập " +
                    "cho đến khi được mở khóa.";

            } else {

                // XAC NHAN MO KHOA

                message =
                    'Bạn có chắc chắn muốn mở khóa tài khoản "' +
                    customerName +
                    '" không?\n\n' +
                    "Khách hàng sẽ có thể đăng nhập trở lại.";

            }

            const confirmed = window.confirm(message);

            if (!confirmed) {

                event.preventDefault();

                return;

            }

            // HAN CHE NHAN NUT NHIEU LAN

            const submitButton = form.querySelector(
                'button[type="submit"]'
            );

            if (submitButton instanceof HTMLButtonElement) {

                submitButton.disabled = true;

            }

        });

    });

});
// ==========================================
// QUAN LY DON HANG - MYESTORE
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    // ======================================
    // 1. KIEM TRA KHOANG NGAY TIM KIEM
    // ======================================

    const filterForm =
        document.getElementById("dhFilterForm");

    const tuNgay =
        document.getElementById("dhTuNgay");

    const denNgay =
        document.getElementById("dhDenNgay");

    if (
        filterForm instanceof HTMLFormElement &&
        tuNgay instanceof HTMLInputElement &&
        denNgay instanceof HTMLInputElement
    ) {

        function kiemTraNgay() {

            denNgay.setCustomValidity("");

            if (
                tuNgay.value !== "" &&
                denNgay.value !== "" &&
                tuNgay.value > denNgay.value
            ) {

                denNgay.setCustomValidity(
                    "Ngày kết thúc không được nhỏ hơn ngày bắt đầu."
                );

                return false;
            }

            return true;
        }

        tuNgay.addEventListener("change", function () {

            if (tuNgay.value !== "") {

                denNgay.min = tuNgay.value;

            } else {

                denNgay.removeAttribute("min");
            }

            kiemTraNgay();
        });

        denNgay.addEventListener(
            "change",
            kiemTraNgay
        );

        filterForm.addEventListener(
            "submit",
            function (event) {

                if (!kiemTraNgay()) {

                    event.preventDefault();

                    denNgay.reportValidity();
                }
            }
        );

        if (tuNgay.value !== "") {

            denNgay.min = tuNgay.value;
        }

        kiemTraNgay();
    }

    // ======================================
    // 2. XEM TRUOC TRANG THAI MOI
    // ======================================

    const trangThaiMoi =
        document.getElementById("dhTrangThaiMoi");

    const trangThaiPreview =
        document.getElementById("dhTrangThaiPreview");

    if (
        trangThaiMoi instanceof HTMLSelectElement &&
        trangThaiPreview
    ) {

        function capNhatTrangThaiPreview() {

            const option =
                trangThaiMoi.options[
                trangThaiMoi.selectedIndex
                ];

            if (!option) {

                trangThaiPreview.textContent =
                    "Chưa chọn trạng thái";

                return;
            }

            trangThaiPreview.textContent =
                option.text.trim();
        }

        trangThaiMoi.addEventListener(
            "change",
            capNhatTrangThaiPreview
        );

        capNhatTrangThaiPreview();
    }

    // ======================================
    // 3. DEM KY TU GHI CHU
    // ======================================

    const ghiChu =
        document.getElementById("dhGhiChu");

    const ghiChuCount =
        document.getElementById("dhGhiChuCount");

    if (
        ghiChu instanceof HTMLTextAreaElement &&
        ghiChuCount
    ) {

        function demKyTu() {

            const soKyTu = ghiChu.value.length;

            ghiChuCount.textContent =
                soKyTu + "/500";

            if (soKyTu >= 500) {

                ghiChuCount.classList.add(
                    "text-danger"
                );

                ghiChuCount.classList.remove(
                    "text-muted"
                );

            } else {

                ghiChuCount.classList.remove(
                    "text-danger"
                );

                ghiChuCount.classList.add(
                    "text-muted"
                );
            }
        }

        ghiChu.addEventListener(
            "input",
            demKyTu
        );

        demKyTu();
    }

    // ======================================
    // 4. XAC NHAN CAP NHAT DON HANG
    // ======================================

    const editForm =
        document.getElementById("dhEditForm");

    const saveButton =
        document.getElementById("dhSaveButton");

    if (
        editForm instanceof HTMLFormElement &&
        saveButton instanceof HTMLButtonElement
    ) {

        editForm.addEventListener(
            "submit",
            function (event) {

                if (!editForm.checkValidity()) {

                    event.preventDefault();

                    editForm.reportValidity();

                    return;
                }

                let thongBao =
                    "Bạn có chắc chắn muốn cập nhật đơn hàng này không?";

                if (
                    trangThaiMoi instanceof HTMLSelectElement
                ) {

                    const option =
                        trangThaiMoi.options[
                        trangThaiMoi.selectedIndex
                        ];

                    if (option) {

                        thongBao =
                            "Xác nhận lưu đơn hàng với trạng thái: "
                            + option.text.trim()
                            + "?";
                    }
                }

                const dongY =
                    window.confirm(thongBao);

                if (!dongY) {

                    event.preventDefault();

                    return;
                }

                // HAN CHE GUI FORM NHIEU LAN

                saveButton.disabled = true;

                saveButton.textContent =
                    "Đang lưu...";
            }
        );

        // KHOI PHUC NUT KHI QUAY LAI TRANG

        window.addEventListener(
            "pageshow",
            function () {

                saveButton.disabled = false;

                saveButton.innerHTML =
                    '<i class="bi bi-floppy"></i> Lưu thay đổi';
            }
        );
    }

    // ======================================
    // 5. IN DON HANG
    // ======================================

    const printButtons =
        document.querySelectorAll("[data-dh-print]");

    printButtons.forEach(function (button) {

        button.addEventListener(
            "click",
            function () {

                window.print();
            }
        );
    });

});
// =========================================
// QUAN LY MA GIAM GIA - MYESTORE
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    // 1. XAC NHAN BAT / TAT VOUCHER

    const confirmForms =
        document.querySelectorAll("form[data-mg-confirm]");

    confirmForms.forEach(function (form) {

        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        form.addEventListener("submit", function (event) {

            const message =
                form.getAttribute("data-mg-confirm")
                || "Bạn có chắc chắn muốn thực hiện?";

            if (!window.confirm(message)) {
                event.preventDefault();
            }

        });

    });

    // 2. KIEM TRA FORM VOUCHER

    const voucherForm =
        document.getElementById("mgVoucherForm");

    if (!(voucherForm instanceof HTMLFormElement)) {
        return;
    }

    const codeInput =
        document.getElementById("TenMaGiamGia");

    const typeInput =
        document.getElementById("LoaiGiamGia");

    const valueInput =
        document.getElementById("GiaTriGiam");

    const maxInput =
        document.getElementById("GiamToiDa");

    const minimumInput =
        document.getElementById("DonHangToiThieu");

    const quantityInput =
        document.getElementById("SoLuong");

    const startInput =
        document.getElementById("NgayBatDau");

    const endInput =
        document.getElementById("NgayKetThuc");

    const statusInput =
        document.getElementById("TrangThai");

    const maxGroup =
        document.getElementById("mgMaxDiscountGroup");

    const unit =
        document.getElementById("mgDiscountUnit");

    const hint =
        document.getElementById("mgDiscountHint");

    const remaining =
        document.getElementById("mgRemaining");

    const previewCode =
        document.getElementById("mgPreviewCode");

    const previewValue =
        document.getElementById("mgPreviewValue");

    const previewMinimum =
        document.getElementById("mgPreviewMinimum");

    const previewMaximum =
        document.getElementById("mgPreviewMaximum");

    const previewQuantity =
        document.getElementById("mgPreviewQuantity");

    const previewStatus =
        document.getElementById("mgPreviewStatus");

    // KIEM TRA KIEU PHAN TU HTML

    if (
        !(codeInput instanceof HTMLInputElement) ||
        !(valueInput instanceof HTMLInputElement) ||
        !(maxInput instanceof HTMLInputElement) ||
        !(minimumInput instanceof HTMLInputElement) ||
        !(quantityInput instanceof HTMLInputElement) ||
        !(startInput instanceof HTMLInputElement) ||
        !(endInput instanceof HTMLInputElement) ||
        !(statusInput instanceof HTMLInputElement)
    ) {
        return;
    }

    if (
        !(typeInput instanceof HTMLSelectElement) &&
        !(typeInput instanceof HTMLInputElement)
    ) {
        return;
    }

    // 3. DINH DANG SO TIEN

    function formatMoney(value) {

        const number = Number(value);

        if (!Number.isFinite(number)) {
            return "0 đ";
        }

        return number.toLocaleString("vi-VN", {
            maximumFractionDigits: 2
        }) + " đ";

    }

    // 4. CAP NHAT GIAO DIEN VOUCHER

    function updateVoucherPreview() {

        const code = codeInput.value
            .trim()
            .toUpperCase();

        const type = typeInput.value;

        const value = Number(valueInput.value);

        const minimum =
            Number(minimumInput.value);

        const maximum =
            Number(maxInput.value);

        const quantity =
            Number(quantityInput.value);

        const used = remaining
            ? Number(remaining.getAttribute("data-used") || "0")
            : 0;

        const isPercent =
            type === "PhanTram";

        // MA GIAM GIA

        if (previewCode) {

            previewCode.textContent =
                code || "MA-VOUCHER";

        }

        // LOAI GIAM GIA

        if (unit) {

            unit.textContent =
                isPercent ? "%" : "đ";

        }

        if (hint) {

            hint.textContent = isPercent
                ? "Nhập phần trăm giảm từ 0.01 đến 100."
                : "Nhập số tiền được giảm.";

        }

        if (maxGroup) {

            maxGroup.style.display =
                isPercent ? "" : "none";

        }

        if (isPercent) {

            valueInput.max = "100";
            maxInput.disabled = false;

        } else {

            valueInput.removeAttribute("max");
            maxInput.disabled = true;

        }

        // XEM TRUOC GIA TRI GIAM

        if (previewValue) {

            if (isPercent) {

                previewValue.textContent =
                    "GIẢM " +
                    (Number.isFinite(value) ? value : 0)
                        .toLocaleString("vi-VN") +
                    "%";

            } else {

                previewValue.textContent =
                    "GIẢM " + formatMoney(value);

            }

        }

        if (previewMinimum) {

            previewMinimum.textContent =
                "Đơn hàng tối thiểu " +
                formatMoney(minimum);

        }

        if (previewMaximum) {

            if (isPercent && maximum > 0) {

                previewMaximum.textContent =
                    "Giảm tối đa " +
                    formatMoney(maximum);

            } else if (isPercent) {

                previewMaximum.textContent =
                    "Không giới hạn mức giảm";

            } else {

                previewMaximum.textContent =
                    "Giảm số tiền cố định";

            }

        }

        if (previewQuantity) {

            previewQuantity.textContent =
                Math.max(0, quantity)
                    .toLocaleString("vi-VN")
                + " lượt sử dụng";

        }

        if (remaining) {

            remaining.textContent =
                Math.max(0, quantity - used)
                    .toLocaleString("vi-VN");

        }

        if (previewStatus) {

            previewStatus.textContent =
                statusInput.checked
                    ? "Đang bật"
                    : "Đã tắt";

            previewStatus.className =
                statusInput.checked
                    ? "mg-status mg-success mt-3"
                    : "mg-status mg-secondary mt-3";

        }

        // KIEM TRA GIA TRI GIAM

        valueInput.setCustomValidity("");

        if (
            valueInput.value === "" ||
            !Number.isFinite(value) ||
            value <= 0
        ) {

            valueInput.setCustomValidity(
                "Giá trị giảm phải lớn hơn 0."
            );

        } else if (isPercent && value > 100) {

            valueInput.setCustomValidity(
                "Phần trăm giảm không được vượt quá 100%."
            );

        }

        // KIEM TRA SO LUONG

        quantityInput.setCustomValidity("");

        if (
            quantityInput.value === "" ||
            !Number.isInteger(quantity) ||
            quantity < used ||
            quantity > 2147483647
        ) {

            quantityInput.setCustomValidity(
                "Số lượng không hợp lệ hoặc nhỏ hơn số lượt đã dùng."
            );

        }

        // KIEM TRA THOI GIAN

        endInput.setCustomValidity("");

        if (startInput.value && endInput.value) {

            const start =
                new Date(startInput.value);

            const end =
                new Date(endInput.value);

            if (end <= start) {

                endInput.setCustomValidity(
                    "Ngày kết thúc phải sau ngày bắt đầu."
                );

            }

        }

    }

    // 5. TU DONG IN HOA MA VOUCHER

    codeInput.addEventListener("input", function () {

        if (!codeInput.readOnly) {

            codeInput.value =
                codeInput.value.toUpperCase();

        }

        updateVoucherPreview();

    });

    // 6. LANG NGHE THAY DOI DU LIEU

    const fields = [
        typeInput,
        valueInput,
        maxInput,
        minimumInput,
        quantityInput,
        startInput,
        endInput,
        statusInput
    ];

    fields.forEach(function (field) {

        field.addEventListener(
            "input",
            updateVoucherPreview
        );

        field.addEventListener(
            "change",
            updateVoucherPreview
        );

    });

    // 7. KIEM TRA TRUOC KHI GUI FORM

    voucherForm.addEventListener("submit", function (event) {

        updateVoucherPreview();

        if (!voucherForm.checkValidity()) {

            event.preventDefault();

            voucherForm.reportValidity();

        }

    });

    // 8. KHOI TAO GIAO DIEN

    updateVoucherPreview();

});
// =========================================
// QUAN LY BANNER - MYESTORE
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    // 1. XAC NHAN BAT / TAT BANNER

    const confirmForms =
        document.querySelectorAll("form[data-bn-confirm]");

    confirmForms.forEach(function (form) {

        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        form.addEventListener("submit", function (event) {

            const message =
                form.getAttribute("data-bn-confirm")
                || "Bạn có chắc chắn muốn thực hiện?";

            if (!window.confirm(message)) {

                event.preventDefault();

            }

        });

    });

    // 2. KIEM TRA FORM

    const bannerForm =
        document.getElementById("bnBannerForm");

    if (!(bannerForm instanceof HTMLFormElement)) {
        return;
    }

    const fileInput =
        document.getElementById("FileAnh");

    const titleInput =
        document.getElementById("TieuDe");

    const startInput =
        document.getElementById("NgayBatDau");

    const endInput =
        document.getElementById("NgayKetThuc");

    const statusInput =
        document.getElementById("TrangThai");

    const previewImage =
        document.getElementById("bnImagePreview");

    const placeholder =
        document.getElementById("bnPreviewPlaceholder");

    const imageError =
        document.getElementById("bnImageError");

    const fileInfo =
        document.getElementById("bnFileInfo");

    const imageSize =
        document.getElementById("bnImageSize");

    const removeButton =
        document.getElementById("bnRemoveImage");

    const previewTitle =
        document.getElementById("bnPreviewTitle");

    const statusPreview =
        document.getElementById("bnStatusPreview");

    // KIEM TRA KIEU DU LIEU HTML

    if (
        !(fileInput instanceof HTMLInputElement) ||
        !(titleInput instanceof HTMLInputElement) ||
        !(startInput instanceof HTMLInputElement) ||
        !(endInput instanceof HTMLInputElement) ||
        !(statusInput instanceof HTMLInputElement) ||
        !(previewImage instanceof HTMLImageElement) ||
        !(placeholder instanceof HTMLElement) ||
        !(removeButton instanceof HTMLButtonElement)
    ) {
        return;
    }

    const currentImage =
        fileInput.getAttribute("data-current-image") || "";

    const maxFileSize = 5 * 1024 * 1024;

    const allowedExtensions = [
        "jpg",
        "jpeg",
        "png",
        "webp"
    ];

    let objectUrl = "";

    // 3. GIAI PHONG URL ANH TAM

    function releaseImageUrl() {

        if (objectUrl !== "") {

            URL.revokeObjectURL(objectUrl);

            objectUrl = "";

        }

    }

    // 4. HIEN THI LOI HINH ANH

    function setImageError(message) {

        fileInput.setCustomValidity(message);

        if (imageError) {

            imageError.textContent = message;

        }

    }

    // 5. KHOI PHUC ANH CU

    function restoreCurrentImage() {

        releaseImageUrl();

        removeButton.hidden = true;

        if (fileInfo) {
            fileInfo.textContent = "";
        }

        if (imageSize) {
            imageSize.textContent = "";
        }

        if (currentImage !== "") {

            previewImage.src = currentImage;

            previewImage.hidden = false;

            placeholder.hidden = true;

        } else {

            previewImage.removeAttribute("src");

            previewImage.hidden = true;

            placeholder.hidden = false;

        }

    }

    // 6. XEM TRUOC HINH ANH

    function previewBannerImage() {

        setImageError("");

        const file = fileInput.files
            ? fileInput.files[0]
            : null;

        if (!file) {

            restoreCurrentImage();

            return;

        }

        const extension = file.name
            .split(".")
            .pop()
            ?.toLowerCase() || "";

        // KIEM TRA DINH DANG

        if (!allowedExtensions.includes(extension)) {

            fileInput.value = "";

            restoreCurrentImage();

            setImageError(
                "Chỉ hỗ trợ ảnh JPG, JPEG, PNG và WEBP."
            );

            return;

        }

        // KIEM TRA DUNG LUONG

        if (
            file.size === 0 ||
            file.size > maxFileSize
        ) {

            fileInput.value = "";

            restoreCurrentImage();

            setImageError(
                "Hình ảnh phải có dung lượng lớn hơn 0 và không quá 5MB."
            );

            return;

        }

        releaseImageUrl();

        objectUrl = URL.createObjectURL(file);

        previewImage.src = objectUrl;

        previewImage.hidden = false;

        placeholder.hidden = true;

        removeButton.hidden = false;

        if (fileInfo) {

            const sizeMB =
                (file.size / (1024 * 1024)).toFixed(2);

            fileInfo.textContent =
                file.name + " - " + sizeMB + " MB";

        }

    }

    // 7. KIEM TRA KICH THUOC ANH

    previewImage.addEventListener("load", function () {

        if (!imageSize) {
            return;
        }

        const width = previewImage.naturalWidth;

        const height = previewImage.naturalHeight;

        if (width <= 0 || height <= 0) {
            return;
        }

        const ratio = width / height;

        let message =
            "Kích thước: " +
            width + " × " + height + " px";

        if (Math.abs(ratio - 3) > 0.15) {

            message +=
                " — Nên sử dụng ảnh tỷ lệ 3:1.";

            imageSize.style.color = "#d97706";

        } else {

            message +=
                " — Tỷ lệ phù hợp.";

            imageSize.style.color = "#15803d";

        }

        imageSize.textContent = message;

    });

    // 8. KIEM TRA ANH BI LOI

    previewImage.addEventListener("error", function () {

        if (objectUrl !== "") {

            fileInput.value = "";

            restoreCurrentImage();

            setImageError(
                "Không thể đọc hình ảnh. Vui lòng chọn ảnh khác."
            );

        } else {

            previewImage.hidden = true;

            placeholder.hidden = false;

            if (imageSize) {

                imageSize.textContent =
                    "Không tìm thấy ảnh hiện tại.";

            }

        }

    });

    // 9. SU KIEN CHON ANH

    fileInput.addEventListener(
        "change",
        previewBannerImage
    );

    // 10. BO ANH MOI DA CHON

    removeButton.addEventListener("click", function () {

        fileInput.value = "";

        setImageError("");

        restoreCurrentImage();

    });

    // 11. CAP NHAT TIEU DE XEM TRUOC

    function updateTitle() {

        if (previewTitle) {

            previewTitle.textContent =
                titleInput.value.trim()
                || "Tiêu đề Banner";

        }

    }

    titleInput.addEventListener(
        "input",
        updateTitle
    );

    // 12. KIEM TRA THOI GIAN

    function validateBannerDates() {

        endInput.setCustomValidity("");

        if (
            startInput.value !== "" &&
            endInput.value !== ""
        ) {

            const start =
                new Date(startInput.value);

            const end =
                new Date(endInput.value);

            if (end <= start) {

                endInput.setCustomValidity(
                    "Ngày kết thúc phải sau ngày bắt đầu."
                );

                return false;

            }

        }

        return true;

    }

    // 13. XEM TRUOC TRANG THAI

    function updateBannerStatus() {

        const validDates = validateBannerDates();

        if (!statusPreview) {
            return;
        }

        const now = new Date();

        const start = startInput.value
            ? new Date(startInput.value)
            : null;

        const end = endInput.value
            ? new Date(endInput.value)
            : null;

        let statusText = "";

        let statusClass = "";

        if (!validDates || start === null) {

            statusText = "Thời gian không hợp lệ";

            statusClass = "bn-status-danger";

        } else if (!statusInput.checked) {

            statusText = "Đang ẩn";

            statusClass = "bn-status-secondary";

        } else if (start > now) {

            statusText = "Chưa bắt đầu";

            statusClass = "bn-status-info";

        } else if (end !== null && end <= now) {

            statusText = "Đã hết hạn";

            statusClass = "bn-status-danger";

        } else {

            statusText = "Đang hiển thị";

            statusClass = "bn-status-success";

        }

        statusPreview.textContent = statusText;

        statusPreview.className =
            "bn-status " + statusClass;

    }

    startInput.addEventListener(
        "input",
        updateBannerStatus
    );

    endInput.addEventListener(
        "input",
        updateBannerStatus
    );

    statusInput.addEventListener(
        "change",
        updateBannerStatus
    );

    // 14. KIEM TRA TRUOC KHI GUI FORM

    bannerForm.addEventListener("submit", function (event) {

        updateBannerStatus();

        if (!bannerForm.checkValidity()) {

            event.preventDefault();

            bannerForm.reportValidity();

        }

    });

    // 15. KHOI TAO

    restoreCurrentImage();

    updateTitle();

    updateBannerStatus();

    if (
        currentImage !== "" &&
        previewImage.complete &&
        previewImage.naturalWidth > 0
    ) {

        previewImage.dispatchEvent(
            new Event("load")
        );

    }

    window.addEventListener(
        "pagehide",
        releaseImageUrl
    );

});
/* =========================================
   THONG KE DOANH THU - MYESTORE
========================================= */

document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // 1. DINH DANG TIEN VIET NAM
    // =====================================

    function formatMoney(value) {

        return new Intl.NumberFormat("vi-VN", {
            style: "currency",
            currency: "VND",
            maximumFractionDigits: 0
        }).format(Number(value) || 0);

    }


    // =====================================
    // 2. DINH DANG NGAY
    // =====================================

    function formatDate(date) {

        const year = date.getFullYear();

        const month = String(
            date.getMonth() + 1
        ).padStart(2, "0");

        const day = String(
            date.getDate()
        ).padStart(2, "0");

        return year + "-" + month + "-" + day;

    }


    // =====================================
    // 3. BO LOC THOI GIAN
    // =====================================

    const filterForm =
        document.getElementById("dtFilterForm");

    const fromInput =
        document.getElementById("dtTuNgay");

    const toInput =
        document.getElementById("dtDenNgay");

    const rangeButtons =
        document.querySelectorAll("[data-dt-range]");


    function getDateRange(mode) {

        const today = new Date();

        const from = new Date(
            today.getFullYear(),
            today.getMonth(),
            today.getDate()
        );

        const to = new Date(from);

        switch (mode) {

            case "today":

                break;

            case "7days":

                from.setDate(from.getDate() - 6);

                break;

            case "30days":

                from.setDate(from.getDate() - 29);

                break;

            case "month":

                from.setDate(1);

                break;

            case "year":

                from.setMonth(0, 1);

                break;

            default:

                return null;

        }

        return {
            from: formatDate(from),
            to: formatDate(to)
        };

    }


    if (
        filterForm instanceof HTMLFormElement &&
        fromInput instanceof HTMLInputElement &&
        toInput instanceof HTMLInputElement
    ) {

        function validateDateRange() {

            toInput.setCustomValidity("");

            if (
                fromInput.value &&
                toInput.value &&
                fromInput.value > toInput.value
            ) {

                toInput.setCustomValidity(
                    "Đến ngày phải lớn hơn hoặc bằng từ ngày."
                );

                return false;

            }

            return true;

        }


        function updateActiveButton() {

            rangeButtons.forEach(function (button) {

                const mode = button.getAttribute(
                    "data-dt-range"
                );

                const range = getDateRange(mode);

                const isActive =
                    range !== null &&
                    range.from === fromInput.value &&
                    range.to === toInput.value;

                button.classList.toggle(
                    "active",
                    isActive
                );

            });

        }


        rangeButtons.forEach(function (button) {

            button.addEventListener("click", function () {

                const mode = button.getAttribute(
                    "data-dt-range"
                );

                const range = getDateRange(mode);

                if (!range) {

                    return;

                }

                fromInput.value = range.from;

                toInput.value = range.to;

                validateDateRange();

                updateActiveButton();

                filterForm.requestSubmit();

            });

        });


        fromInput.addEventListener("change", function () {

            validateDateRange();

            updateActiveButton();

        });


        toInput.addEventListener("change", function () {

            validateDateRange();

            updateActiveButton();

        });


        filterForm.addEventListener("submit", function (event) {

            if (!validateDateRange()) {

                event.preventDefault();

                toInput.reportValidity();

            }

        });

        validateDateRange();

        updateActiveButton();

    }


    // =====================================
    // 4. NUT IN BAO CAO
    // =====================================

    const printButton =
        document.getElementById("dtPrintButton");

    if (printButton) {

        printButton.addEventListener("click", function () {

            window.print();

        });

    }


    // =====================================
    // 5. DOC DU LIEU CHART
    // =====================================

    const chartDataElement =
        document.getElementById("dtChartData");

    if (!chartDataElement) {

        return;

    }

    const ChartLibrary = Reflect.get(window, "Chart");

    if (typeof ChartLibrary !== "function") {

        console.warn(
            "Chart.js chưa được tải thành công."
        );

        const chartContainers =
            document.querySelectorAll(
                ".dt-chart-large, .dt-chart-small"
            );

        chartContainers.forEach(function (container) {

            const message = document.createElement("p");

            message.className = "dt-empty-note";

            message.textContent =
                "Không tải được biểu đồ. " +
                "Vui lòng kiểm tra kết nối Internet.";

            container.replaceChildren(message);

        });

        return;

    }


    let chartData;

    try {

        chartData = JSON.parse(
            chartDataElement.textContent || "{}"
        );

    } catch (error) {

        console.error(
            "Không đọc được dữ liệu thống kê.",
            error
        );

        return;

    }


    // =====================================
    // 6. BIEU DO DOANH THU THEO NGAY
    // =====================================

    const revenueCanvas =
        document.getElementById("dtRevenueChart");

    if (revenueCanvas instanceof HTMLCanvasElement) {

        new ChartLibrary(revenueCanvas, {

            type: "bar",

            data: {

                labels: chartData.ngay || [],

                datasets: [{

                    label: "Doanh thu",

                    data: chartData.doanhThu || [],

                    backgroundColor: "rgba(22, 163, 74, .75)",

                    borderColor: "#15803d",

                    borderWidth: 1,

                    borderRadius: 5,

                    maxBarThickness: 45

                }]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                interaction: {

                    mode: "index",

                    intersect: false

                },

                plugins: {

                    legend: {

                        display: false

                    },

                    tooltip: {

                        callbacks: {

                            label: function (context) {

                                return "Doanh thu: " +
                                    formatMoney(context.parsed.y);

                            }

                        }

                    }

                },

                scales: {

                    x: {

                        grid: {

                            display: false

                        },

                        ticks: {

                            maxTicksLimit: 15,

                            maxRotation: 45

                        }

                    },

                    y: {

                        beginAtZero: true,

                        suggestedMax: 1000000,

                        ticks: {

                            callback: function (value) {

                                return formatMoney(value);

                            }

                        },

                        grid: {

                            color: "#e5e7eb"

                        }

                    }

                }

            }

        });

    }


    // =====================================
    // 7. MAU TRANG THAI DON HANG
    // =====================================

    function getStatusColor(id) {

        switch (Number(id)) {

            case 1:
                return "#94a3b8";

            case 2:
                return "#3b82f6";

            case 3:
                return "#f59e0b";

            case 4:
                return "#8b5cf6";

            case 5:
                return "#16a34a";

            case 6:
                return "#ef4444";

            default:
                return "#64748b";

        }

    }


    // =====================================
    // 8. BIEU DO TRANG THAI DON HANG
    // =====================================

    const orderCanvas =
        document.getElementById("dtOrderChart");

    if (orderCanvas instanceof HTMLCanvasElement) {

        const statusColors =
            (chartData.maTrangThai || [])
                .map(getStatusColor);

        new ChartLibrary(orderCanvas, {

            type: "doughnut",

            data: {

                labels: chartData.trangThai || [],

                datasets: [{

                    data: chartData.soLuongTrangThai || [],

                    backgroundColor: statusColors,

                    borderWidth: 3,

                    borderColor: "#ffffff",

                    hoverOffset: 6

                }]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                cutout: "65%",

                plugins: {

                    legend: {

                        display: false

                    },

                    tooltip: {

                        callbacks: {

                            label: function (context) {

                                return context.label +
                                    ": " +
                                    context.raw +
                                    " đơn hàng";

                            }

                        }

                    }

                }

            }

        });

    }


    // =====================================
    // 9. BIEU DO THANH TOAN
    // =====================================

    const paymentCanvas =
        document.getElementById("dtPaymentChart");

    if (paymentCanvas instanceof HTMLCanvasElement) {

        new ChartLibrary(paymentCanvas, {

            type: "doughnut",

            data: {

                labels: chartData.phuongThuc || [],

                datasets: [{

                    data: chartData.doanhThuThanhToan || [],

                    backgroundColor: [

                        "#16a34a",

                        "#2563eb"

                    ],

                    borderColor: "#ffffff",

                    borderWidth: 3,

                    hoverOffset: 6

                }]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                cutout: "65%",

                plugins: {

                    legend: {

                        position: "bottom"

                    },

                    tooltip: {

                        callbacks: {

                            label: function (context) {

                                return context.label +
                                    ": " +
                                    formatMoney(context.raw);

                            }

                        }

                    }

                }

            }

        });

    }

});
// =========================================
// MYESTORE - STOREFRONT JAVASCRIPT
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    // Chỉ chạy ở giao diện bán hàng
    if (!document.body.classList.contains("store-body")) {
        return;
    }

    // =====================================
    // 1. MENU TÀI KHOẢN
    // =====================================

    const accountToggle =
        document.getElementById("storeAccountToggle");

    const accountMenu =
        document.getElementById("storeAccountMenu");

    if (
        accountToggle instanceof HTMLButtonElement &&
        accountMenu instanceof HTMLElement
    ) {

        accountToggle.addEventListener("click", function () {

            const isHidden = accountMenu.hidden;

            accountMenu.hidden = !isHidden;

            accountToggle.setAttribute(
                "aria-expanded",
                String(isHidden)
            );

        });

        document.addEventListener("click", function (event) {

            const target = event.target;

            if (!(target instanceof Node)) {
                return;
            }

            if (
                !accountToggle.contains(target) &&
                !accountMenu.contains(target)
            ) {

                accountMenu.hidden = true;

                accountToggle.setAttribute(
                    "aria-expanded",
                    "false"
                );

            }

        });

        document.addEventListener("keydown", function (event) {

            if (event.key === "Escape") {

                accountMenu.hidden = true;

                accountToggle.setAttribute(
                    "aria-expanded",
                    "false"
                );

            }

        });

    }


    // =====================================
    // 2. THÔNG BÁO
    // =====================================

    const toast = document.getElementById("storeToast");

    let toastTimer = 0;

    const messageButtons =
        document.querySelectorAll("[data-store-message]");

    messageButtons.forEach(function (button) {

        if (!(button instanceof HTMLElement)) {
            return;
        }

        button.addEventListener("click", function () {

            if (!(toast instanceof HTMLElement)) {
                return;
            }

            const message =
                button.getAttribute("data-store-message");

            if (!message) {
                return;
            }

            toast.textContent = message;

            toast.hidden = false;

            window.clearTimeout(toastTimer);

            toastTimer = window.setTimeout(function () {

                toast.hidden = true;

            }, 3500);

        });

    });


    // =====================================
    // 3. XỬ LÝ HÌNH ẢNH BỊ LỖI
    // =====================================

    const images =
        document.querySelectorAll("img[data-store-image]");

    images.forEach(function (image) {

        if (!(image instanceof HTMLImageElement)) {
            return;
        }

        function showPlaceholder() {

            image.hidden = true;

            const parent = image.parentElement;

            if (!parent) {
                return;
            }

            const placeholder = parent.querySelector(
                ".store-product-placeholder," +
                ".store-category-placeholder," +
                ".store-banner-placeholder"
            );

            if (placeholder instanceof HTMLElement) {

                placeholder.hidden = false;

            }

        }

        image.addEventListener(
            "error",
            showPlaceholder
        );

        // Xử lý ảnh đã lỗi trước khi JavaScript chạy
        if (image.complete && image.naturalWidth === 0) {

            showPlaceholder();

        }

    });


    // =====================================
    // 4. NÚT VỀ ĐẦU TRANG
    // =====================================

    const backTop =
        document.getElementById("storeBackTop");

    if (backTop instanceof HTMLButtonElement) {

        function updateBackTop() {

            backTop.hidden = window.scrollY < 350;

        }

        window.addEventListener(
            "scroll",
            updateBackTop,
            { passive: true }
        );

        backTop.addEventListener("click", function () {

            window.scrollTo({

                top: 0,

                behavior: "smooth"

            });

        });

        updateBackTop();

    }


    // =====================================
    // 5. TÌM KIẾM SẢN PHẨM
    // =====================================

    const searchForm =
        document.querySelector(".store-search");

    if (searchForm instanceof HTMLFormElement) {

        searchForm.addEventListener("submit", function () {

            const searchInput =
                searchForm.querySelector(
                    'input[name="keyword"]'
                );

            if (searchInput instanceof HTMLInputElement) {

                searchInput.value =
                    searchInput.value.trim();

            }

        });

    }

});
// =========================================
// PHAN 20 - MYESTORE SHOP FILTER
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    const filterForm =
        document.getElementById("shopFilterForm");

    // Chỉ chạy tại trang cửa hàng
    if (!(filterForm instanceof HTMLFormElement)) {
        return;
    }

    const minPrice =
        document.getElementById("shopMinPrice");

    const maxPrice =
        document.getElementById("shopMaxPrice");

    const priceError =
        document.getElementById("shopPriceError");

    const sortValue =
        document.getElementById("shopSortValue");


    // =====================================
    // 1. KIEM TRA KHOANG GIA
    // =====================================

    function validatePrice() {

        if (
            !(minPrice instanceof HTMLInputElement) ||
            !(maxPrice instanceof HTMLInputElement)
        ) {
            return true;
        }

        const minRaw = minPrice.value.trim();

        const maxRaw = maxPrice.value.trim();

        const min = minRaw === ""
            ? null
            : Number(minRaw);

        const max = maxRaw === ""
            ? null
            : Number(maxRaw);

        let message = "";

        if (
            minPrice.validity.badInput ||
            maxPrice.validity.badInput
        ) {

            message = "Vui lòng nhập giá hợp lệ.";

        }
        else if (
            (min !== null && !Number.isFinite(min)) ||
            (max !== null && !Number.isFinite(max))
        ) {

            message = "Vui lòng nhập giá hợp lệ.";

        }
        else if (
            (min !== null && min < 0) ||
            (max !== null && max < 0)
        ) {

            message = "Khoảng giá không được âm.";

        }
        else if (
            min !== null &&
            max !== null &&
            min > max
        ) {

            message =
                "Giá thấp nhất không được lớn hơn giá cao nhất.";

        }

        minPrice.setCustomValidity(message);

        maxPrice.setCustomValidity("");

        if (priceError instanceof HTMLElement) {

            priceError.textContent = message;

            priceError.hidden = message === "";

        }

        return message === "";
    }


    // =====================================
    // 2. KIEM TRA KHI NHAP GIA
    // =====================================

    if (minPrice instanceof HTMLInputElement) {

        minPrice.addEventListener(
            "input",
            validatePrice
        );

    }

    if (maxPrice instanceof HTMLInputElement) {

        maxPrice.addEventListener(
            "input",
            validatePrice
        );

    }


    // =====================================
    // 3. KIEM TRA KHI GUI FORM
    // =====================================

    filterForm.addEventListener("submit", function (event) {

        if (!validatePrice()) {

            event.preventDefault();

            filterForm.reportValidity();

            return;

        }

        const keywordInput =
            filterForm.querySelector(
                'input[name="keyword"]'
            );

        if (keywordInput instanceof HTMLInputElement) {

            keywordInput.value =
                keywordInput.value.trim();

        }

    });


    // =====================================
    // 4. SAP XEP SAN PHAM
    // =====================================

    function applySort(value) {

        if (!(sortValue instanceof HTMLInputElement)) {
            return;
        }

        if (!validatePrice()) {

            filterForm.reportValidity();

            return;

        }

        sortValue.value = value;

        filterForm.requestSubmit();

    }

    const sortButtons =
        document.querySelectorAll("[data-shop-sort]");

    sortButtons.forEach(function (button) {

        if (!(button instanceof HTMLButtonElement)) {
            return;
        }

        button.addEventListener("click", function () {

            const value =
                button.getAttribute("data-shop-sort");

            if (!value) {
                return;
            }

            applySort(value);

        });

    });


    // =====================================
    // 5. SAP XEP THEO GIA
    // =====================================

    const priceSort =
        document.getElementById("shopPriceSort");

    if (priceSort instanceof HTMLSelectElement) {

        priceSort.addEventListener("change", function () {

            if (priceSort.value === "") {

                applySort("moinhat");

                return;

            }

            applySort(priceSort.value);

        });

    }


    // =====================================
    // 6. KHOANG GIA NHANH
    // =====================================

    const quickPriceButtons =
        document.querySelectorAll(
            "[data-shop-min][data-shop-max]"
        );

    function updateQuickPriceActive() {

        if (
            !(minPrice instanceof HTMLInputElement) ||
            !(maxPrice instanceof HTMLInputElement)
        ) {
            return;
        }

        quickPriceButtons.forEach(function (button) {

            if (!(button instanceof HTMLButtonElement)) {
                return;
            }

            const min =
                button.getAttribute("data-shop-min") || "";

            const max =
                button.getAttribute("data-shop-max") || "";

            const active =
                minPrice.value === min &&
                maxPrice.value === max;

            button.classList.toggle("active", active);

        });

    }

    quickPriceButtons.forEach(function (button) {

        if (!(button instanceof HTMLButtonElement)) {
            return;
        }

        button.addEventListener("click", function () {

            if (
                !(minPrice instanceof HTMLInputElement) ||
                !(maxPrice instanceof HTMLInputElement)
            ) {
                return;
            }

            minPrice.value =
                button.getAttribute("data-shop-min") || "";

            maxPrice.value =
                button.getAttribute("data-shop-max") || "";

            validatePrice();

            updateQuickPriceActive();

        });

    });

    if (minPrice instanceof HTMLInputElement) {

        minPrice.addEventListener(
            "input",
            updateQuickPriceActive
        );

    }

    if (maxPrice instanceof HTMLInputElement) {

        maxPrice.addEventListener(
            "input",
            updateQuickPriceActive
        );

    }

    updateQuickPriceActive();


    // =====================================
    // 7. AN HIEN BO LOC TREN DIEN THOAI
    // =====================================

    const filterToggle =
        document.getElementById("shopFilterToggle");

    if (filterToggle instanceof HTMLButtonElement) {

        function setFilterExpanded(expanded) {

            filterForm.hidden = !expanded;

            filterToggle.setAttribute(
                "aria-expanded",
                String(expanded)
            );

            const icon =
                filterToggle.querySelector("i");

            if (icon instanceof HTMLElement) {

                icon.classList.toggle(
                    "bi-chevron-up",
                    expanded
                );

                icon.classList.toggle(
                    "bi-chevron-down",
                    !expanded
                );

            }

        }

        filterToggle.addEventListener("click", function () {

            setFilterExpanded(filterForm.hidden);

        });

        const mobileMedia =
            window.matchMedia("(max-width: 768px)");

        function updateFilterLayout() {

            setFilterExpanded(!mobileMedia.matches);

        }

        mobileMedia.addEventListener(
            "change",
            updateFilterLayout
        );

        updateFilterLayout();

    }

});
// ==========================================
// PHAN 21 - CHI TIET SAN PHAM MYESTORE
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const detailPage =
        document.getElementById("detailPage");

    // Chi chay tai trang chi tiet san pham

    if (!(detailPage instanceof HTMLElement)) {
        return;
    }


    // ======================================
    // 1. LAY DU LIEU SAN PHAM
    // ======================================

    const priceValue =
        Number(detailPage.dataset.price);

    const stockValue =
        Number(detailPage.dataset.stock);

    const productId =
        Number(detailPage.dataset.productId);

    const price =
        Number.isFinite(priceValue) && priceValue >= 0
            ? priceValue
            : 0;

    const stock =
        Number.isFinite(stockValue)
            ? Math.max(0, Math.floor(stockValue))
            : 0;


    // ======================================
    // 2. LAY CAC THANH PHAN GIAO DIEN
    // ======================================

    const quantityInput =
        document.getElementById("detailQuantity");

    const minusButton =
        document.getElementById("detailMinus");

    const plusButton =
        document.getElementById("detailPlus");

    const subtotalElement =
        document.getElementById("detailSubtotal");

    const mainImage =
        document.getElementById("detailMainImage");

    const imagePlaceholder =
        document.getElementById("detailImagePlaceholder");

    const notice =
        document.getElementById("detailNotice");


    // ======================================
    // 3. DINH DANG TIEN VIET NAM
    // ======================================

    function formatMoney(value) {

        return new Intl.NumberFormat("vi-VN", {
            maximumFractionDigits: 0
        }).format(value) + " đ";

    }


    // ======================================
    // 4. HIEN THI THONG BAO
    // ======================================

    let noticeTimer = 0;

    function showNotice(message) {

        if (!(notice instanceof HTMLElement)) {
            return;
        }

        notice.textContent = message;
        notice.hidden = false;

        window.clearTimeout(noticeTimer);

        noticeTimer = window.setTimeout(function () {

            notice.hidden = true;

        }, 5000);

    }


    // ======================================
    // 5. KIEM TRA SO LUONG
    // ======================================

    function getQuantity() {

        if (!(quantityInput instanceof HTMLInputElement)) {
            return stock > 0 ? 1 : 0;
        }

        if (stock <= 0) {
            return 0;
        }

        let quantity = Number(quantityInput.value);

        if (!Number.isFinite(quantity)) {
            quantity = 1;
        }

        quantity = Math.floor(quantity);

        if (quantity < 1) {
            quantity = 1;
        }

        if (quantity > stock) {
            quantity = stock;
        }

        return quantity;

    }


    // ======================================
    // 6. CAP NHAT SO LUONG VA TAM TINH
    // ======================================

    function updateQuantity(quantity, writeInput = true) {

        if (!Number.isFinite(quantity)) {
            quantity = stock > 0 ? 1 : 0;
        }

        quantity = Math.floor(quantity);

        if (stock <= 0) {

            quantity = 0;

        } else {

            quantity = Math.max(
                1,
                Math.min(quantity, stock)
            );

        }

        if (quantityInput instanceof HTMLInputElement) {

            if (writeInput) {
                quantityInput.value = String(quantity);
            }

            quantityInput.disabled = stock <= 0;

        }

        if (minusButton instanceof HTMLButtonElement) {

            minusButton.disabled =
                stock <= 0 || quantity <= 1;

        }

        if (plusButton instanceof HTMLButtonElement) {

            plusButton.disabled =
                stock <= 0 || quantity >= stock;

        }

        if (subtotalElement instanceof HTMLElement) {

            subtotalElement.textContent =
                formatMoney(price * quantity);

        }

        return quantity;

    }


    // ======================================
    // 7. NUT GIAM SO LUONG
    // ======================================

    if (minusButton instanceof HTMLButtonElement) {

        minusButton.addEventListener("click", function () {

            const quantity = getQuantity();

            if (quantity > 1) {

                updateQuantity(quantity - 1);

            }

        });

    }


    // ======================================
    // 8. NUT TANG SO LUONG
    // ======================================

    if (plusButton instanceof HTMLButtonElement) {

        plusButton.addEventListener("click", function () {

            const quantity = getQuantity();

            if (quantity < stock) {

                updateQuantity(quantity + 1);

            }

        });

    }


    // ======================================
    // 9. NHAP SO LUONG TRUC TIEP
    // ======================================

    if (quantityInput instanceof HTMLInputElement) {

        quantityInput.addEventListener("input", function () {

            if (quantityInput.value === "") {
                return;
            }

            const rawQuantity =
                Number(quantityInput.value);

            if (rawQuantity > stock && stock > 0) {

                showNotice(
                    "Bạn chỉ có thể mua tối đa "
                    + stock
                    + " sản phẩm."
                );

            }

            updateQuantity(getQuantity());

        });

        quantityInput.addEventListener("blur", function () {

            updateQuantity(getQuantity());

        });

        quantityInput.addEventListener("change", function () {

            updateQuantity(getQuantity());

        });

    }


    // ======================================
    // 10. XU LY ANH LOI
    // ======================================

    if (mainImage instanceof HTMLImageElement) {

        mainImage.addEventListener("error", function () {

            mainImage.hidden = true;

            if (imagePlaceholder instanceof HTMLElement) {
                imagePlaceholder.hidden = false;
            }

        });

        mainImage.addEventListener("load", function () {

            mainImage.hidden = false;

            if (imagePlaceholder instanceof HTMLElement) {
                imagePlaceholder.hidden = true;
            }

        });

        if (mainImage.complete &&
            mainImage.naturalWidth === 0) {

            mainImage.hidden = true;

            if (imagePlaceholder instanceof HTMLElement) {
                imagePlaceholder.hidden = false;
            }

        }

    }


    // ======================================
    // 11. BAM ANH NHO DOI ANH LON
    // ======================================

    const thumbnails =
        detailPage.querySelectorAll("[data-detail-image]");

    thumbnails.forEach(function (thumbnail) {

        if (!(thumbnail instanceof HTMLButtonElement)) {
            return;
        }

        thumbnail.addEventListener("click", function () {

            const imageUrl =
                thumbnail.dataset.detailImage;

            if (!imageUrl) {
                return;
            }

            if (mainImage instanceof HTMLImageElement) {

                mainImage.src = imageUrl;

                if (mainImage.complete &&
                    mainImage.naturalWidth > 0) {

                    mainImage.hidden = false;

                    if (imagePlaceholder instanceof HTMLElement) {
                        imagePlaceholder.hidden = true;
                    }

                }

            }

            thumbnails.forEach(function (item) {

                item.classList.remove("active");

                item.setAttribute(
                    "aria-pressed",
                    "false"
                );

            });

            thumbnail.classList.add("active");

            thumbnail.setAttribute(
                "aria-pressed",
                "true"
            );

        });

    });


    // ======================================
    // 12. CHUAN BI KET NOI GIO HANG
    // ======================================

    const actionButtons =
        detailPage.querySelectorAll("[data-detail-action]");

    actionButtons.forEach(function (button) {

        if (!(button instanceof HTMLButtonElement)) {
            return;
        }

        button.addEventListener("click", function () {

            const quantity =
                updateQuantity(getQuantity());

            if (stock <= 0 || quantity <= 0) {

                showNotice("Sản phẩm hiện đã hết hàng.");

                return;

            }

            if (!Number.isInteger(productId) ||
                productId <= 0) {

                showNotice("Mã sản phẩm không hợp lệ.");

                return;

            }

            const action =
                button.dataset.detailAction;

            // Du lieu chuan bi cho phan 22

            const cartRequest = {

                maSanPham: productId,

                soLuong: quantity,

                muaNgay: action === "buy"

            };

            console.log(
                "Du lieu chuan bi gui gio hang:",
                cartRequest
            );

            showNotice(

                "Đã chọn "
                + quantity
                + " sản phẩm. Tạm tính "
                + formatMoney(price * quantity)
                + ". Chức năng giỏ hàng sẽ được hoàn thiện ở phần 22."

            );

        });

    });


    // ======================================
    // 13. KHOI TAO GIAO DIEN
    // ======================================

    updateQuantity(getQuantity());

});
// ==========================================
// PHAN 22 - GIO HANG MYESTORE
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    if (!document.body.classList.contains("store-body")) {
        return;
    }


    // ======================================
    // 1. LAY CAU HINH AJAX
    // ======================================

    const config =
        document.getElementById("cartAjaxConfig");

    const headerCount =
        document.getElementById("cartHeaderCount");

    const toast =
        document.getElementById("cartAjaxToast");

    const toastIcon =
        document.getElementById("cartAjaxToastIcon");

    const toastMessage =
        document.getElementById("cartAjaxToastMessage");

    const toastClose =
        document.getElementById("cartAjaxToastClose");

    let toastTimer = 0;

    let cartRequestBusy = false;


    // ======================================
    // 2. HIEN THI THONG BAO
    // ======================================

    function showCartToast(message, success = true) {

        if (!(toast instanceof HTMLElement)) {
            return;
        }

        if (toastMessage instanceof HTMLElement) {

            toastMessage.textContent = message;

        }

        if (toastIcon instanceof HTMLElement) {

            toastIcon.className = success
                ? "bi bi-check-circle-fill"
                : "bi bi-exclamation-circle-fill";

        }

        toast.classList.toggle(
            "cart-toast-error",
            !success
        );

        toast.hidden = false;

        window.clearTimeout(toastTimer);

        toastTimer = window.setTimeout(function () {

            toast.hidden = true;

        }, 4000);

    }


    // ======================================
    // 3. DONG THONG BAO
    // ======================================

    if (toastClose instanceof HTMLButtonElement) {

        toastClose.addEventListener("click", function () {

            if (toast instanceof HTMLElement) {

                toast.hidden = true;

            }

            window.clearTimeout(toastTimer);

        });

    }


    // ======================================
    // 4. CAP NHAT SO LUONG TREN HEADER
    // ======================================

    function updateCartCount(count) {

        if (!(headerCount instanceof HTMLElement)) {
            return;
        }

        const number = Number(count);

        if (!Number.isFinite(number) || number < 0) {
            return;
        }

        headerCount.textContent = String(number);

    }


    // ======================================
    // 5. LAY SO LUONG CAN THEM
    // ======================================

    function getAddQuantity(button) {

        const sourceId =
            button.dataset.quantitySource;

        if (sourceId) {

            const source =
                document.getElementById(sourceId);

            if (source instanceof HTMLInputElement) {

                const value = Number(source.value);

                const max = Number(source.max);

                if (!Number.isInteger(value) ||
                    value < 1) {

                    return 0;

                }

                if (Number.isFinite(max) &&
                    value > max) {

                    return 0;

                }

                return value;

            }

            return 0;

        }

        const quantity =
            Number(button.dataset.quantity || "1");

        return Number.isInteger(quantity) &&
            quantity > 0
            ? quantity
            : 0;

    }


    // ======================================
    // 6. THEM SAN PHAM BANG AJAX
    // ======================================

    async function addToCart(button) {

        if (cartRequestBusy) {
            return;
        }

        if (!(config instanceof HTMLElement)) {

            showCartToast(
                "Bạn cần đăng nhập để mua hàng.",
                false
            );

            return;

        }

        const addUrl = config.dataset.addUrl;

        const loginUrl = config.dataset.loginUrl;

        const tokenInput = config.querySelector(
            'input[name="__RequestVerificationToken"]'
        );

        if (!addUrl ||
            !(tokenInput instanceof HTMLInputElement)) {

            showCartToast(
                "Không tìm thấy cấu hình giỏ hàng.",
                false
            );

            return;

        }

        const productId =
            Number(button.dataset.productId);

        const quantity =
            getAddQuantity(button);

        const buyNow =
            button.dataset.buyNow === "true";


        // KIEM TRA MA SAN PHAM

        if (!Number.isInteger(productId) ||
            productId <= 0) {

            showCartToast(
                "Mã sản phẩm không hợp lệ.",
                false
            );

            return;

        }


        // KIEM TRA SO LUONG

        if (quantity <= 0) {

            showCartToast(
                "Số lượng mua không hợp lệ.",
                false
            );

            return;

        }


        // CHUAN BI DU LIEU POST

        const formData = new URLSearchParams();

        formData.append(
            "maSanPham",
            String(productId)
        );

        formData.append(
            "soLuong",
            String(quantity)
        );

        formData.append(
            "muaNgay",
            String(buyNow)
        );

        formData.append(
            "__RequestVerificationToken",
            tokenInput.value
        );


        // KHOA NUT TRONG KHI GUI REQUEST

        const oldContent = button.innerHTML;

        cartRequestBusy = true;

        button.disabled = true;

        button.classList.add("cart-loading");

        button.textContent = "Đang xử lý...";


        try {

            const response = await fetch(addUrl, {

                method: "POST",

                credentials: "same-origin",

                headers: {

                    "Content-Type":
                        "application/x-www-form-urlencoded;charset=UTF-8",

                    "X-Requested-With":
                        "XMLHttpRequest"

                },

                body: formData.toString()

            });


            // SESSION DANG NHAP HET HAN

            if (response.status === 401 ||
                response.redirected) {

                if (loginUrl) {

                    window.location.assign(loginUrl);

                } else {

                    showCartToast(
                        "Phiên đăng nhập đã hết hạn.",
                        false
                    );

                }

                return;

            }


            // KHONG CO QUYEN

            if (response.status === 403) {

                showCartToast(
                    "Bạn không có quyền thực hiện thao tác này.",
                    false
                );

                return;

            }


            // LOI ANTIFORGERY

            if (response.status === 400) {

                showCartToast(
                    "Yêu cầu không hợp lệ. Vui lòng tải lại trang.",
                    false
                );

                return;

            }

            if (!response.ok) {

                throw new Error(
                    "HTTP " + response.status
                );

            }


            // DOC DU LIEU JSON

            const result = await response.json();


            // CAP NHAT SO LUONG

            if (result.cartCount !== undefined) {

                updateCartCount(result.cartCount);

            }


            // THEM THAT BAI

            if (!result.success) {

                showCartToast(

                    result.message ||
                    "Không thể thêm sản phẩm.",

                    false

                );

                return;

            }


            // THEM THANH CONG

            showCartToast(

                result.message ||
                "Đã thêm sản phẩm vào giỏ hàng.",

                true

            );


            // MUA NGAY

            if (buyNow && result.redirectUrl) {

                window.location.assign(
                    result.redirectUrl
                );

            }

        } catch (error) {

            console.error(
                "Loi them gio hang:",
                error
            );

            showCartToast(
                "Không thể xác nhận kết quả. Hãy kiểm tra giỏ hàng trước khi thử lại.",
                false
            );

        } finally {

            cartRequestBusy = false;

            button.disabled = false;

            button.classList.remove(
                "cart-loading"
            );

            button.innerHTML = oldContent;

        }

    }


    // ======================================
    // 7. BAT SU KIEN NUT MUA
    // ======================================

    const addButtons =
        document.querySelectorAll("[data-cart-add]");

    addButtons.forEach(function (button) {

        if (!(button instanceof HTMLButtonElement)) {
            return;
        }

        button.addEventListener("click", function () {

            addToCart(button);

        });

    });


    // ======================================
    // 8. CHON SAN PHAM VA CHON TAT CA
    // ======================================

    const selectInputs =
        document.querySelectorAll(
            "[data-cart-auto-submit]"
        );

    selectInputs.forEach(function (input) {

        if (!(input instanceof HTMLInputElement)) {
            return;
        }

        input.addEventListener("change", function () {

            const form = input.form;

            if (!(form instanceof HTMLFormElement)) {
                return;
            }

            // Checkbox bo chon khong tu gui gia tri.
            // Tao input hidden false khi bo chon.

            const oldHidden = form.querySelector(
                "[data-cart-false-value]"
            );

            if (oldHidden) {
                oldHidden.remove();
            }

            if (!input.checked) {

                const hidden =
                    document.createElement("input");

                hidden.type = "hidden";

                hidden.name = input.name;

                hidden.value = "false";

                hidden.setAttribute(
                    "data-cart-false-value",
                    "true"
                );

                form.appendChild(hidden);

            }

            form.requestSubmit();

        });

    });


    // ======================================
    // 9. XAC NHAN XOA SAN PHAM
    // ======================================

    const confirmForms =
        document.querySelectorAll(
            "form[data-cart-confirm]"
        );

    confirmForms.forEach(function (form) {

        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        form.addEventListener("submit", function (event) {

            const message =
                form.dataset.cartConfirm ||
                "Bạn có chắc muốn thực hiện thao tác này?";

            if (!window.confirm(message)) {

                event.preventDefault();

            }

        });

    });


    // ======================================
    // 10. CAP NHAT SO LUONG TRONG GIO HANG
    // ======================================

    const quantityForms =
        document.querySelectorAll(
            "[data-cart-quantity-form]"
        );

    quantityForms.forEach(function (form) {

        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        const input =
            form.querySelector(
                "[data-cart-quantity]"
            );

        const minus =
            form.querySelector(
                "[data-cart-minus]"
            );

        const plus =
            form.querySelector(
                "[data-cart-plus]"
            );

        if (!(input instanceof HTMLInputElement)) {
            return;
        }

        const stock =
            Number(form.dataset.stock);

        if (!Number.isInteger(stock) ||
            stock <= 0 ||
            input.disabled) {

            return;

        }


        // KIEM TRA SO LUONG

        function normalizeQuantity(value) {

            if (!Number.isFinite(value)) {

                value = 1;

            }

            return Math.max(
                1,
                Math.min(
                    Math.floor(value),
                    stock
                )
            );

        }


        // CAP NHAT TRANG THAI NUT

        function updateButton(button, daYeuThich) {

            const icon = button.querySelector("i");

            const text = button.querySelector(
                ".wishlist-button-text"
            );

            button.dataset.liked = String(daYeuThich);

            button.classList.toggle(
                "is-liked",
                daYeuThich
            );

            button.setAttribute(
                "aria-pressed",
                String(daYeuThich)
            );

            if (icon) {
                icon.className = daYeuThich
                    ? "bi bi-heart-fill"
                    : "bi bi-heart";
            }

            if (text) {
                text.textContent = daYeuThich
                    ? "Đã yêu thích"
                    : "Yêu thích";
            }

            button.title = daYeuThich
                ? "Bỏ yêu thích"
                : "Thêm vào yêu thích";

            button.setAttribute(
                "aria-label",
                button.title
            );
        }

        // GIAM SO LUONG

        if (minus instanceof HTMLButtonElement) {

            minus.addEventListener("click", function () {

                const value =
                    normalizeQuantity(
                        Number(input.value) - 1
                    );

                input.value = String(value);

                updateButtons();

                form.requestSubmit();

            });

        }


        // TANG SO LUONG

        if (plus instanceof HTMLButtonElement) {

            plus.addEventListener("click", function () {

                const value =
                    normalizeQuantity(
                        Number(input.value) + 1
                    );

                input.value = String(value);

                updateButtons();

                form.requestSubmit();

            });

        }


        // NHAP SO LUONG TRUC TIEP

        input.addEventListener("change", function () {

            const rawValue =
                Number(input.value);

            if (rawValue > stock) {

                showCartToast(

                    "Kho chỉ còn "
                    + stock
                    + " sản phẩm.",

                    false

                );

            }

            input.value = String(
                normalizeQuantity(rawValue)
            );

            updateButtons();

        });


        // KIEM TRA TRUOC KHI SUBMIT

        form.addEventListener("submit", function (event) {

            if (form.dataset.submitting === "true") {

                event.preventDefault();

                return;

            }

            input.value = String(
                normalizeQuantity(
                    Number(input.value)
                )
            );

            form.dataset.submitting = "true";

            if (minus instanceof HTMLButtonElement) {

                minus.disabled = true;

            }

            if (plus instanceof HTMLButtonElement) {

                plus.disabled = true;

            }

        });

        updateButtons();

    });

});
/* ==================================================
   MYESTORE - CHECKOUT JAVASCRIPT
================================================== */

document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById("checkoutForm");

    if (!(form instanceof HTMLFormElement)) {
        return;
    }

    const voucherInput =
        document.getElementById("checkoutVoucherCode");

    const applyButton =
        document.getElementById("checkoutApplyVoucher");

    const removeButton =
        document.getElementById("checkoutRemoveVoucher");

    const voucherMessage =
        document.getElementById("checkoutVoucherMessage");

    const submitButton =
        document.getElementById("checkoutSubmit");

    const submitText =
        document.getElementById("checkoutSubmitText");

    const subtotalElement =
        document.getElementById("checkoutSubtotal");

    const shippingElement =
        document.getElementById("checkoutShippingFee");

    const discountElement =
        document.getElementById("checkoutDiscount");

    const totalElement =
        document.getElementById("checkoutGrandTotal");

    const token = form.querySelector(
        'input[name="__RequestVerificationToken"]'
    );


    // KIEM TRA KIEU PHAN TU

    if (!(voucherInput instanceof HTMLInputElement) ||
        !(applyButton instanceof HTMLButtonElement) ||
        !(removeButton instanceof HTMLButtonElement) ||
        !(submitButton instanceof HTMLButtonElement) ||
        !(token instanceof HTMLInputElement)) {

        return;
    }


    // TRANG THAI

    let isSubmitting = false;

    let isApplyingVoucher = false;

    let voucherDirty = false;

    const initiallyDisabled = submitButton.disabled;


    // ==========================================
    // 1. DINH DANG TIEN VIET NAM
    // ==========================================

    function formatMoney(value) {

        return new Intl.NumberFormat("vi-VN", {
            maximumFractionDigits: 2
        }).format(Number(value)) + " đ";

    }


    // ==========================================
    // 2. THONG BAO VOUCHER
    // ==========================================

    function showVoucherMessage(message, success) {

        if (!voucherMessage) {
            return;
        }

        voucherMessage.textContent = message;

        voucherMessage.classList.remove(
            "success",
            "error"
        );

        voucherMessage.classList.add(
            success ? "success" : "error"
        );

    }


    // ==========================================
    // 3. CAP NHAT TONG TIEN
    // ==========================================

    function updateTotals(data) {

        if (subtotalElement) {

            subtotalElement.textContent =
                formatMoney(data.tongTienHang);

        }

        if (shippingElement) {

            shippingElement.textContent =
                formatMoney(data.phiVanChuyen);

        }

        if (discountElement) {

            discountElement.textContent =
                "-" + formatMoney(data.tienGiamGia);

        }

        if (totalElement) {

            totalElement.textContent =
                formatMoney(data.tongThanhToan);

        }

    }


    // ==========================================
    // 4. TRANG THAI NUT DAT HANG
    // ==========================================

    function updateSubmitState() {

        submitButton.disabled =
            initiallyDisabled ||
            isSubmitting ||
            isApplyingVoucher ||
            voucherDirty;

    }


    // ==========================================
    // 5. AJAX AP DUNG VOUCHER
    // ==========================================

    async function applyVoucher() {

        if (isApplyingVoucher || isSubmitting) {
            return;
        }

        const url = applyButton.dataset.url;

        if (!url) {

            showVoucherMessage(
                "Không tìm thấy đường dẫn kiểm tra voucher.",
                false
            );

            return;
        }

        const code = voucherInput.value
            .trim()
            .toUpperCase();

        voucherInput.value = code;

        isApplyingVoucher = true;

        applyButton.disabled = true;

        removeButton.disabled = true;

        voucherInput.readOnly = true;

        applyButton.textContent = "Đang kiểm tra...";

        updateSubmitState();

        try {

            const body = new URLSearchParams();

            body.append("maGiamGia", code);

            body.append(
                "__RequestVerificationToken",
                token.value
            );

            const response = await fetch(url, {

                method: "POST",

                credentials: "same-origin",

                headers: {

                    "Content-Type":
                        "application/x-www-form-urlencoded",

                    "X-Requested-With":
                        "XMLHttpRequest"

                },

                body: body.toString()

            });


            if (response.redirected) {

                throw new Error(
                    "Phiên đăng nhập có thể đã hết hạn. " +
                    "Vui lòng tải lại trang."
                );

            }

            if (!response.ok) {

                throw new Error(
                    "Không thể kiểm tra mã giảm giá."
                );

            }

            const data = await response.json();


            // CAP NHAT NEU SERVER TRA VE TONG TIEN

            if (typeof data.tongThanhToan === "number") {

                updateTotals(data);

            }


            if (data.success) {

                voucherDirty = false;

                showVoucherMessage(
                    data.message,
                    true
                );

            } else {

                voucherDirty = true;

                showVoucherMessage(
                    data.message ||
                    "Mã giảm giá không hợp lệ.",
                    false
                );

            }

        } catch (error) {

            voucherDirty = true;

            showVoucherMessage(

                error instanceof Error
                    ? error.message
                    : "Có lỗi xảy ra. Vui lòng thử lại.",

                false

            );

        } finally {

            isApplyingVoucher = false;

            applyButton.disabled = false;

            removeButton.disabled = false;

            voucherInput.readOnly = false;

            applyButton.textContent = "Áp dụng";

            updateSubmitState();

        }

    }


    // ==========================================
    // 6. SU KIEN AP DUNG VOUCHER
    // ==========================================

    applyButton.addEventListener(
        "click",
        function () {

            applyVoucher();

        }
    );


    // ==========================================
    // 7. NHAN ENTER TRONG O VOUCHER
    // ==========================================

    voucherInput.addEventListener(
        "keydown",
        function (event) {

            if (event.key === "Enter") {

                event.preventDefault();

                applyVoucher();

            }

        }
    );


    // ==========================================
    // 8. THAY DOI MA GIAM GIA
    // ==========================================

    voucherInput.addEventListener(
        "input",
        function () {

            voucherDirty = true;

            showVoucherMessage(
                "Mã giảm giá đã thay đổi. " +
                "Vui lòng bấm Áp dụng.",
                false
            );

            updateSubmitState();

        }
    );


    // ==========================================
    // 9. XOA VOUCHER
    // ==========================================

    removeButton.addEventListener(
        "click",
        function () {

            if (isApplyingVoucher || isSubmitting) {
                return;
            }

            voucherInput.value = "";

            voucherDirty = true;

            applyVoucher();

        }
    );


    // ==========================================
    // 10. PHUONG THUC THANH TOAN
    // ==========================================

    const paymentInputs = form.querySelectorAll(
        'input[name="PhuongThucThanhToan"]'
    );

    function updatePaymentText() {

        const selectedPayment = form.querySelector(
            'input[name="PhuongThucThanhToan"]:checked'
        );

        if (!submitText) {
            return;
        }

        if (!(selectedPayment instanceof HTMLInputElement)) {
            submitText.textContent = "ĐẶT HÀNG";
            return;
        }

        switch (selectedPayment.value) {

            case "PayPal":
                submitText.textContent =
                    "TIẾP TỤC THANH TOÁN PAYPAL";
                break;

            case "VNPay":
                submitText.textContent =
                    "TIẾP TỤC THANH TOÁN VNPAY";
                break;

            default:
                submitText.textContent = "ĐẶT HÀNG";
                break;
        }
    }

    paymentInputs.forEach(function (input) {

        input.addEventListener(
            "change",
            updatePaymentText
        );

    });

    updatePaymentText();


    // ==========================================
    // 11. CHONG BAM DAT HANG NHIEU LAN
    // ==========================================

    form.addEventListener("submit", function (event) {

        if (event.defaultPrevented) {
            return;
        }

        if (isSubmitting ||
            isApplyingVoucher ||
            voucherDirty) {

            event.preventDefault();

            return;

        }


        // KIEM TRA HTML VALIDATION

        if (!form.checkValidity()) {

            event.preventDefault();

            form.reportValidity();

            return;

        }

        // KIEM TRA PHUONG THUC THANH TOAN

        const selectedPayment = form.querySelector(
            'input[name="PhuongThucThanhToan"]:checked'
        );

        if (
            !(selectedPayment instanceof HTMLInputElement) ||
            !["COD", "PayPal", "VNPay"].includes(selectedPayment.value)
        ) {

            event.preventDefault();

            alert("Vui lòng chọn phương thức thanh toán hợp lệ.");

            return;
        }

        // XAC NHAN DAT HANG

        const confirmed = window.confirm(
            "Bạn có chắc chắn muốn đặt hàng không?"
        );

        if (!confirmed) {

            event.preventDefault();

            return;

        }


        // KHOA NUT DAT HANG

        isSubmitting = true;

        updateSubmitState();

        applyButton.disabled = true;

        removeButton.disabled = true;

        voucherInput.readOnly = true;

        if (submitText) {

            submitText.textContent =
                "ĐANG XỬ LÝ ĐƠN HÀNG...";

        }

        const icon = submitButton.querySelector("i");

        if (icon) {

            icon.className =
                "spinner-border spinner-border-sm";

        }

    });


    // ==========================================
    // 12. KHOI PHUC NUT KHI QUAY LAI TRANG
    // ==========================================

    window.addEventListener("pageshow", function (event) {

        if (!event.persisted) {
            return;
        }

        isSubmitting = false;

        isApplyingVoucher = false;

        applyButton.disabled = false;

        removeButton.disabled = false;

        voucherInput.readOnly = false;

        updatePaymentText();
        const icon = submitButton.querySelector("i");

        if (icon) {

            icon.className = "bi bi-bag-check";

        }

        updateSubmitState();

    });

});
// ==========================================
// XAC NHAN THANH TOAN COD
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    document.querySelectorAll(".cod-confirm-form")
        .forEach(function (form) {

            if (!(form instanceof HTMLFormElement)) {
                return;
            }

            form.addEventListener("submit", function (event) {

                const button = form.querySelector(
                    ".cod-confirm-btn"
                );

                if (!(button instanceof HTMLButtonElement)) {
                    return;
                }

                if (button.disabled) {
                    event.preventDefault();
                    return;
                }

                const confirmed = window.confirm(
                    "Bạn xác nhận đã nhận đủ tiền COD " +
                    "của đơn hàng này?\n\n" +
                    "Vui lòng kiểm tra kỹ trước khi xác nhận."
                );

                if (!confirmed) {
                    event.preventDefault();
                    return;
                }

                button.disabled = true;

                button.innerHTML =
                    '<span class="spinner-border spinner-border-sm"></span>' +
                    ' Đang xác nhận...';
            });
        });
});
// ==========================================
// THANH TOAN PAYPAL
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const createForm =
        document.getElementById("paymentCreateForm");

    const captureForm =
        document.getElementById("paymentCaptureForm");

    function handlePaymentForm(form) {

        if (!form) {
            return;
        }

        form.addEventListener("submit", function (event) {

            if (form.dataset.submitting === "true") {

                event.preventDefault();

                return;
            }

            form.dataset.submitting = "true";

            const button =
                form.querySelector('button[type="submit"]');

            if (button) {

                button.disabled = true;

                button.innerHTML =
                    '<span class="spinner-border spinner-border-sm"></span>' +
                    ' Đang xử lý...';
            }

        });

    }

    handlePaymentForm(createForm);

    handlePaymentForm(captureForm);

    // TU DONG CAPTURE SAU KHI PAYPAL APPROVE

    if (captureForm) {

        captureForm.requestSubmit();

    }

});
// ==========================================
// MYESTORE - LICH SU DON HANG
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const ordersPage =
        document.querySelector(".myorders-page");

    if (!ordersPage) {
        return;
    }


    // ======================================
    // 1. XU LY ANH SAN PHAM BI LOI
    // ======================================

    const productImages =
        ordersPage.querySelectorAll(
            ".myorders-product-image img"
        );

    productImages.forEach(function (image) {

        function showFallback() {

            const parent = image.parentElement;

            if (!parent) {
                return;
            }

            image.remove();

            const icon = document.createElement("i");

            icon.className = "bi bi-image";

            parent.appendChild(icon);
        }

        image.addEventListener(
            "error",
            showFallback,
            { once: true }
        );

        if (image.complete && image.naturalWidth === 0) {
            showFallback();
        }

    });


    // ======================================
    // 2. TIEP TUC THANH TOAN PAYPAL
    // ======================================

    const paymentForms =
        ordersPage.querySelectorAll(
            ".myorders-paypal-form"
        );

    paymentForms.forEach(function (form) {

        form.addEventListener("submit", function (event) {

            if (form.dataset.submitting === "true") {

                event.preventDefault();

                return;
            }

            form.dataset.submitting = "true";

            const button =
                form.querySelector(
                    'button[type="submit"]'
                );

            if (button) {

                button.disabled = true;

                button.innerHTML =
                    '<span class="spinner-border ' +
                    'spinner-border-sm"></span>' +
                    ' Đang chuyển hướng...';
            }

        });

    });


    // ======================================
    // 3. KHOI PHUC NUT KHI QUAY LAI TRANG
    // ======================================

    window.addEventListener("pageshow", function (event) {

        if (!event.persisted) {
            return;
        }

        paymentForms.forEach(function (form) {

            delete form.dataset.submitting;

            const button =
                form.querySelector(
                    'button[type="submit"]'
                );

            if (button) {

                button.disabled = false;

                button.innerHTML =
                    '<i class="bi bi-paypal"></i>' +
                    ' Tiếp tục thanh toán';
            }

        });

    });

});
// ==========================================
// MYESTORE - CHI TIET DON HANG KHACH HANG
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const detailPage =
        document.querySelector(".myorder-detail-page");

    if (!detailPage) {
        return;
    }


    // ======================================
    // 1. THONG BAO SAO CHEP
    // ======================================

    const toast =
        document.getElementById("myorderCopyToast");

    const toastMessage =
        document.getElementById("myorderCopyMessage");

    let toastTimer;

    function showCopyToast(message) {

        if (!toast || !toastMessage) {
            return;
        }

        toastMessage.textContent = message;

        toast.classList.add("show");

        clearTimeout(toastTimer);

        toastTimer = setTimeout(function () {

            toast.classList.remove("show");

        }, 2500);
    }


    // ======================================
    // 2. SAO CHEP MA VAN DON VA GIAO DICH
    // ======================================

    const copyButtons =
        detailPage.querySelectorAll("[data-copy]");

    copyButtons.forEach(function (button) {

        button.addEventListener("click", async function () {

            const value = button.dataset.copy;

            if (!value) {
                return;
            }

            try {

                await navigator.clipboard.writeText(value);

                showCopyToast("Đã sao chép: " + value);

            } catch (error) {

                showCopyToast(
                    "Không thể sao chép. Vui lòng sao chép thủ công."
                );
            }

        });

    });


    // ======================================
    // 3. XU LY HINH ANH SAN PHAM LOI
    // ======================================

    const images =
        detailPage.querySelectorAll(
            ".myorders-product-image img"
        );

    images.forEach(function (image) {

        function showFallback() {

            const parent = image.parentElement;

            if (!parent) {
                return;
            }

            image.remove();

            const icon = document.createElement("i");

            icon.className = "bi bi-image";

            parent.appendChild(icon);
        }

        image.addEventListener(
            "error",
            showFallback,
            { once: true }
        );

        if (image.complete && image.naturalWidth === 0) {

            showFallback();
        }

    });


    // ======================================
    // 4. TIEP TUC THANH TOAN PAYPAL
    // ======================================

    const paymentForms =
        detailPage.querySelectorAll(
            ".myorders-paypal-form"
        );

    paymentForms.forEach(function (form) {

        const button =
            form.querySelector('button[type="submit"]');

        const originalContent =
            button ? button.innerHTML : "";

        form.addEventListener("submit", function (event) {

            if (form.dataset.submitting === "true") {

                event.preventDefault();

                return;
            }

            form.dataset.submitting = "true";

            if (button) {

                button.disabled = true;

                button.innerHTML =
                    '<span class="spinner-border ' +
                    'spinner-border-sm"></span>' +
                    ' Đang chuyển đến PayPal...';
            }

        });

        window.addEventListener("pageshow", function () {

            delete form.dataset.submitting;

            if (button) {

                button.disabled = false;

                button.innerHTML = originalContent;
            }

        });

    });


    // ======================================
    // 5. IN CHI TIET DON HANG
    // ======================================

    const printButton =
        document.getElementById("myorderPrintButton");

    if (printButton) {

        printButton.addEventListener("click", function () {

            window.print();

        });
    }

});
/* =====================================================
   PHAN 26 - SAN PHAM YEU THICH
   MYESTORE WISHLIST JAVASCRIPT
===================================================== */

document.addEventListener("DOMContentLoaded", function () {

    const page = document.querySelector(".wishlist-page");

    // Chi chay tai trang san pham yeu thich
    if (!page) {
        return;
    }

    const token = page.querySelector(
        '#wishlistToken input[name="__RequestVerificationToken"]'
    )?.value;

    const updateUrl = page.dataset.updateUrl;

    const cartUrl = page.dataset.cartUrl;

    const cartIndexUrl = page.dataset.cartIndex;

    const modal = document.getElementById(
        "wishlistRemoveModal"
    );

    const removeName = document.getElementById(
        "wishlistRemoveName"
    );

    const cancelRemove = document.getElementById(
        "wishlistCancelRemove"
    );

    const confirmRemove = document.getElementById(
        "wishlistConfirmRemove"
    );

    let selectedProductId = null;

    let previousFocus = null;

    let removing = false;

    let toastTimer = null;


    /* ==========================================
       1. HIEN THI THONG BAO
    ========================================== */

    function showToast(message, isError = false) {

        const toast = document.getElementById(
            "wishlistToast"
        );

        const icon = document.getElementById(
            "wishlistToastIcon"
        );

        const text = document.getElementById(
            "wishlistToastMessage"
        );

        if (!toast || !icon || !text) {
            return;
        }

        clearTimeout(toastTimer);

        text.textContent = message;

        toast.classList.toggle("error", isError);

        icon.className = isError
            ? "bi bi-exclamation-circle-fill"
            : "bi bi-check-circle-fill";

        toast.classList.add("show");

        toastTimer = setTimeout(function () {

            toast.classList.remove("show");

        }, 3000);
    }


    /* ==========================================
       2. DOC KET QUA AJAX
    ========================================== */

    async function readResponse(response) {

        // Xu ly khi het phien dang nhap
        if (response.redirected) {

            window.location.href = response.url;

            throw new Error(
                "Phiên đăng nhập đã hết hạn."
            );
        }

        if (response.status === 401) {

            throw new Error(
                "Vui lòng đăng nhập lại."
            );
        }

        if (response.status === 403) {

            throw new Error(
                "Bạn không có quyền thực hiện thao tác này."
            );
        }

        const contentType =
            response.headers.get("content-type") || "";

        if (!contentType.includes("application/json")) {

            if (response.status === 400) {

                throw new Error(
                    "Yêu cầu không hợp lệ. Vui lòng tải lại trang."
                );
            }

            throw new Error(
                "Không nhận được dữ liệu hợp lệ từ hệ thống."
            );
        }

        const result = await response.json();

        if (!response.ok || !result.success) {

            throw new Error(
                result.message || "Thao tác không thành công."
            );
        }

        return result;
    }


    /* ==========================================
       3. MO HOP THOAI XAC NHAN
    ========================================== */

    function openRemoveModal(button) {

        if (!modal || removing) {
            return;
        }

        selectedProductId = Number(
            button.dataset.productId
        );

        if (!Number.isInteger(selectedProductId)
            || selectedProductId <= 0) {

            showToast(
                "Mã sản phẩm không hợp lệ.",
                true
            );

            return;
        }

        previousFocus = button;

        removeName.textContent =
            button.dataset.productName || "sản phẩm này";

        modal.hidden = false;

        cancelRemove?.focus();
    }


    /* ==========================================
       4. DONG HOP THOAI
    ========================================== */

    function closeRemoveModal() {

        if (!modal || removing) {
            return;
        }

        modal.hidden = true;

        selectedProductId = null;

        previousFocus?.focus();

        previousFocus = null;
    }


    /* ==========================================
       5. SU KIEN NUT BO YEU THICH
    ========================================== */

    page.querySelectorAll(".wishlist-btn-remove")
        .forEach(function (button) {

            button.addEventListener("click", function () {

                openRemoveModal(button);

            });

        });

    cancelRemove?.addEventListener(
        "click",
        closeRemoveModal
    );

    modal?.addEventListener("click", function (event) {

        if (event.target === modal) {

            closeRemoveModal();

        }

    });

    document.addEventListener("keydown", function (event) {

        if (!modal || modal.hidden) {
            return;
        }

        if (event.key === "Escape") {

            closeRemoveModal();

        }

        // Giu focus trong hop thoai
        if (event.key === "Tab") {

            const buttons = Array.from(
                modal.querySelectorAll(
                    "button:not([disabled])"
                )
            );

            if (buttons.length === 0) {

                event.preventDefault();

                return;
            }

            const first = buttons[0];

            const last = buttons[buttons.length - 1];

            if (event.shiftKey
                && document.activeElement === first) {

                event.preventDefault();

                last.focus();

            } else if (!event.shiftKey
                && document.activeElement === last) {

                event.preventDefault();

                first.focus();

            }
        }

    });


    /* ==========================================
       6. AJAX XOA SAN PHAM YEU THICH
    ========================================== */

    confirmRemove?.addEventListener(
        "click",
        async function () {

            if (removing || !selectedProductId) {
                return;
            }

            if (!token || !updateUrl) {

                showToast(
                    "Thiếu thông tin xác thực. Vui lòng tải lại trang.",
                    true
                );

                return;
            }

            removing = true;

            const originalText = confirmRemove.innerHTML;

            confirmRemove.disabled = true;

            if (cancelRemove) {
                cancelRemove.disabled = true;
            }

            confirmRemove.innerHTML = `
                <span class="spinner-border spinner-border-sm"></span>
                Đang xử lý...
            `;

            let success = false;

            try {

                const response = await fetch(updateUrl, {

                    method: "POST",

                    credentials: "same-origin",

                    headers: {

                        "Content-Type": "application/json",

                        "RequestVerificationToken": token,

                        "X-Requested-With": "XMLHttpRequest"

                    },

                    body: JSON.stringify({

                        maSanPham: selectedProductId,

                        daYeuThich: false

                    })

                });

                const result = await readResponse(response);

                success = true;

                // Luu thong bao de hien thi sau khi tai lai
                try {

                    sessionStorage.setItem(
                        "MYEStore.WishlistMessage",
                        result.message
                    );

                } catch {

                    // Khong anh huong viec xoa san pham

                }

                const total = document.getElementById(
                    "wishlistTotal"
                );

                if (total) {

                    total.textContent = result.tongYeuThich;

                }

                removing = false;

                closeRemoveModal();

                showToast(result.message);

                // Tai lai de dong bo thong ke va phan trang
                window.location.reload();

            } catch (error) {

                showToast(
                    error.message || "Không thể bỏ yêu thích.",
                    true
                );

            } finally {

                if (!success) {

                    removing = false;

                    confirmRemove.disabled = false;

                    confirmRemove.innerHTML = originalText;

                    if (cancelRemove) {
                        cancelRemove.disabled = false;
                    }

                }

            }

        }
    );


    /* ==========================================
       7. CAP NHAT SO LUONG GIO HANG
    ========================================== */

    function updateCartCount(count) {

        if (count === undefined || count === null) {
            return;
        }

        const elements = document.querySelectorAll(

            "#cartCount, " +
            "#storeCartCount, " +
            "[data-cart-count]"

        );

        elements.forEach(function (element) {

            element.textContent = count;

        });
    }


    /* ==========================================
       8. THEM VAO GIO HANG / MUA NGAY
    ========================================== */

    const cartButtons = page.querySelectorAll(
        ".wishlist-add-cart"
    );

    let addingToCart = false;

    cartButtons.forEach(function (button) {

        button.addEventListener(
            "click",
            async function () {

                if (addingToCart) {
                    return;
                }

                const maSanPham = Number(
                    button.dataset.productId
                );

                const muaNgay =
                    button.dataset.buyNow === "true";

                if (!Number.isInteger(maSanPham)
                    || maSanPham <= 0) {

                    showToast(
                        "Mã sản phẩm không hợp lệ.",
                        true
                    );

                    return;
                }

                if (!token || !cartUrl) {

                    showToast(
                        "Thiếu thông tin xác thực.",
                        true
                    );

                    return;
                }

                addingToCart = true;

                const originalText = button.innerHTML;

                cartButtons.forEach(function (item) {

                    item.disabled = true;

                });

                button.innerHTML = `
                    <span class="spinner-border spinner-border-sm"></span>
                    Đang xử lý...
                `;

                try {

                    const formData = new URLSearchParams();

                    formData.append(
                        "maSanPham",
                        String(maSanPham)
                    );

                    formData.append(
                        "soLuong",
                        "1"
                    );

                    formData.append(
                        "muaNgay",
                        String(muaNgay)
                    );

                    formData.append(
                        "__RequestVerificationToken",
                        token
                    );

                    const response = await fetch(cartUrl, {

                        method: "POST",

                        credentials: "same-origin",

                        headers: {

                            "Content-Type":
                                "application/x-www-form-urlencoded",

                            "RequestVerificationToken": token,

                            "X-Requested-With":
                                "XMLHttpRequest"

                        },

                        body: formData

                    });

                    const result = await readResponse(response);

                    updateCartCount(result.cartCount);

                    showToast(
                        result.message ||
                        "Đã thêm sản phẩm vào giỏ hàng."
                    );

                    if (muaNgay) {

                        window.location.href =
                            result.redirectUrl || cartIndexUrl;

                        return;
                    }

                } catch (error) {

                    showToast(
                        error.message ||
                        "Không thể thêm vào giỏ hàng.",
                        true
                    );

                } finally {

                    addingToCart = false;

                    button.innerHTML = originalText;

                    cartButtons.forEach(function (item) {

                        item.disabled = false;

                    });

                }

            }
        );

    });


    /* ==========================================
       9. TU DONG SAP XEP
    ========================================== */

    const sortSelect = document.getElementById(
        "wishlistSort"
    );

    sortSelect?.addEventListener(
        "change",
        function () {

            this.form?.requestSubmit();

        }
    );


    /* ==========================================
       10. XU LY HINH ANH LOI
    ========================================== */

    page.querySelectorAll(".wishlist-image")
        .forEach(function (image) {

            function showPlaceholder() {

                const placeholder =
                    document.createElement("i");

                placeholder.className =
                    "bi bi-image wishlist-placeholder";

                image.replaceWith(placeholder);
            }

            image.addEventListener(
                "error",
                showPlaceholder,
                { once: true }
            );

            if (image.complete
                && image.naturalWidth === 0) {

                showPlaceholder();

            }

        });


    /* ==========================================
       11. HIEN THI THONG BAO SAU KHI TAI LAI
    ========================================== */

    try {

        const savedMessage = sessionStorage.getItem(
            "MYEStore.WishlistMessage"
        );

        if (savedMessage) {

            sessionStorage.removeItem("MYEStore.WishlistMessage");

            showToast(savedMessage);

        }

    } catch {

        // Khong anh huong cac chuc nang khac

    }

});
// =========================================
// PHAN 26 - SAN PHAM YEU THICH
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    const config = document.getElementById("storeWishlistConfig");

    if (!config) return;

    const authenticated = config.dataset.authenticated === "true";
    const customer = config.dataset.customer === "true";

    const listUrl = config.dataset.listUrl;
    const updateUrl = config.dataset.updateUrl;
    const loginUrl = config.dataset.loginUrl;

    const token = config.querySelector(
        'input[name="__RequestVerificationToken"]'
    )?.value;

    const likedProducts = new Set();
    const pendingProducts = new Set();

    let initialized = false;
    let toastTimer;

    // HIEN THI THONG BAO

    function showToast(message, success = true) {

        const toast = document.getElementById(
            "storeWishlistToast"
        );

        const icon = document.getElementById(
            "storeWishlistToastIcon"
        );

        const text = document.getElementById(
            "storeWishlistToastMessage"
        );

        if (!toast || !text) {
            alert(message);
            return;
        }

        text.textContent = message;

        if (icon) {
            icon.className = success
                ? "bi bi-check-circle-fill"
                : "bi bi-exclamation-circle-fill";
        }

        toast.hidden = false;
        toast.classList.add("show");
        toast.classList.toggle("error", !success);

        clearTimeout(toastTimer);

        toastTimer = setTimeout(function () {
            toast.classList.remove("show");
        }, 3000);
    }

    // CAP NHAT TRANG THAI TRAI TIM

    function updateButtons(productId, liked) {

        document.querySelectorAll(".js-wishlist-toggle")
            .forEach(function (button) {

                if (Number(button.dataset.productId) !== productId) {
                    return;
                }

                button.dataset.liked = String(liked);

                button.classList.toggle("is-liked", liked);

                button.setAttribute(
                    "aria-pressed",
                    String(liked)
                );

                const title = liked
                    ? "Bỏ yêu thích"
                    : "Thêm vào yêu thích";

                button.title = title;

                button.setAttribute("aria-label", title);

                const icon = button.querySelector("i");

                if (icon) {
                    icon.className = liked
                        ? "bi bi-heart-fill"
                        : "bi bi-heart";
                }

                const text = button.querySelector(
                    ".wishlist-button-text"
                );

                if (text) {
                    text.textContent = liked
                        ? "Đã yêu thích"
                        : "Yêu thích";
                }
            });
    }

    // CAP NHAT SO LUONG YEU THICH

    function updateCount(count) {

        document.querySelectorAll(
            "#storeWishlistCount, #wishlistCount, [data-wishlist-count]"
        ).forEach(function (element) {

            element.textContent = count;

        });
    }

    // DOC KET QUA AJAX

    async function readResponse(response) {

        if (response.redirected || response.status === 401) {
            throw new Error("Vui lòng đăng nhập lại.");
        }

        if (response.status === 403) {
            throw new Error("Bạn không có quyền thực hiện.");
        }

        const contentType =
            response.headers.get("content-type") || "";

        if (!contentType.includes("application/json")) {
            throw new Error(
                "Máy chủ trả về lỗi HTTP " + response.status
            );
        }

        const result = await response.json();

        if (!response.ok || result.success !== true) {
            throw new Error(
                result.message || "Không thể xử lý yêu cầu."
            );
        }

        return result;
    }

    // TAI DANH SACH YEU THICH TU DATABASE

    async function loadWishlist() {

        if (!authenticated || !customer) {
            initialized = true;
            return;
        }

        try {

            const response = await fetch(listUrl, {
                method: "GET",
                cache: "no-store",
                credentials: "same-origin",
                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            const result = await readResponse(response);

            if (!Array.isArray(result.maSanPhams)) {
                throw new Error("Dữ liệu yêu thích không hợp lệ.");
            }

            likedProducts.clear();

            result.maSanPhams.forEach(function (id) {
                likedProducts.add(Number(id));
            });

            document.querySelectorAll(".js-wishlist-toggle")
                .forEach(function (button) {

                    const id = Number(button.dataset.productId);

                    updateButtons(id, likedProducts.has(id));

                });

            updateCount(likedProducts.size);

            initialized = true;

            console.log("Wishlist initialized successfully");

        } catch (error) {

            initialized = false;

            console.error("Wishlist load error:", error);

            showToast(error.message, false);
        }
    }

    // XU LY KHI BAM TRAI TIM

    document.addEventListener("click", async function (event) {

        if (!(event.target instanceof Element)) return;

        const button = event.target.closest(
            ".js-wishlist-toggle"
        );

        if (!button) return;

        event.preventDefault();
        event.stopPropagation();

        if (!authenticated) {

            const returnUrl =
                window.location.pathname +
                window.location.search +
                window.location.hash;

            const url = new URL(loginUrl, window.location.origin);

            url.searchParams.set("returnUrl", returnUrl);

            window.location.href = url.toString();

            return;
        }

        if (!customer) {
            showToast("Chức năng dành cho khách hàng.", false);
            return;
        }

        if (!initialized) {
            showToast("Chưa tải được danh sách yêu thích.", false);
            return;
        }

        const productId = Number(button.dataset.productId);

        if (!Number.isInteger(productId) || productId <= 0) {
            return;
        }

        if (pendingProducts.has(productId)) return;

        if (!token) {
            showToast("Không tìm thấy mã bảo mật.", false);
            return;
        }

        const newState = !likedProducts.has(productId);

        pendingProducts.add(productId);

        button.disabled = true;

        button.classList.add("is-loading");

        try {

            const response = await fetch(updateUrl, {

                method: "POST",

                credentials: "same-origin",

                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token,
                    "X-Requested-With": "XMLHttpRequest"
                },

                body: JSON.stringify({
                    maSanPham: productId,
                    daYeuThich: newState
                })

            });

            const result = await readResponse(response);

            if (typeof result.daYeuThich !== "boolean") {
                throw new Error("Trạng thái trả về không hợp lệ.");
            }

            if (result.daYeuThich) {

                likedProducts.add(productId);

            } else {

                likedProducts.delete(productId);

            }

            updateButtons(
                productId,
                result.daYeuThich
            );

            updateCount(
                result.tongYeuThich ?? likedProducts.size
            );

            showToast(
                result.message ||
                (
                    result.daYeuThich
                        ? "Đã thêm vào yêu thích."
                        : "Đã bỏ yêu thích."
                )
            );

        } catch (error) {

            console.error("Wishlist update error:", error);

            showToast(error.message, false);

        } finally {

            pendingProducts.delete(productId);

            button.disabled = false;

            button.classList.remove("is-loading");
        }

    });

    // KHOI TAO CHUC NANG

    loadWishlist();

});
function updateCount(count) {

    document.querySelectorAll(
        "#storeWishlistCount, #wishlistCount, [data-wishlist-count]"
    ).forEach(function (element) {

        element.textContent = count;

    });
}
/* ==========================================
   PHAN 27 - DANH GIA SAN PHAM
========================================== */

(function () {

    "use strict";

    function initReviews() {

        const host = document.getElementById(
            "danh-gia-san-pham"
        );

        if (!host || host.dataset.reviewInitialized === "true")
            return;

        host.dataset.reviewInitialized = "true";

        let isLoading = false;


        // ======================================
        // LAY SECTION HIEN TAI
        // ======================================

        function getSection() {

            return host.querySelector(
                "[data-review-section]"
            );
        }


        // ======================================
        // LAY ANTIFORGERY TOKEN
        // ======================================

        function getToken(section) {

            return section.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value || "";
        }


        // ======================================
        // HIEN THI THONG BAO
        // ======================================

        function showMessage(message, isError = false) {

            const box = host.querySelector(
                "[data-review-message]"
            );

            if (!box)
                return;

            box.textContent = message;

            box.hidden = false;

            box.classList.toggle(
                "is-error",
                isError
            );
        }


        // ======================================
        // TRANG THAI LOADING
        // ======================================

        function setLoading(value) {

            isLoading = value;

            const section = getSection();

            if (section) {

                section.classList.toggle(
                    "is-loading",
                    value
                );

                section.setAttribute(
                    "aria-busy",
                    String(value)
                );
            }
        }


        // ======================================
        // CHON SO SAO
        // ======================================

        function updateStars(section, value) {

            const input = section.querySelector(
                "[data-review-star-value]"
            );

            if (input)
                input.value = value;

            section.querySelectorAll(
                "[data-review-star]"
            ).forEach(button => {

                const star = Number(
                    button.dataset.reviewStar
                );

                const icon = button.querySelector("i");

                button.setAttribute(
                    "aria-pressed",
                    String(star <= value)
                );

                if (icon) {

                    icon.className = star <= value
                        ? "bi bi-star-fill"
                        : "bi bi-star";
                }
            });
        }


        // ======================================
        // LAY DU LIEU BO LOC
        // ======================================

        function getFilters(section) {

            return {

                locSoSao: section.querySelector(
                    "[data-review-filter].active"
                )?.dataset.reviewFilter || "",

                sapXep: section.querySelector(
                    "[data-review-sort]"
                )?.value || "moi-nhat"
            };
        }


        // ======================================
        // TAI LAI DANH SACH DANH GIA
        // ======================================

        async function loadReviews(
            locSoSao = "",
            sapXep = "moi-nhat",
            page = 1
        ) {

            const section = getSection();

            if (!section)
                return;

            const url = new URL(
                section.dataset.listUrl,
                window.location.origin
            );

            url.searchParams.set(
                "maSanPham",
                section.dataset.productId
            );

            url.searchParams.set(
                "sapXep",
                sapXep
            );

            url.searchParams.set(
                "page",
                page
            );

            if (locSoSao) {

                url.searchParams.set(
                    "locSoSao",
                    locSoSao
                );
            }

            const response = await fetch(url, {

                method: "GET",

                cache: "no-store",

                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            if (!response.ok || response.redirected) {

                throw new Error(
                    "Không thể tải danh sách đánh giá."
                );
            }

            const html = await response.text();

            host.innerHTML = html;
        }


        // ======================================
        // DOC KET QUA JSON
        // ======================================

        async function readResponse(response) {

            if (response.status === 401 ||
                response.redirected) {

                throw new Error(
                    "Phiên đăng nhập đã hết hạn. Vui lòng tải lại trang."
                );
            }

            if (response.status === 403) {

                throw new Error(
                    "Bạn không có quyền thực hiện thao tác này."
                );
            }

            const contentType =
                response.headers.get("content-type") || "";

            if (!contentType.includes("application/json")) {

                throw new Error(
                    "Yêu cầu không hợp lệ. Vui lòng tải lại trang."
                );
            }

            const result = await response.json();

            if (!response.ok || !result.success) {

                throw new Error(
                    result.message || "Có lỗi xảy ra."
                );
            }

            return result;
        }


        // ======================================
        // GUI / CAP NHAT DANH GIA
        // ======================================

        host.addEventListener("submit", async function (e) {

            const form = e.target.closest(
                "[data-review-form]"
            );

            if (!form)
                return;

            e.preventDefault();

            if (isLoading)
                return;

            const section = getSection();

            if (!section)
                return;

            const token = getToken(section);

            const maSanPham = Number(
                section.dataset.productId
            );

            const soSao = Number(
                form.querySelector(
                    "[data-review-star-value]"
                )?.value
            );

            const noiDung = form.querySelector(
                "[data-review-content]"
            )?.value.trim() || "";

            if (soSao < 1 || soSao > 5 ||
                !Number.isInteger(soSao)) {

                showMessage(
                    "Vui lòng chọn từ 1 đến 5 sao.",
                    true
                );

                return;
            }

            if (noiDung.length > 2000) {

                showMessage(
                    "Nội dung không được vượt quá 2000 ký tự.",
                    true
                );

                return;
            }

            if (!token) {

                showMessage(
                    "Không tìm thấy mã xác thực.",
                    true
                );

                return;
            }

            const isEdit = form.dataset.edit === "true";

            const url = isEdit
                ? section.dataset.updateUrl
                : section.dataset.addUrl;

            setLoading(true);

            let daLuu = false;

            try {

                const response = await fetch(url, {

                    method: "POST",

                    headers: {

                        "Content-Type": "application/json",

                        "RequestVerificationToken": token,

                        "X-Requested-With": "XMLHttpRequest"
                    },

                    body: JSON.stringify({

                        maSanPham: maSanPham,

                        soSao: soSao,

                        noiDung: noiDung
                    })
                });

                const result = await readResponse(response);

                daLuu = true;

                await loadReviews();

                showMessage(result.message);

            } catch (error) {

                showMessage(
                    daLuu
                        ? "Đã lưu đánh giá. Vui lòng tải lại trang để xem kết quả."
                        : error.message,
                    !daLuu
                );

            } finally {

                setLoading(false);
            }
        });


        // ======================================
        // XOA DANH GIA
        // ======================================

        async function deleteReview(section) {

            if (!window.confirm(
                "Bạn có chắc chắn muốn xóa đánh giá này?"
            )) {
                return;
            }

            const token = getToken(section);

            if (!token) {

                showMessage(
                    "Không tìm thấy mã xác thực.",
                    true
                );

                return;
            }

            setLoading(true);

            let daXoa = false;

            try {

                const body = new URLSearchParams();

                body.set(
                    "maSanPham",
                    section.dataset.productId
                );

                const response = await fetch(
                    section.dataset.deleteUrl,
                    {

                        method: "POST",

                        headers: {

                            "Content-Type":
                                "application/x-www-form-urlencoded",

                            "RequestVerificationToken": token,

                            "X-Requested-With":
                                "XMLHttpRequest"
                        },

                        body: body
                    }
                );

                const result = await readResponse(response);

                daXoa = true;

                await loadReviews();

                showMessage(result.message);

            } catch (error) {

                showMessage(
                    daXoa
                        ? "Đã xóa đánh giá. Vui lòng tải lại trang."
                        : error.message,
                    !daXoa
                );

            } finally {

                setLoading(false);
            }
        }


        // ======================================
        // SU KIEN CLICK
        // ======================================

        host.addEventListener("click", async function (e) {

            if (isLoading)
                return;

            const section = getSection();

            if (!section)
                return;

            const starButton = e.target.closest(
                "[data-review-star]"
            );

            if (starButton) {

                updateStars(
                    section,
                    Number(starButton.dataset.reviewStar)
                );

                return;
            }

            const deleteButton = e.target.closest(
                "[data-review-delete]"
            );

            if (deleteButton) {

                await deleteReview(section);

                return;
            }

            const filterButton = e.target.closest(
                "[data-review-filter]"
            );

            const pageButton = e.target.closest(
                "[data-review-page]"
            );

            if (!filterButton && !pageButton)
                return;

            const filters = getFilters(section);

            const locSoSao = filterButton
                ? filterButton.dataset.reviewFilter
                : filters.locSoSao;

            const page = pageButton
                ? Number(pageButton.dataset.reviewPage)
                : 1;

            setLoading(true);

            try {

                await loadReviews(
                    locSoSao,
                    filters.sapXep,
                    page
                );

            } catch (error) {

                showMessage(error.message, true);

            } finally {

                setLoading(false);
            }
        });


        // ======================================
        // SAP XEP DANH GIA
        // ======================================

        host.addEventListener("change", async function (e) {

            if (!e.target.matches("[data-review-sort]") ||
                isLoading) {

                return;
            }

            const section = getSection();

            const filters = getFilters(section);

            setLoading(true);

            try {

                await loadReviews(
                    filters.locSoSao,
                    filters.sapXep,
                    1
                );

            } catch (error) {

                showMessage(error.message, true);

            } finally {

                setLoading(false);
            }
        });


        // ======================================
        // DEM KY TU
        // ======================================

        host.addEventListener("input", function (e) {

            if (!e.target.matches("[data-review-content]"))
                return;

            const counter = host.querySelector(
                "[data-review-character-count]"
            );

            if (counter) {

                counter.textContent =
                    e.target.value.length;
            }
        });
    }


    // ==========================================
    // KHOI TAO
    // ==========================================

    if (document.readyState === "loading") {

        document.addEventListener(
            "DOMContentLoaded",
            initReviews
        );

    } else {

        initReviews();
    }

})();
/* ==========================================
   DANH GIA SAN PHAM TRONG DON HANG
========================================== */

(function () {

    function initOrderReview() {

        const modalElement =
            document.getElementById("orderReviewModal");

        if (!modalElement) return;

        if (modalElement.dataset.initialized === "true")
            return;

        if (typeof bootstrap === "undefined") {
            console.error("Chưa tải Bootstrap JavaScript.");
            return;
        }

        modalElement.dataset.initialized = "true";

        const modal =
            bootstrap.Modal.getOrCreateInstance(modalElement);

        const form =
            document.getElementById("orderReviewForm");

        const productId =
            document.getElementById("orderReviewProductId");

        const productName =
            document.getElementById("orderReviewProductName");

        const isEdit =
            document.getElementById("orderReviewIsEdit");

        const rating =
            document.getElementById("orderReviewRating");

        const ratingText =
            document.getElementById("orderReviewRatingText");

        const content =
            document.getElementById("orderReviewContent");

        const counter =
            document.getElementById("orderReviewCounter");

        const message =
            document.getElementById("orderReviewMessage");

        const submitBtn =
            document.getElementById("orderReviewSubmitBtn");

        const submitText =
            document.getElementById("orderReviewSubmitText");

        const deleteBtn =
            document.getElementById("orderReviewDeleteBtn");

        const modalTitle =
            document.getElementById("orderReviewModalTitle");

        const stars =
            modalElement.querySelectorAll(".order-review-star");

        const token =
            form.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

        let isLoading = false;
        let isReadOnly = false;

        const ratingLabels = {
            1: "Rất không hài lòng",
            2: "Không hài lòng",
            3: "Bình thường",
            4: "Hài lòng",
            5: "Tuyệt vời"
        };


        // ==========================================
        // 1. CAP NHAT SO SAO
        // ==========================================

        function updateStars(value) {

            value = Number(value);

            if (!Number.isInteger(value)
                || value < 1
                || value > 5) {
                value = 5;
            }

            rating.value = value;

            stars.forEach(function (star) {

                const starValue =
                    Number(star.dataset.star);

                star.classList.toggle(
                    "active",
                    starValue <= value
                );

                star.setAttribute(
                    "aria-pressed",
                    starValue === value ? "true" : "false"
                );

            });

            ratingText.textContent =
                ratingLabels[value];
        }


        // ==========================================
        // 2. DEM KY TU
        // ==========================================

        function updateCounter() {

            counter.textContent =
                content.value.length;
        }


        // ==========================================
        // 3. HIEN THI THONG BAO
        // ==========================================

        function showMessage(text, success) {

            message.className = success
                ? "alert alert-success"
                : "alert alert-danger";

            message.textContent = text;
        }

        function clearMessage() {

            message.className = "alert d-none";
            message.textContent = "";
        }


        // ==========================================
        // 4. TRANG THAI DANG XU LY
        // ==========================================

        function setLoading(loading) {

            isLoading = loading;

            submitBtn.disabled =
                loading || isReadOnly;

            deleteBtn.disabled =
                loading || isReadOnly;

            content.disabled =
                loading || isReadOnly;

            stars.forEach(function (star) {

                star.disabled =
                    loading || isReadOnly;
            });

            modalElement
                .querySelectorAll('[data-bs-dismiss="modal"]')
                .forEach(function (button) {

                    button.disabled = loading;
                });

            if (loading) {

                submitText.textContent =
                    "Đang xử lý...";

            } else {

                submitText.textContent =
                    isEdit.value === "true"
                        ? "Cập nhật đánh giá"
                        : "Gửi đánh giá";
            }
        }


        // KHONG DONG POPUP KHI DANG GUI DU LIEU

        modalElement.addEventListener(
            "hide.bs.modal",
            function (event) {

                if (isLoading) {
                    event.preventDefault();
                }
            }
        );


        // ==========================================
        // 5. MO POPUP DANH GIA
        // ==========================================

        document.addEventListener("click", function (event) {

            const button =
                event.target.closest(".js-order-review");

            if (!button || isLoading) return;

            clearMessage();

            const reviewed =
                button.dataset.reviewed === "true";

            const visible =
                button.dataset.reviewVisible !== "false";

            isReadOnly = reviewed && !visible;

            productId.value =
                button.dataset.productId;

            productName.textContent =
                button.dataset.productName || "Sản phẩm";

            isEdit.value =
                reviewed ? "true" : "false";

            content.value = reviewed
                ? (button.dataset.content || "")
                : "";

            updateStars(
                reviewed
                    ? Number(button.dataset.rating)
                    : 5
            );

            updateCounter();

            modalTitle.textContent = isReadOnly
                ? "Xem đánh giá sản phẩm"
                : reviewed
                    ? "Chỉnh sửa đánh giá"
                    : "Đánh giá sản phẩm";

            submitBtn.classList.toggle(
                "d-none",
                isReadOnly
            );

            deleteBtn.classList.toggle(
                "d-none",
                !reviewed || isReadOnly
            );

            setLoading(false);

            if (isReadOnly) {

                showMessage(
                    "Đánh giá đang bị quản trị viên ẩn.",
                    false
                );
            }

            modal.show(button);
        });


        // ==========================================
        // 6. SU KIEN CHON SAO
        // ==========================================

        stars.forEach(function (star) {

            star.addEventListener("click", function () {

                if (isLoading || isReadOnly) return;

                updateStars(
                    Number(star.dataset.star)
                );
            });
        });


        // ==========================================
        // 7. SU KIEN NHAP NOI DUNG
        // ==========================================

        content.addEventListener(
            "input",
            updateCounter
        );


        // ==========================================
        // 8. DOC KET QUA TU SERVER
        // ==========================================

        async function readResponse(response) {

            if (response.status === 401
                || response.status === 403
                || response.redirected) {

                throw new Error(
                    "Phiên đăng nhập đã hết hạn hoặc bạn không có quyền thực hiện."
                );
            }

            const contentType =
                response.headers.get("content-type") || "";

            if (!contentType.includes("application/json")) {

                throw new Error(
                    "Máy chủ trả về dữ liệu không hợp lệ."
                );
            }

            const result = await response.json();

            if (!response.ok || result.success !== true) {

                throw new Error(
                    result.message
                    || "Không thể thực hiện đánh giá."
                );
            }

            return result;
        }


        // ==========================================
        // 9. THEM HOAC CAP NHAT DANH GIA
        // ==========================================

        form.addEventListener("submit", async function (event) {

            event.preventDefault();

            if (isLoading || isReadOnly) return;

            clearMessage();

            const maSanPham =
                Number(productId.value);

            const soSao =
                Number(rating.value);

            const noiDung =
                content.value.trim();

            if (!Number.isInteger(maSanPham)
                || maSanPham <= 0) {

                showMessage(
                    "Sản phẩm không hợp lệ.",
                    false
                );

                return;
            }

            if (!Number.isInteger(soSao)
                || soSao < 1
                || soSao > 5) {

                showMessage(
                    "Vui lòng chọn từ 1 đến 5 sao.",
                    false
                );

                return;
            }

            if (noiDung.length > 2000) {

                showMessage(
                    "Nội dung không được vượt quá 2000 ký tự.",
                    false
                );

                return;
            }

            if (!token) {

                showMessage(
                    "Thiếu mã xác thực. Vui lòng tải lại trang.",
                    false
                );

                return;
            }

            const editing =
                isEdit.value === "true";

            const url = editing
                ? modalElement.dataset.updateUrl
                : modalElement.dataset.addUrl;

            setLoading(true);

            let success = false;

            try {

                const response = await fetch(url, {

                    method: "POST",

                    credentials: "same-origin",

                    headers: {
                        "Content-Type": "application/json",
                        "RequestVerificationToken": token,
                        "Accept": "application/json"
                    },

                    body: JSON.stringify({

                        maSanPham: maSanPham,

                        soSao: soSao,

                        noiDung: noiDung
                    })
                });

                const result =
                    await readResponse(response);

                success = true;

                showMessage(

                    result.message || (
                        editing
                            ? "Cập nhật đánh giá thành công!"
                            : "Gửi đánh giá thành công!"
                    ),

                    true
                );

                setTimeout(function () {

                    window.location.reload();

                }, 1000);

            } catch (error) {

                showMessage(

                    error.message
                    || "Có lỗi xảy ra. Vui lòng thử lại.",

                    false
                );

            } finally {

                if (!success) {
                    setLoading(false);
                }
            }
        });


        // ==========================================
        // 10. XOA DANH GIA
        // ==========================================

        deleteBtn.addEventListener("click", async function () {

            if (isLoading || isReadOnly) return;

            if (isEdit.value !== "true") return;

            const confirmed = window.confirm(

                "Bạn có chắc chắn muốn xóa đánh giá này không?"
            );

            if (!confirmed) return;

            clearMessage();

            if (!token) {

                showMessage(
                    "Thiếu mã xác thực. Vui lòng tải lại trang.",
                    false
                );

                return;
            }

            setLoading(true);

            let success = false;

            try {

                const body = new URLSearchParams();

                body.append(
                    "maSanPham",
                    productId.value
                );

                const response = await fetch(

                    modalElement.dataset.deleteUrl,

                    {
                        method: "POST",

                        credentials: "same-origin",

                        headers: {
                            "Content-Type":
                                "application/x-www-form-urlencoded",

                            "RequestVerificationToken": token,

                            "Accept": "application/json"
                        },

                        body: body.toString()
                    }
                );

                const result =
                    await readResponse(response);

                success = true;

                showMessage(

                    result.message
                    || "Xóa đánh giá thành công!",

                    true
                );

                setTimeout(function () {

                    window.location.reload();

                }, 1000);

            } catch (error) {

                showMessage(

                    error.message
                    || "Không thể xóa đánh giá.",

                    false
                );

            } finally {

                if (!success) {
                    setLoading(false);
                }
            }
        });

    }


    // ==========================================
    // 11. KHOI TAO
    // ==========================================

    if (document.readyState === "loading") {

        document.addEventListener(
            "DOMContentLoaded",
            initOrderReview
        );

    } else {

        initOrderReview();
    }

})();
/* ==========================================
   ADMIN - AN HIEN DANH GIA SAN PHAM
========================================== */

(function () {

    function initAdminReview() {

        const page = document.querySelector(
            "[data-admin-review]"
        );

        if (!page) return;

        if (page.dataset.initialized === "true") {
            return;
        }

        page.dataset.initialized = "true";


        // 1. THONG TIN CAN THIET

        const updateUrl = page.dataset.updateUrl;

        const token = page.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        const message = page.querySelector(
            "[data-admin-review-message]"
        );

        let isLoading = false;


        // 2. HIEN THI THONG BAO

        function showMessage(text, success) {

            if (!message) return;

            message.className = success
                ? "alert alert-success"
                : "alert alert-danger";

            message.textContent = text;

            message.scrollIntoView({
                behavior: "smooth",
                block: "center"
            });
        }


        // 3. TRANG THAI XU LY

        function setLoading(loading) {

            isLoading = loading;

            page.querySelectorAll(
                ".js-admin-review-toggle"
            ).forEach(function (button) {

                button.disabled = loading;

            });
        }


        // 4. DOC PHAN HOI SERVER

        async function readResponse(response) {

            if (response.status === 401
                || response.status === 403
                || response.redirected) {

                throw new Error(
                    "Phiên đăng nhập đã hết hạn hoặc bạn không có quyền thực hiện."
                );
            }

            const contentType =
                response.headers.get("content-type") || "";

            if (!contentType.includes("application/json")) {

                throw new Error(
                    "Máy chủ trả về dữ liệu không hợp lệ."
                );
            }

            const result = await response.json();

            if (!response.ok || result.success !== true) {

                throw new Error(

                    result.message
                    || "Không thể cập nhật trạng thái đánh giá."

                );
            }

            return result;
        }


        // 5. SU KIEN BAM NUT AN / HIEN

        page.addEventListener(
            "click",
            async function (event) {

                const button = event.target.closest(
                    ".js-admin-review-toggle"
                );

                if (!button || isLoading) return;

                const maDanhGia =
                    button.dataset.reviewId;

                const nextStatus =
                    button.dataset.nextStatus;


                // KIEM TRA DU LIEU

                if (!maDanhGia
                    || !/^[1-9]\d*$/.test(maDanhGia)) {

                    showMessage(
                        "Mã đánh giá không hợp lệ.",
                        false
                    );

                    return;
                }

                if (nextStatus !== "true"
                    && nextStatus !== "false") {

                    showMessage(
                        "Trạng thái đánh giá không hợp lệ.",
                        false
                    );

                    return;
                }

                if (!updateUrl || !token) {

                    showMessage(
                        "Thiếu thông tin xác thực. Vui lòng tải lại trang.",
                        false
                    );

                    return;
                }


                // XAC NHAN THAO TAC

                const restoring =
                    nextStatus === "true";

                const confirmMessage = restoring

                    ? "Bạn có chắc chắn muốn khôi phục đánh giá này?"

                    : "Bạn có chắc chắn muốn ẩn đánh giá này? Đánh giá sẽ không còn hiển thị công khai.";

                if (!window.confirm(confirmMessage)) {

                    return;
                }


                // LUU NOI DUNG NUT BAN DAU

                const originalContent =
                    button.innerHTML;

                setLoading(true);

                button.textContent =
                    "Đang xử lý...";

                let success = false;

                try {

                    // TAO DU LIEU POST

                    const body =
                        new URLSearchParams();

                    body.append(
                        "maDanhGia",
                        maDanhGia
                    );

                    body.append(
                        "trangThai",
                        nextStatus
                    );


                    // GUI AJAX

                    const response = await fetch(
                        updateUrl,
                        {
                            method: "POST",

                            credentials: "same-origin",

                            headers: {

                                "Content-Type":
                                    "application/x-www-form-urlencoded",

                                "RequestVerificationToken":
                                    token,

                                "Accept":
                                    "application/json"
                            },

                            body: body.toString()
                        }
                    );


                    // DOC KET QUA

                    const result =
                        await readResponse(response);

                    success = true;

                    showMessage(

                        result.message || (
                            restoring
                                ? "Khôi phục đánh giá thành công!"
                                : "Ẩn đánh giá thành công!"
                        ),

                        true
                    );


                    // TAI LAI TRANG
                    // DONG BO THONG KE VA TRANG THAI

                    setTimeout(function () {

                        window.location.reload();

                    }, 1000);

                } catch (error) {

                    showMessage(

                        error.message
                        || "Có lỗi xảy ra. Vui lòng thử lại.",

                        false
                    );

                } finally {

                    if (!success) {

                        button.innerHTML =
                            originalContent;

                        setLoading(false);
                    }
                }
            }
        );
    }


    // 6. KHOI TAO JAVASCRIPT

    if (document.readyState === "loading") {

        document.addEventListener(
            "DOMContentLoaded",
            initAdminReview
        );

    } else {

        initAdminReview();
    }

})();
// =========================================
// MYESTORE - SOCIAL SHARE
// =========================================

document.addEventListener("DOMContentLoaded", function () {

    const message = document.getElementById(
        "productShareMessage"
    );

    function showShareMessage(text) {

        if (!message) return;

        message.textContent = text;
    }

    async function copyShareUrl(url) {

        if (!url) return false;

        try {

            await navigator.clipboard.writeText(url);

            return true;

        } catch (error) {

            return false;
        }
    }

    // SAO CHEP LIEN KET

    document.querySelectorAll("[data-share-copy]")
        .forEach(function (button) {

            button.addEventListener("click", async function () {

                const url = button.dataset.shareUrl;

                const success = await copyShareUrl(url);

                if (success) {

                    showShareMessage(
                        "Đã sao chép liên kết sản phẩm!"
                    );

                } else {

                    window.prompt(
                        "Sao chép liên kết sản phẩm:",
                        url
                    );
                }
            });
        });

    // CHIA SE QUA ZALO

    document.querySelectorAll("[data-share-zalo]")
        .forEach(function (button) {

            button.addEventListener("click", async function () {

                const url = button.dataset.shareUrl;

                if (!url) return;

                const success = await copyShareUrl(url);

                if (success) {

                    showShareMessage(
                        "Đã sao chép liên kết. " +
                        "Bạn hãy dán vào cuộc trò chuyện Zalo."
                    );

                } else {

                    window.prompt(
                        "Sao chép liên kết để gửi qua Zalo:",
                        url
                    );
                }

                window.location.href =
                    "https://chat.zalo.me/";
            });
        });

});
// ==========================================
// MAILCHIMP NEWSLETTER - AJAX JSONP
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    const form = document.getElementById(
        "mc-embedded-subscribe-form"
    );

    const message = document.getElementById(
        "newsletter-message"
    );

    if (!form || !message) return;

    const button = form.querySelector(
        'button[type="submit"]'
    );

    if (!button) return;

    form.addEventListener("submit", function (e) {

        e.preventDefault();

        if (button.disabled) return;

        if (!form.reportValidity()) return;

        button.disabled = true;
        button.textContent = "Đang đăng ký...";

        message.className = "newsletter-message";
        message.textContent = "";

        const url = new URL(form.action);

        url.pathname = url.pathname.replace(
            /\/post$/,
            "/post-json"
        );

        const formData = new FormData(form);

        formData.forEach(function (value, key) {
            url.searchParams.set(key, String(value));
        });

        const callbackName =
            "mailchimpCallback_" + Date.now();

        url.searchParams.set("c", callbackName);

        const script = document.createElement("script");

        let timeout;

        function cleanup() {

            clearTimeout(timeout);

            script.remove();

            delete window[callbackName];

            button.disabled = false;
            button.textContent = "Đăng ký ngay";
        }

        window[callbackName] = function (response) {

            if (response.result === "success") {

                message.className =
                    "newsletter-message success";

                message.textContent =
                    "Đăng ký nhận ưu đãi thành công! " +
                    "Cảm ơn bạn đã đăng ký MYEStore.";

                form.reset();

            } else {

                message.className =
                    "newsletter-message error";

                const detail = String(
                    response.msg || ""
                ).toLowerCase();

                if (detail.includes("already subscribed")) {

                    message.textContent =
                        "Email này đã đăng ký nhận ưu đãi!";

                } else {

                    message.textContent =
                        "Không thể đăng ký. " +
                        "Vui lòng kiểm tra email và thử lại.";
                }
            }

            cleanup();
        };

        script.onerror = function () {

            message.className =
                "newsletter-message error";

            message.textContent =
                "Không thể kết nối Mailchimp. Vui lòng thử lại.";

            cleanup();
        };

        timeout = setTimeout(function () {

            message.className =
                "newsletter-message error";

            message.textContent =
                "Phản hồi quá lâu. Vui lòng kiểm tra lại.";

            cleanup();

        }, 15000);

        script.src = url.toString();

        document.body.appendChild(script);
    });
});
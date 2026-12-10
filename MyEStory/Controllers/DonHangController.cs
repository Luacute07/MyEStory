using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyEStory.Services;
using MyEStory.Models.ViewModels;

namespace MyEStory.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DonHangController : Controller
    {
        private readonly IDonHangService _donHangService;

        public DonHangController(
            IDonHangService donHangService)
        {
            _donHangService = donHangService;
        }

        // ==========================================
        // 1. DANH SACH DON HANG
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? keyword,
            int? maTrangThai,
            string? phuongThuc,
            DateTime? tuNgay,
            DateTime? denNgay)
        {
            // KIEM TRA KHOANG THOI GIAN

            if (tuNgay.HasValue
                && denNgay.HasValue
                && tuNgay.Value.Date > denNgay.Value.Date)
            {
                TempData["Error"] =
                    "Ngày bắt đầu không được lớn hơn " +
                    "ngày kết thúc.";

                return RedirectToAction(nameof(Index));
            }

            // LAY TOAN BO DON HANG DE THONG KE

            var tatCaDonHang =
                await _donHangService
                .LayDanhSachAsync();

            // THONG KE TONG QUAN

            ViewBag.TongDonHang =
                tatCaDonHang.Count;

            ViewBag.ChoXacNhan =
                tatCaDonHang.Count(x =>
                    x.TenTrangThai == "Chờ xác nhận");

            ViewBag.DaXacNhan =
                tatCaDonHang.Count(x =>
                    x.TenTrangThai == "Đã xác nhận");

            ViewBag.DangChuanBi =
                tatCaDonHang.Count(x =>
                    x.TenTrangThai == "Đang chuẩn bị hàng");

            ViewBag.DangGiaoHang =
                tatCaDonHang.Count(x =>
                    x.TenTrangThai == "Đang giao hàng");

            ViewBag.HoanThanh =
                tatCaDonHang.Count(x =>
                    x.TenTrangThai == "Hoàn thành");

            ViewBag.DaHuy =
                tatCaDonHang.Count(x =>
                    x.TenTrangThai == "Đã hủy");

            // GIA TRI DON HANG HOAN THANH

            ViewBag.GiaTriDonHoanThanh =
                tatCaDonHang

                .Where(x =>
                    x.TenTrangThai == "Hoàn thành")

                .Sum(x =>
                    x.TongThanhToan ?? 0m);

            // DON HANG HOM NAY

            ViewBag.DonHangHomNay =
                tatCaDonHang.Count(x =>
                    x.NgayDat.Date == DateTime.Today);

            // DANH SACH SAU KHI LOC

            var danhSach =
                await _donHangService.LayDanhSachAsync(
                    keyword,
                    maTrangThai,
                    phuongThuc,
                    tuNgay,
                    denNgay);

            // DANH SACH TRANG THAI

            var trangThais =
                await _donHangService.LayTrangThaiAsync();

            foreach (var item in trangThais)
            {
                item.Selected =
                    item.Value == maTrangThai?.ToString();
            }

            ViewBag.DanhSachTrangThai = trangThais;

            // PHUONG THUC THANH TOAN

            ViewBag.DanhSachPhuongThuc =
                new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Value = "COD",

                        Text = "Thanh toán khi nhận hàng",

                        Selected = phuongThuc == "COD"
                    },

                    new SelectListItem
                    {
                        Value = "PayPal",

                        Text = "PayPal",

                        Selected = phuongThuc == "PayPal"
                    }
                };

            // GIU LAI BO LOC

            ViewBag.Keyword = keyword;

            ViewBag.MaTrangThai = maTrangThai;

            ViewBag.PhuongThuc = phuongThuc;

            ViewBag.TuNgay =
                tuNgay?.ToString("yyyy-MM-dd");

            ViewBag.DenNgay =
                denNgay?.ToString("yyyy-MM-dd");

            return View(danhSach);
        }

        // ==========================================
        // 2. CHI TIET DON HANG
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Details(long id)
        {
            var model =
                await _donHangService.LayChiTietAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        // ==========================================
        // 3. CHINH SUA DON HANG - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var model =
                await _donHangService.LayCapNhatAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            if (model.TenTrangThaiHienTai == "Hoàn thành"
                || model.TenTrangThaiHienTai == "Đã hủy")
            {
                TempData["Error"] =
                    "Đơn hàng đã kết thúc, " +
                    "không thể chỉnh sửa.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            return View(model);
        }

        // ==========================================
        // 4. CHINH SUA DON HANG - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            long id,
            CapNhatDonHangViewModel model)
        {
            if (id != model.MaDonHang)
            {
                return BadRequest();
            }

            // LAY LAI DU LIEU TU DATABASE

            var duLieu =
                await _donHangService.LayCapNhatAsync(id);

            if (duLieu == null)
            {
                return NotFound();
            }

            // KHOI PHUC THONG TIN CHI DOC

            model.ThongTin = duLieu.ThongTin;

            model.TenTrangThaiHienTai =
                duLieu.TenTrangThaiHienTai;

            model.DanhSachTrangThai =
                duLieu.DanhSachTrangThai;

            model.VanChuyen.MaDonHang = id;
            // KHOI PHUC THONG TIN VAN CHUYEN CHI DOC

            model.VanChuyen.MaVanChuyen =
                duLieu.VanChuyen.MaVanChuyen;

            model.VanChuyen.NgayGiaoHang =
                duLieu.VanChuyen.NgayGiaoHang;

            model.VanChuyen.NgayNhanHang =
                duLieu.VanChuyen.NgayNhanHang;

            model.VanChuyen.TrangThai =
                duLieu.VanChuyen.TrangThai;
            // BO VALIDATION CAC THUOC TINH CHI DOC

            var keys = ModelState.Keys

                .Where(k =>
                    k == "ThongTin"

                    || k.StartsWith("ThongTin.")

                    || k == "DanhSachTrangThai"

                    || k.StartsWith("DanhSachTrangThai[")

                    || k == "TenTrangThaiHienTai")

                .ToList();

            foreach (var key in keys)
            {
                ModelState.Remove(key);
            }

            // KIEM TRA TRANG THAI DONG THOI

            if (model.MaTrangThaiHienTai
                != duLieu.MaTrangThaiHienTai)
            {
                TempData["Error"] =
                    "Đơn hàng vừa được thay đổi. " +
                    "Vui lòng kiểm tra lại.";

                return RedirectToAction(
                    nameof(Edit),
                    new { id });
            }

            // KIEM TRA DU LIEU

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // GOI SERVICE CAP NHAT

            var ketQua =
                await _donHangService.CapNhatAsync(model);

            if (!ketQua.ThanhCong)
            {
                TempData["Error"] = ketQua.ThongBao;

                return RedirectToAction(
                    nameof(Edit),
                    new { id });
            }

            TempData["Success"] = ketQua.ThongBao;

            return RedirectToAction(
                nameof(Details),
                new { id });
        }

        // ==========================================
        // 5. IN DON HANG
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Print(long id)
        {
            var model =
                await _donHangService.LayChiTietAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
    }
}
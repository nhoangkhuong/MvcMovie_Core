using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _88243020270_NguyenHoangKhuong.Data;
using _88243020270_NguyenHoangKhuong.Models;
using _88243020270_NguyenHoangKhuong.Extension;

namespace _88243020270_NguyenHoangKhuong.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/{fileName}";
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            var relatedMovies = await _context.Movies
                .Include(m => m.GenreObj)
                .Where(m => m.GenreID == movie.GenreID && m.ID != movie.ID)
                .OrderByDescending(m => m.Rated)
                .ThenByDescending(m => m.ReleaseDate)
                .Take(4)
                .ToListAsync();

            var genreMovieCount = await _context.Movies
                .CountAsync(m => m.GenreID == movie.GenreID);

            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                RelatedMovies = relatedMovies,
                GenreMovieCount = genreMovieCount
            };

            return View(viewModel);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath,PictureUpload")] Movie movie)
        {
            if (ModelState.IsValid)
            {
                if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
                {
                    movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                }
                else
                {
                    movie.PicturePath = "/images/no-image.jpg";
                }

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title,Summary,ReleaseDate,Genre,GenreID,Price,Rated,PicturePath,PictureUpload")] Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
                    {
                        movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                    }
                    else if (string.IsNullOrWhiteSpace(movie.PicturePath))
                    {
                        movie.PicturePath = "/images/no-image.jpg";
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET/POST: Movies/AddToCart/5?quantity=1
        public async Task<IActionResult> AddToCart(int? id, int quantity = 1)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon
            {
                NgayLap = DateTime.Now,
                ChiTietHoaDons = new List<ChiTietHoaDon>()
            };

            if (id.HasValue)
            {
                var movie = await _context.Movies.FindAsync(id.Value);
                if (movie != null)
                {
                    var item = hoaDon.ChiTietHoaDons.FirstOrDefault(c => c.MaMovie == movie.ID);
                    if (item == null)
                    {
                        hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
                        {
                            MaMovie = movie.ID,
                            MovieObj = movie,
                            SoLuong = quantity
                        });
                    }
                    else
                    {
                        item.SoLuong += quantity;
                    }

                    hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(c => (c.MovieObj?.Price ?? 0) * c.SoLuong);
                    HttpContext.Session.Set("HoaDon", hoaDon);
                }

                if (HttpMethods.IsPost(Request.Method))
                {
                    return RedirectToAction(nameof(AddToCart));
                }
            }

            return View(hoaDon);
        }

        // GET: Movies/RemoveFromCart?maMovies=5
        public IActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon != null)
            {
                var item = hoaDon.ChiTietHoaDons.FirstOrDefault(c => c.MaMovie == maMovies);
                if (item != null)
                {
                    hoaDon.ChiTietHoaDons.Remove(item);
                    hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(c => (c.MovieObj?.Price ?? 0) * c.SoLuong);
                    HttpContext.Session.Set("HoaDon", hoaDon);
                }
            }

            return RedirectToAction(nameof(AddToCart));
        }

        // GET: Movies/Checkout
        public IActionResult Checkout()
        {
            return View();
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(ShippingDetail detail)
        {
            var sessionHoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (sessionHoaDon == null || sessionHoaDon.ChiTietHoaDons == null || !sessionHoaDon.ChiTietHoaDons.Any())
            {
                ModelState.AddModelError("", "Sorry, your cart is empty!");
                return View(detail);
            }

            if (ModelState.IsValid)
            {
                var newHoaDon = new HoaDon
                {
                    NgayLap = DateTime.Now,
                    TongTien = sessionHoaDon.TongTien,
                    MaKhachHang = User.Identity?.IsAuthenticated == true ? User.Identity.Name : detail.Email,
                    ChiTietHoaDons = sessionHoaDon.ChiTietHoaDons.Select(c => new ChiTietHoaDon
                    {
                        MaMovie = c.MaMovie,
                        SoLuong = c.SoLuong
                    }).ToList()
                };

                detail.ReleaseDate = DateTime.Now;

                _context.HoaDons.Add(newHoaDon);
                _context.ShippingDetails.Add(detail);
                await _context.SaveChangesAsync();

                var rowsHtml = new StringBuilder();
                foreach (var item in sessionHoaDon.ChiTietHoaDons)
                {
                    var title = WebUtility.HtmlEncode(item.MovieObj?.Title ?? $"Movie #{item.MaMovie}");
                    var price = item.MovieObj?.Price ?? 0;
                    var subTotal = price * item.SoLuong;
                    rowsHtml.Append($@"
                        <tr>
                            <td style='padding:8px;border:1px solid #ddd;'>{title}</td>
                            <td style='padding:8px;border:1px solid #ddd;text-align:center;'>{item.SoLuong}</td>
                            <td style='padding:8px;border:1px solid #ddd;text-align:right;'>{price:N0} VNĐ</td>
                            <td style='padding:8px;border:1px solid #ddd;text-align:right;'>{subTotal:N0} VNĐ</td>
                        </tr>");
                }

                var safeName = WebUtility.HtmlEncode(detail.Name);
                var safeAddress = WebUtility.HtmlEncode(detail.Address);
                var safeEmail = WebUtility.HtmlEncode(detail.Email);
                var safeMobile = WebUtility.HtmlEncode(detail.Mobile);

                var emailBody = $@"
                    <div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;'>
                        <h2 style='color:#0f172a;'>Xác nhận đơn hàng #{newHoaDon.MaHoaDon}</h2>
                        <p>Xin chào <strong>{safeName}</strong>,</p>
                        <p>Cảm ơn bạn đã đặt hàng tại <strong>MvcMovie (88243020270 - Nguyễn Hoàng Khương)</strong>.</p>
                        <h4>Thông tin giao hàng</h4>
                        <ul>
                            <li><strong>Họ tên:</strong> {safeName}</li>
                            <li><strong>Email:</strong> {safeEmail}</li>
                            <li><strong>Địa chỉ:</strong> {safeAddress}</li>
                            <li><strong>Số điện thoại:</strong> {safeMobile}</li>
                            <li><strong>Ngày đặt:</strong> {newHoaDon.NgayLap:dd/MM/yyyy HH:mm}</li>
                        </ul>
                        <h4>Chi tiết đơn hàng</h4>
                        <table style='width:100%;border-collapse:collapse;'>
                            <thead>
                                <tr style='background:#f1f5f9;'>
                                    <th style='padding:8px;border:1px solid #ddd;text-align:left;'>Tên phim</th>
                                    <th style='padding:8px;border:1px solid #ddd;text-align:center;'>SL</th>
                                    <th style='padding:8px;border:1px solid #ddd;text-align:right;'>Đơn giá</th>
                                    <th style='padding:8px;border:1px solid #ddd;text-align:right;'>Thành tiền</th>
                                </tr>
                            </thead>
                            <tbody>{rowsHtml}</tbody>
                            <tfoot>
                                <tr>
                                    <td colspan='3' style='padding:8px;border:1px solid #ddd;text-align:right;'><strong>Tổng cộng:</strong></td>
                                    <td style='padding:8px;border:1px solid #ddd;text-align:right;color:#dc2626;'><strong>{newHoaDon.TongTien:N0} VNĐ</strong></td>
                                </tr>
                            </tfoot>
                        </table>
                    </div>";

                var fromEmail = _config["Email:Address"];
                var appPassword = _config["Email:AppPassword"];

                try
                {
                    bool sent = await EmailServiceNew.SendMailGoogleSmtp(
                        fromEmail,
                        detail.Email,
                        $"Xác nhận đơn hàng #{newHoaDon.MaHoaDon} - MvcMovie",
                        emailBody,
                        fromEmail,
                        appPassword);
                    ViewBag.EmailSent = sent;
                }
                catch (Exception ex)
                {
                    ViewBag.EmailSent = false;
                    var detailMsg = ex.Message;
                    if (ex.InnerException != null)
                    {
                        detailMsg += " | Inner: " + ex.InnerException.Message;
                        if (ex.InnerException.InnerException != null)
                        {
                            detailMsg += " | Root: " + ex.InnerException.InnerException.Message;
                        }
                    }
                    ViewBag.EmailError = detailMsg;
                }

                HttpContext.Session.Remove("HoaDon");
                return View("CheckoutCompleted");
            }

            return View(detail);
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}

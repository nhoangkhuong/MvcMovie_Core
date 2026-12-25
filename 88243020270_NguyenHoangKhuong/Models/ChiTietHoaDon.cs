using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _88243020270_NguyenHoangKhuong.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int MaChiTietHoaDon { get; set; }

        [ForeignKey("HoaDonObj")]
        public int MaHoaDon { get; set; }

        public HoaDon HoaDonObj { get; set; }

        [ForeignKey("MovieObj")]
        public int MaMovie { get; set; }

        public Movie MovieObj { get; set; }

        public int SoLuong { get; set; }
    }
}

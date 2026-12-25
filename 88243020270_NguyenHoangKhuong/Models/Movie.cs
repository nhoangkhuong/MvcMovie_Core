using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using _88243020270_NguyenHoangKhuong.Validation;

namespace _88243020270_NguyenHoangKhuong.Models
{
    public class Movie
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên phim")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Tên phim từ 3 đến 200 ký tự")]
        public string Title { get; set; }

        public string Summary { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        [CheckDateGreaterThanToday]
        public DateTime ReleaseDate { get; set; }

        [Genre]
        public string Genre { get; set; }

        [ForeignKey("GenreObj")]
        [Display(Name = "Genre")]
        public int GenreID { get; set; }

        public Genre GenreObj { get; set; }

        [Range(5000, double.MaxValue, ErrorMessage = "Giá phải từ 5000 trở lên")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(1, 5, ErrorMessage = "Xếp hạng từ 1 đến 5")]
        public int Rated { get; set; }

        public string PicturePath { get; set; }

        [NotMapped]
        [Display(Name = "Picture")]
        public IFormFile PictureUpload { get; set; }
    }
}

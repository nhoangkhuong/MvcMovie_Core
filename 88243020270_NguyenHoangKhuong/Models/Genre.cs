using System.ComponentModel.DataAnnotations;

namespace _88243020270_NguyenHoangKhuong.Models
{
    public class Genre
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thể loại")]
        [StringLength(200)]
        public string Name { get; set; }

        public IList<Movie> Movies { get; set; }
    }
}

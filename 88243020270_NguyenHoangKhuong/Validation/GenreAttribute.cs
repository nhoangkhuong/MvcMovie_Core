using System.ComponentModel.DataAnnotations;
using _88243020270_NguyenHoangKhuong.Data;

namespace _88243020270_NguyenHoangKhuong.Validation
{
    public class GenreAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult("Vui lòng nhập ID thể loại.");
            }

            if (!int.TryParse(value.ToString(), out int genreId))
            {
                return new ValidationResult("ID thể loại phải là một số nguyên.");
            }

            var dbContext = validationContext.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
            if (dbContext == null)
            {
                return ValidationResult.Success;
            }

            bool exists = dbContext.Genres.Any(g => g.ID == genreId);
            if (!exists)
            {
                return new ValidationResult($"Thể loại với ID = {genreId} không tồn tại trong CSDL.");
            }

            return ValidationResult.Success;
        }
    }
}

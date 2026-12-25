using System.ComponentModel.DataAnnotations;

namespace _88243020270_NguyenHoangKhuong.Validation
{
    public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value is DateTime dateValue)
            {
                if (dateValue.Date >= DateTime.Today)
                {
                    return ValidationResult.Success;
                }
                return new ValidationResult("Ngày phát hành phải lớn hơn hoặc bằng ngày hiện tại.");
            }
            return new ValidationResult("Ngày phát hành không hợp lệ.");
        }
    }
}

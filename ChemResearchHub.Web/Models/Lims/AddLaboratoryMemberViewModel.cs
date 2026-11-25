using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class AddLaboratoryMemberViewModel
{
    [Required(ErrorMessage = "شناسه کاربر الزامی است.")]
    [StringLength(256, ErrorMessage = "شناسه کاربر نمی‌تواند بیشتر از ۲۵۶ کاراکتر باشد.")]
    [Display(Name = "شناسه کاربر")]
    public string UserId { get; set; } = string.Empty;

    [Range(1, 4, ErrorMessage = "لطفاً نقش معتبر انتخاب کنید.")]
    [Display(Name = "نقش")]
    public int Role { get; set; } = 1;
}
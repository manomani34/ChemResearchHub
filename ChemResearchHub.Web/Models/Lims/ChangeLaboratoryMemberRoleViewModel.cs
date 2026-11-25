using System.ComponentModel.DataAnnotations;

namespace ChemResearchHub.Web.Models.Lims;

public sealed class ChangeLaboratoryMemberRoleViewModel
{
    [Range(1, 4, ErrorMessage = "لطفاً نقش معتبر انتخاب کنید.")]
    [Display(Name = "نقش")]
    public int Role { get; set; }
}
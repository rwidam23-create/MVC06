using System.ComponentModel.DataAnnotations;

namespace MVC04.ViewModel.MemberShip
{
    public class CreateMembershipViewModel
    {
        [Range(1,int.MaxValue,ErrorMessage ="Please Choose a Plan")]
        [Display(Name ="Plan")]

        public int PlanId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Member")]
        [Display(Name = "Member")]
        public int MemberId {  get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }
    }
}

namespace api.Models
{
    public class Bill
    {
        public string BillID { get; set; }=string.Empty;
        public DateTime CreatAt { get; set; }
        public bool StatusPayment { get; set; } = false;
        public virtual User User { get; set; } = new User();
        public virtual Course Course { get; set; } = new Course();
        public virtual Enrollment Enrollment { get; set; } = new Enrollment();
    }
}
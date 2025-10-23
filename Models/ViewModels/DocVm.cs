namespace DoctorManagmentSystem.Models.ViewModels
{
    public class DocVm
    {
        public List<Doctor> Doctors { get; set; }
        public List<Specialization> Specializations { get; set; }

        public string DocName { get; set; }
        public int SpecId { get; set; }


        // Pagination
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}

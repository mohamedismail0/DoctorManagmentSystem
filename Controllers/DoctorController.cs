
namespace DoctorManagmentSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        public IActionResult Index(DocVm docVm , int page =1)
        {
            var itemsInPage = 2;
            var docs = _context.Doctors.Include(e => e.Specialization).AsQueryable();

            // Filter by Doctor Name
            if (docVm.DocName is not null)
            {
                docs = docs.Where(d => d.Name.Contains(docVm.DocName));
            }

            // Filter by Specialization
            if (docVm.SpecId > 0)
            {
                docs = docs.Where(d => d.SpecializationId == docVm.SpecId);
            }

            // Pagination
            int totalDocs = docs.Count();
            int pageNumber = (int)Math.Ceiling((double)totalDocs / itemsInPage);
            docs = docs.Skip((page - 1) * itemsInPage).Take(itemsInPage);

            // Build ViewModel
            var model = new DocVm
            {
                DocName = docVm.DocName,
                SpecId = docVm.SpecId,
                Doctors = docs.ToList(),
                Specializations = _context.Specializations.ToList(),
                CurrentPage = page,
                TotalPages = pageNumber
            };



            return View(model);
        }
    }
}

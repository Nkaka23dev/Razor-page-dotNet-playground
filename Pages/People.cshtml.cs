using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razor_simple_app.Models;

namespace razor_simple_app.Pages
{
    public class PeopleModel(MyDbContext context) : PageModel
    {

        public List<Person> People { get; set; } = [];

        [BindProperty]
        public Person? NewPerson { get; set; }
        private readonly MyDbContext _context = context;
        public void OnGet()
        {
            // People = [.. _context.People];
            People = [.. _context.People.OrderByDescending(p => p.CreatedAt)];
        }
        public IActionResult OnPost()
        {
            _context.People.Add(NewPerson!);
            _context.SaveChanges();
            return RedirectToPage();
        }
    }
}

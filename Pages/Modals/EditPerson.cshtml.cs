using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using razor_simple_app.Models;

namespace razor_simple_app.Pages.Modals
{
    public class EditPersonModel(MyDbContext context) : PageModel
    {
        private readonly MyDbContext _context = context;
        [BindProperty]
        public Person Person { get; set; } = new();
        public void OnGet(int id)
        {
            Person = _context.People.FirstOrDefault(p => p.Id == id) ?? new Person();
        }

        public IActionResult OnPostPut()
        {
            var existing = _context.People.Find(Person.Id);
            if (existing != null)
            {
                existing.Name = Person.Name;
                existing.Age = Person.Age;
                _context.SaveChanges();
            }
            return RedirectToPage("/People");
        }
    }
}


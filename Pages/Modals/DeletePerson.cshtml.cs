using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using razor_simple_app.Models;

namespace razor_simple_app.Pages.People.Modals
{
    public class DeletePersonModel(MyDbContext context) : PageModel
    {
        private readonly MyDbContext _context = context;
        [BindProperty]
        public Person Person { get; set; } = new();

        public void OnGet(int Id)
        {
            Person = _context.People.FirstOrDefault(p => p.Id == Id) ?? new Person();
            Console.WriteLine(Person.Id);
        }
        public IActionResult OnPostDelete()
        {
            var existing = _context.People.Find(Person.Id);
            if (existing != null)
            {
                _context.People.Remove(existing);
                _context.SaveChanges();
            }
            return RedirectToPage("/People");
        }
    }
}

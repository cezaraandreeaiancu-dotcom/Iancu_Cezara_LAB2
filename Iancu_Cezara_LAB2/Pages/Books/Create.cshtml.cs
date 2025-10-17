using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Iancu_Cezara_LAB2.Data;
using Iancu_Cezara_LAB2.Models;

namespace Iancu_Cezara_LAB2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context _context;

        public CreateModel(Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(
     _context.Set<Author>().Select(a => new
     {
         a.ID,
         Author = a.FirstName + " " + a.LastName
     }),
     "ID",
     "Author"
     );
   
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Iancu_Cezara_LAB2.Data;
using Iancu_Cezara_LAB2.Models;

namespace Iancu_Cezara_LAB2.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context _context;

        public DetailsModel(Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context context)
        {
            _context = context;
        }

        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category.FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                Category = category;
            }
            return Page();
        }
    }
}

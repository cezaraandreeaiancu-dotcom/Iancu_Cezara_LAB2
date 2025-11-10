using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Iancu_Cezara_LAB2.Data;
using Iancu_Cezara_LAB2.Models;

namespace Iancu_Cezara_LAB2.Pages.Borrowings
{
    public class IndexModel : PageModel
    {
        private readonly Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context _context;

        public IndexModel(Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context context)
        {
            _context = context;
        }

        public IList<Borrowing> Borrowing { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Borrowing != null)
            {
                Borrowing = await _context.Borrowing
                .Include(b => b.Book)
                .ThenInclude(b => b.Author)
                .Include(b => b.Member).ToListAsync();
            }
        }
    }
}

using Iancu_Cezara_LAB2.Data;
using Iancu_Cezara_LAB2.Models;
using Iancu_Cezara_LAB2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Iancu_Cezara_LAB2.Pages.Publishers
{
    public class IndexModel : PageModel 
    {
        private readonly Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context _context; 
        public IndexModel(Iancu_Cezara_LAB2.Data.Iancu_Cezara_LAB2Context context) 
        { 
            _context = context;
        } 
        public IList<Publisher> Publisher { get; set; } = default!; 
        public PublisherIndexData PublisherData { get; set; }
        public int PublisherID { get; set; } 
        public int BookID { get; set; } 
        public async Task OnGetAsync(int? id, int? bookID)
        { 
            PublisherData = new PublisherIndexData(); 
            PublisherData.Publishers = await _context.Publisher
                .Include(i => i.Books)
                .ThenInclude(c => c.Author)
                .OrderBy(i => i.PublisherName)
                .ToListAsync(); if (id != null) 
            {
                PublisherID = id.Value;
                Publisher publisher = PublisherData.Publishers
                    .Where(i => i.ID == id.Value)
                    .Single(); PublisherData.Books = publisher.Books;
            }
        }
    }
}

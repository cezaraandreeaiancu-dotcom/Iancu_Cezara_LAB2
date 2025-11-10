using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Iancu_Cezara_LAB2.Models;

namespace Iancu_Cezara_LAB2.Data
{
    public class Iancu_Cezara_LAB2Context : DbContext
    {
        public Iancu_Cezara_LAB2Context (DbContextOptions<Iancu_Cezara_LAB2Context> options)
            : base(options)
        {
        }

        public DbSet<Iancu_Cezara_LAB2.Models.Book> Book { get; set; } = default!;
        public DbSet<Iancu_Cezara_LAB2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Iancu_Cezara_LAB2.Models.Author> Author { get; set; } = default!;
        public DbSet<Iancu_Cezara_LAB2.Models.Category> Category { get; set; } = default!;
        public DbSet<Iancu_Cezara_LAB2.Models.Member> Member { get; set; } = default!;
        public DbSet<Iancu_Cezara_LAB2.Models.Borrowing> Borrowing { get; set; } = default!;
        

    }
}

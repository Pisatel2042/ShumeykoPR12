using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace ShumeykoPR12.Model
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<Пользователи> Пользователи { get; set; }
        public virtual DbSet<Роль> Роль { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Роль>()
                .HasMany(e => e.Пользователи)
                .WithRequired(e => e.Роль1)
                .HasForeignKey(e => e.Роль)
                .WillCascadeOnDelete(false);
        }
    }
}

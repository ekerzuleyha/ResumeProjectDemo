using Microsoft.EntityFrameworkCore;
using ResumeProjectDemo.Entities;

namespace ResumeProjectDemo.Context
{
    public class ResumeContext:DbContext
    {

        //onConfiguring metodu bir konfigürasyon metodu. burada bağlantı yapılandırmasının  konfigürasyonu tutulacak.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-58O17EO;initial catalog=;integrated security=true;trust server certificate=true");
        }

        //burada tabloları tanımlayacağız.
        //c#daki sınıflarla karışmaması için çoğul yapıyoruz.

        public DbSet<About> Abouts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }

       


    }
}

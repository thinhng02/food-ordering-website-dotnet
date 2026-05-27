using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebDatMuaThucAnNhanh.Models;

namespace WebDatMuaThucAnNhanh.Data
{
	public class ApplicationDbContext : IdentityDbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{

		}
        public DbSet<Loai> Loai { get; set; }
        public DbSet<ThucAn> ThucAn { get; set; }
		public DbSet<ApplicationUser> ApplicationUsers { get; set; }
		public DbSet<GioHang> GioHang { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
    }
}
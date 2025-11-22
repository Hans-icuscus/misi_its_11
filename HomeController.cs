using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace asplagi.Controllers
{
    [ApiController]
    [Route("api")]
    public class HomeController : Controller
    {
        [HttpGet("simple-user")]
        public object GetUser()
        {
            return new
            {
                Id = 1,
                Nama = "Lorem Ipsum",
                Username = "loremipsum",
                HomeAddress = "Jl. Adispicing 8",
                Role = new string[]
                {
                    "Admin",
                    "Manager",
                    "Aduditor",
                },
                PerformanceIndex = new int[]
                {
                    99,98,96,80,98
                }
            };
        }
        [HttpGet("produk-summary")]
        public object ProdukSummary()
        {
            return new
            {
                jumlahProduk = 25,
                rataRataHarga = 15400,
                produkTertinggi = new { id = 8, nama = "kabel HDMI", harga = 75000 },
                produkTerendah = new { id = 1, nama = "Penghapus", harga = 1500 }

            };
        }
        [HttpGet("produk-grouped")]
        public object ProdukGrouped()
        {
            return new
            {
                Elektronik = new object[]
                {
                    new { id = 1, nama = "Keyboard" },
                    new { id = 2, nama = "Mouse" }
                },
                ATK = new object[]
                {
                    new { id = 3, nama = "Buku" },
                    new { id = 4, nama = "Pulpen" }
                }
            };
        }

        [HttpGet("summary"]
        public object Summary()
        {
            return new
            {
                TotalProduk = 12,
                ProdukTermahal = new { id = 4, nama = "laptop", harga = 80000000 },
                ProdukTermurah = new { id = 5, nama = "Pensil", harga = 1500 },
                DaftarProduk = new object[]
                {
                    new{id = 1, nama= "Pensil"},
                    new{id = 2, nama = "Buku"}
                }
            };
        }
        [HttpGet("test-connection")]
        public IActionResult TestConnection()
        {
            try
            {
                using var conn = _koneksi.GetConnection();
                conn.open();
                return Ok(new { connected = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { connected = false, error = ex.Message });
            }

        }
    }
}

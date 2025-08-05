using api_bangun_kebun.Contexts;
using api_bangun_kebun.Models;
using Microsoft.AspNetCore.Mvc;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Npgsql.BackendMessages;
using System.Security.Principal;

namespace api_bangun_kebun.Controllers
{
    [ApiController]
    [Route("bangunKebun/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly string __constr;
        private readonly IConfiguration __config;
        private readonly Cloudinary _cloudinary;

        public ProductController(IConfiguration configuration)
        {
            __config = configuration;
            __constr = __config.GetConnectionString("koneksi");

            // Inisialisasi Cloudinary
            var cloudName = __config["Cloudinary:CloudName"];
            var apiKey = __config["Cloudinary:ApiKey"];
            var apiSecret = __config["Cloudinary:ApiSecret"];
            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account);
        }

        [HttpPost("uploadImage")]
        public async Task<IActionResult> UploadImage(IFormFile image)
        {
            try
            {
                if (image == null || image.Length == 0)
                {
                    return BadRequest(new { message = "Gambar tidak ditemukan" });
                }

                using var stream = image.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(image.FileName, stream),
                    Folder = "products",
                    UseFilename = true,
                    UniqueFilename = true
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return Ok(new { imageUrl = uploadResult.SecureUrl.ToString() });
                }

                return StatusCode(500, new { message = "Gagal mengunggah gambar ke Cloudinary" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat mengunggah gambar.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("dataProduct")]
        public IActionResult getDataProduct()
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);

                List<Product> dataProduct = productContext.getDataProduct();

                if (dataProduct.Count > 0)
                {
                    return Ok(dataProduct);
                }

                return NotFound(new { message = "Tidak ada data produk yang ditemukan." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat mengambil data produk.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("dataProductById/{id_produk}")]
        public IActionResult getDataProductById(int id_produk)
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);
                List<Product> dataProduct = productContext.GetDataProductById(id_produk);

                if (dataProduct.Count > 0)
                {
                    return Ok(dataProduct);
                }

                return BadRequest(new { message = "Data produk tidak ditemukan." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat mengambil data produk.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("dataProductByUser/{nama_lengkap}")]
        public IActionResult getDataProductByUser(string nama_lengkap)
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);

                List<Product> dataProduct = productContext.GetDataProductByUser(nama_lengkap);

                if (dataProduct.Count > 0)
                {
                    return Ok(dataProduct);
                }

                return BadRequest(new { message = "Data produk tidak ditemukan untuk pengguna tersebut." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat mengambil data produk berdasarkan pengguna.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("dataProductByJenis/{nama_jenis_product}")]
        public IActionResult getDataProductByJenis(string nama_jenis_product)
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);

                List<Product> dataProduct = productContext.GetDataProductByJenis(nama_jenis_product);

                if (dataProduct.Count > 0)
                {
                    return Ok(dataProduct);
                }

                return BadRequest(new { message = "Data produk tidak ditemukan untuk jenis tersebut." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat mengambil data produk berdasarkan jenis.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("createProduct")]
        public IActionResult createProduct(Product product)
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);

                bool result = productContext.CreateProduct(product);

                if (result)
                {
                    return Ok(new { message = "Berhasil menambahkan produk" });
                }

                return StatusCode(500, new { message = "Gagal menambahkan produk!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat menambahkan produk.",
                    error = ex.Message
                });
            }
        }

        [HttpPut("updateProduct/{id_produk}")]
        public IActionResult updateProduct(int id_produk, Product product)
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);

                bool result = productContext.UpdateProduct(id_produk, product);

                if (result)
                {
                    return Ok(new { message = "Berhasil memperbarui produk" });
                }

                return StatusCode(500, new { message = "Gagal memperbarui produk!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat memperbarui produk.",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("deleteProduct/{id_produk}")]
        public IActionResult deleteProduct(int id_produk)
        {
            try
            {
                ProductContext productContext = new ProductContext(this.__constr);

                bool result = productContext.DeleteProduct(id_produk);

                if (result)
                {
                    return Ok(new { message = "Berhasil menghapus produk" });
                }

                return StatusCode(500, new { message = "Gagal menghapus produk!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Terjadi kesalahan saat menghapus produk.",
                    error = ex.Message
                });
            }
        }
    }
}
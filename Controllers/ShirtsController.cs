using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.Repositories;
using System.Linq;
namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShirtsController : ControllerBase
    {
        //[HttpGet("search")]
        //public IActionResult SearchShirts(
        //    string? brand,
        //    string? color,
        //    string? gender,
        //    int? size,
        //    int page = 1,
        //    int pageSize = 5)
        //{
        //    var shirts = ShirtRepository.GetShirts().AsQueryable();

        //    if (!string.IsNullOrWhiteSpace(brand))
        //        shirts = shirts.Where(x => x.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase));
        //    if (!string.IsNullOrWhiteSpace(color))
        //        shirts = shirts.Where(x => x.Color.Contains(color, StringComparison.OrdinalIgnoreCase));
        //    if(!string.IsNullOrWhiteSpace(gender))
        //        shirts = shirts.Where(x => x.Gender.Contains(gender));
        //    if (size.HasValue)
        //    {
        //        shirts = shirts.Where(x => x.Size == size);
        //    }

        //    //paging
        //    var totalCount = shirts.Count();
        //    var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        //    var result = shirts
        //        .Skip((page - 1) * pageSize)
        //        .Take(pageSize)
        //        .ToList();

        //    var response = new
        //    {
        //        Page = page,
        //        PageSize = pageSize,
        //        TotalCount = totalCount,
        //        TotalPages = totalPages,
        //        Data = result
        //    };

        //    return Ok(response);
        //}
        [HttpGet("search")]
        public IActionResult SearchShirts(
          [FromQuery]  string? brand,
          [FromQuery] string? color,
          [FromQuery] string? gender,
          [FromQuery] int? size,
          [FromQuery]  double? minPrice,
          [FromQuery] double? maxPrice,
          [FromQuery] string? sort,
          [FromQuery] int page = 1,
          [FromQuery] int pageSize = 5)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 5;

            var shirts = ShirtRepository.GetShirts().AsQueryable();

            //filtreleme
            if (!string.IsNullOrWhiteSpace(brand))
                shirts = shirts.Where(x => x.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(color))
                shirts = shirts.Where(x => x.Color.Contains(color, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(gender))
                shirts = shirts.Where(x => x.Gender.Contains(gender, StringComparison.OrdinalIgnoreCase));
            if (size.HasValue)
                shirts = shirts.Where(x => x.Size == size);
            if (minPrice.HasValue)
                shirts = shirts.Where(x => x.Price >= minPrice);
            if (maxPrice.HasValue)
                shirts = shirts.Where(x => x.Price <= maxPrice);


            //sorting
            if (!string.IsNullOrWhiteSpace(sort))
            {
                if (sort.Equals("price_asc", StringComparison.OrdinalIgnoreCase))
                    shirts = shirts.OrderBy(x => x.Price);
                else if (sort.Equals("price_desc", StringComparison.OrdinalIgnoreCase))
                    shirts = shirts.OrderByDescending(x => x.Price);
                
            }


            var totalCount = shirts.Count();
            var totalPages = ((int)Math.Ceiling(totalCount / (double)pageSize));

            var result = shirts
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

            var response = new ApiResponse<object>
            {
                Success = true,
                Message = "Search completed successfully",
                Data = new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    TotalCount = totalCount,
                    Result = result
                }
            };

            return Ok(response);

        }
        [HttpGet]
        public IActionResult GetShirts()
        {
            var shirts = ShirtRepository.GetShirts();
            var response = new ApiResponse<IEnumerable<Shirt>>
            {
                Success = true,
                Message = "Shirts successfully recieved",
                Data = ShirtRepository.GetShirts()
            };
            return Ok(response);
        }

        [HttpGet("{id}")]
        public IActionResult GetShirtById(int id)
        {
            var shirt = ShirtRepository.GetShirtById(id);
            if (shirt == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Shirt not found !"
                });
            }

            return Ok(new ApiResponse<Shirt>
            {
                Success = true,
                Message = "Shirt recieved Successfully",
                Data = shirt
            });
        }

        [HttpPost]
        public IActionResult CreateShirt([FromBody] Shirt shirt)
        {
            ShirtRepository.AddShirt(shirt);

            var response = new ApiResponse<Shirt>
            {
                Success = true,
                Message = "Shirt CREATED successfully",
                Data = shirt
            };

            return CreatedAtAction(nameof(GetShirtById), new { id = shirt.ShirtId }, response);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateShirt(int id, [FromBody] Shirt updatedShirt)
        {
            if (!ShirtRepository.UpdateShirt(id, updatedShirt))
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Tshirt not FOUND"
                });
            }


            return Ok(new ApiResponse<Shirt>
            {
                Success = true,
                Message = "Tshirt UPDATED successfully",
                Data = updatedShirt
            });
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteShirt(int id)
        {
            if (!ShirtRepository.DeleteShirt(id))
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "shirt NOT found"
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = $"shirt with id {id} DELETED successfully"
            });
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using WishlistApi.Data;
using WishlistApi.Models;

namespace WishlistApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        // 1. Create wishlist item
        [HttpPost]
        public IActionResult Create([FromBody] WishlistItem request)
        {
            if (string.IsNullOrWhiteSpace(request.Gift))
            {
                return BadRequest(new { error = "Gift is required" });
            }

            var item = new WishlistItem
            {
                Id = WishlistStore.NextId++,
                Gift = request.Gift,
                Like = request.Like
            };

            WishlistStore.Items.Add(item);

            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        // 2. Get all wishlist items
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(WishlistStore.Items);
        }

        // 3. Get wishlist item by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = WishlistStore.Items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                return NotFound(new { error = "Item not found" });
            }

            return Ok(item);
        }

        // 4. Update wishlist item
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] WishlistItem request)
        {
            if (string.IsNullOrWhiteSpace(request.Gift))
            {
                return BadRequest(new { error = "Invalid body" });
            }

            var item = WishlistStore.Items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                return NotFound(new { error = "ID not found" });
            }

            item.Gift = request.Gift;
            item.Like = request.Like;

            return Ok(item);
        }

        // 5. Delete wishlist item
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = WishlistStore.Items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                return NotFound(new { error = "Item not found" });
            }

            WishlistStore.Items.Remove(item);
            return Ok(new { message = "Item deleted successfully" });
        }
    }
}

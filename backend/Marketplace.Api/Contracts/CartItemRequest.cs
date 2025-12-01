using System.ComponentModel.DataAnnotations;

namespace Marketplace.Api.Contracts;

public class CartItemRequest
{
    [Required]
    public long ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; }
}

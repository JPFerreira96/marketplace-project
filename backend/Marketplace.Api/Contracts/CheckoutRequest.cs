using System.ComponentModel.DataAnnotations;

namespace Marketplace.Api.Contracts;

public class CheckoutRequest
{
    [Required]
    [MinLength(1, ErrorMessage = "Cart needs at least one item")]
    public List<CartItemRequest> Items { get; set; } = new();
}

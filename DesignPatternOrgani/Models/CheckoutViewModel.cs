using System.ComponentModel.DataAnnotations;

namespace DesignPatternOrgani.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Adres en az 10 karakter olmalıdır.")]
    [Display(Name = "Teslimat Adresi")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [Display(Name = "Telefon")]
    public string PhoneNumber { get; set; } = string.Empty;

    public CartViewModel Cart { get; set; } = new();
}

public class OrderResultVm
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public string? OrderNumber { get; set; }
}

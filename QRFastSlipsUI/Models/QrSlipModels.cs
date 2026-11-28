using System.ComponentModel.DataAnnotations;

namespace QRFastSlipsUI.Models;

public class QrSlipInput
{
    [Required(ErrorMessage = "Malzeme kodu zorunludur.")]
    [StringLength(100, ErrorMessage = "Malzeme kodu en fazla 100 karakter olabilir.")]
    public string ItemCode { get; set; } = default!;

    [Required(ErrorMessage = "Fiş tarihi zorunludur.")]
    public DateTime SlipDate { get; set; }

    [Required(ErrorMessage = "Ambar kodu zorunludur.")]
    [StringLength(50, ErrorMessage = "Ambar kodu en fazla 50 karakter olabilir.")]
    public string Warehouse { get; set; } = default!;

    [Required(ErrorMessage = "Miktar zorunludur.")]
    [Range(0.0001, 999999999999.9999, ErrorMessage = "Miktar geçerli bir aralıkta olmalıdır.")]
    public decimal Quantity { get; set; }

    [StringLength(500, ErrorMessage = "QR verisi çok uzun.")]
    public string? RawQrPayload { get; set; }
}

public class FastProdSlipResult
{
    public bool Success { get; set; }
    public string? LogoSlipNo { get; set; }
    public string? RawResponse { get; set; }
    public string? ErrorMessage { get; set; }
}
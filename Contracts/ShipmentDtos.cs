using System.ComponentModel.DataAnnotations;
using ParcelTrackerApi.Domain;

namespace ParcelTrackerApi.Contracts;

/// <summary>
/// Дата-контракт (DTO) для реєстрації нового поштового відправлення.
/// </summary>
public class CreateShipmentRequest
{
    /// <summary>Населений пункт відправлення.</summary>
    /// <example>Житомир</example>
    [Required(ErrorMessage = "Поле SenderCity є обов'язковим.")]
    public string SenderCity { get; set; } = string.Empty;

    /// <summary>Населений пункт призначення.</summary>
    /// <example>Одеса</example>
    [Required(ErrorMessage = "Поле ReceiverCity є обов'язковим.")]
    public string ReceiverCity { get; set; } = string.Empty;

    /// <summary>Назва або опис вмісту посилки.</summary>
    /// <example>Електроніка та кабелі</example>
    [Required(ErrorMessage = "Опис вмісту є обов'язковим.")]
    public string ParcelTitle { get; set; } = string.Empty;

    /// <summary>Спосіб доставки: 0 — Branch, 1 — ExpressCourier, 2 — Locker.</summary>
    /// <example>1</example>
    public ShippingMethod Method { get; set; } = ShippingMethod.Branch;

    /// <summary>Вага посилки у кілограмах (від 0.1 до 500 кг).</summary>
    /// <example>3.2</example>
    [Range(0.1, 500, ErrorMessage = "Вага має бути в межах 0.1–500 кг.")]
    public double WeightKg { get; set; }

    /// <summary>Довжина посилки в сантиметрах.</summary>
    /// <example>40</example>
    public int LengthCm { get; set; }

    /// <summary>Ширина посилки в сантиметрах.</summary>
    /// <example>25</example>
    public int WidthCm { get; set; }

    /// <summary>Висота посилки в сантиметрах.</summary>
    /// <example>15</example>
    public int HeightCm { get; set; }

    /// <summary>Оголошена вартість посилки в гривнях.</summary>
    /// <example>1200</example>
    public decimal DeclaredSum { get; set; }

    /// <summary>Вартість послуги доставки в гривнях.</summary>
    /// <example>115</example>
    public decimal DeliveryFee { get; set; }
}

/// <summary>
/// Дата-контракт (DTO) для оновлення наявного відправлення.
/// </summary>
public class UpdateShipmentRequest : CreateShipmentRequest
{
}

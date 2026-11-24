namespace ParcelTrackerApi.Domain;

/// <summary>
/// Повна модель зареєстрованого поштового відправлення.
/// </summary>
public class ShipmentRecord
{
    /// <summary>Унікальний числовий ідентифікатор відправлення.</summary>
    public int Id { get; set; }

    /// <summary>Місто або населений пункт відправника.</summary>
    public string SenderCity { get; set; } = string.Empty;

    /// <summary>Місто або населений пункт одержувача.</summary>
    public string ReceiverCity { get; set; } = string.Empty;

    /// <summary>Короткий опис вмісту посилки.</summary>
    public string ParcelTitle { get; set; } = string.Empty;

    /// <summary>Обраний спосіб доставки (0 — відділення, 1 — кур'єр, 2 — поштомат).</summary>
    public ShippingMethod Method { get; set; }

    /// <summary>Фактична маса посилки у кілограмах.</summary>
    public double WeightKg { get; set; }

    /// <summary>Довжина пакування у сантиметрах.</summary>
    public int LengthCm { get; set; }

    /// <summary>Ширина пакування у сантиметрах.</summary>
    public int WidthCm { get; set; }

    /// <summary>Висота пакування у сантиметрах.</summary>
    public int HeightCm { get; set; }

    /// <summary>Оголошена цінність відправлення у гривнях.</summary>
    public decimal DeclaredSum { get; set; }

    /// <summary>Розрахована вартість доставки у гривнях.</summary>
    public decimal DeliveryFee { get; set; }

    /// <summary>Дата та час реєстрації відправлення (UTC).</summary>
    public DateTime RegisteredAt { get; set; }
}

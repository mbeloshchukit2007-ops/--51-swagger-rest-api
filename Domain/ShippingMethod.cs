namespace ParcelTrackerApi.Domain;

/// <summary>
/// Спосіб доставки поштового відправлення.
/// </summary>
public enum ShippingMethod
{
    /// <summary>Доставка до поштового відділення.</summary>
    Branch = 0,

    /// <summary>Адресна доставка кур'єром.</summary>
    ExpressCourier = 1,

    /// <summary>Доставка до поштомата.</summary>
    Locker = 2
}

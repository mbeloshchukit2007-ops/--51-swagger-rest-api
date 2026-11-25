using Microsoft.AspNetCore.Mvc;
using ParcelTrackerApi.Contracts;
using ParcelTrackerApi.Domain;

namespace ParcelTrackerApi.Controllers;

/// <summary>
/// Контролер для керування поштовими відправленнями через REST API.
/// </summary>
[ApiController]
[Route("api/shipments")]
[Produces("application/json")]
public class ShipmentsController : ControllerBase
{
    private static readonly List<ShipmentRecord> _records =
    [
        new ShipmentRecord
        {
            Id = 1,
            SenderCity = "Житомир",
            ReceiverCity = "Одеса",
            ParcelTitle = "Комп'ютерні комплектуючі",
            Method = ShippingMethod.ExpressCourier,
            WeightKg = 2.4,
            LengthCm = 35,
            WidthCm = 25,
            HeightCm = 12,
            DeclaredSum = 3200m,
            DeliveryFee = 135m,
            RegisteredAt = DateTime.UtcNow
        },
        new ShipmentRecord
        {
            Id = 2,
            SenderCity = "Вінниця",
            ReceiverCity = "Тернопіль",
            ParcelTitle = "Навчальна література",
            Method = ShippingMethod.Locker,
            WeightKg = 1.1,
            LengthCm = 28,
            WidthCm = 20,
            HeightCm = 8,
            DeclaredSum = 450m,
            DeliveryFee = 70m,
            RegisteredAt = DateTime.UtcNow
        }
    ];

    /// <summary>
    /// Отримати перелік усіх поштових відправлень.
    /// </summary>
    /// <remarks>
    /// Повертає повний список відправлень, зареєстрованих у системі на поточний момент.
    /// </remarks>
    /// <returns>Колекція об'єктів <see cref="ShipmentRecord"/>.</returns>
    /// <response code="200">Список відправлень успішно отримано.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ShipmentRecord>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<ShipmentRecord>> GetAll()
    {
        return Ok(_records);
    }

    /// <summary>
    /// Знайти одне відправлення за його ідентифікатором.
    /// </summary>
    /// <param name="id">Унікальний числовий ID відправлення.</param>
    /// <returns>Знайдений запис відправлення.</returns>
    /// <response code="200">Відправлення знайдено та повернуто.</response>
    /// <response code="404">Відправлення із зазначеним ID не існує.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ShipmentRecord), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ShipmentRecord> GetById(int id)
    {
        var item = _records.FirstOrDefault(s => s.Id == id);
        if (item is null)
        {
            return NotFound(new { error = $"Відправлення з ID={id} не знайдено." });
        }
        return Ok(item);
    }

    /// <summary>
    /// Зареєструвати нове поштове відправлення.
    /// </summary>
    /// <param name="request">Дані нового відправлення у форматі <see cref="CreateShipmentRequest"/>.</param>
    /// <returns>Створене відправлення з новим ID.</returns>
    /// <response code="201">Відправлення створено успішно.</response>
    /// <response code="400">Некоректні або неповні дані у тілі запиту.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ShipmentRecord), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ShipmentRecord> Create([FromBody] CreateShipmentRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        int nextId = _records.Count > 0 ? _records.Max(s => s.Id) + 1 : 1;
        var record = new ShipmentRecord
        {
            Id = nextId,
            SenderCity = request.SenderCity,
            ReceiverCity = request.ReceiverCity,
            ParcelTitle = request.ParcelTitle,
            Method = request.Method,
            WeightKg = request.WeightKg,
            LengthCm = request.LengthCm,
            WidthCm = request.WidthCm,
            HeightCm = request.HeightCm,
            DeclaredSum = request.DeclaredSum,
            DeliveryFee = request.DeliveryFee,
            RegisteredAt = DateTime.UtcNow
        };

        _records.Add(record);
        return CreatedAtAction(nameof(GetById), new { id = record.Id }, record);
    }

    /// <summary>
    /// Оновити параметри існуючого відправлення.
    /// </summary>
    /// <param name="id">Ідентифікатор відправлення для оновлення.</param>
    /// <param name="request">Нові значення полів відправлення.</param>
    /// <returns>Оновлений об'єкт відправлення.</returns>
    /// <response code="200">Запис успішно оновлено.</response>
    /// <response code="400">Помилка валідації вхідних полів.</response>
    /// <response code="404">Відправлення з таким ID не знайдено.</response>
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ShipmentRecord), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ShipmentRecord> Update(int id, [FromBody] UpdateShipmentRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existing = _records.FirstOrDefault(s => s.Id == id);
        if (existing is null)
        {
            return NotFound(new { error = $"Відправлення з ID={id} не знайдено." });
        }

        existing.SenderCity = request.SenderCity;
        existing.ReceiverCity = request.ReceiverCity;
        existing.ParcelTitle = request.ParcelTitle;
        existing.Method = request.Method;
        existing.WeightKg = request.WeightKg;
        existing.LengthCm = request.LengthCm;
        existing.WidthCm = request.WidthCm;
        existing.HeightCm = request.HeightCm;
        existing.DeclaredSum = request.DeclaredSum;
        existing.DeliveryFee = request.DeliveryFee;

        return Ok(existing);
    }

    /// <summary>
    /// Видалити поштове відправлення із системи.
    /// </summary>
    /// <param name="id">Ідентифікатор відправлення, яке потрібно видалити.</param>
    /// <response code="204">Відправлення успішно видалено.</response>
    /// <response code="404">Відправлення з таким ID не знайдено.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        var existing = _records.FirstOrDefault(s => s.Id == id);
        if (existing is null)
        {
            return NotFound(new { error = $"Відправлення з ID={id} не знайдено." });
        }

        _records.Remove(existing);
        return NoContent();
    }
}

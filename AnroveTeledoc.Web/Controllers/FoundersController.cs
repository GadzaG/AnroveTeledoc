using AnroveTeledoc.Application.Abstractions;
using AnroveTeledoc.Application.Features;
using AnroveTeledoc.Application.Features.Founders;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.Web.EndpointResults;
using Microsoft.AspNetCore.Mvc;

namespace AnroveTeledoc.Web.Controllers;

/// <summary>
/// API для работы с учредителями.
/// </summary>
[ApiController]
[Route("[controller]")]
public class FoundersController : ControllerBase
{
    /// <summary>
    /// Получить список учредителей с пагинацией, фильтрацией и сортировкой.
    /// </summary>
    /// <param name="request">Параметры пагинации, фильтрации и сортировки.</param>
    /// <param name="handler">Обработчик получения списка учредителей.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Страница учредителей.</returns>
    [HttpGet]
    public async Task<EndpointResult<PagedResult<ShortFounderDto>>> GetFounders(
        [FromQuery] GetFoundersQuery request,
        [FromServices] GetFoundersHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(request, ct);
    }

    /// <summary>
    /// Получить учредителя по идентификатору.
    /// </summary>
    /// <param name="founderId">Идентификатор учредителя.</param>
    /// <param name="handler">Обработчик получения учредителя.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Данные учредителя.</returns>
    [HttpGet("{founderId:guid}")]
    public async Task<EndpointResult<FounderDto>> GetFounderById(
        [FromRoute] Guid founderId,
        [FromServices] GetFounderByIdHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(new GetFounderByIdQuery(founderId), ct);
    }

    /// <summary>
    /// Создать учредителя.
    /// </summary>
    /// <param name="request">Данные нового учредителя.</param>
    /// <param name="handler">Обработчик создания учредителя.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Идентификатор созданного учредителя.</returns>
    [HttpPost]
    public async Task<EndpointResult<Guid>> CreateFounder(
        [FromBody] CreateFounderCommand request,
        [FromServices] CreateFounderHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(request, ct);
    }

    /// <summary>
    /// Обновить учредителя.
    /// </summary>
    /// <param name="request">Новые данные учредителя.</param>
    /// <param name="handler">Обработчик обновления учредителя.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Результат обновления учредителя.</returns>
    [HttpPut]
    public async Task<EndpointResult> UpdateFounder(
        [FromBody] UpdateFounderCommand request,
        [FromServices] UpdateFounderHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(request, ct);
    }

    /// <summary>
    /// Удалить учредителя.
    /// </summary>
    /// <param name="founderId">Идентификатор учредителя.</param>
    /// <param name="handler">Обработчик удаления учредителя.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Результат удаления учредителя.</returns>
    [HttpDelete("{founderId:guid}")]
    public async Task<EndpointResult> DeleteFounder(
        [FromRoute] Guid founderId,
        [FromServices] DeleteFounderHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(new DeleteFounderCommand(founderId), ct);
    }
}

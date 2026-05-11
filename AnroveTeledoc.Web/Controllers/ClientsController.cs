using AnroveTeledoc.Application.Abstractions;
using AnroveTeledoc.Application.Features.Clients;
using AnroveTeledoc.Contracts;
using AnroveTeledoc.Web.EndpointResults;
using Microsoft.AspNetCore.Mvc;

namespace AnroveTeledoc.Web.Controllers;

/// <summary>
/// API для работы с клиентами и их учредителями.
/// </summary>
[ApiController]
[Route("[controller]")]
public class ClientsController : ControllerBase
{
    /// <summary>
    /// Получить список клиентов с пагинацией, фильтрацией и сортировкой.
    /// </summary>
    /// <param name="request">Параметры пагинации, фильтрации и сортировки.</param>
    /// <param name="handler">Обработчик получения списка клиентов.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Страница клиентов.</returns>
    [HttpGet]
    public async Task<EndpointResult<PagedResult<ShortClientDto>>> GetClients(
        [FromQuery] GetClientsQuery request,
        [FromServices] GetClientsHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(request, ct);
    }

    /// <summary>
    /// Получить клиента по идентификатору.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="handler">Обработчик получения клиента.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Данные клиента.</returns>
    [HttpGet("{clientId:guid}")]
    public async Task<EndpointResult<ClientDto>> GetClientById(
        [FromRoute] Guid clientId,
        [FromServices] GetClientByIdHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(new GetClientByIdQuery(clientId), ct);
    }

    /// <summary>
    /// Создать клиента.
    /// </summary>
    /// <param name="request">Данные нового клиента.</param>
    /// <param name="handler">Обработчик создания клиента.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Идентификатор созданного клиента.</returns>
    [HttpPost]
    public async Task<EndpointResult<Guid>> CreateClient(
        [FromBody] CreateClientCommand request,
        [FromServices] CreateClientHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(request, ct);
    }

    /// <summary>
    /// Обновить клиента.
    /// </summary>
    /// <param name="request">Новые данные клиента.</param>
    /// <param name="handler">Обработчик обновления клиента.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Результат обновления клиента.</returns>
    [HttpPut]
    public async Task<EndpointResult> UpdateClient(
        [FromBody] UpdateClientCommand request,
        [FromServices] UpdateClientHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(request, ct);
    }

    /// <summary>
    /// Удалить клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="handler">Обработчик удаления клиента.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Результат удаления клиента.</returns>
    [HttpDelete("{clientId:guid}")]
    public async Task<EndpointResult> DeleteClient(
        [FromRoute] Guid clientId,
        [FromServices] DeleteClientHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(new DeleteClientCommand(clientId), ct);
    }

    /// <summary>
    /// Добавить учредителя к клиенту.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="founderId">Идентификатор учредителя.</param>
    /// <param name="handler">Обработчик добавления учредителя к клиенту.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Результат добавления учредителя.</returns>
    [HttpPost("{clientId:guid}/founders/{founderId:guid}")]
    public async Task<EndpointResult> AddFounderToClient(
        [FromRoute] Guid clientId,
        [FromRoute] Guid founderId,
        [FromServices] AddFounderToClientHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(new AddFounderToClientCommand(clientId, founderId), ct);
    }

    /// <summary>
    /// Удалить учредителя у клиента.
    /// </summary>
    /// <param name="clientId">Идентификатор клиента.</param>
    /// <param name="founderId">Идентификатор учредителя.</param>
    /// <param name="handler">Обработчик удаления учредителя у клиента.</param>
    /// <param name="ct">Токен отмены операции.</param>
    /// <returns>Результат удаления связи клиента и учредителя.</returns>
    [HttpDelete("{clientId:guid}/founders/{founderId:guid}")]
    public async Task<EndpointResult> RemoveFounderFromClient(
        [FromRoute] Guid clientId,
        [FromRoute] Guid founderId,
        [FromServices] RemoveFounderFromClientHandler handler,
        CancellationToken ct = default)
    {
        return await handler.Handle(new RemoveFounderFromClientCommand(clientId, founderId), ct);
    }
}

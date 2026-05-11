namespace AnroveTeledoc.Domain.Shared.Errors;

public static class ClientsErrors
{
    public static Error NotFound(Guid id)
    {
        return Error.NotFound("client.not.found", $"Клиент по Id '{id}' не найден", "clientId");
    }

    public static Error TitleAlreadyExists()
    {
        return Error.Conflict("client.title.already.exists", "Клиент с таким наименованием уже существует", "title");
    }

    public static Error InnAlreadyExists()
    {
        return Error.Conflict("client.inn.already.exists", "Клиент с таким ИНН уже существует", "inn");
    }

    public static Error IndividualClientCannotHaveFounders()
    {
        return Error.Conflict("client.founders.not.allowed", "У ИП не может быть учредителей", "clientType");
    }

    public static Error CannotChangeTypeToIndividualWhileHasFounders()
    {
        return Error.Conflict(
            "client.has.founders",
            "Нельзя изменить тип клиента на ИП, пока у клиента есть учредители",
            "type");
    }

    public static Error FounderAlreadyAdded()
    {
        return Error.Conflict("client.founder.already.added", "Учредитель уже добавлен к клиенту", "founderId");
    }

    public static Error FounderRelationNotFound(Guid clientId, Guid founderId)
    {
        return Error.NotFound(
            "client.founder.not.found",
            $"Связь клиента '{clientId}' и учредителя '{founderId}' не найдена");
    }
}

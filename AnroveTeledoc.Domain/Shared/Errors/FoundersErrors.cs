namespace AnroveTeledoc.Domain.Shared.Errors;

public static class FoundersErrors
{
    public static Error NotFound(Guid id)
    {
        return Error.NotFound("founder.not.found", $"Учредитель по Id '{id}' не найден", "founderId");
    }

    public static Error InnAlreadyExists()
    {
        return Error.Conflict("founder.inn.already.exists", "Учредитель с таким ИНН уже существует", "inn");
    }
}

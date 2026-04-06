using SchoolManager.Domain.Models;
using System.Data.Common;

namespace SchoolManager.Infrastructure.Data.Mappers;

/// <summary>
/// Выполняет маппинг сущности School в запись БД и обратно.
/// </summary>
public class SchoolMapper : IEntityMapper<School>
{
    public string TableName => "Schools";
    public string SelectColumns => "Id, Name, Address";
    public string InsertSql => "INSERT INTO Schools (Name, Address) VALUES (@name, @address); SELECT last_insert_rowid();";
    public string UpdateSql => "UPDATE Schools SET Name = @name, Address = @address WHERE Id = @id;";

    public School Map(DbDataReader reader)
    {
        return new School
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Address = reader.GetString(reader.GetOrdinal("Address"))
        };
    }

    public void AddInsertParameters(DbCommand command, School entity)
    {
        AddParameter(command, "@name", entity.Name);
        AddParameter(command, "@address", entity.Address);
    }

    public void AddUpdateParameters(DbCommand command, School entity)
    {
        AddParameter(command, "@id", entity.Id);
        AddParameter(command, "@name", entity.Name);
        AddParameter(command, "@address", entity.Address);
    }

    private static void AddParameter(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}


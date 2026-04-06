using SchoolManager.Domain.Models;
using System.Data;
using System.Data.Common;

namespace SchoolManager.Infrastructure.Data.Mappers;

/// <summary>
/// Выполняет маппинг сущности SchoolClass в запись БД и обратно.
/// </summary>
public class SchoolClassMapper : IEntityMapper<Class>
{
    public string TableName => "Classes";
    public string SelectColumns => "Id, SchoolId, Name";
    public string InsertSql => "INSERT INTO Classes (SchoolId, Name) VALUES (@schoolId, @name); SELECT last_insert_rowid();";
    public string UpdateSql => "UPDATE Classes SET SchoolId = @schoolId, Name = @name WHERE Id = @id;";

    public Class Map(DbDataReader reader)
    {
        return new Class
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            SchoolId = reader.GetInt32(reader.GetOrdinal("SchoolId")),
            Name = reader.GetString(reader.GetOrdinal("Name"))
        };
    }

    public void AddInsertParameters(DbCommand command, Class entity)
    {
        AddParameter(command, "@schoolId", entity.SchoolId);
        AddParameter(command, "@name", entity.Name);
    }

    public void AddUpdateParameters(DbCommand command, Class entity)
    {
        AddParameter(command, "@id", entity.Id);
        AddParameter(command, "@schoolId", entity.SchoolId);
        AddParameter(command, "@name", entity.Name);
    }

    private static void AddParameter(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}


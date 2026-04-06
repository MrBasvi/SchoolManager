using SchoolManager.Domain.Models;
using System.Data.Common;
using System.Globalization;

namespace SchoolManager.Infrastructure.Data.Mappers;

/// <summary>
/// Выполняет маппинг сущности Student в запись БД и обратно.
/// </summary>
public class StudentMapper : IEntityMapper<Student>
{
    public string TableName => "Students";
    public string SelectColumns => "Id, ClassId, FirstName, LastName, BirthDate";
    public string InsertSql => "INSERT INTO Students (ClassId, FirstName, LastName, BirthDate) VALUES (@classId, @firstName, @lastName, @birthDate); SELECT last_insert_rowid();";
    public string UpdateSql => "UPDATE Students SET ClassId = @classId, FirstName = @firstName, LastName = @lastName, BirthDate = @birthDate WHERE Id = @id;";

    public Student Map(DbDataReader reader)
    {
        var birthDateRaw = reader.GetString(reader.GetOrdinal("BirthDate"));

        return new Student
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            ClassId = reader.GetInt32(reader.GetOrdinal("ClassId")),
            FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
            LastName = reader.GetString(reader.GetOrdinal("LastName")),
            BirthDate = DateOnly.ParseExact(birthDateRaw, "yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
    }

    public void AddInsertParameters(DbCommand command, Student entity)
    {
        AddParameter(command, "@classId", entity.ClassId);
        AddParameter(command, "@firstName", entity.FirstName);
        AddParameter(command, "@lastName", entity.LastName);
        AddParameter(command, "@birthDate", entity.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    public void AddUpdateParameters(DbCommand command, Student entity)
    {
        AddParameter(command, "@id", entity.Id);
        AddParameter(command, "@classId", entity.ClassId);
        AddParameter(command, "@firstName", entity.FirstName);
        AddParameter(command, "@lastName", entity.LastName);
        AddParameter(command, "@birthDate", entity.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    }

    private static void AddParameter(DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}


namespace TemporalWarehouse.Application.Common.Exceptions;

/// <summary>
/// Exception thrown when attempting to create or update a record with a duplicate unique key value.
/// </summary>
public class DuplicateKeyException : Exception
{
    public string? ConstraintName { get; }
    public string? TableName { get; }

    public DuplicateKeyException(string message, string? constraintName = null, string? tableName = null)
        : base(message)
    {
        ConstraintName = constraintName;
        TableName = tableName;
    }
}


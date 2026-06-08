namespace Microsoft.Office.Audit.Schema;

public class EnumStringValidationException : SchemaViolationException
{
	public AuditLogRecordType RecordType { get; set; }

	public string Name { get; private set; }

	public string Value { get; private set; }

	public EnumStringValidationException(AuditLogRecordType recordType, string propName, string value)
	{
		RecordType = recordType;
		Name = propName;
		Value = value;
	}
}

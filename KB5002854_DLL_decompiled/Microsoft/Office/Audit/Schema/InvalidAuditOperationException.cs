namespace Microsoft.Office.Audit.Schema;

public class InvalidAuditOperationException : SchemaViolationException
{
	public AuditLogRecordType RecordType { get; set; }

	public string Value { get; private set; }

	public InvalidAuditOperationException(AuditLogRecordType recordType, string value)
	{
		RecordType = recordType;
		Value = value;
	}
}

namespace Microsoft.Office.Audit.Schema;

public interface IRecordSerializer
{
	BaseAuditRecord Read(string json, AuditLogRecordType recordType);

	string Write(BaseAuditRecord record);
}

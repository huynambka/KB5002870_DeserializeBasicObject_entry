using System;

namespace Microsoft.Office.Audit.Schema;

public interface IRecordTypeResolver
{
	Type GetAuditRecordType(AuditLogRecordType recordType);
}

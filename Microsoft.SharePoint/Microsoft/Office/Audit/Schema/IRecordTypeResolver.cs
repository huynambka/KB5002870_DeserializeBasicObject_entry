using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x0200028E RID: 654
	public interface IRecordTypeResolver
	{
		// Token: 0x06002096 RID: 8342
		Type GetAuditRecordType(AuditLogRecordType recordType);
	}
}

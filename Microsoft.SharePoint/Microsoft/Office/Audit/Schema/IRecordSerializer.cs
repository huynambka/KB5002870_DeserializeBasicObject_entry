using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000292 RID: 658
	public interface IRecordSerializer
	{
		// Token: 0x0600209B RID: 8347
		BaseAuditRecord Read(string json, AuditLogRecordType recordType);

		// Token: 0x0600209C RID: 8348
		string Write(BaseAuditRecord record);
	}
}

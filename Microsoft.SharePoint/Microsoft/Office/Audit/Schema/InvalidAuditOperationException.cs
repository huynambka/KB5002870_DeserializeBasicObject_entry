using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x0200028C RID: 652
	public class InvalidAuditOperationException : SchemaViolationException
	{
		// Token: 0x0600208A RID: 8330 RVA: 0x001D6A1B File Offset: 0x001D4C1B
		public InvalidAuditOperationException(AuditLogRecordType recordType, string value)
		{
			this.RecordType = recordType;
			this.Value = value;
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x0600208B RID: 8331 RVA: 0x001D6A31 File Offset: 0x001D4C31
		// (set) Token: 0x0600208C RID: 8332 RVA: 0x001D6A39 File Offset: 0x001D4C39
		public AuditLogRecordType RecordType { get; set; }

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x0600208D RID: 8333 RVA: 0x001D6A42 File Offset: 0x001D4C42
		// (set) Token: 0x0600208E RID: 8334 RVA: 0x001D6A4A File Offset: 0x001D4C4A
		public string Value { get; private set; }
	}
}

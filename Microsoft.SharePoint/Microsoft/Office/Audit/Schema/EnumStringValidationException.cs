using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000289 RID: 649
	public class EnumStringValidationException : SchemaViolationException
	{
		// Token: 0x0600205D RID: 8285 RVA: 0x001D6993 File Offset: 0x001D4B93
		public EnumStringValidationException(AuditLogRecordType recordType, string propName, string value)
		{
			this.RecordType = recordType;
			this.Name = propName;
			this.Value = value;
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x0600205E RID: 8286 RVA: 0x001D69B0 File Offset: 0x001D4BB0
		// (set) Token: 0x0600205F RID: 8287 RVA: 0x001D69B8 File Offset: 0x001D4BB8
		public AuditLogRecordType RecordType { get; set; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002060 RID: 8288 RVA: 0x001D69C1 File Offset: 0x001D4BC1
		// (set) Token: 0x06002061 RID: 8289 RVA: 0x001D69C9 File Offset: 0x001D4BC9
		public string Name { get; private set; }

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06002062 RID: 8290 RVA: 0x001D69D2 File Offset: 0x001D4BD2
		// (set) Token: 0x06002063 RID: 8291 RVA: 0x001D69DA File Offset: 0x001D4BDA
		public string Value { get; private set; }
	}
}

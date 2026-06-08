using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x0200028D RID: 653
	public class InvalidEnumValueException : SchemaViolationException
	{
		// Token: 0x0600208F RID: 8335 RVA: 0x001D6A53 File Offset: 0x001D4C53
		public InvalidEnumValueException(string declaringTypeName, string propertyName, object value)
		{
			this.DeclaringTypeName = declaringTypeName;
			this.Value = value;
			this.PropertyName = propertyName;
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x001D6A70 File Offset: 0x001D4C70
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x001D6A78 File Offset: 0x001D4C78
		public string DeclaringTypeName { get; private set; }

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x001D6A81 File Offset: 0x001D4C81
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x001D6A89 File Offset: 0x001D4C89
		public string PropertyName { get; private set; }

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x001D6A92 File Offset: 0x001D4C92
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x001D6A9A File Offset: 0x001D4C9A
		public object Value { get; private set; }
	}
}

using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x0200028A RID: 650
	public class ExpectedValueException : SchemaViolationException
	{
		// Token: 0x06002064 RID: 8292 RVA: 0x001D69E3 File Offset: 0x001D4BE3
		public ExpectedValueException(string declaringTypeName, string propertyName)
		{
			this.DeclaringTypeName = declaringTypeName;
			this.PropertyName = propertyName;
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x001D69F9 File Offset: 0x001D4BF9
		// (set) Token: 0x06002066 RID: 8294 RVA: 0x001D6A01 File Offset: 0x001D4C01
		public string DeclaringTypeName { get; private set; }

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x001D6A0A File Offset: 0x001D4C0A
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x001D6A12 File Offset: 0x001D4C12
		public string PropertyName { get; private set; }
	}
}

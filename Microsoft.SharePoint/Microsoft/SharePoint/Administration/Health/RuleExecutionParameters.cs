using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000ADD RID: 2781
	[Guid("DEFA34BB-57A0-4af7-A08B-278A5DDABE27")]
	internal sealed class RuleExecutionParameters : SPAutoSerializingObject
	{
		// Token: 0x17002206 RID: 8710
		// (get) Token: 0x06007557 RID: 30039 RVA: 0x00360255 File Offset: 0x0035E455
		// (set) Token: 0x06007558 RID: 30040 RVA: 0x0036025D File Offset: 0x0035E45D
		public SPService Service { get; set; }

		// Token: 0x040043BA RID: 17338
		[Persisted]
		public string ClassName;

		// Token: 0x040043BB RID: 17339
		[Persisted]
		public bool RepairErrorsAutomatically;

		// Token: 0x040043BC RID: 17340
		[Persisted]
		public string RuleListItemUrl;
	}
}

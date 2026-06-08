using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E5 RID: 5861
	[ClientCallableType(Name = "UserCustomActionEntityData", ServerTypeId = "{e05a84c0-6fc5-4ae7-be02-f5ac421a5bf6}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
	internal class SPUserCustomActionEntityData
	{
		// Token: 0x17004903 RID: 18691
		// (get) Token: 0x0600EEA2 RID: 61090 RVA: 0x005D88A2 File Offset: 0x005D6AA2
		// (set) Token: 0x0600EEA3 RID: 61091 RVA: 0x005D88AA File Offset: 0x005D6AAA
		[ClientCallable]
		public string Name { get; set; }

		// Token: 0x17004904 RID: 18692
		// (get) Token: 0x0600EEA4 RID: 61092 RVA: 0x005D88B3 File Offset: 0x005D6AB3
		// (set) Token: 0x0600EEA5 RID: 61093 RVA: 0x005D88BB File Offset: 0x005D6ABB
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x17004905 RID: 18693
		// (get) Token: 0x0600EEA6 RID: 61094 RVA: 0x005D88C4 File Offset: 0x005D6AC4
		// (set) Token: 0x0600EEA7 RID: 61095 RVA: 0x005D88CC File Offset: 0x005D6ACC
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17004906 RID: 18694
		// (get) Token: 0x0600EEA8 RID: 61096 RVA: 0x005D88D5 File Offset: 0x005D6AD5
		// (set) Token: 0x0600EEA9 RID: 61097 RVA: 0x005D88DD File Offset: 0x005D6ADD
		[ClientCallable]
		public string Location { get; set; }

		// Token: 0x17004907 RID: 18695
		// (get) Token: 0x0600EEAA RID: 61098 RVA: 0x005D88E6 File Offset: 0x005D6AE6
		// (set) Token: 0x0600EEAB RID: 61099 RVA: 0x005D88EE File Offset: 0x005D6AEE
		[ClientCallable]
		public string Url { get; set; }
	}
}

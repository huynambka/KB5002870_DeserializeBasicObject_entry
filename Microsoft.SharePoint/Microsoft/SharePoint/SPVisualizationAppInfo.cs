using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F7 RID: 5879
	[ClientCallableType(ServerTypeId = "47684720-7A91-4DB0-828A-50F42E8678BB", ValueObject = true, IsBeta = true, Name = "VisualizationAppInfo")]
	internal class SPVisualizationAppInfo
	{
		// Token: 0x1700499C RID: 18844
		// (get) Token: 0x0600F033 RID: 61491 RVA: 0x005E2123 File Offset: 0x005E0323
		// (set) Token: 0x0600F034 RID: 61492 RVA: 0x005E212B File Offset: 0x005E032B
		[ClientCallable]
		public Guid Id { get; set; }

		// Token: 0x1700499D RID: 18845
		// (get) Token: 0x0600F035 RID: 61493 RVA: 0x005E2134 File Offset: 0x005E0334
		// (set) Token: 0x0600F036 RID: 61494 RVA: 0x005E213C File Offset: 0x005E033C
		[ClientCallable]
		public Uri RuntimeUri { get; set; }

		// Token: 0x1700499E RID: 18846
		// (get) Token: 0x0600F037 RID: 61495 RVA: 0x005E2145 File Offset: 0x005E0345
		// (set) Token: 0x0600F038 RID: 61496 RVA: 0x005E214D File Offset: 0x005E034D
		[ClientCallable]
		public Uri DesignUri { get; set; }
	}
}

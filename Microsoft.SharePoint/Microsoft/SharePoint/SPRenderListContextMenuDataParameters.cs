using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E7 RID: 5351
	[ClientCallableType(ServerTypeId = "775A72C4-6D8F-457F-AD76-D2779CA29921", ValueObject = true, Name = "RenderListContextMenuDataParameters")]
	internal class SPRenderListContextMenuDataParameters
	{
		// Token: 0x17004254 RID: 16980
		// (get) Token: 0x0600D859 RID: 55385 RVA: 0x00552545 File Offset: 0x00550745
		// (set) Token: 0x0600D85A RID: 55386 RVA: 0x0055254D File Offset: 0x0055074D
		[ClientCallable]
		public string Field { get; set; }

		// Token: 0x17004255 RID: 16981
		// (get) Token: 0x0600D85B RID: 55387 RVA: 0x00552556 File Offset: 0x00550756
		// (set) Token: 0x0600D85C RID: 55388 RVA: 0x0055255E File Offset: 0x0055075E
		[ClientCallable]
		public string ItemId { get; set; }

		// Token: 0x17004256 RID: 16982
		// (get) Token: 0x0600D85D RID: 55389 RVA: 0x00552567 File Offset: 0x00550767
		// (set) Token: 0x0600D85E RID: 55390 RVA: 0x0055256F File Offset: 0x0055076F
		[ClientCallable]
		public string CascDelWarnMessage { get; set; }

		// Token: 0x17004257 RID: 16983
		// (get) Token: 0x0600D85F RID: 55391 RVA: 0x00552578 File Offset: 0x00550778
		// (set) Token: 0x0600D860 RID: 55392 RVA: 0x00552580 File Offset: 0x00550780
		[ClientCallable]
		public string View { get; set; }

		// Token: 0x17004258 RID: 16984
		// (get) Token: 0x0600D861 RID: 55393 RVA: 0x00552589 File Offset: 0x00550789
		// (set) Token: 0x0600D862 RID: 55394 RVA: 0x00552591 File Offset: 0x00550791
		[ClientCallable]
		public string ViewCount { get; set; }

		// Token: 0x17004259 RID: 16985
		// (get) Token: 0x0600D863 RID: 55395 RVA: 0x0055259A File Offset: 0x0055079A
		// (set) Token: 0x0600D864 RID: 55396 RVA: 0x005525A2 File Offset: 0x005507A2
		[ClientCallable]
		public string IsXslView { get; set; }

		// Token: 0x1700425A RID: 16986
		// (get) Token: 0x0600D865 RID: 55397 RVA: 0x005525AB File Offset: 0x005507AB
		// (set) Token: 0x0600D866 RID: 55398 RVA: 0x005525B3 File Offset: 0x005507B3
		[ClientCallable]
		public string IsCSR { get; set; }

		// Token: 0x1700425B RID: 16987
		// (get) Token: 0x0600D867 RID: 55399 RVA: 0x005525BC File Offset: 0x005507BC
		// (set) Token: 0x0600D868 RID: 55400 RVA: 0x005525C4 File Offset: 0x005507C4
		[ClientCallable]
		public string CustomAction { get; set; }

		// Token: 0x1700425C RID: 16988
		// (get) Token: 0x0600D869 RID: 55401 RVA: 0x005525CD File Offset: 0x005507CD
		// (set) Token: 0x0600D86A RID: 55402 RVA: 0x005525D5 File Offset: 0x005507D5
		[ClientCallable]
		public string ID { get; set; }

		// Token: 0x1700425D RID: 16989
		// (get) Token: 0x0600D86B RID: 55403 RVA: 0x005525DE File Offset: 0x005507DE
		// (set) Token: 0x0600D86C RID: 55404 RVA: 0x005525E6 File Offset: 0x005507E6
		[ClientCallable]
		public string RootFolder { get; set; }

		// Token: 0x1700425E RID: 16990
		// (get) Token: 0x0600D86D RID: 55405 RVA: 0x005525EF File Offset: 0x005507EF
		// (set) Token: 0x0600D86E RID: 55406 RVA: 0x005525F7 File Offset: 0x005507F7
		[ClientCallable]
		[PoundPercentUnsafe(ID = "e54939fa-82f6-419b-aff6-2bae9e4fb1e1", AlternateNotImplemented = true)]
		public string ListViewPageUrl { get; set; }

		// Token: 0x1700425F RID: 16991
		// (get) Token: 0x0600D86F RID: 55407 RVA: 0x00552600 File Offset: 0x00550800
		// (set) Token: 0x0600D870 RID: 55408 RVA: 0x00552608 File Offset: 0x00550808
		[ClientCallable]
		public string OverrideScope { get; set; }

		// Token: 0x17004260 RID: 16992
		// (get) Token: 0x0600D871 RID: 55409 RVA: 0x00552611 File Offset: 0x00550811
		// (set) Token: 0x0600D872 RID: 55410 RVA: 0x00552619 File Offset: 0x00550819
		[ClientCallable]
		public string InplaceSearchQuery { get; set; }

		// Token: 0x17004261 RID: 16993
		// (get) Token: 0x0600D873 RID: 55411 RVA: 0x00552622 File Offset: 0x00550822
		// (set) Token: 0x0600D874 RID: 55412 RVA: 0x0055262A File Offset: 0x0055082A
		[ClientCallable]
		public string InplaceFullListSearch { get; set; }
	}
}

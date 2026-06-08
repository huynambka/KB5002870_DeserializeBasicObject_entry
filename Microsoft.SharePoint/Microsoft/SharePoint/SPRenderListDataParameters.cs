using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E5 RID: 5349
	[ClientCallableType(ServerTypeId = "ae2d69b3-12fa-4ecb-ba76-bba24d51e83d", ValueObject = true, Name = "RenderListDataParameters")]
	public class SPRenderListDataParameters
	{
		// Token: 0x17004241 RID: 16961
		// (get) Token: 0x0600D831 RID: 55345 RVA: 0x005523F2 File Offset: 0x005505F2
		// (set) Token: 0x0600D832 RID: 55346 RVA: 0x005523FA File Offset: 0x005505FA
		[ClientCallable]
		public string ViewXml { get; set; }

		// Token: 0x17004242 RID: 16962
		// (get) Token: 0x0600D833 RID: 55347 RVA: 0x00552403 File Offset: 0x00550603
		// (set) Token: 0x0600D834 RID: 55348 RVA: 0x0055240B File Offset: 0x0055060B
		[ClientCallable]
		public string OverrideViewXml { get; set; }

		// Token: 0x17004243 RID: 16963
		// (get) Token: 0x0600D835 RID: 55349 RVA: 0x00552414 File Offset: 0x00550614
		// (set) Token: 0x0600D836 RID: 55350 RVA: 0x0055241C File Offset: 0x0055061C
		[ClientCallable]
		public string Paging { get; set; }

		// Token: 0x17004244 RID: 16964
		// (get) Token: 0x0600D837 RID: 55351 RVA: 0x00552425 File Offset: 0x00550625
		// (set) Token: 0x0600D838 RID: 55352 RVA: 0x0055242D File Offset: 0x0055062D
		[PoundPercentUnsafe(ID = "dd35d500-1a40-4663-97c2-82a578776bb9", AlternateNotImplemented = true)]
		[ClientCallable]
		public string FolderServerRelativeUrl { get; set; }

		// Token: 0x17004245 RID: 16965
		// (get) Token: 0x0600D839 RID: 55353 RVA: 0x00552436 File Offset: 0x00550636
		// (set) Token: 0x0600D83A RID: 55354 RVA: 0x0055243E File Offset: 0x0055063E
		[ClientCallable]
		public SPRenderListDataOptions RenderOptions { get; set; }

		// Token: 0x17004246 RID: 16966
		// (get) Token: 0x0600D83B RID: 55355 RVA: 0x00552447 File Offset: 0x00550647
		// (set) Token: 0x0600D83C RID: 55356 RVA: 0x0055244F File Offset: 0x0055064F
		[ClientCallable]
		public bool DatesInUtc { get; set; }

		// Token: 0x17004247 RID: 16967
		// (get) Token: 0x0600D83D RID: 55357 RVA: 0x00552458 File Offset: 0x00550658
		// (set) Token: 0x0600D83E RID: 55358 RVA: 0x00552460 File Offset: 0x00550660
		[ClientCallable]
		public bool FirstGroupOnly { get; set; }

		// Token: 0x17004248 RID: 16968
		// (get) Token: 0x0600D83F RID: 55359 RVA: 0x00552469 File Offset: 0x00550669
		// (set) Token: 0x0600D840 RID: 55360 RVA: 0x00552471 File Offset: 0x00550671
		[ClientCallable(IsBeta = true)]
		public bool ExpandGroups { get; set; }

		// Token: 0x17004249 RID: 16969
		// (get) Token: 0x0600D841 RID: 55361 RVA: 0x0055247A File Offset: 0x0055067A
		// (set) Token: 0x0600D842 RID: 55362 RVA: 0x00552482 File Offset: 0x00550682
		[ClientCallable(IsBeta = true)]
		public bool ReplaceGroup { get; set; }

		// Token: 0x1700424A RID: 16970
		// (get) Token: 0x0600D843 RID: 55363 RVA: 0x0055248B File Offset: 0x0055068B
		// (set) Token: 0x0600D844 RID: 55364 RVA: 0x00552493 File Offset: 0x00550693
		[ClientCallable]
		public bool AllowMultipleValueFilterForTaxonomyFields { get; set; }

		// Token: 0x1700424B RID: 16971
		// (get) Token: 0x0600D845 RID: 55365 RVA: 0x0055249C File Offset: 0x0055069C
		// (set) Token: 0x0600D846 RID: 55366 RVA: 0x005524A4 File Offset: 0x005506A4
		[ClientCallable(IsBeta = true)]
		public string ImageFieldsToTryRewriteToCdnUrls { get; set; }

		// Token: 0x1700424C RID: 16972
		// (get) Token: 0x0600D847 RID: 55367 RVA: 0x005524AD File Offset: 0x005506AD
		// (set) Token: 0x0600D848 RID: 55368 RVA: 0x005524B5 File Offset: 0x005506B5
		[ClientCallable(IsBeta = true)]
		public bool AddRequiredFields { get; set; }

		// Token: 0x1700424D RID: 16973
		// (get) Token: 0x0600D849 RID: 55369 RVA: 0x005524BE File Offset: 0x005506BE
		// (set) Token: 0x0600D84A RID: 55370 RVA: 0x005524C6 File Offset: 0x005506C6
		internal bool DeferredRender { get; set; }

		// Token: 0x1700424E RID: 16974
		// (get) Token: 0x0600D84B RID: 55371 RVA: 0x005524CF File Offset: 0x005506CF
		// (set) Token: 0x0600D84C RID: 55372 RVA: 0x005524D7 File Offset: 0x005506D7
		[ClientCallable(IsBeta = true)]
		public bool ShowStubFiles { get; set; }
	}
}

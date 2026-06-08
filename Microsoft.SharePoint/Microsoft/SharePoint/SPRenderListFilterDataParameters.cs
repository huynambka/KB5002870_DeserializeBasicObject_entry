using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E6 RID: 5350
	[ClientCallableType(ServerTypeId = "5932E072-C4E0-4809-B1C9-88077C4DF471", ValueObject = true, Name = "RenderListFilterDataParameters")]
	internal class SPRenderListFilterDataParameters
	{
		// Token: 0x1700424F RID: 16975
		// (get) Token: 0x0600D84E RID: 55374 RVA: 0x005524E8 File Offset: 0x005506E8
		// (set) Token: 0x0600D84F RID: 55375 RVA: 0x005524F0 File Offset: 0x005506F0
		[ClientCallable]
		public string ViewId { get; set; }

		// Token: 0x17004250 RID: 16976
		// (get) Token: 0x0600D850 RID: 55376 RVA: 0x005524F9 File Offset: 0x005506F9
		// (set) Token: 0x0600D851 RID: 55377 RVA: 0x00552501 File Offset: 0x00550701
		[ClientCallable]
		public string OverrideScope { get; set; }

		// Token: 0x17004251 RID: 16977
		// (get) Token: 0x0600D852 RID: 55378 RVA: 0x0055250A File Offset: 0x0055070A
		// (set) Token: 0x0600D853 RID: 55379 RVA: 0x00552512 File Offset: 0x00550712
		[ClientCallable]
		public string ProcessQStringToCAML { get; set; }

		// Token: 0x17004252 RID: 16978
		// (get) Token: 0x0600D854 RID: 55380 RVA: 0x0055251B File Offset: 0x0055071B
		// (set) Token: 0x0600D855 RID: 55381 RVA: 0x00552523 File Offset: 0x00550723
		[ClientCallable]
		public string FieldInternalName { get; set; }

		// Token: 0x17004253 RID: 16979
		// (get) Token: 0x0600D856 RID: 55382 RVA: 0x0055252C File Offset: 0x0055072C
		// (set) Token: 0x0600D857 RID: 55383 RVA: 0x00552534 File Offset: 0x00550734
		[ClientCallable]
		public bool ExcludeFieldFilteringHtml { get; set; }
	}
}

using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021ED RID: 8685
	[ClientCallableType(Name = "FormulaCreationInfo", ServerTypeId = "{d97dd569-2c72-4108-8d9d-5c5b7c8a842f}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	internal class FormulaCreationInfo
	{
		// Token: 0x17006535 RID: 25909
		// (get) Token: 0x060154F4 RID: 87284 RVA: 0x008358EA File Offset: 0x00833AEA
		// (set) Token: 0x060154F5 RID: 87285 RVA: 0x008358F2 File Offset: 0x00833AF2
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17006536 RID: 25910
		// (get) Token: 0x060154F6 RID: 87286 RVA: 0x008358FB File Offset: 0x00833AFB
		// (set) Token: 0x060154F7 RID: 87287 RVA: 0x00835903 File Offset: 0x00833B03
		[ClientCallable]
		public string WebTemplate { get; set; }

		// Token: 0x17006537 RID: 25911
		// (get) Token: 0x060154F8 RID: 87288 RVA: 0x0083590C File Offset: 0x00833B0C
		// (set) Token: 0x060154F9 RID: 87289 RVA: 0x00835914 File Offset: 0x00833B14
		[ClientCallable]
		public Guid[] RecipeGuids { get; set; }

		// Token: 0x17006538 RID: 25912
		// (get) Token: 0x060154FA RID: 87290 RVA: 0x0083591D File Offset: 0x00833B1D
		// (set) Token: 0x060154FB RID: 87291 RVA: 0x00835925 File Offset: 0x00833B25
		[ClientCallable]
		public Guid DesignPackageGuid { get; set; }

		// Token: 0x17006539 RID: 25913
		// (get) Token: 0x060154FC RID: 87292 RVA: 0x0083592E File Offset: 0x00833B2E
		// (set) Token: 0x060154FD RID: 87293 RVA: 0x00835936 File Offset: 0x00833B36
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x1700653A RID: 25914
		// (get) Token: 0x060154FE RID: 87294 RVA: 0x0083593F File Offset: 0x00833B3F
		// (set) Token: 0x060154FF RID: 87295 RVA: 0x00835947 File Offset: 0x00833B47
		[ClientCallable]
		public string PreviewImageUrl { get; set; }

		// Token: 0x1700653B RID: 25915
		// (get) Token: 0x06015500 RID: 87296 RVA: 0x00835950 File Offset: 0x00833B50
		// (set) Token: 0x06015501 RID: 87297 RVA: 0x00835958 File Offset: 0x00833B58
		[ClientCallable]
		public string PreviewImageAltText { get; set; }

		// Token: 0x1700653C RID: 25916
		// (get) Token: 0x06015502 RID: 87298 RVA: 0x00835961 File Offset: 0x00833B61
		// (set) Token: 0x06015503 RID: 87299 RVA: 0x00835969 File Offset: 0x00833B69
		[ClientCallable]
		public int Version { get; set; }

		// Token: 0x1700653D RID: 25917
		// (get) Token: 0x06015504 RID: 87300 RVA: 0x00835972 File Offset: 0x00833B72
		// (set) Token: 0x06015505 RID: 87301 RVA: 0x0083597A File Offset: 0x00833B7A
		[ClientCallable]
		public bool IsDefault { get; set; }
	}
}

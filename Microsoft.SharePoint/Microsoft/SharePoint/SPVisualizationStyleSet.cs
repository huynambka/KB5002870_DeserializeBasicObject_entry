using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F9 RID: 5881
	[ClientCallableType(ServerTypeId = "AB366D26-BE89-4814-B6E6-D9E45AFF97BF", ValueObject = true, IsBeta = true, Name = "VisualizationStyleSet")]
	internal class SPVisualizationStyleSet
	{
		// Token: 0x170049A5 RID: 18853
		// (get) Token: 0x0600F049 RID: 61513 RVA: 0x005E228C File Offset: 0x005E048C
		// (set) Token: 0x0600F04A RID: 61514 RVA: 0x005E2294 File Offset: 0x005E0494
		[ClientCallable]
		public string AspectRatio { get; set; }

		// Token: 0x170049A6 RID: 18854
		// (get) Token: 0x0600F04B RID: 61515 RVA: 0x005E229D File Offset: 0x005E049D
		// (set) Token: 0x0600F04C RID: 61516 RVA: 0x005E22A5 File Offset: 0x005E04A5
		[ClientCallable]
		public string MinHeight { get; set; }

		// Token: 0x170049A7 RID: 18855
		// (get) Token: 0x0600F04D RID: 61517 RVA: 0x005E22AE File Offset: 0x005E04AE
		// (set) Token: 0x0600F04E RID: 61518 RVA: 0x005E22B6 File Offset: 0x005E04B6
		[ClientCallable]
		public string BackgroundColor { get; set; }

		// Token: 0x170049A8 RID: 18856
		// (get) Token: 0x0600F04F RID: 61519 RVA: 0x005E22BF File Offset: 0x005E04BF
		// (set) Token: 0x0600F050 RID: 61520 RVA: 0x005E22C7 File Offset: 0x005E04C7
		[ClientCallable]
		public List<SPVisualizationField> Fields { get; set; }
	}
}

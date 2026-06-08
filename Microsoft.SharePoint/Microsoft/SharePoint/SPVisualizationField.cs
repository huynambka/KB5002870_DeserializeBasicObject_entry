using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020016FA RID: 5882
	[ClientCallableType(ServerTypeId = "4F32C806-2DDE-4142-9E2B-2E2E082FB9CF", ValueObject = true, IsBeta = true, Name = "VisualizationField")]
	internal class SPVisualizationField
	{
		// Token: 0x170049A9 RID: 18857
		// (get) Token: 0x0600F052 RID: 61522 RVA: 0x005E22D8 File Offset: 0x005E04D8
		// (set) Token: 0x0600F053 RID: 61523 RVA: 0x005E22E0 File Offset: 0x005E04E0
		[ClientCallable]
		public string InternalName { get; set; }

		// Token: 0x170049AA RID: 18858
		// (get) Token: 0x0600F054 RID: 61524 RVA: 0x005E22E9 File Offset: 0x005E04E9
		// (set) Token: 0x0600F055 RID: 61525 RVA: 0x005E22F1 File Offset: 0x005E04F1
		[ClientCallable]
		public string Style { get; set; }
	}
}

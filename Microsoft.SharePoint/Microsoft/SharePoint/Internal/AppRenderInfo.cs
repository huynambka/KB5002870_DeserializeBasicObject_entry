using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200149C RID: 5276
	[ClientCallableType(ServerTypeId = "{9EC702EF-B2DC-47EC-8804-08469C89C938}", ScriptClientNamespace = "SP.Internal", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	internal class AppRenderInfo
	{
		// Token: 0x17004161 RID: 16737
		// (get) Token: 0x0600D5E0 RID: 54752 RVA: 0x00549E76 File Offset: 0x00548076
		// (set) Token: 0x0600D5E1 RID: 54753 RVA: 0x00549E7E File Offset: 0x0054807E
		[ClientCallableProperty]
		public string PrimaryDeviceWidth { get; set; }

		// Token: 0x17004162 RID: 16738
		// (get) Token: 0x0600D5E2 RID: 54754 RVA: 0x00549E87 File Offset: 0x00548087
		// (set) Token: 0x0600D5E3 RID: 54755 RVA: 0x00549E8F File Offset: 0x0054808F
		[ClientCallableProperty]
		public string PrimaryDeviceHeight { get; set; }

		// Token: 0x17004163 RID: 16739
		// (get) Token: 0x0600D5E4 RID: 54756 RVA: 0x00549E98 File Offset: 0x00548098
		// (set) Token: 0x0600D5E5 RID: 54757 RVA: 0x00549EA0 File Offset: 0x005480A0
		[ClientCallableProperty]
		public string BackgroundColor { get; set; }
	}
}

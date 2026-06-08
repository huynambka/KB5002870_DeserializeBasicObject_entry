using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E2 RID: 5346
	[ClientCallableType(ServerTypeId = "e63bb8d3-d1fa-4987-9661-dcbe25d46935", ValueObject = true, Name = "RenderListDataOptions")]
	[Flags]
	public enum SPRenderListDataOptions
	{
		// Token: 0x0400891B RID: 35099
		None = 0,
		// Token: 0x0400891C RID: 35100
		ContextInfo = 1,
		// Token: 0x0400891D RID: 35101
		ListData = 2,
		// Token: 0x0400891E RID: 35102
		ListSchema = 4,
		// Token: 0x0400891F RID: 35103
		MenuView = 8,
		// Token: 0x04008920 RID: 35104
		ListContentType = 16,
		// Token: 0x04008921 RID: 35105
		FileSystemItemId = 32,
		// Token: 0x04008922 RID: 35106
		ClientFormSchema = 64,
		// Token: 0x04008923 RID: 35107
		QuickLaunch = 128,
		// Token: 0x04008924 RID: 35108
		Spotlight = 256,
		// Token: 0x04008925 RID: 35109
		Visualization = 512,
		// Token: 0x04008926 RID: 35110
		ViewMetadata = 1024,
		// Token: 0x04008927 RID: 35111
		DisableAutoHyperlink = 2048,
		// Token: 0x04008928 RID: 35112
		EnableMediaTAUrls = 4096,
		// Token: 0x04008929 RID: 35113
		ParentInfo = 8192,
		// Token: 0x0400892A RID: 35114
		PageContextInfo = 16384,
		// Token: 0x0400892B RID: 35115
		ClientSideComponentManifest = 32768
	}
}

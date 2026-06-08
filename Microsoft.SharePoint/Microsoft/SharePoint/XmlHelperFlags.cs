using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001518 RID: 5400
	[Flags]
	internal enum XmlHelperFlags
	{
		// Token: 0x04008AF4 RID: 35572
		None = 0,
		// Token: 0x04008AF5 RID: 35573
		AddNameSpace = 1,
		// Token: 0x04008AF6 RID: 35574
		AddPermissions = 2,
		// Token: 0x04008AF7 RID: 35575
		AddServerRedir = 4,
		// Token: 0x04008AF8 RID: 35576
		AllProperties = 8,
		// Token: 0x04008AF9 RID: 35577
		AppendOnlyHistory = 16,
		// Token: 0x04008AFA RID: 35578
		AllowRichText = 32,
		// Token: 0x04008AFB RID: 35579
		SkipFieldsWithInvalidName = 64,
		// Token: 0x04008AFC RID: 35580
		RemoveInvalidXmlChars = 128,
		// Token: 0x04008AFD RID: 35581
		Workflow = 256,
		// Token: 0x04008AFE RID: 35582
		ForceBrowserRender = 512,
		// Token: 0x04008AFF RID: 35583
		IncludeDenyMask = 1024,
		// Token: 0x04008B00 RID: 35584
		TrimScopes = 2048
	}
}

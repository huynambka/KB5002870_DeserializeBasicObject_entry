using System;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C2D RID: 11309
	[Flags]
	internal enum AccessFlags
	{
		// Token: 0x04011F34 RID: 73524
		Read = 1,
		// Token: 0x04011F35 RID: 73525
		Write = 2,
		// Token: 0x04011F36 RID: 73526
		Execute = 4,
		// Token: 0x04011F37 RID: 73527
		Source = 16,
		// Token: 0x04011F38 RID: 73528
		Script = 512,
		// Token: 0x04011F39 RID: 73529
		NoRemoteWrite = 1024,
		// Token: 0x04011F3A RID: 73530
		NoRemoteRead = 4096,
		// Token: 0x04011F3B RID: 73531
		NoRemoteExecute = 8192,
		// Token: 0x04011F3C RID: 73532
		NoRemoteScript = 16384,
		// Token: 0x04011F3D RID: 73533
		NoPhysicalDirectory = 32768
	}
}

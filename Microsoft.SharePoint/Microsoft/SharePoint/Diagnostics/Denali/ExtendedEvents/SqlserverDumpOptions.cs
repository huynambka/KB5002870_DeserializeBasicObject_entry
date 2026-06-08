using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200276D RID: 10093
	internal enum SqlserverDumpOptions
	{
		// Token: 0x0400F899 RID: 63641
		CriticalCloudDbDump = 4096,
		// Token: 0x0400F89A RID: 63642
		CriticalClrDump = 1024,
		// Token: 0x0400F89B RID: 63643
		ExternalDebugger = 16,
		// Token: 0x0400F89C RID: 63644
		Frames = 2,
		// Token: 0x0400F89D RID: 63645
		LocalDumpOnly = 2048,
		// Token: 0x0400F89E RID: 63646
		MiniDumpAllThreads = 128,
		// Token: 0x0400F89F RID: 63647
		Modules = 4,
		// Token: 0x0400F8A0 RID: 63648
		Registers = 8,
		// Token: 0x0400F8A1 RID: 63649
		ShortStack = 1,
		// Token: 0x0400F8A2 RID: 63650
		SkipOwnEC = 64,
		// Token: 0x0400F8A3 RID: 63651
		SkipPssDump = 512,
		// Token: 0x0400F8A4 RID: 63652
		UserInitiatedDump = 256,
		// Token: 0x0400F8A5 RID: 63653
		WatsonReporting = 32
	}
}

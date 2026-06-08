using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E0 RID: 2272
	internal interface ISPFileSystemCache
	{
		// Token: 0x17001A51 RID: 6737
		// (get) Token: 0x06005DF1 RID: 24049
		// (set) Token: 0x06005DF2 RID: 24050
		bool Enabled { get; set; }

		// Token: 0x17001A52 RID: 6738
		// (get) Token: 0x06005DF3 RID: 24051
		bool Initialized { get; }

		// Token: 0x17001A53 RID: 6739
		// (get) Token: 0x06005DF4 RID: 24052
		string CacheDirectory { get; }
	}
}

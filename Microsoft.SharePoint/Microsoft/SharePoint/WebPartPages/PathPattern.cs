using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F82 RID: 12162
	[Flags]
	public enum PathPattern
	{
		// Token: 0x04018AFB RID: 101115
		None = 0,
		// Token: 0x04018AFC RID: 101116
		File = 1,
		// Token: 0x04018AFD RID: 101117
		Folder = 2,
		// Token: 0x04018AFE RID: 101118
		URL = 4,
		// Token: 0x04018AFF RID: 101119
		RelativeURL = 8,
		// Token: 0x04018B00 RID: 101120
		All = 15
	}
}

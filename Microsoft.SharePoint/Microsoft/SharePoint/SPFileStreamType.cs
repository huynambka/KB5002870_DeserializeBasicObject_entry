using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001464 RID: 5220
	internal enum SPFileStreamType : byte
	{
		// Token: 0x040085CE RID: 34254
		NeedForFullFile,
		// Token: 0x040085CF RID: 34255
		LeafData,
		// Token: 0x040085D0 RID: 34256
		ObjectData,
		// Token: 0x040085D1 RID: 34257
		PreBeta1Max,
		// Token: 0x040085D2 RID: 34258
		Unknown = 3,
		// Token: 0x040085D3 RID: 34259
		LeafOrOdbData = 10,
		// Token: 0x040085D4 RID: 34260
		NeedForFullFile2,
		// Token: 0x040085D5 RID: 34261
		HashedData,
		// Token: 0x040085D6 RID: 34262
		HashedLeafOrOdbData
	}
}

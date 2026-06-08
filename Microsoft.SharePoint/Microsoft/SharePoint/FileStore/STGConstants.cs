using System;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x02001134 RID: 4404
	[Flags]
	public enum STGConstants
	{
		// Token: 0x04006553 RID: 25939
		STG_E_READFAULT = -2147287010,
		// Token: 0x04006554 RID: 25940
		STG_E_WRITEFAULT = -2147287011,
		// Token: 0x04006555 RID: 25941
		STG_E_INVALIDFUNCTION = -2147287039,
		// Token: 0x04006556 RID: 25942
		S_OK = 0,
		// Token: 0x04006557 RID: 25943
		STGM_DELETEONRELEASE = 67108864,
		// Token: 0x04006558 RID: 25944
		STGM_SHARE_DENY_NONE = 64,
		// Token: 0x04006559 RID: 25945
		STGM_READ = 0,
		// Token: 0x0400655A RID: 25946
		STGM_WRITE = 1,
		// Token: 0x0400655B RID: 25947
		STGM_READWRITE = 2,
		// Token: 0x0400655C RID: 25948
		STGY_LOCKBYTES = 3
	}
}

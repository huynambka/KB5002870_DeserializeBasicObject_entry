using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000966 RID: 2406
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 16)]
	internal struct SPPersistedObjectClassRecordHeader
	{
		// Token: 0x04003B84 RID: 15236
		[FieldOffset(0)]
		public int CacheVersion;

		// Token: 0x04003B85 RID: 15237
		[FieldOffset(4)]
		public int Count;

		// Token: 0x04003B86 RID: 15238
		[FieldOffset(8)]
		public long ConfigVersion;
	}
}

using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000970 RID: 2416
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 16)]
	internal struct SPPersistedObjectContainerCollectionHeader
	{
		// Token: 0x04003B95 RID: 15253
		[FieldOffset(0)]
		public int CacheVersion;

		// Token: 0x04003B96 RID: 15254
		[FieldOffset(4)]
		public int ClassCount;

		// Token: 0x04003B97 RID: 15255
		[FieldOffset(8)]
		public int DependencyCount;

		// Token: 0x04003B98 RID: 15256
		[FieldOffset(12)]
		public int ObjectCount;

		// Token: 0x04003B99 RID: 15257
		[FieldOffset(16)]
		public long ConfigVersion;
	}
}

using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200096B RID: 2411
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 16)]
	internal struct SPPersistedObjectDependencyHeader
	{
		// Token: 0x04003B8A RID: 15242
		[FieldOffset(0)]
		public int CacheVersion;

		// Token: 0x04003B8B RID: 15243
		[FieldOffset(4)]
		public int Count;

		// Token: 0x04003B8C RID: 15244
		[FieldOffset(8)]
		public long ConfigVersion;
	}
}

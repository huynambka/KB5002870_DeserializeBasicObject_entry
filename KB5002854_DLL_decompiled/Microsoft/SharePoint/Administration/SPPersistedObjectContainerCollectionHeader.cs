using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 16)]
internal struct SPPersistedObjectContainerCollectionHeader
{
	[FieldOffset(0)]
	public int CacheVersion;

	[FieldOffset(4)]
	public int ClassCount;

	[FieldOffset(8)]
	public int DependencyCount;

	[FieldOffset(12)]
	public int ObjectCount;

	[FieldOffset(16)]
	public long ConfigVersion;
}

using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode, Size = 16)]
internal struct SPPersistedObjectClassRecordHeader
{
	[FieldOffset(0)]
	public int CacheVersion;

	[FieldOffset(4)]
	public int Count;

	[FieldOffset(8)]
	public long ConfigVersion;
}

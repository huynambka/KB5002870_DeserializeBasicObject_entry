using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

[StructLayout(LayoutKind.Explicit, Size = 24)]
internal struct SPOWSVariant
{
	[FieldOffset(0)]
	public int int32Val;

	[FieldOffset(0)]
	public short int16Val;

	[FieldOffset(0)]
	public byte uint8Val;

	[FieldOffset(0)]
	public double doubleVal;

	[FieldOffset(0)]
	public byte boolVal;

	[FieldOffset(0)]
	public double timeVal;

	[FieldOffset(0)]
	public unsafe char* pwzVal;

	[FieldOffset(0)]
	public unsafe sbyte* pszVal;

	[FieldOffset(0)]
	public unsafe byte* pbVal;

	[FieldOffset(0)]
	public unsafe Guid* guidVal;

	[FieldOffset(0)]
	public unsafe char* pwzToken;

	[FieldOffset(0)]
	public long int64Val;

	[FieldOffset(0)]
	public IntPtr pvectorVal;

	[FieldOffset(8)]
	public OWSDBTYPE type;

	[FieldOffset(12)]
	public uint len;

	[FieldOffset(16)]
	public uint pos;

	[FieldOffset(20)]
	public byte bAllocated;
}

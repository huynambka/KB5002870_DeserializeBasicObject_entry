using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct WacBucketParameters
{
	private const int BUCKET_STRING_LENGTH = 255;

	[DataMember]
	public int fInited;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] eventTypeName;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p1;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p2;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p3;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p4;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p5;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p6;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p7;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p8;

	[DataMember]
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
	public char[] p9;

	[DataMember]
	public uint dw1;

	[DataMember]
	public uint dw2;

	[DataMember]
	public uint dw3;

	[DataMember]
	public uint dw4;

	[DataMember]
	public uint dw5;

	[DataMember]
	public uint dw6;

	[DataMember]
	public uint dw7;

	[DataMember]
	public uint dw8;

	[DataMember]
	public uint dw9;
}

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE15-0181-0000-0000-000000000000")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFTEQuery
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetProperties([In] uint cPropertySets, [In] ref tagDBPROPSET rgPropertySets);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetDefaultProperties([In] uint cResults);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void ExecuteSQLQuery([In][MarshalAs(UnmanagedType.BStr)] string bstrQuery);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void ExecuteSerializedQuery([In][MarshalAs(UnmanagedType.BStr)] string bstrQuery);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetResults([MarshalAs(UnmanagedType.Struct)] out object pvarResults);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetQueryMetadata(ref tag_inner_PROPVARIANT pVarMetadata);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetSerializedQueryMetadata([MarshalAs(UnmanagedType.BStr)] out string pbstrMetadata);
}

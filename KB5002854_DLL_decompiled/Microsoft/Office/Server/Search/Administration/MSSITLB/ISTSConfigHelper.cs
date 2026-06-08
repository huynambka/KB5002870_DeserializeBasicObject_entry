using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE16-0167-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FDual | TypeLibTypeFlags.FDispatchable)]
public interface ISTSConfigHelper
{
	[DispId(1610743808)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Struct)]
	object GetSubWebs([In][MarshalAs(UnmanagedType.BStr)] string bstrServer, [In][MarshalAs(UnmanagedType.BStr)] string bstrUserName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743809)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Struct)]
	object GetLists([In][MarshalAs(UnmanagedType.BStr)] string bstrSubWeb, [In][MarshalAs(UnmanagedType.BStr)] string bstrUserName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743810)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Struct)]
	object GetProperties([In][MarshalAs(UnmanagedType.BStr)] string bstrList, [In][MarshalAs(UnmanagedType.BStr)] string bstrUserName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);
}

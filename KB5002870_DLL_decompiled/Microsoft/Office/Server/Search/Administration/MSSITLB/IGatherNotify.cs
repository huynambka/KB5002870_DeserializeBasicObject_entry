using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE16-0144-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FDual | TypeLibTypeFlags.FDispatchable)]
public interface IGatherNotify
{
	[DispId(1610743808)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Init([In][MarshalAs(UnmanagedType.BStr)] string bstrApplication, [In][MarshalAs(UnmanagedType.BStr)] string bstrProject, [In][MarshalAs(UnmanagedType.Struct)][Optional] object varScopesBstrArray);

	[DispId(1610743809)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void AddScope([In][MarshalAs(UnmanagedType.BStr)] string bstrScope);

	[DispId(1610743810)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RemoveScope([In][MarshalAs(UnmanagedType.BStr)] string bstrScope);

	[DispId(1610743811)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void OnDataChange([In] int eChangeAdvise, [In][MarshalAs(UnmanagedType.BStr)] string bstrPhysicalAddress, [In][MarshalAs(UnmanagedType.BStr)] string bstrLogicalAddress);

	[DispId(1610743812)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void OnDataMove([In] int eChangeAdviseSemantics, [In][MarshalAs(UnmanagedType.BStr)] string bstrOldAddress, [In][MarshalAs(UnmanagedType.BStr)] string bstrNewAddress, [In][MarshalAs(UnmanagedType.BStr)] string bstrNewLogicalAddress);
}

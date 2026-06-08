using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE16-017B-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FDual | TypeLibTypeFlags.FDispatchable)]
public interface ICrawlerCache
{
	[DispId(1610743808)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Get([In][MarshalAs(UnmanagedType.BStr)] string bstrSSACrawlKey, [In][MarshalAs(UnmanagedType.BStr)] string bstrObjectKey, [In] int lObjectType, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] out byte[] ppsaBuffer);

	[DispId(1610743809)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Put([In][MarshalAs(UnmanagedType.BStr)] string bstrSSACrawlKey, [In][MarshalAs(UnmanagedType.BStr)] string bstrObjectKey, [In] int lObjectType, [In][MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] byte[] psaBuffer);

	[DispId(1610743810)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RequestStart();

	[DispId(1610743811)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RequestDone(uint dwRequests, uint dwBytes, uint dwTime, int fIsGet);

	[DispId(1610743812)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void UpdateOneNotePerfCounters(uint dwOneNoteObjectType, uint dwCachedItemType, uint dwStatus, uint dwSizeBucket);
}

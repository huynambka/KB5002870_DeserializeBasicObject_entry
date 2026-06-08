using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("C73106C0-AC80-11D1-8DF3-00C04FB6EF4F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ISearchPropertyMappingInformation
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Initialize();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetPropertyMapping([In][MarshalAs(UnmanagedType.LPWStr)] string pcwszPropertyMappingRef, [MarshalAs(UnmanagedType.Interface)] out ISearchPropertyMapping ppSearchPropertyMapping);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void FlushPropertyMapping([In][MarshalAs(UnmanagedType.LPWStr)] string pcwszPropertyMappingRef);
}

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("C73106C1-AC80-11D1-8DF3-00C04FB6EF4F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ISearchPropertyMapping
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetTarget([In] ref tagFULLPROPSPEC pfpsSource, [MarshalAs(UnmanagedType.Interface)][Out] ISearchPropertyMapping wszTargetUri, [In] uint dwSizeInWChar, out uint pdwLengthInWChar, out tagFULLPROPSPEC pfpsTarget);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetContentClass([MarshalAs(UnmanagedType.Interface)][Out] ISearchPropertyMapping wszContentClass, [In] uint dwSizeInWChar, out uint pdwLengthInWChar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetEnumeration([MarshalAs(UnmanagedType.Interface)] out ISearchPropertyEnumeration pSearchPropertyEnumeration);
}

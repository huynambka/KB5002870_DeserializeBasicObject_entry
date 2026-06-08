using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("C73106C2-AC80-11D1-8DF3-00C04FB6EF4F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ISearchPropertyEnumeration
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Reset();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Next();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetSourceUri([MarshalAs(UnmanagedType.Interface)][Out] ISearchPropertyEnumeration wszUri, [In] uint dwSizeInWChar, out uint pdwLengthInWChar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetTargetUri([MarshalAs(UnmanagedType.Interface)][Out] ISearchPropertyEnumeration wszUri, [In] uint dwSizeInWChar, out uint pdwLengthInWChar);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetType(out ushort pwType);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetSourceFps(out tagFULLPROPSPEC fpsSource);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetTargetFps(out tagFULLPROPSPEC fpsTarget);
}

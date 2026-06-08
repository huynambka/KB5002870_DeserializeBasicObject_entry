using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.CompliancePolicy.Classification;

[ComImport]
[Guid("615A546C-8D4C-4053-A888-7B397AC3EF6E")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[TypeLibType(TypeLibTypeFlags.FNonExtensible)]
public interface ICAClassificationSession
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void ClassifyUpdates([In][MarshalAs(UnmanagedType.BStr)] string bstrText, [In] uint ulRelativeOffset, [In] int lTextShift, [In] uint ulModifiedTextStart, [In] uint ulModifiedTextEnd);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICAClassificationResultCollection GetClassificationResults();
}

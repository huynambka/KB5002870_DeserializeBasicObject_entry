using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.CompliancePolicy.Classification;

[ComImport]
[Guid("74A483B1-65A8-4F0E-B201-549673C6F2E1")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[TypeLibType(TypeLibTypeFlags.FNonExtensible)]
public interface ICAClassificationStreamSession
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICAClassificationResultCollection ClassifyStream([In][MarshalAs(UnmanagedType.Interface)] IStream stream);
}

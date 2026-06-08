using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.CompliancePolicy.Classification;

[ClassInterface(ClassInterfaceType.None)]
[ComImport]
[Guid("7D3549FB-E229-4AE0-A0C6-C381EF9F5858")]
[TypeLibType(TypeLibTypeFlags.FCanCreate)]
public class MicrosoftFingerprintCreator : IMicrosoftFingerprintCreator, IFingerprintCreator
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern uint GetBase64EncodedFingerprint([In][MarshalAs(UnmanagedType.BStr)] string strText, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)] out byte[] fingerprint);
}

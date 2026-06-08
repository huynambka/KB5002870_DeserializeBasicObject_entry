using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("C552B0AA-5B64-48FE-9129-B9F2177273A2")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebRegisterDirectiveManager
{
	void Destroy();

	void GetRegisterDirectiveFromConfig([In][MarshalAs(UnmanagedType.I4)] int index, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] attributeIDs, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] attributeValues);

	[return: MarshalAs(UnmanagedType.I4)]
	int GetRegisterDirectiveFromConfigCount();

	void Initialize([In][MarshalAs(UnmanagedType.Interface)] IWebDocument webDocument, [In][MarshalAs(UnmanagedType.Interface)] IOleServiceProvider serviceProvider);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetCaseSensitiveTagName([In][MarshalAs(UnmanagedType.LPWStr)] string tagPrefix, [In][MarshalAs(UnmanagedType.LPWStr)] string tagName);

	void UpdateRegisterDirectives([In][MarshalAs(UnmanagedType.I4)] int registerDirectiveCount, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I4, SizeParamIndex = 0)] int[] attributeCounts, [In][MarshalAs(UnmanagedType.I4)] int totalAttributeCount, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I4, SizeParamIndex = 2)] int[] attributeIDs, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.BStr, SizeParamIndex = 2)] string[] attributeValues);
}

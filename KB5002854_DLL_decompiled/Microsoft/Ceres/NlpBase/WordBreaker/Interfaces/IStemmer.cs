using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.WordBreaker.Interfaces;

[ComImport]
[Guid("EFBAF140-7F42-11CE-BE57-00AA0051FE20")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IStemmer
{
	void Init([MarshalAs(UnmanagedType.U4)] int maxTokenSize, [MarshalAs(UnmanagedType.Bool)] out bool license);

	void GenerateWordForms([MarshalAs(UnmanagedType.LPWStr)] string inputBuffer, [MarshalAs(UnmanagedType.U4)] int inputBufferLength, [MarshalAs(UnmanagedType.Interface)] IWordFormSink wordFormSink);

	void GetLicenseToUse([MarshalAs(UnmanagedType.LPWStr)] out string licenseBuffer);
}

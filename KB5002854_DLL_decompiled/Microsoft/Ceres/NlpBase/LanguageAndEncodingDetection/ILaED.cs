using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.NlpBase.LanguageAndEncodingDetection;

[CLSCompliant(false)]
[ComImport]
[Guid("ED9A3C1C-4396-46E4-BA6D-98DB5BEC131D")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ILaED
{
	void Init();

	void IdentifyLanguage([MarshalAs(UnmanagedType.I2)] out short prime, [MarshalAs(UnmanagedType.I2)] out short secondary, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.U1, SizeParamIndex = 3)] byte[] inputBuffer, [MarshalAs(UnmanagedType.I4)] int inputBufferLength, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.I2, SizeParamIndex = 5)] short[] languageHint, [MarshalAs(UnmanagedType.I4)] int languageHintLength, [MarshalAs(UnmanagedType.I2)] short verbosity, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.U1, SizeParamIndex = 8)][Out] byte[] logBuffer, [In][MarshalAs(UnmanagedType.I4)][Out] ref int logBufferLength);

	void IdentifyEncoding([MarshalAs(UnmanagedType.I2)] out short encoding, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.U1, SizeParamIndex = 2)] byte[] inputBuffer, [MarshalAs(UnmanagedType.I4)] int inputBufferLength);
}

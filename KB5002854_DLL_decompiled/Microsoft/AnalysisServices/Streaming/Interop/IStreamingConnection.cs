using System.CodeDom.Compiler;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[GeneratedCode("Manually generated", "1.0.0.0")]
[Guid("cd75485a-4019-443e-a0cc-678e31b6f904")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IStreamingConnection
{
	string Database
	{
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	string Server
	{
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	void Close();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetAccessToken([MarshalAs(UnmanagedType.BStr)] string in_bstrUserId, [MarshalAs(UnmanagedType.I4)] BIServiceType in_iServiceType, [MarshalAs(UnmanagedType.I4)] DatabaseAccess in_iAccess);

	void Trace([MarshalAs(UnmanagedType.I4)] TraceLevel in_traceLevel, [MarshalAs(UnmanagedType.BStr)] string message);

	void ReportQueryExecution(uint elapsedTime, string query);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsLicenseRequired([MarshalAs(UnmanagedType.U4)] uint in_uAlgorithmId, [MarshalAs(UnmanagedType.U4)] uint in_cbAlgorithmParams, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.U1, SizeParamIndex = 1)] byte[] in_algorithmParams, [MarshalAs(UnmanagedType.U4)] out uint out_cbAdditionalDecisionData, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.U1, SizeParamIndex = 3)] out byte[] out_additionalDecisionData);
}

using System.CodeDom.Compiler;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Streaming.Interop;

[ComVisible(true)]
[GeneratedCode("Manually generated", "1.0.0.0")]
[Guid("e64af275-f481-485e-873b-def629afd969")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IStreamingConnector
{
	IStreamingConnection Connect(SSPM_CONNPROPS in_connprops, SSPM_CALLBACKS in_callbacks);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetClientCertificateThumbprint();

	[return: MarshalAs(UnmanagedType.I1)]
	bool ShouldOverrideCommandTimeout([MarshalAs(UnmanagedType.I4)] out int out_commandTimeoutInSeconds);

	[return: MarshalAs(UnmanagedType.I1)]
	bool IsCloudService();
}

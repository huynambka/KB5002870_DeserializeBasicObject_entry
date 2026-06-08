using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Security.SandboxLogging;

public interface ILog
{
	void HandleTraceTag(uint tag, UlsTraceLevel level, string message);

	[return: MarshalAs(UnmanagedType.U1)]
	bool HandleDebugAssertTag(uint tag, string message);

	void HandleShipAssertSzTag(uint tag, string message);

	void HandleShipAssertTag(uint tag);
}

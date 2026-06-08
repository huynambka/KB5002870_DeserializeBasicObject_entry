using System.Runtime.InteropServices;

namespace Microsoft.Ceres.Common.Tools.Sandbox.Log;

public interface ILog
{
	void TraceTag(uint tag, UlsTraceLevel level, string formatString, params object[] args);

	[return: MarshalAs(UnmanagedType.U1)]
	bool DebugAssertTag(uint tag, string formatString, params object[] args);

	[return: MarshalAs(UnmanagedType.U1)]
	bool ShipAssertTag(uint tag, string formatString, params object[] args);
}

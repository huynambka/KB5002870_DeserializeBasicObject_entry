using System.Diagnostics;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IAssertAdapter
{
	void DebugAssertTag(uint tag, LogCategory category, bool condition, string message);

	void DebugAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data);

	void ShipAssertTag(uint tag, LogCategory category, bool condition, string message);

	void ShipAssertTag(uint tag, LogCategory category, bool condition, string formatString, params object[] data);

	void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, string formatString, params object[] data);
}

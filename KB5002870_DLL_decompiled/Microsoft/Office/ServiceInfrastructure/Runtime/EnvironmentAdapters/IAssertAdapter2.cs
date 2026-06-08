using System.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Definitions;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IAssertAdapter2 : IAssertAdapter
{
	void DebugAssertTag(uint tag, OsiUlsCategory category, bool condition, string message);

	void DebugAssertTag(uint tag, OsiUlsCategory category, bool condition, string formatString, params object[] data);

	void ShipAssertTag(uint tag, OsiUlsCategory category, bool condition, string message);

	void ShipAssertTag(uint tag, OsiUlsCategory category, bool condition, string formatString, params object[] data);

	void ShipAssertTagRemoteProcess(Process process, uint nativeThreadId, uint tag, OsiUlsCategory category, string formatString, params object[] data);
}

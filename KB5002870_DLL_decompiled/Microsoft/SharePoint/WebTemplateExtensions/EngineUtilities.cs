using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebTemplateExtensions;

internal static class EngineUtilities
{
	internal static SPMonitoredScope GetMonitoredScope(string label, TraceSeverity traceSeverity)
	{
		return new SPMonitoredScope(label, traceSeverity);
	}
}

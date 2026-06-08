using Newtonsoft.Json;

namespace Microsoft.SharePoint.Utilities;

[JsonObject(/*Could not decode attribute arguments.*/)]
internal class CSPReportRoot
{
	[JsonProperty(PropertyName = "csp-report")]
	public CSPReport cspReport;
}

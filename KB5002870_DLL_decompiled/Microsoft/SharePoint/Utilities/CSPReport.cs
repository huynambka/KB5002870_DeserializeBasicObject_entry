using Cil;
using Cil.Events.Internal;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Utilities;

[JsonObject(/*Could not decode attribute arguments.*/)]
internal class CSPReport : IMetricEvent
{
	[JsonProperty(PropertyName = "blocked-uri")]
	public string blockedUri;

	[JsonProperty]
	public string disposition;

	[JsonProperty(PropertyName = "document-uri")]
	public string documentUri;

	[JsonProperty(PropertyName = "effective-directive")]
	public string effectiveDirective;

	[JsonProperty(PropertyName = "line-number")]
	public string lineNumber;

	[JsonProperty(PropertyName = "original-policy")]
	public string originalPolicy;

	[JsonProperty]
	public string referrer;

	[JsonProperty(PropertyName = "script-sample")]
	public string scriptSample;

	[JsonProperty(PropertyName = "source-file")]
	public string sourceFile;

	[JsonProperty(PropertyName = "status-code")]
	public string statusCode;

	[JsonProperty(PropertyName = "violated-directive")]
	public string violatedDirective;

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int count => 1;
}

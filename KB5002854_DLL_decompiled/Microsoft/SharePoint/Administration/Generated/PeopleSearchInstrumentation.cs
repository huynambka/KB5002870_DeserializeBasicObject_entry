using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PeopleSearchInstrumentation : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SubFeature { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string AnalysisResult { get; private set; }

	public PeopleSearchInstrumentation(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SubFeature", out var value))
		{
			SubFeature = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AnalysisResult", out value))
		{
			AnalysisResult = value as string;
		}
	}
}

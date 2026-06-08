using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class DarkDeployment_FeatureRequest : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FeatureName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ReturnedValue { get; private set; }

	public DarkDeployment_FeatureRequest(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("FeatureName", out var value))
		{
			FeatureName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ReturnedValue", out value))
		{
			ReturnedValue = value as string;
		}
	}
}

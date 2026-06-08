using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class LightboxView : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MediaUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileExtension { get; private set; }

	public LightboxView(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("MediaUrl", out var value))
		{
			MediaUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FileExtension", out value))
		{
			FileExtension = value as string;
		}
	}
}

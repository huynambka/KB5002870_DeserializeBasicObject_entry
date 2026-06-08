using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class YammerPanelCollapseExpand : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Collapsed { get; private set; }

	public YammerPanelCollapseExpand(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Collapsed", out var value) && value is bool)
		{
			Collapsed = (bool)value;
		}
	}
}

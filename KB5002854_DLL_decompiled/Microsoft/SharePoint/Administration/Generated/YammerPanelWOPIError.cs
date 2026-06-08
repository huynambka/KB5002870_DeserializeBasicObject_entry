using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class YammerPanelWOPIError : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ErrorCode { get; private set; }

	public YammerPanelWOPIError(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ErrorCode", out var value) && value is int)
		{
			ErrorCode = (int)value;
		}
	}
}

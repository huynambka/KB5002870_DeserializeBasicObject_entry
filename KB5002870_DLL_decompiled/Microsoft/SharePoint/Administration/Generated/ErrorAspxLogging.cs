using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ErrorAspxLogging : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PUID { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Url { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CallingFunction { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CallStack { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DisplayTitle { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DisplayDescription { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DisplayDetails { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserAgent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsIncidentTriggered { get; private set; }

	public ErrorAspxLogging(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("PUID", out var value))
		{
			PUID = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Url", out value))
		{
			Url = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CallingFunction", out value))
		{
			CallingFunction = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CallStack", out value))
		{
			CallStack = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DisplayTitle", out value))
		{
			DisplayTitle = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DisplayDescription", out value))
		{
			DisplayDescription = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DisplayDetails", out value))
		{
			DisplayDetails = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserAgent", out value))
		{
			UserAgent = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsIncidentTriggered", out value) && value is bool)
		{
			IsIncidentTriggered = (bool)value;
		}
	}
}

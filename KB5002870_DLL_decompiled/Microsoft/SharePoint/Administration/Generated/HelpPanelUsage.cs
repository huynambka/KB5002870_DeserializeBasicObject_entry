using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class HelpPanelUsage : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string EventName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SearchTerm { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SelectedTitle { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SelectedUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProductVersion { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteTemplate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Language { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserRole { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Webparts { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ListTemplateName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Subscriptions { get; private set; }

	public HelpPanelUsage(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("EventName", out var value))
		{
			EventName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SearchTerm", out value))
		{
			SearchTerm = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SelectedTitle", out value))
		{
			SelectedTitle = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SelectedUrl", out value))
		{
			SelectedUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProductVersion", out value))
		{
			ProductVersion = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteTemplate", out value))
		{
			SiteTemplate = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PageName", out value))
		{
			PageName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Language", out value))
		{
			Language = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserRole", out value))
		{
			UserRole = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Webparts", out value))
		{
			Webparts = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ListTemplateName", out value))
		{
			ListTemplateName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Subscriptions", out value))
		{
			Subscriptions = value as string;
		}
	}
}

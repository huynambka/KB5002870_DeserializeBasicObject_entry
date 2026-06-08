using System.Globalization;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class ActionHandlerParameters
{
	internal CultureInfo UICulture { get; private set; }

	internal string WebUrl { get; private set; }

	internal ActionTrigger Trigger { get; private set; }

	internal ActionHandlerParameters(string webUrl, CultureInfo uiCulture, ActionTrigger trigger)
	{
		WebUrl = webUrl;
		UICulture = uiCulture;
		Trigger = trigger;
	}
}

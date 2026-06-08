using System;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

internal static class WebTemplateExtensionIdUtility
{
	private const string WebTemplateExtensionIdKey = "WebTemplateExtensionId";

	internal static Guid GetWebTemplateExtensionId(SPWeb web)
	{
		Guid result = Guid.Empty;
		string text = web.AllProperties["WebTemplateExtensionId"] as string;
		if (!string.IsNullOrEmpty(text))
		{
			Guid.TryParse(text, out result);
		}
		return result;
	}

	internal static void SetWebTemplateExtensionId(SPWeb web, Guid webTemplateExtensionId)
	{
		web.AllProperties["WebTemplateExtensionId"] = webTemplateExtensionId.ToString();
	}
}

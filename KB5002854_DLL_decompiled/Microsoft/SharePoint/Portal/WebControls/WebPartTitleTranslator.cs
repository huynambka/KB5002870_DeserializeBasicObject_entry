using System;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class WebPartTitleTranslator
{
	internal static void TranslateTitle(WebPart webPart)
	{
		checked
		{
			if (!string.IsNullOrEmpty(((Part)(object)webPart).Title) && ((Part)(object)webPart).Title.StartsWith("$Resources:", StringComparison.Ordinal))
			{
				((Part)(object)webPart).Title = SPUtility.GetLocalizedString(((Part)(object)webPart).Title, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			if (!string.IsNullOrEmpty(((Part)(object)webPart).Description) && ((Part)(object)webPart).Description.StartsWith("$Resources:", StringComparison.Ordinal))
			{
				((Part)(object)webPart).Description = SPUtility.GetLocalizedString(((Part)(object)webPart).Description, (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
		}
	}
}

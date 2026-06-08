using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

internal static class PublishingThemingUtilities
{
	internal static bool ContextWebIsInheritingTheme
	{
		get
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				return false;
			}
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(SPContext.Current.Web);
			if (publishingWeb.Web.Site.Features[FeatureIds.PublishingResources] != null)
			{
				return publishingWeb.ThemedCssFolderUrl.IsInheriting;
			}
			return false;
		}
	}

	internal static void AddThemeInheritanceWarningStatusBarToPage(Control originatingControl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("var statusId = addStatus(\"\", \"{0}\", false);", SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("ThemeInheritanceWarning")));
		stringBuilder.Append("setStatusPriColor(statusId, \"yellow\");");
		SPPageContentManager.RegisterStartupScript(originatingControl, originatingControl.GetType(), "ThemeInheritanceStatusBar", stringBuilder.ToString());
	}
}

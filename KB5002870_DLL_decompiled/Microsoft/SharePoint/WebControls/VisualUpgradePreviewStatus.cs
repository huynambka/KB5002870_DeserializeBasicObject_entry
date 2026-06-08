using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[Obsolete("No longer used since Deferred site upgrade succeeded Visual Upgrade.")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class VisualUpgradePreviewStatus : WebControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		SPWeb web = SPContext.Current.Web;
		if (web != null && web.UIVersion == 15 && web.UIVersionConfigurationEnabled)
		{
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("VisualUpgradePreviewStatusTitle")));
			StringBuilder stringBuilder = new StringBuilder(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("VisualUpgradePreviewStatus"))));
			if (web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
			{
				string text2 = SPHttpUtility.HtmlEncode(SPResource.GetString("VisualUpgradePreviewStatusViewSettingsLink"));
				string format = " <a href=\"{0}\">{1}</a>";
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, format, new object[2]
				{
					SPHttpUtility.UrlPathEncode(SPUtility.MakeLayoutsUrlCore(web, "prjsetng.aspx", null, webRelative: true, localizable: false), allowHashParameter: false),
					text2
				})));
			}
			string format2 = "<script type=\"text/javascript\">\r\n//<![CDATA[\r\n//removeAllStatus(false);\r\nvar statusId = addStatus('{1}', '{2}');\r\nsetStatusPriColor(statusId, '{0}');\r\n//]]>\r\n</script>";
			writer.Write(string.Format(CultureInfo.InvariantCulture, format2, new object[3]
			{
				"yellow",
				text,
				stringBuilder.ToString()
			}));
		}
	}
}

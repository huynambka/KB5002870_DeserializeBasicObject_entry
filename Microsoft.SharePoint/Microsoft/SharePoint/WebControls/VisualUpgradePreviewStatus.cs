using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002426 RID: 9254
	[Obsolete("No longer used since Deferred site upgrade succeeded Visual Upgrade.")]
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class VisualUpgradePreviewStatus : WebControl
	{
		// Token: 0x06016BF9 RID: 93177 RVA: 0x008AEF20 File Offset: 0x008AD120
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			SPWeb web = SPContext.Current.Web;
			if (web == null)
			{
				return;
			}
			if (web.UIVersion == 15 && web.UIVersionConfigurationEnabled)
			{
				string text = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("VisualUpgradePreviewStatusTitle", new object[0])));
				StringBuilder stringBuilder = new StringBuilder(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("VisualUpgradePreviewStatus", new object[0]))));
				if (web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
				{
					string text2 = SPHttpUtility.HtmlEncode(SPResource.GetString("VisualUpgradePreviewStatusViewSettingsLink", new object[0]));
					string text3 = " <a href=\"{0}\">{1}</a>";
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, text3, new object[]
					{
						SPHttpUtility.UrlPathEncode(SPUtility.MakeLayoutsUrlCore(web, "prjsetng.aspx", null, true, false, 0, 0), false),
						text2
					})));
				}
				string text4 = "<script type=\"text/javascript\">\r\n//<![CDATA[\r\n//removeAllStatus(false);\r\nvar statusId = addStatus('{1}', '{2}');\r\nsetStatusPriColor(statusId, '{0}');\r\n//]]>\r\n</script>";
				writer.Write(string.Format(CultureInfo.InvariantCulture, text4, new object[]
				{
					"yellow",
					text,
					stringBuilder.ToString()
				}));
			}
		}
	}
}

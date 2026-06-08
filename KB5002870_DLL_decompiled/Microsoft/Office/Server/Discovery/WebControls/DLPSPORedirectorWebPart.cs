using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SPORedirectorWebPart")]
public sealed class DLPSPORedirectorWebPart : WebPart
{
	private const string DLPPolicyPageName = "/DLPPolicies.aspx";

	private const string DLPManagementPageName = "/DLPManagement.aspx";

	private const string DLPBindingsPageName = "/DLPBindings.aspx";

	protected override void OnInit(EventArgs e)
	{
		if (Utility.IsDLPEnableHybrid())
		{
			string path = HttpContext.Current.Request.Path;
			string serverRelativeUrl = SPContext.Current.Web.ServerRelativeUrl;
			string name = CultureInfo.CurrentUICulture.Name;
			string text = "https://compliance.protection.outlook.com/Ucc/?p=DLP/DataLossPrevention.slab&mkt= " + SPHttpUtility.HtmlUrlAttributeEncode(name) + "&wa=wsignin1.0";
			if (path.Equals(SPUrlUtility.CombineUrl(serverRelativeUrl, "/DLPPolicies.aspx")))
			{
				SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
			}
			else if (path.Equals(SPUrlUtility.CombineUrl(serverRelativeUrl, "/DLPManagement.aspx")))
			{
				SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
			}
			else if (path.Equals(SPUrlUtility.CombineUrl(serverRelativeUrl, "/DLPBindings.aspx")))
			{
				SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
			}
			else
			{
				ULS.SendTraceTag(9209879u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "this page shouldn't include the DLPPSPORedirector");
			}
		}
	}
}

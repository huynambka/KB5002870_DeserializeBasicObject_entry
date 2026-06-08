using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfileAdminEditor : ProfileUI
{
	public ProfileAdminEditor()
	{
		try
		{
			HttpRequest request = HttpContext.Current.Request;
			string text = string.Empty;
			if (SPRequestParameterUtility.GetValue<string>(request, "q") != null)
			{
				text = "?q=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(request, "q"));
				if (SPRequestParameterUtility.GetValue<string>(request, "ConsoleView") != null)
				{
					text = text + "&ConsoleView=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(request, "ConsoleView"));
				}
			}
			base.DefaultReturnUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWebAndTenantCheck, "ProfMngr.aspx") + text;
			base.ShowMappedIcon = true;
			base.IsEditMode = true;
			base.FirstPageElementId = "SettingsOrReturnURL";
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890374u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileAdminEditor: Unhandled exception inside constructor: " + ex.ToString());
			throw;
		}
	}
}

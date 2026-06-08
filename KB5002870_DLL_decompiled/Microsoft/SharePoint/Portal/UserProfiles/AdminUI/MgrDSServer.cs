using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MgrDSServer : ProfileAdminPage
{
	protected PageLevelError PageLevelError1;

	protected override void OnInit(EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "__ActionDomain__", (SPRequestParameterSource)1);
		if (value != null && value.Trim().Length > 0)
		{
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "__Action__", (SPRequestParameterSource)1);
			if (value2 != null && value2.Trim().Length > 0)
			{
				switch (value2)
				{
				case "Edit":
				{
					string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
					string text = "?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value3) + "&" + SPHttpUtility.UrlKeyValueEncode("dn", value);
					AdminUIGlobal.Redirect((Page)(object)this, "EditDSServer.aspx" + text);
					break;
				}
				case "Delete":
					DeleteDC(value);
					break;
				}
			}
		}
		base.OnInit(e);
	}

	private void DeleteDC(string strDNtoDelete)
	{
		try
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
				ConnectionManager connectionManager = userProfileConfigManager.ConnectionManager;
				connectionManager[strDNtoDelete].Delete();
			}
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3572;
		}
		catch (NoJobServerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3571;
		}
		catch (ImportInProgressException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3564;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(929593653u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "MgrDSServer.DeleteDC(): {0}.", ex4);
			PageLevelError1.ErrorTextLocId = (LocStringId)3551;
		}
	}
}

using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AddDocumentToolBarButton : ToolBarButton
{
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 512u);
		base.OnInit(e);
	}

	protected override string GetHrefString()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		string uploadUrl = null;
		Guid siteId = SPContext.Current.Site.ID;
		Guid webId = SPContext.Current.Web.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb val2 = null;
				try
				{
					val2 = val.OpenWeb(webId);
					if (val2 != null)
					{
						SPFolder val3 = val2.RootFolder.SubFolders["Document Library"];
						uploadUrl = CategoryUtil.MakeUrlSiteRelative("/_layouts/upload.aspx?List=");
						uploadUrl += SPHttpUtility.UrlKeyValueEncode(val3.ContainingDocumentLibrary.ToString());
						uploadUrl += "&RootFolder=";
						uploadUrl += SPHttpUtility.UrlKeyValueEncode(val3.ServerRelativeUrl);
						uploadUrl += "&Source=";
						uploadUrl += SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.OriginalString);
					}
				}
				catch (Exception ex)
				{
					uploadUrl = null;
					ULS.SendTraceTag(897087086u, ULSCat.msoulscat_toolbar_cs_pp, ULSTraceLevel.High, "Exception occured trying to constructor upload url to \"Document Library\" list.  Disabling AddDocumentToolBarButton control." + ex.ToString());
				}
				finally
				{
					if (val2 != null)
					{
						val2.Close();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		if (uploadUrl == null)
		{
			base.Enabled = false;
			return string.Empty;
		}
		return uploadUrl;
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)2;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}
}

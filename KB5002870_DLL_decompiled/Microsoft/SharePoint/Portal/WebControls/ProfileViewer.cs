using System;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:viewprofilewebpart")]
public class ProfileViewer : ProfileUI, IDesignTimeHtmlProvider
{
	private bool m_bShowBusinessCardIfEmpty;

	[Obsolete("The business card is always visible now.")]
	public bool ShowBusinessCardIfEmpty
	{
		get
		{
			return m_bShowBusinessCardIfEmpty;
		}
		set
		{
			m_bShowBusinessCardIfEmpty = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return StringResourceManager.GetString((LocStringId)3788);
	}

	public ProfileViewer()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("ProfileViewer.ProfileViewer");
			try
			{
				SPSite site = SPContext.Current.Site;
				UserProfileApplicationProxy currentApplicationProxy = ProfileUI.CurrentApplicationProxy;
				string mySitePortalUrl = currentApplicationProxy.GetMySitePortalUrl(site.Zone, ProfileUI.CurrentPartitionId);
				if (mySitePortalUrl != null)
				{
					base.DefaultReturnUrl = PersonalSpaceGlobal.EnsureTrailingSlash(mySitePortalUrl) + "Person.aspx";
				}
				base.ShowSections = true;
				base.ShowTitle = false;
				base.ShowOnlyVisibleOnViewer = true;
				base.UseProfileStyles = true;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890376u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileViewer: Unhandled exception inside constructor: " + ex.ToString());
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			base.OnLoad(e);
			if (objLoader.IsProfileOwner && base.ReturnUrl != null && base.ReturnUrl.IndexOf(objLoader.ProfileUserEditPage) >= 0)
			{
				SetFocus("upedit");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1890377u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "ProfileViewer: Unhandled exception inside OnLoad: " + ex.ToString());
			throw;
		}
	}

	private void SetFocus(string strCtrlID)
	{
		string text = "\nobj=document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(strCtrlID) + "');\nif (obj!=null) obj.focus();";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "SetMyFocus", text);
	}
}

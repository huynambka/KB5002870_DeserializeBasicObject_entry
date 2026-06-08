using System;
using System.Drawing;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileServiceStatisticsWebPartBase : WebPartLoc, IDesignTimeHtmlProvider
{
	protected internal const string kstrHTMLProfileBodyStyle = "<tr class=\"ms-profilebody\"><td height=\"16px\">";

	protected internal const string kstrHTMLProfileBodyStyleHalf = "<tr class=\"ms-profilebody\"><td height=\"8px\">";

	protected internal const string kstrHTMLProfileBodyStyleWide = "<tr class=\"ms-profilebody\"><td height=\"16px\" colspan=2>";

	protected internal const string kstrHTMLProfileHeaderStyle = "<tr class=\"ms-profilehierarchysectionheader\"><td width=\"70%\" height=\"16px\">";

	protected internal UserProfileConfigManager m_upcm;

	internal bool m_HideWebpart;

	internal bool m_LoadFailed;

	internal bool m_Upscale;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return GetNormalDesignTimeHtml();
	}

	public UserProfileServiceStatisticsWebPartBase()
	{
		CssRegistration.Register("Themable/portal.css");
		((WebPart)this).UseDefaultStyles = false;
		((Control)(object)this).Load += LoadControl;
	}

	private void LoadControl(object sender, EventArgs e)
	{
		StopProcessingRequestIfNotNeeded();
		if (string.IsNullOrEmpty(((Part)(object)this).Title))
		{
			((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)1947);
		}
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return;
		}
		try
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				m_upcm = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
				_LoadStatusAndSettings();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702115434u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "{0}:LoadControl failed, Exception: {1}", ((object)this).GetType().Name, ex);
			m_LoadFailed = true;
		}
	}

	internal virtual void _LoadStatusAndSettings()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		((WebControl)(object)this).BackColor = Color.Transparent;
	}

	protected static void RenderSectionHeader(string sectionTitle, HtmlTextWriter writer)
	{
		if (writer != null)
		{
			writer.Write("<tr class=\"ms-profilehierarchysectionheader\"><td width=\"70%\" height=\"16px\">");
			SPHttpUtility.HtmlEncode(sectionTitle, (TextWriter)writer);
			writer.WriteLine("</td><td/></tr>");
		}
	}
}

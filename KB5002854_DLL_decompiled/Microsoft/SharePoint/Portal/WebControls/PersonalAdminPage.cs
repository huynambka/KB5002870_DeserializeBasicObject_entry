using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PersonalAdminPage : LayoutsPageBase, IPersonalPage
{
	private PersonalPageCommon m_objCommon;

	public bool IsPersonal => m_objCommon.IsPersonal;

	public SPSite PersonalSite => m_objCommon.PersonalSite;

	public SPWeb PersonalWeb => m_objCommon.PersonalWeb;

	public UserProfile Profile => m_objCommon.Profile;

	public UserProfile MyProfile => m_objCommon.MyProfile;

	public bool IsProfileError => m_objCommon.IsProfileError;

	public string PersonalSiteUrl => m_objCommon.PersonalSiteUrl;

	public string PersonalSiteLayoutsUrl => m_objCommon.PersonalSiteLayoutsUrl;

	public ProfilePropertyLoader ProfilePropertyLoader => m_objCommon.ProfilePropertyLoader;

	public SPSite HostSite => m_objCommon.HostSite;

	public SPWeb HostWeb => m_objCommon.HostWeb;

	public PersonalAdminPage()
	{
		m_objCommon = new PersonalPageCommon();
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		m_objCommon.OnInit((Page)(object)this);
		if (MyProfile != null && SPContext.Current.Web.WebTemplate.Equals("SPSPERS", StringComparison.OrdinalIgnoreCase))
		{
			string text = PersonalSpaceGlobal.EnsureTrailingSlash(SPContext.Current.Site.ServerRelativeUrl);
			string text2 = (string)MyProfile["PersonalSpace"].Value;
			if (text2 == null || text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) < 0)
			{
				ULS.SendTraceTag(2474891u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "UnauthorizedAccessException occurred in PersonalAdminPage.OnInit ({0})", SPAlternateUrl.ContextUri.PathAndQuery);
				SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
			}
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		ContentPlaceHolder contentPlaceHolder = (ContentPlaceHolder)((Page)this).Master.FindControl("PlaceHolderLeftNavBar");
		if (contentPlaceHolder != null)
		{
			SPLinkButton val = (SPLinkButton)contentPlaceHolder.FindControl("idNavLinkViewAll");
			if (val != null && PersonalWeb != null)
			{
				val.NavigateUrl = PersonalWeb.Url + "/_layouts/viewlsts.aspx";
			}
			SPLinkButton val2 = (SPLinkButton)contentPlaceHolder.FindControl("idNavLinkRecycleBin");
			if (val2 != null && PersonalWeb != null)
			{
				val2.NavigateUrl = PersonalWeb.Url + "/_layouts/recyclebin.aspx";
			}
			SPLinkButton val3 = (SPLinkButton)contentPlaceHolder.FindControl("idNavLinkSiteHierarchy");
			if (val3 != null && PersonalWeb != null)
			{
				val3.NavigateUrl = PersonalWeb.Url + "/_layouts/viewlsts.aspx";
			}
			SPHierarchyDataSourceControl val4 = (SPHierarchyDataSourceControl)contentPlaceHolder.FindControl("TreeViewDataSource");
			if (val4 != null && PersonalWeb != null)
			{
				val4.Web = PersonalWeb;
				val4.RootWebId = PersonalWeb.ID.ToString();
				val4.RootContextObject = null;
			}
			SiteMapDataSource siteMapDataSource = (SiteMapDataSource)contentPlaceHolder.FindControl("QuickLaunchSiteMap");
			if (siteMapDataSource != null && PersonalWeb != null)
			{
				siteMapDataSource.ShowStartingNode = false;
			}
			if (val != null && PersonalWeb == null)
			{
				((Control)(object)val).Visible = false;
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
		m_objCommon.Dispose();
	}

	protected override void OnUnload(EventArgs e)
	{
		((Control)this).OnUnload(e);
		m_objCommon.Dispose();
	}
}

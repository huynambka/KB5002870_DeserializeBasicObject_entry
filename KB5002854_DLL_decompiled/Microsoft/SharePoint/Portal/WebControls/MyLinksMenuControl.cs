using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MyLinksMenuControl : ToolBarMenuButton, IPreRenderOverride, IDesignTimeHtmlProvider
{
	private bool? m_isV4Mode = null;

	private SocialItemType m_availableSocialItem;

	private bool IsV4Mode
	{
		get
		{
			if (!m_isV4Mode.HasValue)
			{
				m_isV4Mode = SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.UIVersion >= 4;
			}
			return m_isV4Mode.Value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((ToolBarMenuButton)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((ToolBarMenuButton)this).OnPreRender(e);
		SetControl();
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.SocialRibbon.js", false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void OnPreRenderOverride(EventArgs arguments)
	{
		((Control)(object)this).OnPreRender(arguments);
	}

	public void SetControl()
	{
		if (((Control)(object)this).Page.IsCallback)
		{
			return;
		}
		try
		{
			if (SPServiceContext.Current == (SPServiceContext)null || !UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
			{
				((Control)(object)this).Visible = false;
				return;
			}
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			if (!proxy.CheckUserAccess(SPServiceContext.Current, UserProfileApplicationUserRights.UsePersonalFeatures))
			{
				((Control)(object)this).Visible = false;
				return;
			}
			((ToolBarMenuButton)this).MenuControl.MenuFormat = (MenuFormat)2;
			((ToolBarMenuButton)this).MenuTemplateControl.LargeIconMode = true;
		}
		catch (UserProfileException ex)
		{
			ULS.SendTraceTag(1668101941u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Failed to check user access from user profile application: {0}", ex);
			((Control)(object)this).Visible = false;
			return;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(930642544u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "MyLinksMenuControl: Error initializing data: {0}.", ex2);
			((Control)(object)this).Visible = false;
			return;
		}
		((ToolBarMenuButton)this).MenuControl.Text = StringResourceManager.GetString((LocStringId)7078);
		((ToolBarMenuButton)this).MenuControl.HoverCellActiveCssClass = "ms-SpLinkButtonActive ms-welcomeMenu s4-mySiteMenu";
		((ToolBarMenuButton)this).MenuControl.HoverCellInActiveCssClass = "ms-SpLinkButtonInActive ms-welcomeMenu s4-mySiteMenu";
		if (IsV4Mode)
		{
			((ToolBarMenuButton)this).MenuControl.MenuFormat = (MenuFormat)5;
			((ToolBarMenuButton)this).MenuControl.UseDivForMenu = false;
			((ToolBarMenuButton)this).MenuControl.ArrowImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";
			((ToolBarMenuButton)this).MenuControl.ArrowImageWidth = 5;
			((ToolBarMenuButton)this).MenuControl.ArrowImageHeight = 3;
			((ToolBarMenuButton)this).MenuControl.ArrowImageOffsetX = 0;
			((ToolBarMenuButton)this).MenuControl.ArrowImageOffsetY = 372;
			((ToolBarMenuButton)this).MenuControl.HoverArrowImageUrl = "/_layouts/15/images/mossfgimg.png?rev=43";
			((ToolBarMenuButton)this).MenuControl.HoverArrowImageWidth = 5;
			((ToolBarMenuButton)this).MenuControl.HoverArrowImageHeight = 3;
			((ToolBarMenuButton)this).MenuControl.HoverArrowImageOffsetX = 0;
			((ToolBarMenuButton)this).MenuControl.HoverArrowImageOffsetY = 375;
		}
	}

	public override string GetDesignTimeHtml()
	{
		SetControl();
		((Control)(object)this).EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((Control)(object)this).Render(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MyLinksMenuControl.CreateChildControls");
		try
		{
			((ToolBarMenuButton)this).CreateChildControls();
			if (!MyLinksUserControlHelpers.VisibleMySiteLink())
			{
				((Control)(object)this).Visible = false;
				return;
			}
			ControlCollection controls = ((Control)(object)((ToolBarMenuButton)this).MenuTemplateControl).Controls;
			AddMySiteLinkToMenu(controls);
			controls.Add((Control)new MenuSeparatorTemplate());
			m_availableSocialItem = SocialDataGlobal.GetAvailableSocialItemType(((Control)(object)this).Context);
			Uri thoughtsUrl = SocialDataGlobal.GetThoughtsUrl(((Control)(object)this).Context);
			if (m_availableSocialItem != SocialItemType.None && null != thoughtsUrl)
			{
				MenuItemTemplate val2 = new MenuItemTemplate();
				val2.Text = StringResourceManager.GetString((LocStringId)7089);
				val2.Description = StringResourceManager.GetString((LocStringId)7090);
				val2.ClientOnClickNavigateUrl = thoughtsUrl.AbsoluteUri;
				controls.Add((Control)(object)val2);
			}
			if (m_availableSocialItem != SocialItemType.None)
			{
				MenuItemTemplate val3 = new MenuItemTemplate();
				val3.Text = StringResourceManager.GetString((LocStringId)7092);
				val3.Description = StringResourceManager.GetString((LocStringId)7093);
				Uri pageUri = SocialItemUrlNormalizer.GetPageUri(((Control)(object)this).Context);
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				if (contextWeb != null && contextWeb.UIVersion < 4)
				{
					string v4BookmarkletUrl = SocialUIHelper.GetV4BookmarkletUrl();
					val3.ClientOnClickNavigateUrl = "javascript:var%20d=document,l=d.location,e=encodeURIComponent,n=(typeof(GetPageNormalizedUrl)=='function'?GetPageNormalizedUrl():l.href),u='" + SPHttpUtility.EcmaScriptStringLiteralEncode(v4BookmarkletUrl) + "?DisplayUrl='+e(l.href)+'&Url='+e(n)+'&Title='+e(d.title);OpenSocialDialog=function(){if(!window.open(u,null,'toolbar=0,status=0,resizable=0,scrollbars=1,width=650,height=400'))l.href=u};OpenSocialDialog();void(0)";
				}
				else
				{
					val3.ClientOnClickScript = BuildOpenTRCScript(pageUri, 0.ToString(CultureInfo.InvariantCulture));
				}
				controls.Add((Control)(object)val3);
			}
			if (thoughtsUrl != null)
			{
				MenuItemTemplate val4 = new MenuItemTemplate();
				val4.Text = StringResourceManager.GetString((LocStringId)7094);
				val4.Description = StringResourceManager.GetString((LocStringId)7095);
				val4.ClientOnClickNavigateUrl = thoughtsUrl.AbsoluteUri;
				controls.Add((Control)(object)val4);
			}
			controls.Add((Control)new MenuSeparatorTemplate());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718903607u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "MyLinksMenuControl: Error creating child controls: {0}.", ex);
			((Control)(object)this).Visible = false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string BuildOpenTRCScript(Uri uri, string mode)
	{
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(uri.AbsoluteUri);
		string function = "function(){OpenTRC('" + text + "', document.title, " + mode + ");}";
		string scriptFile = "SocialData.js";
		string type = "OpenTRC";
		string result = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(function, scriptFile, type);
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(((Control)(object)this).Page);
		return result;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		try
		{
			((ToolBarMenuButton)this).Render(writer);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930642545u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Exception occurred while rendering MyLinksMenuControl: {0}.", ex);
		}
	}

	private bool AddMySiteLinkToMenu(ControlCollection menuItems)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		if (!MyLinksUserControlHelpers.VisibleMySiteLink())
		{
			return false;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		if (((Control)(object)this).Page is IPersonalPage personalPage && HttpContext.Current.Request.FilePath.EndsWith("/default.aspx", StringComparison.OrdinalIgnoreCase))
		{
			text = (string)personalPage.MyProfile["SPS-OWAUrl"].Value;
		}
		if (string.IsNullOrEmpty(text))
		{
			text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)1735));
			text3 = PersonalSpaceGlobal.EnsureTrailingSlash(new UserProfileManager().MySiteHostUrl) + "default.aspx";
		}
		else
		{
			text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4587));
			text3 = text;
		}
		MenuItemTemplate val = new MenuItemTemplate();
		val.Text = text2;
		val.ClientOnClickNavigateUrl = text3;
		val.Description = StringResourceManager.GetString((LocStringId)1736);
		menuItems.Add((Control)(object)val);
		return true;
	}

	internal static bool AddMembershipsToMenu(ICollection<Control> menuItems, MembershipManager memberships)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		bool flag = false;
		string imageUrl = "/_layouts/images/myshrpts.gif";
		try
		{
			Membership[] items = memberships.GetItems();
			if (items.Length > 0)
			{
				SubMenuTemplate val = null;
				Membership[] array = items;
				foreach (Membership membership in array)
				{
					if (membership.MembershipGroup.Source == MembershipSource.SharePointSite)
					{
						if (!flag)
						{
							val = new SubMenuTemplate();
							val.ImageUrl = imageUrl;
							val.Text = StringResourceManager.GetString((LocStringId)7078);
							val.Description = StringResourceManager.GetString((LocStringId)7079);
							menuItems.Add((Control)(object)val);
							flag = true;
						}
						MenuItemTemplate val2 = new MenuItemTemplate();
						val2.Text = membership.MembershipGroup.DisplayName;
						val2.ClientOnClickNavigateUrl = membership.MembershipGroup.Url;
						((Control)(object)val).Controls.Add((Control)(object)val2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593959u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error adding memberships to menu, ignoring: {0}.", ex);
		}
		return flag;
	}
}

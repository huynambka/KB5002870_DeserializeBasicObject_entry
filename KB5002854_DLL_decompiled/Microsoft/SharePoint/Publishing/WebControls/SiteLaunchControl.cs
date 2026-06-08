using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SiteLaunchControl : WebControl
{
	private const string SiteLaunchOnlineImage = "sitelaunchsharedanonymously.png";

	private const string SiteLaunchOfflineImage = "sitelaunchunshared.png";

	private const string OnlineImageKey = "sitelaunchsharedanonymously";

	private const string OfflineImageKey = "sitelaunchunshared";

	protected override void OnPreRender(EventArgs e)
	{
		InitSiteLaunchRibbon();
		base.OnPreRender(e);
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Invalid comparison between Unknown and I4
		try
		{
			SPRibbon current = SPRibbon.GetCurrent(Page);
			if (current != null && ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)1073741824))
			{
				Guid guid = new Guid("11B17BEC-1CED-43BB-AA88-B758B0B26CBE");
				if (!SPKillSwitch.IsActivated(guid, "3/15/2017", "PeopleHD_PublicSitesRemoveBanner"))
				{
					string value = "<script type=\"text/javascript\">\r\n//<![CDATA[\r\nfunction renderRemoveSiteBanner() {\r\n    var mainArea = document.getElementById(\"s4-workspace\");\r\n    var bannerElement = document.createElement(\"div\");\r\n    var linkElement = document.createElement(\"a\");\r\n    linkElement.style.color = \"red\";\r\n    linkElement.href = \"https://support.microsoft.com/help/3027254\";\r\n    linkElement.innerText = '" + Resources.GetString("SmallBusinessWebsiteRemoveReminder") + "';\r\n    bannerElement.style.textAlign = \"center\";\r\n    bannerElement.style.fontSize = \"18pt\";\r\n    bannerElement.style.fontWeight = \"bold\";\r\n    bannerElement.style.backgroundColor = \"rgba(239, 239, 239, 0.84)\";\r\n    bannerElement.appendChild(linkElement);\r\n    mainArea.parentElement.insertBefore(bannerElement, mainArea);\r\n}\r\n_spBodyOnLoadFunctionNames.push('renderRemoveSiteBanner');\r\n//]]>\r\n</script>";
					writer.Write(value);
				}
				bool flag = false;
				try
				{
					SPSiteSubscription siteSubscription = SPContext.Current.Site.SiteSubscription;
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
					settings.TryGetProperty("_fast_extendanon", ref flag);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22140680u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Failed to get subscription settings: {0}, {1}", ex.GetType(), ex.StackTrace);
				}
				Guid guid2 = new Guid("A0E3F308-C81B-4EAA-A0D5-868D46B5025D");
				bool flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PublicSitesHideAnonymousEOL) || (!SPKillSwitch.IsActivated(guid2, "3/15/2017", "PeopleHD_PublicSitesShowAnonymousEOL") && !flag);
				ULS.SendTraceTag(22140681u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Render make site public: {0}, site extended: {1}", flag2, flag);
				if (!flag2)
				{
					bool flag3 = (int)SPContext.Current.Web.AnonymousState == 2;
					string text = (flag3 ? Resources.GetString("SmallBusinessWebsiteAccessControlMakePrivateDialogTitle") : Resources.GetString("SmallBusinessWebsiteAccessControlMakePublicDialogTitle"));
					string text2 = (flag3 ? Resources.GetString("SmallBusinessWebsiteAccessControlPublicDialogDescription") : Resources.GetString("SmallBusinessWebsiteAccessControlPrivateDialogDescription"));
					string text3 = "/" + SPUtility.ContextLayoutsFolder + "/images/";
					string text4 = (flag3 ? SPUtility.GetThemedImageUrl(text3 + "sitelaunchsharedanonymously.png", "sitelaunchsharedanonymously") : SPUtility.GetThemedImageUrl(text3 + "sitelaunchunshared.png", "sitelaunchunshared"));
					writer.Write("<a id=\"site_launch_button\" title=\"" + text2 + "\" class=\"ms-promotedActionButton\" href=\"#\" onclick=\"javascript:ToggleSBWSiteAccessControl();return false;\" >");
					writer.Write("<img class=\"ms-promotedActionButton-icon\" src=\"" + text4 + "\" alt=\"" + text + "\"/>");
					writer.Write("<span class=\"ms-promotedActionButton-text\">" + text + "</span>");
					writer.Write("</a>");
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(22140682u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed rendering Public Site site launcher: {0}, {1}", ex2.GetType(), ex2.StackTrace);
		}
		base.RenderContents(writer);
	}

	private void InitSiteLaunchRibbon()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null && ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)1073741824))
		{
			int num = (((int)SPContext.Current.Web.AnonymousState != 0) ? 1 : 0);
			string text = string.Format(CultureInfo.InvariantCulture, "function OpenAccessControlPopUp()\r\n\t\t        {{\r\n\t\t\t        if (_spPageContextInfo.webServerRelativeUrl != null) \r\n                    {{\r\n\t\t\t            var siteurl = _spPageContextInfo.webServerRelativeUrl;\r\n\t\t\t            if (siteurl.charAt(siteurl.length - 1) != '/') \r\n                        {{\r\n\t\t\t\t            siteurl = siteurl + '/';\r\n\t\t\t            }}\r\n\t\t\t        }}\r\n\t\t\t        if ({0} == '1')\r\n\t\t\t        {{\r\n\t\t\t\t        OpenPopUpPage(siteurl + '_layouts/15/websiteaccesscontroldialog.aspx?stage=makeprivate',function(){{RefreshSBWSiteAccessControl('1');}}); \r\n\t\t\t        }}\r\n\t\t\t        else\r\n\t\t\t        {{\r\n\t\t\t\t        OpenPopUpPage(siteurl + '_layouts/15/websiteaccesscontroldialog.aspx?stage=draft',function(){{RefreshSBWSiteAccessControl('0');}}); \r\n\t\t\t        }}\r\n\t\t        }}\r\n\t\t        function RefreshSBWSiteAccessControl(sbwFlag)\r\n\t\t        {{\r\n\t\t\t        if (typeof(g_sbwSiteLaunchRibbonFlag) != 'undefined' && sbwFlag != g_sbwSiteLaunchRibbonFlag)\r\n\t\t\t        {{\r\n\t\t\t\t        location.reload(true);\r\n\t\t\t        }}\r\n\t\t        }}\r\n\r\n\t\t        function ToggleSBWSiteAccessControl() \r\n\t\t        {{\t\t\t\r\n\t\t\t\t    EnsureScriptFunc('callout.js', 'Callout', function()\r\n\t\t\t\t    {{\r\n                        var sbwControl = document.getElementById('site_launch_button');\r\n\t\t\t            if (sbwControl == null)\r\n\t\t\t            {{\r\n\t\t\t\t            return;\t\r\n\t\t\t            }}\r\n\t\t\t\t\t    var accessControlCallout = CalloutManager.getFromLaunchPointIfExists(sbwControl);\r\n\t\t\t\t\t    if (accessControlCallout == null)\r\n\t\t\t\t\t    {{\r\n\t\t\t\t\t\t    var calloutContent=[];\r\n\t\t\t\t\t\t    if ({0} == '1')\r\n\t\t\t\t\t\t    {{\r\n\t\t\t\t\t\t\t    calloutContent.push('<div id=\"sbwCallOutDiv\"><h2 class=\"ms-dlg-heading\">{1}</h2><p>{2}</p></div>');\r\n\t\t\t\t\t\t    }}\r\n\t\t\t\t\t\t    else\r\n\t\t\t\t\t\t    {{\r\n\t\t\t\t\t\t\t    calloutContent.push('<div id=\"sbwCallOutDiv\"><h2 class=\"ms-dlg-heading\">{3}</h2><p>{4}</p></div>');\r\n\t\t\t\t\t\t    }}\r\n\t\t\t\t\t\t    accessControlCallout = CalloutManager.createNew({{\r\n\t\t\t\t\t\t\t    launchPoint: sbwControl,\r\n\t\t\t\t\t\t\t    ID: 'CallOut_SBW_AccessControl',\r\n\t\t\t\t\t\t\t    openOptions : {{ event: 'none', showCloseButton: true, closeCalloutOnBlur: true }},\r\n                                contentWidth: 400, \r\n\t\t\t\t\t\t\t    content: calloutContent.join('')\r\n\t\t\t\t\t\t    }});\r\n\t\t\t\t\t\t    if ({0} == '1')\r\n\t\t\t\t\t\t    {{\r\n\t\t\t\t\t\t\t    accessControlCallout.addAction(\r\n\t\t\t\t\t\t\t\t    new CalloutAction({{\r\n\t\t\t\t\t\t\t\t\t    text:'{5}',\r\n\t\t\t\t\t\t\t\t\t    onClickCallback:OpenAccessControlPopUp\r\n\t\t\t\t\t\t\t\t    }})\r\n\t\t\t\t\t\t\t    );\r\n\t\t\t\t\t\t    }}\r\n\t\t\t\t\t\t    else \r\n\t\t\t\t\t\t    {{\r\n\t\t\t\t\t\t\t    accessControlCallout.addAction(\r\n\t\t\t\t\t\t\t\t    new CalloutAction({{\r\n\t\t\t\t\t\t\t\t\t    text: '{6}',\r\n\t\t\t\t\t\t\t\t\t    onClickCallback:OpenAccessControlPopUp\r\n\t\t\t\t\t\t\t\t    }})\r\n\t\t\t\t\t\t\t    );\r\n\t\t\t\t\t\t    }}\r\n\t\t\t\t\t    }}\r\n\t\t\t\t\t    accessControlCallout.toggle();\r\n\t\t\t\t    }});\r\n\r\n\t\t        }}", num, SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmallBusinessWebsiteAccessControlCallOutPublicStatusText")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmallBusinessWebsiteAccessControlPublicDialogDescription")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmallBusinessWebsiteAccessControlCallOutPrivateStatusText")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmallBusinessWebsiteAccessControlPrivateDialogDescription")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmallBusinessWebsiteAccessControlMakePrivateDialogTitle")), SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("SmallBusinessWebsiteAccessControlMakePublicDialogTitle")));
			SPPageContentManager.RegisterStartupScript(Page, typeof(SmallBusinessWebsiteConsoleAction), "SBWSiteLaunchRibbonFlag", text);
		}
	}
}

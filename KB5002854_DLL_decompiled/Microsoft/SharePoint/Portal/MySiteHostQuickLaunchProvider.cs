using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MySiteHostQuickLaunchProvider : SPNavigationProvider
{
	private const string OWNERPROFILE = "MySiteHostQuickLaunchProvider_OwnerProfile";

	private const string PERSONALWEB = "MySiteHostQuickLaunchProvider_PersonalWeb";

	private const string HOSTWEB = "MySiteHostQuickLaunchProvider_Web";

	private const string CURRENTNODE = "MySiteHostQuickLaunchProvider_CurrentNode";

	private const string HOSTWEBINITIALIZED = "MySiteHostQuickLaunchProvider_Initialized";

	private static UserProfile OwnerProfile
	{
		get
		{
			return GetContext<UserProfile>("MySiteHostQuickLaunchProvider_OwnerProfile");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteHostQuickLaunchProvider_OwnerProfile"] = value;
			}
		}
	}

	private static SPWeb PersonalWeb
	{
		get
		{
			if (HttpContext.Current.Handler is IPersonalPage personalPage)
			{
				return personalPage.PersonalWeb;
			}
			return GetContext<SPWeb>("MySiteHostQuickLaunchProvider_PersonalWeb");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteHostQuickLaunchProvider_PersonalWeb"] = value;
			}
		}
	}

	private static SPWeb HostWeb
	{
		get
		{
			if (HttpContext.Current.Handler is IPersonalPage personalPage)
			{
				return personalPage.HostWeb;
			}
			return GetContext<SPWeb>("MySiteHostQuickLaunchProvider_Web");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteHostQuickLaunchProvider_Web"] = value;
			}
		}
	}

	protected override SPWeb Web
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			Initialize();
			if (HostWeb == null)
			{
				return ((SPNavigationProvider)this).Web;
			}
			return HostWeb;
		}
	}

	private static SiteMapNode SelectedNode
	{
		get
		{
			return GetContext<SiteMapNode>("MySiteHostQuickLaunchProvider_CurrentNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteHostQuickLaunchProvider_CurrentNode"] = value;
			}
		}
	}

	internal static bool HasPersonalBlog => WebHasPersonalBlog(PersonalWeb);

	public override SiteMapNode CurrentNode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (HostWeb == null || OwnerProfile == null)
			{
				return ((SPNavigationProvider)this).CurrentNode;
			}
			return SelectedNode;
		}
	}

	protected override bool IsEditable => false;

	private static T GetContext<T>(string key)
	{
		if (HttpContext.Current == null)
		{
			return default(T);
		}
		object obj = HttpContext.Current.Items[key];
		if (obj != null)
		{
			return (T)obj;
		}
		return default(T);
	}

	internal static bool WebHasPersonalBlog(SPWeb personalWeb)
	{
		if (personalWeb != null)
		{
			return !string.IsNullOrEmpty(((StringDictionary)(object)personalWeb.Properties)["urn:schemas-microsoft-com:sharepoint:portal:profile:BlogWebId"]);
		}
		return false;
	}

	private static void Initialize()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		object obj = HttpContext.Current.Items["MySiteHostQuickLaunchProvider_Initialized"];
		if (obj != null)
		{
			return;
		}
		HostWeb = null;
		PersonalWeb = null;
		SelectedNode = null;
		OwnerProfile = IdentityControl.GetOwnerProfile(HttpContext.Current.Handler as Page, SPControl.GetContextWeb(HttpContext.Current));
		if (OwnerProfile != null)
		{
			IPersonalPage personalPage = HttpContext.Current.Handler as IPersonalPage;
			if (personalPage == null)
			{
				SPSite personalSite = OwnerProfile.PersonalSite;
				if (personalSite != null)
				{
					PersonalWeb = personalSite.OpenWeb();
				}
				SPSite val = new SPSite(OwnerProfile.UserProfileManager.MySiteHostUrl);
				if (val != null)
				{
					SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
					HostWeb = ((contextSite != null && contextSite.ID == val.ID) ? contextSite.RootWeb : val.RootWeb);
				}
			}
		}
		HttpContext.Current.Items["MySiteHostQuickLaunchProvider_Initialized"] = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode parent)
	{
		if (parent == null)
		{
			return null;
		}
		if (HostWeb == null || OwnerProfile == null)
		{
			return ((SPNavigationProvider)this).GetChildNodes(parent);
		}
		SiteMapNodeCollection siteMapNodeCollection = null;
		if (OwnerProfile != null)
		{
			if (OwnerProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Guest))
			{
				return siteMapNodeCollection;
			}
			bool flag = OwnerProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Storage);
			bool flag2 = OwnerProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Social);
			string text = SPUrlUtility.CombineUrl(OwnerProfile.UserProfileManager.MySiteHostUrl, "Default.aspx").ToUpperInvariant();
			if (parent.Key == ((SiteMapProvider)(object)this).GetRootNodeCore().Key)
			{
				siteMapNodeCollection = new SiteMapNodeCollection();
				if (!OwnerProfile.IsSelf)
				{
					AddProfileNode(siteMapNodeCollection, isSelf: false);
					if (flag && !OwnerProfile.IsPersonalSiteHybridRemote)
					{
						AddDocumentsNode(siteMapNodeCollection);
					}
					AddPeopleNode(siteMapNodeCollection, isSelf: false);
					if (HasPersonalBlog)
					{
						AddBlogNode(PersonalWeb, (SiteMapProvider)(object)this, siteMapNodeCollection, redirect: false);
					}
				}
				else
				{
					siteMapNodeCollection = new SiteMapNodeCollection();
					bool flag3 = UserProfileGlobal.SupportsPersonImmersiveView();
					string text2 = SPUrlUtility.CombineUrl(OwnerProfile.UserProfileManager.MySiteHostUrl, "Person.aspx");
					foreach (SiteMapNode childNode in ((SPNavigationProvider)this).GetChildNodes(parent))
					{
						if (flag2 || string.IsNullOrWhiteSpace(childNode.Url) || !text.EndsWith(childNode.Url.ToUpperInvariant(), StringComparison.CurrentCulture))
						{
							if (flag3 && !string.IsNullOrWhiteSpace(childNode.Url) && text2.EndsWith(childNode.Url, StringComparison.OrdinalIgnoreCase))
							{
								AddProfileNode(siteMapNodeCollection, isSelf: true);
								continue;
							}
							siteMapNodeCollection.Add(childNode);
							UpdateCurrentNode(childNode);
						}
					}
					if (!flag2)
					{
						AddPeopleNode(siteMapNodeCollection, isSelf: true);
					}
					if (flag)
					{
						AddBlogNode(PersonalWeb, (SiteMapProvider)(object)this, siteMapNodeCollection, redirect: true);
					}
				}
				AddAppsNode(siteMapNodeCollection);
			}
		}
		else
		{
			siteMapNodeCollection = new SiteMapNodeCollection();
			foreach (SiteMapNode childNode2 in ((SPNavigationProvider)this).GetChildNodes(parent))
			{
				siteMapNodeCollection.Add(childNode2);
				UpdateCurrentNode(childNode2);
			}
		}
		return siteMapNodeCollection;
	}

	internal static void UpdateCurrentNode(SiteMapNode node)
	{
		string url = node.Url;
		if (PersonalWeb != null && url.IndexOf("MySite.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			if (IsPointingToCurrentList(node) || IsPointingToCurrentStaticPage(node))
			{
				SelectedNode = node;
			}
			return;
		}
		string text = HttpUtility.UrlDecode(SPAlternateUrl.ContextUri.AbsolutePath);
		if (!string.IsNullOrEmpty(url) && text.IndexOf(HttpUtility.UrlDecode(url), StringComparison.OrdinalIgnoreCase) >= 0)
		{
			SelectedNode = node;
		}
	}

	private static bool IsPointingToCurrentStaticPage(SiteMapNode node)
	{
		string text = HttpUtility.UrlDecode(SPAlternateUrl.ContextUri.AbsoluteUri);
		if (node.Url.Contains("AllTasks") && text.IndexOf(HttpUtility.UrlDecode("Highlights.aspx"), StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	private static bool IsPointingToCurrentList(SiteMapNode node)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		SPList list = SPContext.Current.List;
		SPViewContext viewContext = SPContext.Current.ViewContext;
		if (list != null && viewContext != null)
		{
			SPView view = viewContext.View;
			if (view != null)
			{
				string url = node.Url;
				if ((int)list.BaseTemplate == 700)
				{
					if (url.Contains("AllDocuments") && view.BaseViewID != "54")
					{
						return true;
					}
					if (url.Contains("SharedDocuments") && view.BaseViewID == "54")
					{
						return true;
					}
				}
				else if ((int)list.BaseTemplate == 550)
				{
					if ((url.Contains("FollowedDocuments") || url.Contains("FollowedContent")) && view.BaseViewID == "1")
					{
						return true;
					}
					if (url.Contains("AllSites") && view.BaseViewID == "2")
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static void AddChildNode(SiteMapProvider owner, SiteMapNodeCollection children, string nodeUrl, string nodeTitle)
	{
		if (!string.IsNullOrEmpty(nodeUrl) && !string.IsNullOrEmpty(nodeTitle))
		{
			SiteMapNode siteMapNode = new SiteMapNode(owner, Guid.NewGuid().ToString("N"), nodeUrl, nodeTitle, nodeTitle);
			children.Add(siteMapNode);
			UpdateCurrentNode(siteMapNode);
		}
	}

	internal void AddChildNode(SiteMapNodeCollection children, string nodeUrl, string nodeTitle)
	{
		AddChildNode((SiteMapProvider)(object)this, children, nodeUrl, nodeTitle);
	}

	internal void AddDocumentsNode(SiteMapNodeCollection children)
	{
		if (PersonalWeb != null)
		{
			string mySiteDocumentLibraryFullUrl = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryFullUrl(PersonalWeb, skip15CompatibilityCheck: true);
			if (!string.IsNullOrEmpty(mySiteDocumentLibraryFullUrl))
			{
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_Documents_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
				AddChildNode(children, mySiteDocumentLibraryFullUrl, localizedString);
			}
		}
	}

	internal static void AddBlogNode(SPWeb personalWeb, SiteMapProvider owner, SiteMapNodeCollection children, bool redirect)
	{
		if (SocialUtility.CanUseSocialFeatures(SPContext.Current) && personalWeb != null)
		{
			string text = null;
			text = ((!redirect) ? SPUrlUtility.CombineUrl(personalWeb.Url, "blog") : SPUrlUtility.CombineUrl(OwnerProfile.UserProfileManager.MySiteHostUrl, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, "MySite.aspx?Blog=1")));
			if (!string.IsNullOrEmpty(text))
			{
				string stringWithCultureInfo = StringResourceManager.GetStringWithCultureInfo("MySiteBlog_Name", CultureInfo.CurrentUICulture);
				AddChildNode(owner, children, text, stringWithCultureInfo);
			}
		}
	}

	internal void AddPeopleNode(SiteMapNodeCollection children, bool isSelf)
	{
		if (SocialUtility.CanUseSocialFeatures(SPContext.Current))
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_People_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			string text = SPUrlUtility.CombineUrl(OwnerProfile.UserProfileManager.MySiteHostUrl, "MyPeople.aspx");
			if (!isSelf)
			{
				text = UrlUtility.SafeAppendQueryStringParameter(text, "accountname", (string)OwnerProfile["AccountName"].Value);
			}
			AddChildNode(children, text, localizedString);
		}
	}

	internal void AddProfileNode(SiteMapNodeCollection children, bool isSelf)
	{
		string text = SPUrlUtility.CombineUrl(OwnerProfile.UserProfileManager.MySiteHostUrl, UserProfileGlobal.GetProfilePage());
		string text2 = null;
		checked
		{
			if (!isSelf)
			{
				string text3 = (string)OwnerProfile["PreferredName"].Value;
				text3 = SearchCommon.TrimAndChopStringBySize(text3, 50);
				string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_ProfileNotSelf_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				text2 = string.Format(CultureInfo.CurrentUICulture, localizedString, new object[1] { text3 });
				text = UrlUtility.SafeAppendQueryStringParameter(text, "accountname", (string)OwnerProfile["AccountName"].Value);
			}
			else
			{
				text2 = SPUtility.GetLocalizedString("$Resources:spscore,GlobalQuickLaunch_Profile_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			AddChildNode(children, text, text2);
		}
	}

	internal void AddAppsNode(SiteMapNodeCollection children)
	{
		if (PersonalWeb != null && PersonalWeb.Site.WebApplication.IsUserLicensedForEntity("MySites"))
		{
			string text = "$Resources:spscore,GlobalQuickLaunch_Apps_Text;";
			string localizedString = SPUtility.GetLocalizedString(text, "spscore", checked((uint)CultureInfo.CurrentUICulture.LCID));
			string nodeUrl = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(PersonalWeb), "viewlsts.aspx");
			AddChildNode(children, nodeUrl, localizedString);
		}
	}
}

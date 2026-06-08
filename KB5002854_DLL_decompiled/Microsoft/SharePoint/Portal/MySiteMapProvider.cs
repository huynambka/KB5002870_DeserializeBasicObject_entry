using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MySiteMapProvider : SPNavigationProvider
{
	private const string PINNEDSTATE = "PinnedState";

	private const string PINNED = "Pinned";

	private const string UNPINNED = "Unpinned";

	private const string CURRENTNODE = "MySiteMapProvider_CurrentNode";

	private const string ROOTNODE = "MySiteMapProvider_RootNode";

	private static SiteMapNode Current
	{
		get
		{
			return (SiteMapNode)_GetContextValue("MySiteMapProvider_CurrentNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteMapProvider_CurrentNode"] = value;
			}
		}
	}

	private static SiteMapNode Root
	{
		get
		{
			return (SiteMapNode)_GetContextValue("MySiteMapProvider_RootNode");
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["MySiteMapProvider_RootNode"] = value;
			}
		}
	}

	public override SiteMapNode CurrentNode
	{
		get
		{
			if (Current == null)
			{
				((SiteMapProvider)(object)this).GetRootNodeCore();
			}
			return Current;
		}
	}

	private static object _GetContextValue(string key)
	{
		if (HttpContext.Current == null)
		{
			return null;
		}
		return HttpContext.Current.Items[key];
	}

	public MySiteMapProvider()
	{
		ULS.SendTraceTag(913388650u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Constructing MySiteMapProvider");
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("MySiteMapProvider.GetChildNodes");
		try
		{
			if (node == null)
			{
				return null;
			}
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
			UserProfile userProfile = profileLoader.GetUserProfile();
			if (node.Key == ((SiteMapProvider)(object)this).GetRootNodeCore().Key)
			{
				return PopulateChildNodes(userProfile, node);
			}
			SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
			try
			{
				if (userProfile.PersonalizationLinks.DefaultPolicy.PrivacyPolicy == PrivacyPolicy.Disabled)
				{
					return siteMapNodeCollection;
				}
				string text = node["PinnedState"];
				if (text != null)
				{
					if (text.Equals("Pinned", StringComparison.Ordinal))
					{
						string url = "javascript:" + MySiteDataSource.GetUnpinCallback(node.Url);
						string text2 = StringResourceManager.GetString((LocStringId)7040);
						SiteMapNode siteMapNode = new SiteMapNode((SiteMapProvider)(object)this, "UNPIN_" + node.Key, url, text2, "MySite-" + text2);
						siteMapNode["AllowScriptUrl"] = true.ToString();
						siteMapNodeCollection.Add(siteMapNode);
					}
					else if (text.Equals("Unpinned", StringComparison.Ordinal))
					{
						string url2 = "javascript:" + MySiteDataSource.GetPinCallback();
						string text3 = StringResourceManager.GetString((LocStringId)7039);
						SiteMapNode siteMapNode2 = new SiteMapNode((SiteMapProvider)(object)this, "PIN_" + node.Key, url2, text3, "MySite-" + text3);
						siteMapNode2["AllowScriptUrl"] = true.ToString();
						siteMapNodeCollection.Add(siteMapNode2);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701131577u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "MySiteMapProvider: Exception while creating pinning links: {0}.", ex);
			}
			return siteMapNodeCollection;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override SiteMapNode GetRootNodeCore()
	{
		if (Root == null)
		{
			Root = ((SPNavigationProvider)this).FindSiteMapNode("sid:1002");
		}
		return Root;
	}

	private SiteMapNodeCollection PopulateChildNodes(UserProfile profile, SiteMapNode parent)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		Current = null;
		SiteMapNodeCollection siteMapNodeCollection = null;
		SiteMapNode siteMapNode = null;
		if (((SPNavigationProvider)this).Web.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase) || ((SPNavigationProvider)this).Web.WebTemplate.Equals("SPSMSITE", StringComparison.OrdinalIgnoreCase))
		{
			siteMapNodeCollection = ((SPNavigationProvider)this).GetChildNodes(parent);
			SiteMapNode siteMapNode2 = null;
			foreach (SiteMapNode item in siteMapNodeCollection)
			{
				if (item.Url.IndexOf("Person.aspx", StringComparison.OrdinalIgnoreCase) > 0)
				{
					siteMapNode = item;
				}
				else if (item.Url.IndexOf("MySite.aspx", StringComparison.OrdinalIgnoreCase) > 0 && !profile.CanCreatePersonalSite)
				{
					siteMapNode2 = item;
				}
			}
			if (siteMapNode2 != null)
			{
				siteMapNodeCollection.Remove(siteMapNode2);
			}
		}
		else if (profile != null)
		{
			siteMapNodeCollection = new SiteMapNodeCollection();
			string value = UrlUtility.EnsureNoTrailingSlash(UserProfileGlobal.GetBaseMySiteUrl(profile).ToUpperInvariant());
			SPSite val = new SPSite(profile.UserProfileManager.MySiteHostUrl);
			try
			{
				SPWeb rootWeb = val.RootWeb;
				try
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					foreach (SPNavigationNode item2 in (SPBaseCollection)rootWeb.Navigation.TopNavigationBar)
					{
						SPNavigationNode val2 = item2;
						string text = SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(val2.Url);
						text = SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(text, ServerApplication.CurrentUrlZone);
						SiteMapNode siteMapNode4 = new SiteMapNode((SiteMapProvider)(object)this, text, text, val2.Title, val2.Title);
						siteMapNodeCollection.Add(siteMapNode4);
						if (text.IndexOf("MySite.aspx", StringComparison.OrdinalIgnoreCase) > 0 && contextUri.AbsoluteUri.StartsWith(value, StringComparison.OrdinalIgnoreCase))
						{
							Current = siteMapNode4;
						}
					}
				}
				finally
				{
					((IDisposable)rootWeb)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		Page page = HttpContext.Current.Handler as Page;
		if (IsProfileUrl(SPAlternateUrl.ContextUri.AbsoluteUri))
		{
			UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(page);
			if (pageProfile != null && !pageProfile.IsSelf)
			{
				string text2 = StringResourceManager.GetString((LocStringId)1743) + StringResourceManager.GetString((LocStringId)5317) + (string)pageProfile["PreferredName"].Value;
				string absoluteUri = pageProfile.PublicUrl.AbsoluteUri;
				SiteMapNode siteMapNode5 = new SiteMapNode((SiteMapProvider)(object)this, absoluteUri, absoluteUri, text2, text2);
				siteMapNodeCollection.Add(siteMapNode5);
				Current = siteMapNode5;
			}
			else if (siteMapNode != null)
			{
				Current = siteMapNode;
			}
		}
		if (SPAlternateUrl.ContextUri.AbsolutePath.IndexOf("tagprofile.aspx", StringComparison.OrdinalIgnoreCase) > 0)
		{
			string text3;
			string url;
			try
			{
				Guid guid = new Guid(page.Request[SocialTagUtility.TermIDQueryString]);
				Term term = SocialTagUtility.GetTerm(guid);
				text3 = term.Name;
				url = SocialUIHelper.CreateTagProfileUrl(SPAlternateUrl.ContextUri.AbsolutePath, guid);
			}
			catch (ArgumentNullException)
			{
				text3 = string.Empty;
				url = string.Empty;
			}
			catch (FormatException)
			{
				text3 = string.Empty;
				url = string.Empty;
			}
			string text4 = StringResourceManager.GetString((LocStringId)7537) + StringResourceManager.GetString((LocStringId)5317) + text3;
			string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
			SiteMapNode siteMapNode6 = new SiteMapNode((SiteMapProvider)(object)this, absolutePath, url, text4, text4);
			siteMapNodeCollection.Add(siteMapNode6);
			Current = siteMapNode6;
		}
		if (SPServiceContext.Current != (SPServiceContext)null && UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			try
			{
				PersonalizationLinksSyncedListLoader personalizationLinksSyncedListLoader = PersonalizationLinksSyncedListLoader.Get(SPServiceContext.Current);
				foreach (ServerLink targetedItem in personalizationLinksSyncedListLoader.GetTargetedItems())
				{
					SiteMapNode siteMapNode7 = new SiteMapNode((SiteMapProvider)(object)this, targetedItem.Url, targetedItem.Url, targetedItem.Title, targetedItem.Title);
					siteMapNodeCollection.Add(siteMapNode7);
					if (IsUrlInCurrentWeb(siteMapNode7.Url))
					{
						Current = siteMapNode7;
					}
				}
				Privacy effectivePrivacy = AsSeenBy.GetEffectivePrivacy(page);
				PersonalizationLink[] items = profile.PersonalizationLinks.GetItems(effectivePrivacy);
				foreach (PersonalizationLink personalizationLink in items)
				{
					SiteMapNode siteMapNode8 = new SiteMapNode((SiteMapProvider)(object)this, personalizationLink.Url, personalizationLink.Url, personalizationLink.Title, personalizationLink.Title);
					siteMapNodeCollection.Add(siteMapNode8);
					siteMapNode8["PinnedState"] = "Pinned";
					if (IsUrlInCurrentWeb(siteMapNode8.Url))
					{
						Current = siteMapNode8;
					}
				}
			}
			catch (UserProfileException ex3)
			{
				ULS.SendTraceTag(1701131617u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Failed to get personalization links: {0}", ex3);
			}
		}
		if (Current == null && ((SPNavigationProvider)this).Web.WebTemplate.Equals("SPSMSITE", StringComparison.OrdinalIgnoreCase))
		{
			SPWeb web = SPContext.Current.Web;
			SiteMapNode siteMapNode9 = new SiteMapNode((SiteMapProvider)(object)this, web.Url, web.Url, web.Title, web.Title);
			siteMapNodeCollection.Add(siteMapNode9);
			siteMapNode9["PinnedState"] = "Unpinned";
			Current = siteMapNode9;
		}
		return siteMapNodeCollection;
	}

	private static bool IsProfileUrl(string url)
	{
		string[] array = new string[7] { "Person.aspx", "OrganizationView.aspx", "personcontent.aspx", "thoughts.aspx", "MyContactLinks.aspx", "MyMemberships.aspx", "MyPeople.aspx" };
		string[] array2 = array;
		foreach (string value in array2)
		{
			if (url.IndexOf(value, StringComparison.OrdinalIgnoreCase) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsUrlInCurrentWeb(string compareUrl)
	{
		string url = SPContext.Current.Web.Url;
		if (compareUrl.ToUpperInvariant().Contains(url.ToUpperInvariant()))
		{
			return true;
		}
		string text = SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(url);
		string text2 = SPFarm.Local.AlternateUrlCollections.SerializeUrlForStorage(compareUrl);
		return text2.ToUpperInvariant().Contains(text.ToUpperInvariant());
	}

	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		return ((SiteMapProvider)(object)this).GetRootNodeCore();
	}
}

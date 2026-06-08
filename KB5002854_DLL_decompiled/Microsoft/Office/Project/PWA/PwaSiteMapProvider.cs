using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PwaSiteMapProvider : SPNavigationProvider
{
	private SiteMapProvider _parentSiteMapProvider;

	private SiteMapCacheManager _cacheManager;

	private object _lockToken;

	public bool MetadataInitialized { get; private set; }

	public override SiteMapProvider ParentProvider
	{
		get
		{
			return _parentSiteMapProvider;
		}
		set
		{
			lock (_lockToken)
			{
				_parentSiteMapProvider = value;
			}
		}
	}

	public override SiteMapProvider RootProvider
	{
		get
		{
			if (((SiteMapProvider)(object)this).ParentProvider != null)
			{
				return ((SiteMapProvider)(object)this).ParentProvider.RootProvider;
			}
			return (SiteMapProvider)(object)this;
		}
	}

	public override SiteMapNode RootNode
	{
		get
		{
			SiteMapValue rootNode = CurrentSiteMap.RootNode;
			return CreateSiteMapNode(rootNode.Key, rootNode.ReadUrlForReturnToClient(), rootNode.Title);
		}
	}

	public override SiteMapNode CurrentNode
	{
		get
		{
			string rawUrl = FindCurrentUrl();
			LocalizedSiteMapInfo currentSiteMap = CurrentSiteMap;
			SiteMapNode siteMapNode = FindSiteMapNodeInternal(currentSiteMap, rawUrl);
			if (siteMapNode == null)
			{
				return null;
			}
			if (IsAccessibleToUserInternal(currentSiteMap, siteMapNode, currentSiteMap.LookupSiteMapValue(siteMapNode.Key)))
			{
				return siteMapNode;
			}
			return null;
		}
	}

	protected override string EditLinksAlternateAction
	{
		get
		{
			if (!((SPNavigationProvider)this).IsEditable || PjContextOrNull == null)
			{
				return ((SPNavigationProvider)this).EditLinksAlternateAction;
			}
			if (!KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated)
			{
				return "javascript:window.location.href=unescape(\"" + PJUtility.PJEscape(PjContextOrNull.GetPWAPageUrl("Admin/SiteMap.aspx")) + "\");";
			}
			return "javascript:window.location.href='" + PjContextOrNull.GetPWAPageUrl("Admin/SiteMap.aspx") + "';";
		}
	}

	protected override bool IsEditable => IsEditableInternal();

	private PJContext PjContextOrNull
	{
		get
		{
			string key = "PJContextCreationAttemptForSiteMapFailed";
			if (HttpContext.Current.Items[key] == null)
			{
				try
				{
					return PJContext.Current;
				}
				catch (Exception)
				{
					HttpContext.Current.Items[key] = true;
				}
			}
			return null;
		}
	}

	private LocalizedSiteMapInfo CurrentSiteMap
	{
		get
		{
			if (PjContextOrNull != null)
			{
				return _cacheManager.GetSiteMap(PjContextOrNull.Site.ID, PjContextOrNull.LanguageCulture);
			}
			return _cacheManager.GetSiteMap(Guid.Empty, CultureInfo.CurrentUICulture);
		}
	}

	public PwaSiteMapProvider()
	{
		_lockToken = new object();
		ServerSettings.RegisterUpdateEventHandler(OnServerSettingsLoaded);
	}

	public override void Initialize(string name, NameValueCollection attributes)
	{
		if (attributes == null)
		{
			throw new ArgumentNullException();
		}
		lock (_lockToken)
		{
			((SPNavigationProvider)this).Initialize(name, attributes);
			_cacheManager = new SiteMapCacheManager();
			MetadataInitialized = attributes["initializeMetadata"] != null && attributes["initializeMetadata"].ToLowerInvariant() == "true";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		SiteMapValue rootNode = CurrentSiteMap.RootNode;
		return CreateSiteMapNode(rootNode.Key, rootNode.ReadUrlForReturnToClient(), rootNode.Title);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		if (rawUrl == null)
		{
			throw new ArgumentNullException("rawUrl");
		}
		lock (_lockToken)
		{
			LocalizedSiteMapInfo currentSiteMap = CurrentSiteMap;
			return FindSiteMapNodeInternal(currentSiteMap, rawUrl);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		lock (_lockToken)
		{
			LocalizedSiteMapInfo currentSiteMap = CurrentSiteMap;
			SiteMapValue siteMapValue = currentSiteMap.LookupSiteMapValue(node.Key);
			if (siteMapValue != null)
			{
				List<SiteMapValue> children = siteMapValue.Children;
				children.Sort();
				foreach (SiteMapValue item in children)
				{
					SiteMapNode siteMapNode = CreateSiteMapNode(item.Key, item.ReadUrlForReturnToClient(), item.Title);
					if (IsAccessibleToUserInternal(currentSiteMap, siteMapNode, item))
					{
						siteMapNodeCollection.Add(siteMapNode);
					}
				}
			}
		}
		return siteMapNodeCollection;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentException();
		}
		SiteMapNode result = null;
		lock (_lockToken)
		{
			LocalizedSiteMapInfo currentSiteMap = CurrentSiteMap;
			SiteMapValue siteMapValue = currentSiteMap.LookupSiteMapValue(node.Key);
			if (siteMapValue != null)
			{
				SiteMapValue parent = siteMapValue.Parent;
				if (parent != null)
				{
					result = CreateSiteMapNode(parent.Key, parent.ReadUrlForReturnToClient(), parent.Title);
				}
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool IsAccessibleToUser(HttpContext context, SiteMapNode nodeToShowOrHide)
	{
		if (nodeToShowOrHide == null)
		{
			throw new ArgumentNullException("nodeToShowOrHide");
		}
		LocalizedSiteMapInfo currentSiteMap = CurrentSiteMap;
		SiteMapValue nodeToShowOrHideProperties = currentSiteMap.LookupSiteMapValue(nodeToShowOrHide.Key);
		return IsAccessibleToUserInternal(currentSiteMap, nodeToShowOrHide, nodeToShowOrHideProperties);
	}

	private void OnServerSettingsLoaded(Guid siteId, WebAdminDataSet.WebAdminRow dr)
	{
		if (MetadataInitialized)
		{
			Guid currentVersionStamp = dr.Field<Guid>("WADMIN_SITEMAP_CACHE_VERSION");
			_cacheManager.SetSiteMapVersion(siteId, currentVersionStamp);
		}
	}

	private SiteMapNode CreateSiteMapNode(string key, string url, string title)
	{
		SiteMapNode siteMapNode = null;
		try
		{
			string url2 = SanitizeUrl(url);
			return new SiteMapNode((SiteMapProvider)(object)this, key, url2, title);
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(2745039u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "URL Protocol not allowed for url: '{0}'. Setting url to empty string for this site map node", PIIUtility.FormatForPIIScrub(url));
			return new SiteMapNode((SiteMapProvider)(object)this, key, string.Empty, title);
		}
	}

	public static string SanitizeUrl(string url)
	{
		string text = SafeHtmlWrapper.MakeSafe(url);
		try
		{
			SPNavigationProvider.ValidateUrl(text);
			return text;
		}
		catch (UriFormatException)
		{
			ULS.SendTraceTag(2745040u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "URL Protocol not allowed for url: '{0}'. Setting url to empty string for this site map node", PIIUtility.FormatForPIIScrub(url));
			return string.Empty;
		}
	}

	private bool IsAccessibleToUserInternal(LocalizedSiteMapInfo cache, SiteMapNode nodeToShowOrHide, SiteMapValue nodeToShowOrHideProperties)
	{
		bool flag = false;
		if (nodeToShowOrHideProperties != null)
		{
			if (nodeToShowOrHideProperties.IsHidden)
			{
				return false;
			}
			if (PjContextOrNull == null)
			{
				return false;
			}
			IEnumerable<Guid> permisisonsForPage = SiteMapPermissions.GetPermisisonsForPage(nodeToShowOrHideProperties.SiteMapUid);
			if (permisisonsForPage.Any())
			{
				try
				{
					PermissionBitmask globalPermissions = PjContextOrNull.Security.GetGlobalPermissions();
					flag = permisisonsForPage.Any((Guid p) => globalPermissions[p]);
				}
				catch (SoapException ex)
				{
					ULS.SendTraceTag(1713804u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Soap Exception error when attempting to see if the site map link is accesible to user. Exception is {0} ", ex);
					return false;
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				return false;
			}
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context.Site.WebApplication.IsAdministrationWebApplication && !nodeToShowOrHideProperties.IsWssNode)
			{
				return false;
			}
			if (cache.ExpandedLinks)
			{
				return true;
			}
			return ShowLinkWhenCollapsingEnabled(cache, nodeToShowOrHide);
		}
		return false;
	}

	private bool ShowLinkWhenCollapsingEnabled(LocalizedSiteMapInfo cache, SiteMapNode nodeToShowOrHide)
	{
		bool result = false;
		SiteMapValue rootNode = cache.RootNode;
		SiteMapValue siteMapValue = cache.LookupSiteMapValue(FindCurrentUrl());
		if (siteMapValue != null)
		{
			result = siteMapValue.Url.IndexOf("default.aspx", StringComparison.OrdinalIgnoreCase) >= 0 || (nodeToShowOrHide.ParentNode != null && nodeToShowOrHide.ParentNode.Key == rootNode.Key) || nodeToShowOrHide.Key.StartsWith(siteMapValue.Key) || ((siteMapValue.Parent != null && siteMapValue.Parent.ContainsChild(nodeToShowOrHide.Key)) ? true : false);
		}
		else if (nodeToShowOrHide.ParentNode == null || nodeToShowOrHide.ParentNode.Key == rootNode.Key)
		{
			result = true;
		}
		return result;
	}

	private SiteMapNode FindSiteMapNodeInternal(LocalizedSiteMapInfo cache, string rawUrl)
	{
		SiteMapValue siteMapValue = cache.LookupSiteMapValue(rawUrl.ToLowerInvariant());
		SiteMapNode result = null;
		if (siteMapValue != null)
		{
			SiteMapNode siteMapNode = CreateSiteMapNode(siteMapValue.Key, siteMapValue.ReadUrlForReturnToClient(), siteMapValue.Title);
			if (IsAccessibleToUserInternal(cache, siteMapNode, siteMapValue))
			{
				result = siteMapNode;
			}
		}
		return result;
	}

	private bool IsEditableInternal()
	{
		if (PjContextOrNull == null)
		{
			return false;
		}
		return PjContextOrNull.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ManageServerConfiguration);
	}

	private string FindCurrentUrl()
	{
		return HttpContext.Current.Request.RawUrl.ToLowerInvariant();
	}
}

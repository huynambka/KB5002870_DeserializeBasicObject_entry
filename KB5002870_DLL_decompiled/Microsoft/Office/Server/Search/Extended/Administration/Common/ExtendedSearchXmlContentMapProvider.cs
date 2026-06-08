using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Extended.Administration.Common;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ExtendedSearchXmlContentMapProvider : SiteMapProvider
{
	private const string _layouts = "/_layouts/";

	private SiteMapProvider parentSiteMapProvider;

	private string sourceFilename;

	private SiteMapNode rootNode;

	private ArrayList siteMapNodes;

	private ArrayList childParentRelationship;

	private string[] extendedPage = new string[9]
	{
		SearchAdminConstants.KEYWORD_MANAGEMENT_PAGE_NAME,
		SearchAdminConstants.ADDKEYWORD_PAGE_NAME,
		SearchAdminConstants.KEYWORDDETAILS_PAGE_NAME,
		"addbestbet.aspx",
		SearchAdminConstants.ADD_FEATURED_CONTENT_PAGE_NAME,
		SearchAdminConstants.RANK_PROMOTION_MANAGEMENT_PAGE_NAME,
		SearchAdminConstants.ADD_RANK_PROMOTION_PAGE_NAME,
		SearchAdminConstants.USER_CONTEXT_MANAGEMENT_PAGE_NAME,
		SearchAdminConstants.USER_CONTEXT_ADD_USER_CONTEXT_PAGE_NAME
	};

	private int _page;

	private string k = string.Empty;

	private string mode = string.Empty;

	private string p = string.Empty;

	private string f = string.Empty;

	private string b = string.Empty;

	private ISPReaderWriterLock extendedSearchLock;

	public override SiteMapNode CurrentNode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			InitializeLocalParams(HttpContext.Current);
			string rawUrl = FindCurrentUrl();
			return FindSiteMapNode(rawUrl);
		}
	}

	public override SiteMapNode RootNode
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return rootNode;
		}
	}

	public override SiteMapProvider ParentProvider
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return parentSiteMapProvider;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			parentSiteMapProvider = value;
		}
	}

	public override SiteMapProvider RootProvider
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (ParentProvider != null)
			{
				return ParentProvider.RootProvider;
			}
			return this;
		}
	}

	public ExtendedSearchXmlContentMapProvider()
	{
		extendedSearchLock = SPReaderWriterLock.Create("ExtendedSearchProvider", ULSCat.msoulscat_SEARCH_Admin, -1, LockRecursionPolicy.SupportsRecursion);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		if (RootNode.Url == rawUrl)
		{
			return RootNode;
		}
		SiteMapNode siteMapNode = null;
		return GetNode(siteMapNodes, rawUrl);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		for (int i = 0; i < childParentRelationship.Count; i++)
		{
			string text = ((DictionaryEntry)childParentRelationship[i]).Key as string;
			SiteMapNode node2 = GetNode(childParentRelationship, text);
			if (node != null && node2 != null && node.Url == node2.Url)
			{
				SiteMapNode siteMapNode = FindSiteMapNode(text);
				if (siteMapNode != null)
				{
					siteMapNodeCollection.Add(siteMapNode);
				}
			}
		}
		return siteMapNodeCollection;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override SiteMapNode GetRootNodeCore()
	{
		return RootNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		SiteMapNode siteMapNode = null;
		return GetParentNodeBasedOnLocalVariables(node);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection attributes)
	{
		base.Initialize(name, attributes);
		sourceFilename = ((attributes == null) ? string.Empty : attributes["siteMapFile"]);
		siteMapNodes = new ArrayList();
		childParentRelationship = new ArrayList();
		BuildSiteMap();
	}

	private static SiteMapNode GetNode(ArrayList list, string url)
	{
		if (url.IndexOf("?", StringComparison.OrdinalIgnoreCase) > 0)
		{
			url = url.Substring(0, url.IndexOf("?", StringComparison.OrdinalIgnoreCase));
		}
		for (int i = 0; i < list.Count; i++)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)list[i];
			if (string.Equals(dictionaryEntry.Key.ToString(), url, StringComparison.OrdinalIgnoreCase))
			{
				return dictionaryEntry.Value as SiteMapNode;
			}
		}
		return null;
	}

	private static string FindCurrentUrl()
	{
		string empty = string.Empty;
		try
		{
			return SPAlternateUrl.ContextUri.AbsolutePath;
		}
		catch
		{
			throw;
		}
	}

	private void GetExtendedSearchTitle(string url, ref string title)
	{
		if (url.IndexOf(extendedPage[0], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_Keyword_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[1], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_AddKeyword_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[2], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_KeywordDetails_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[3], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_AddBestBet_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[4], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_AddFeaturedContent_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[5], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_RankPromotionManagement_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[6], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_AddRankPromotion_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[7], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_UserContextManagement_BreadCrumb);
		}
		else if (url.IndexOf(extendedPage[8], StringComparison.OrdinalIgnoreCase) > 0)
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_AddContextManagement_BreadCrumb);
		}
		else if (string.Equals(url, "/", StringComparison.OrdinalIgnoreCase))
		{
			title = StringResourceManager.GetString(LocStringId.FSAdmin_Home_BreadCrumb);
		}
	}

	private void LoadNodes(XmlNodeList ndList)
	{
		string text = "";
		string text2 = "";
		foreach (XmlNode nd in ndList)
		{
			if (nd.Name != "#comment" && nd.Attributes["title"] != null && nd.Attributes["url"] != null)
			{
				text = nd.Attributes["url"].Value;
				text2 = nd.Attributes["title"].Value.ToString();
				GetExtendedSearchTitle(text.ToUpperInvariant(), ref text2);
				SiteMapNode siteMapNode = new SiteMapNode(this, text, text, text2);
				siteMapNodes.Add(new DictionaryEntry(siteMapNode.Url, siteMapNode));
				if (siteMapNodes.Count <= 1)
				{
					rootNode = siteMapNode;
				}
				if (nd.ParentNode != null && siteMapNodes.Count > 1)
				{
					string rawUrl = "";
					if (nd.ParentNode.Attributes["parentUrl"] != null)
					{
						rawUrl = nd.ParentNode.Attributes["parentUrl"].Value;
					}
					else if (nd.ParentNode.Attributes["url"] != null)
					{
						rawUrl = nd.ParentNode.Attributes["url"].Value;
					}
					SiteMapNode siteMapNode2 = FindSiteMapNode(rawUrl);
					if (siteMapNode2 != null)
					{
						childParentRelationship.Add(new DictionaryEntry(siteMapNode.Url, siteMapNode2));
					}
				}
			}
			if (nd.HasChildNodes)
			{
				LoadNodes(nd.ChildNodes);
			}
		}
	}

	protected virtual void BuildSiteMap()
	{
		if (rootNode != null)
		{
			return;
		}
		string pathToOpen = HttpContext.Current.Server.MapPath("~\\" + sourceFilename);
		XmlDocument doc = new XmlDocument();
		using (extendedSearchLock.AcquireWriterLock())
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
			{
				using XmlReader reader = XmlReader.Create(pathToOpen);
				doc.Load(reader);
			});
			rootNode = null;
			siteMapNodes.Clear();
			childParentRelationship.Clear();
			XmlElement documentElement = doc.DocumentElement;
			XmlNodeList childNodes = documentElement.ChildNodes;
			LoadNodes(childNodes);
		}
	}

	private void InitializeLocalParams(HttpContext context)
	{
		base.RootNode.ReadOnly = false;
		k = string.Empty;
		mode = string.Empty;
		p = string.Empty;
		b = string.Empty;
		f = string.Empty;
		if (context.Request.Params[SearchAdminConstants.QS_KEYWORD_NAME] != null)
		{
			k = context.Request.Params[SearchAdminConstants.QS_KEYWORD_NAME].Trim();
		}
		if (context.Request.Params["mode"] != null)
		{
			mode = context.Request.Params["mode"].ToUpperInvariant();
		}
		if (context.Request.Params["p"] != null)
		{
			p = context.Request.Params["p"].Trim();
		}
		if (context.Request.Params["f"] != null)
		{
			f = context.Request.Params["f"].Trim();
		}
		if (context.Request.Params["b"] != null)
		{
			b = context.Request.Params["b"].Trim();
		}
		_page = SetPageVariable(context);
	}

	private int SetPageVariable(HttpContext context)
	{
		int result = 0;
		string text = SPAlternateUrl.ContextUri.AbsoluteUri.ToUpperInvariant();
		if (text.IndexOf(extendedPage[0], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 1;
		}
		else if (text.IndexOf(extendedPage[1], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 2;
			if (!string.IsNullOrEmpty(k))
			{
				result = 3;
			}
		}
		else if (text.IndexOf(extendedPage[2], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 4;
		}
		else if (text.IndexOf(extendedPage[4], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 5;
			if (!string.IsNullOrEmpty(f))
			{
				result = 6;
			}
		}
		else if (text.IndexOf(extendedPage[3], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 7;
			if (!string.IsNullOrEmpty(b))
			{
				result = 8;
			}
		}
		else if (text.IndexOf(extendedPage[5], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 9;
			if (!string.IsNullOrEmpty(mode) && string.Compare(mode, "d", StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = 10;
			}
		}
		else if (text.IndexOf(extendedPage[6], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 11;
			if (!string.IsNullOrEmpty(mode))
			{
				result = ((string.Compare(mode, "b", StringComparison.OrdinalIgnoreCase) != 0) ? (string.IsNullOrEmpty(p) ? 13 : 14) : (string.IsNullOrEmpty(p) ? 11 : 12));
			}
		}
		else if (text.IndexOf(extendedPage[7], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = 15;
		}
		else if (text.IndexOf(extendedPage[8], StringComparison.OrdinalIgnoreCase) >= 0)
		{
			result = ((!string.IsNullOrEmpty(k)) ? 17 : 16);
		}
		return result;
	}

	private SiteMapNode GetParentNodeBasedOnLocalVariables(SiteMapNode node)
	{
		SiteMapNode siteMapNode = null;
		string text = node.Url.ToUpperInvariant();
		switch (_page)
		{
		case 1:
			node.ReadOnly = false;
			siteMapNode = GetNode(childParentRelationship, node.Url);
			_page = 0;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_Keyword_BreadCrumb);
			break;
		case 2:
			node.ReadOnly = false;
			siteMapNode = GetNode(childParentRelationship, node.Url);
			_page = 4;
			siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
			_page = 1;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddKeyword_BreadCrumb);
			break;
		case 3:
			if (text.IndexOf(extendedPage[1], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				node.ReadOnly = false;
				siteMapNode = GetNode(childParentRelationship, node.Url);
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditKeyword_BreadCrumb);
				_page = 4;
			}
			break;
		case 4:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			if (text.IndexOf(extendedPage[2], StringComparison.OrdinalIgnoreCase) >= 0 && k.Length > 0)
			{
				node.ReadOnly = false;
				node.Url = "/_layouts/" + SearchAdminConstants.KEYWORDDETAILS_PAGE_NAME + "?k=" + k;
			}
			else if (node.Url.IndexOf(SearchAdminConstants.KEYWORDDETAILS_PAGE_NAME, StringComparison.OrdinalIgnoreCase) >= 0 && k.Length <= 0)
			{
				node.ReadOnly = false;
				node.Url = "/_layouts/" + SearchAdminConstants.KEYWORDDETAILS_PAGE_NAME;
			}
			_page = 1;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_KeywordDetails_BreadCrumb);
			break;
		case 5:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddFeaturedContent_BreadCrumb);
			_page = 4;
			break;
		case 6:
			if (text.IndexOf(extendedPage[4], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				node.ReadOnly = false;
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditFeaturedContent_BreadCrumb);
				siteMapNode = GetNode(childParentRelationship, node.Url);
				_page = 4;
			}
			break;
		case 7:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddBestBet_BreadCrumb);
			_page = 4;
			break;
		case 8:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditBestBet_BreadCrumb);
			_page = 4;
			break;
		case 9:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			_page = 4;
			if (k.Length <= 0)
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_SiteBoost_BreadCrumb);
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 1;
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 0;
				node.Url = "/_layouts/" + SearchAdminConstants.RANK_PROMOTION_MANAGEMENT_PAGE_NAME + "?mode=B";
			}
			else
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_SiteBoost_BreadCrumb);
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				node.Url = "/_layouts/" + SearchAdminConstants.RANK_PROMOTION_MANAGEMENT_PAGE_NAME + "?mode=B";
				_page = 4;
			}
			break;
		case 10:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			_page = 4;
			if (k.Length <= 0)
			{
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 1;
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 0;
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_SiteDemotion_BreadCrumb);
				node.Url = "/_layouts/" + SearchAdminConstants.RANK_PROMOTION_MANAGEMENT_PAGE_NAME + "?mode=D";
			}
			else
			{
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_SiteDemotion_BreadCrumb);
				node.Url = "/_layouts/" + SearchAdminConstants.RANK_PROMOTION_MANAGEMENT_PAGE_NAME + "?mode=D";
				_page = 4;
			}
			break;
		case 11:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			_page = 4;
			if (k.Length <= 0)
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddSiteBoost_BreadCrumb);
				_page = 9;
			}
			else
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddKeywordBoost_BreadCrumb);
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 4;
			}
			break;
		case 12:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			_page = 4;
			if (k.Length <= 0)
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditSiteBoost_BreadCrumb);
				_page = 9;
			}
			else
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditKeywordBoost_BreadCrumb);
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 4;
			}
			break;
		case 13:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			_page = 4;
			if (k.Length <= 0)
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddSiteDemotion_BreadCrumb);
				_page = 10;
			}
			else
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddKeywordDemotion_BreadCrumb);
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 4;
			}
			break;
		case 14:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			_page = 4;
			if (k.Length <= 0)
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditSiteDemotion_BreadCrumb);
				_page = 10;
			}
			else
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditKeywordDemotion_BreadCrumb);
				siteMapNode = GetParentNodeBasedOnLocalVariables(siteMapNode);
				_page = 4;
			}
			break;
		case 15:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_UserContextManagement_BreadCrumb);
			_page = 0;
			break;
		case 16:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			_page = 15;
			node.ReadOnly = false;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_AddContextManagement_BreadCrumb);
			break;
		case 17:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_EditUserContextManagement_BreadCrumb);
			_page = 15;
			break;
		default:
			siteMapNode = GetNode(childParentRelationship, node.Url);
			node.ReadOnly = false;
			if (string.Equals(node.Title, "/", StringComparison.OrdinalIgnoreCase))
			{
				node.Title = StringResourceManager.GetString(LocStringId.FSAdmin_Home_BreadCrumb);
			}
			break;
		case 18:
			break;
		}
		return siteMapNode;
	}
}

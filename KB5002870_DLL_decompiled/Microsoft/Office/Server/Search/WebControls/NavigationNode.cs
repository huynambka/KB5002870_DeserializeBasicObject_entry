using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class NavigationNode
{
	public enum DefaultNode
	{
		Everything = 1001,
		People = 1002,
		Conversations = 1003,
		ThisSite = 0
	}

	public int id;

	public string name;

	public string url;

	public string promptString;

	internal static NavigationNode[] CurrentNavigationCollection
	{
		get
		{
			NavigationNode[] result = null;
			SiteMapNode searchRootNode = SearchProvisionUtils.SearchRootNode;
			if (searchRootNode != null && searchRootNode.HasChildNodes)
			{
				SiteMapNodeCollection childNodes = searchRootNode.ChildNodes;
				if (childNodes != null)
				{
					result = childNodes.Cast<SiteMapNode>().Select((SiteMapNode n, int i) => (n != null) ? new NavigationNode(i, SearchCommon.ResolveResource(n.Title), n.Url) : null).ToArray();
				}
			}
			else
			{
				result = GetDefaultNavigationCollection();
			}
			return result;
		}
	}

	public NavigationNode(int id, string name, string url, string promptString)
	{
		this.id = id;
		this.name = SPHttpUtility.HtmlEncode(name);
		this.url = url;
		this.promptString = promptString;
	}

	public NavigationNode(int id, string name, string url)
		: this(id, name, url, string.Format(CultureInfo.CurrentCulture, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_QueryPrompString_Template), new object[1] { name }))
	{
	}

	public NavigationNode(DefaultNode defaultNode, string name, string url)
		: this((int)defaultNode, name, url, string.Format(CultureInfo.CurrentCulture, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_QueryPrompString_Template), new object[1] { (name != null) ? name.ToLower(CultureInfo.CurrentUICulture) : string.Empty }))
	{
	}

	internal static NavigationNode[] GetDefaultNavigationCollection()
	{
		List<NavigationNode> list = new List<NavigationNode>(4);
		bool flag = true;
		if (!SearchAdminUtils.IsSpo())
		{
			string searchCenterUrl = SearchCommon.GetSearchCenterUrl();
			flag = !string.IsNullOrEmpty(searchCenterUrl);
		}
		if (flag)
		{
			list.Add(new NavigationNode(DefaultNode.Everything, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_AllContentText), SPUtility.ConcatUrls("{searchcenterurl}", "results.aspx")));
			if (!SearchAdminUtils.IsSPFSKU())
			{
				list.Add(new NavigationNode(DefaultNode.People, WebPartPlatform.Current.GetLocResourceString(LocStringId.Nav_People), SPUtility.ConcatUrls("{searchcenterurl}", "peopleresults.aspx")));
				if (SearchAdminUtils.CanUseSocialFeatures(SPContext.Current))
				{
					list.Add(new NavigationNode(DefaultNode.Conversations, WebPartPlatform.Current.GetLocResourceString(LocStringId.Nav_Conversations), SPUtility.ConcatUrls("{searchcenterurl}", "conversationresults.aspx")));
				}
			}
		}
		list.Add(new NavigationNode(DefaultNode.ThisSite, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_ThisSite_Label), SPUtility.ConcatUrls(SPUtility.WebRelativeUrlPrefix, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "osssearchresults.aspx?u={contexturl}"))));
		return Enumerable.ToArray(list);
	}
}

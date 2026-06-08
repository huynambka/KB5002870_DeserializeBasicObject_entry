using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SiteDirectoryCategoryProvider : SiteMapProvider
{
	internal class SiteDirectoryWebWrapper : IDisposable
	{
		private string _WebUrl;

		private SPWeb _Web;

		private bool _ShouldDisposeWeb;

		public SPWeb Web
		{
			get
			{
				if (_Web == null)
				{
					if (string.IsNullOrEmpty(_WebUrl))
					{
						_Web = SPControl.GetContextWeb(HttpContext.Current);
					}
					else
					{
						_Web = SPControl.GetContextSite(HttpContext.Current).OpenWeb(_WebUrl);
						_ShouldDisposeWeb = true;
					}
				}
				return _Web;
			}
		}

		public SiteDirectoryWebWrapper()
		{
		}

		public SiteDirectoryWebWrapper(string webUrl)
		{
			_WebUrl = webUrl;
		}

		public void Dispose()
		{
			try
			{
				if (_ShouldDisposeWeb && _Web != null)
				{
					_Web.Dispose();
				}
			}
			finally
			{
				_Web = null;
			}
		}
	}

	private const string ChoiceXmlTag = "CHOICE";

	private Guid RootCategoryGuid = new Guid("42CABA0A-5B96-4B46-AB88-E69BEC0865D2");

	private XmlDocument XmlDoc = new XmlDocument();

	private string NavigationBaseUrl = string.Empty;

	private SPView NavigationView;

	private string[] NavigationViewFieldArray;

	private string _WebUrl = string.Empty;

	private string _SourceListName = string.Empty;

	private string _ViewID = string.Empty;

	public string WebUrl
	{
		get
		{
			return _WebUrl;
		}
		set
		{
			_WebUrl = value;
		}
	}

	public string SourceListName
	{
		get
		{
			return _SourceListName;
		}
		set
		{
			_SourceListName = value;
		}
	}

	public string ViewID
	{
		get
		{
			return _ViewID;
		}
		set
		{
			_ViewID = value;
		}
	}

	public override SiteMapNode CurrentNode => null;

	protected override SiteMapNode GetRootNodeCore()
	{
		return CreateSiteMapNode(CreateRootSiteDirectoryCategoryNode());
	}

	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Invalid comparison between Unknown and I4
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Invalid comparison between Unknown and I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Invalid comparison between Unknown and I4
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Invalid comparison between Unknown and I4
		if (node == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "node");
		}
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection();
		SplitSiteMapKey(node.Key, out var Id, out var ParentId);
		if (ParentId == null || ParentId.Length <= 0)
		{
			throw new ArgumentOutOfRangeException("node", "Invalid parent ID in the node's key");
		}
		if (Id == null || Id.Length <= 0)
		{
			throw new ArgumentOutOfRangeException("node", "Invalid ID in the node's key");
		}
		using (SiteDirectoryWebWrapper sdWebWrapper = new SiteDirectoryWebWrapper(WebUrl))
		{
			SPList siteDirectoryList = GetSiteDirectoryList(sdWebWrapper);
			Guid guid = new Guid(ParentId);
			if (guid == Guid.Empty)
			{
				bool flag = false;
				if (siteDirectoryList == null)
				{
					return null;
				}
				SPFieldCollection fields = siteDirectoryList.Fields;
				if (fields == null)
				{
					return null;
				}
				if (GetCategoryNavigationView(sdWebWrapper) == null)
				{
					return null;
				}
				if (NavigationViewFieldArray == null || NavigationViewFieldArray.Length <= 0)
				{
					return null;
				}
				string[] navigationViewFieldArray = NavigationViewFieldArray;
				foreach (string text in navigationViewFieldArray)
				{
					SPField fieldByInternalName = fields.GetFieldByInternalName(text);
					if ((int)fieldByInternalName.Type == 6 || (int)fieldByInternalName.Type == 15)
					{
						siteMapNodeCollection.Add(CreateSiteMapNode(CreateFieldSiteDirectoryNode(fieldByInternalName, Id)));
						flag = true;
					}
				}
				if (!flag)
				{
					return null;
				}
			}
			else
			{
				if (!(guid == RootCategoryGuid))
				{
					return null;
				}
				SPField val = null;
				Guid guid2 = new Guid(Id);
				val = siteDirectoryList.Fields[guid2];
				if (val == null)
				{
					return null;
				}
				if ((int)val.Type != 6 && (int)val.Type != 15)
				{
					throw new ArgumentOutOfRangeException("node", "Node doesn't correspond to either a choice or multiple choice field");
				}
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(val.SchemaXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					XmlDoc.Load(xmlTextReader);
				}
				string url = string.Empty;
				string text2 = val.Title;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = val.InternalName;
				}
				string baseUrl = GetBaseUrl(sdWebWrapper);
				if (!string.IsNullOrEmpty(baseUrl))
				{
					url = baseUrl + "?Column=" + SPHttpUtility.UrlKeyValueEncode(val.InternalName) + "&ColumnDisplayName=" + SPHttpUtility.UrlKeyValueEncode(text2) + "&Value=";
				}
				TraverseChoices(siteMapNodeCollection, XmlDoc.ChildNodes, url, Id);
				if (siteMapNodeCollection.Count <= 0)
				{
					return null;
				}
			}
		}
		return siteMapNodeCollection;
	}

	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "node");
		}
		SplitSiteMapKey(node.Key, out var Id, out var ParentId);
		if (ParentId == null || ParentId.Length <= 0)
		{
			throw new ArgumentOutOfRangeException("node", "Invalid parent ID in the node's key");
		}
		if (Id == null || Id.Length <= 0)
		{
			throw new ArgumentOutOfRangeException("node", "Invalid ID in the node's key");
		}
		Guid guid = new Guid(ParentId);
		if (guid == Guid.Empty)
		{
			return null;
		}
		if (guid == RootCategoryGuid)
		{
			return CreateSiteMapNode(CreateRootSiteDirectoryCategoryNode());
		}
		using SiteDirectoryWebWrapper sdWebWrapper = new SiteDirectoryWebWrapper(WebUrl);
		SPField field = GetSiteDirectoryList(sdWebWrapper).Fields[guid];
		return CreateSiteMapNode(CreateFieldSiteDirectoryNode(field, guid.ToString()));
	}

	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		return null;
	}

	public void Refresh()
	{
		using SiteDirectoryWebWrapper sdWebWrapper = new SiteDirectoryWebWrapper(WebUrl);
		GetCategoryNavigationView(sdWebWrapper);
	}

	private SPView GetCategoryNavigationView(SiteDirectoryWebWrapper sdWebWrapper)
	{
		try
		{
			SPList siteDirectoryList = GetSiteDirectoryList(sdWebWrapper);
			if (string.IsNullOrEmpty(ViewID))
			{
				NavigationView = siteDirectoryList.Views[SiteDirectoryUtil.CategoriesViewDisplayName];
			}
			else
			{
				Guid guid = new Guid(ViewID);
				NavigationView = siteDirectoryList.Views[guid];
			}
			if (((SPBaseCollection)NavigationView.ViewFields).Count > 0)
			{
				NavigationViewFieldArray = new string[((SPBaseCollection)NavigationView.ViewFields).Count];
				int num = 0;
				foreach (string item in (SPBaseCollection)NavigationView.ViewFields)
				{
					NavigationViewFieldArray[num] = item;
					num = checked(num + 1);
				}
			}
			else
			{
				NavigationViewFieldArray = null;
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(946108534u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, "Category Provider: Invalid View. Exception stacktrace: " + ex.ToString());
			return NavigationView;
		}
		return NavigationView;
	}

	private void SplitSiteMapKey(string Key, out string Id, out string ParentId)
	{
		char[] separator = new char[1] { '_' };
		if (Key == null || Key.Length <= 0)
		{
			throw new ArgumentNullException("Key");
		}
		string[] array = Key.Split(separator);
		if (array.Length != 2)
		{
			throw new ArgumentOutOfRangeException("Key");
		}
		Id = array[0];
		ParentId = array[1];
	}

	private void TraverseChoices(SiteMapNodeCollection NodeCollection, XmlNodeList ChildNodes, string Url, string ParentID)
	{
		if (NodeCollection == null)
		{
			throw new ArgumentNullException("NodeCollection");
		}
		if (ChildNodes == null || ChildNodes.Count <= 0)
		{
			return;
		}
		foreach (XmlNode ChildNode in ChildNodes)
		{
			if (ChildNode.Name.Equals("CHOICE", StringComparison.OrdinalIgnoreCase))
			{
				NodeCollection.Add(CreateSiteMapNode(CreateLeafSiteDirectorynode(ChildNode.InnerText, Url, ParentID)));
			}
			else if (ChildNode.ChildNodes != null && ChildNode.ChildNodes.Count >= 0)
			{
				TraverseChoices(NodeCollection, ChildNode.ChildNodes, Url, ParentID);
			}
		}
	}

	private SPList GetSiteDirectoryList(SiteDirectoryWebWrapper sdWebWrapper)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected I4, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		SPList result = null;
		if (string.IsNullOrEmpty(SourceListName))
		{
			SPListCollection lists = sdWebWrapper.Web.Lists;
			if (lists == null)
			{
				return null;
			}
			foreach (SPList item in (SPBaseCollection)lists)
			{
				SPList val = item;
				if (val != null)
				{
					int num = (int)val.BaseTemplate;
					if (num == 300)
					{
						result = val;
						break;
					}
				}
			}
		}
		else
		{
			SPList val2 = sdWebWrapper.Web.Lists[SourceListName];
			int num2 = (int)val2.BaseTemplate;
			if (num2 == 300)
			{
				result = val2;
			}
		}
		return result;
	}

	private string GetBaseUrl(SiteDirectoryWebWrapper sdWebWrapper)
	{
		if (NavigationBaseUrl == null || NavigationBaseUrl.Length <= 0)
		{
			NavigationBaseUrl = GetResultsUrlForCurrentPage(sdWebWrapper, SPAlternateUrl.ContextUri);
		}
		return NavigationBaseUrl;
	}

	private static string GetResultsUrlForCurrentPage(SiteDirectoryWebWrapper sdWebWrapper, Uri CurrentPageUrl)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		SPList tabsList = SiteDirectoryUtil.GetTabsList(sdWebWrapper.Web);
		if (tabsList == null)
		{
			return string.Empty;
		}
		SPListItemCollection items = tabsList.GetItems(tabsList.DefaultView);
		string str = CurrentPageUrl.AbsolutePath.ToLowerInvariant();
		str = HttpUtility.UrlDecode(str);
		string text = null;
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val = item;
			string text2 = ((SPItem)val)["PagewMenu"] as string;
			if (str.EndsWith(text2, StringComparison.CurrentCultureIgnoreCase))
			{
				text = (string)((SPItem)val)["TabName"];
			}
			else if (text != null && text.Equals((string)((SPItem)val)["TabName"], StringComparison.OrdinalIgnoreCase))
			{
				return ServerApplication.GetMappedUrl(ServerApplication.GetCanonicalUrl(GetPagesDocLibURL(sdWebWrapper) + text2));
			}
		}
		return string.Empty;
	}

	private static string GetPagesDocLibURL(SiteDirectoryWebWrapper sdWebWrapper)
	{
		string empty = string.Empty;
		return sdWebWrapper.Web.Url + "/" + PublishingWeb.GetPagesListName(sdWebWrapper.Web) + "/";
	}

	private SiteDirectoryCategoryNode CreateRootSiteDirectoryCategoryNode()
	{
		return new SiteDirectoryCategoryNode("Categories", null, RootCategoryGuid.ToString(), Guid.Empty.ToString());
	}

	private SiteDirectoryCategoryNode CreateFieldSiteDirectoryNode(SPField Field, string ParentID)
	{
		return new SiteDirectoryCategoryNode(Field.Title, string.Empty, Field.Id.ToString(), ParentID);
	}

	private SiteDirectoryCategoryNode CreateLeafSiteDirectorynode(string Title, string Url, string ParentID)
	{
		string url = string.Empty;
		if (!string.IsNullOrEmpty(Url))
		{
			url = Url + SPHttpUtility.UrlKeyValueEncode(Title);
		}
		return new SiteDirectoryCategoryNode(Title, url, Guid.NewGuid().ToString(), ParentID);
	}

	private SiteMapNode CreateSiteMapNode(SiteDirectoryCategoryNode CategoryNode)
	{
		return new SiteMapNode(this, CategoryNode.Key, CategoryNode.Url, CategoryNode.Title);
	}
}

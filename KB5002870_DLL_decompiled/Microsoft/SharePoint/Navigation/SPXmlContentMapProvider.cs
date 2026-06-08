using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPXmlContentMapProvider : XmlSiteMapProvider
{
	private string m_strPathToSiteMapFile;

	private Dictionary<string, string> m_dict;

	private bool m_bPageExceptionsInit;

	private string PathToSiteMapFile
	{
		get
		{
			return m_strPathToSiteMapFile;
		}
		set
		{
			m_strPathToSiteMapFile = value;
		}
	}

	private Dictionary<string, string> PageExceptions
	{
		get
		{
			if (m_dict == null)
			{
				m_dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			return m_dict;
		}
	}

	private bool PageExceptionsInitialized
	{
		get
		{
			return m_bPageExceptionsInit;
		}
		set
		{
			m_bPageExceptionsInit = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Initialize(string name, NameValueCollection attributes)
	{
		if (attributes != null)
		{
			PathToSiteMapFile = attributes["siteMapFile"];
		}
		base.Initialize(name, attributes);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode BuildSiteMap()
	{
		SiteMapNode result = base.BuildSiteMap();
		LoadUrlParameterList();
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(string rawUrl)
	{
		if (rawUrl == null)
		{
			throw new ArgumentNullException();
		}
		if (DeltaPage.IsRenderingDelta(HttpContext.Current))
		{
			rawUrl = DeltaPage.RemoveDeltaQueryParameters(rawUrl);
		}
		SiteMapNode siteMapNode = null;
		try
		{
			siteMapNode = base.FindSiteMapNode(rawUrl);
			if (siteMapNode == null)
			{
				siteMapNode = FindSiteMapNodeWithSourceParam(rawUrl);
			}
			if (siteMapNode == null)
			{
				siteMapNode = FindSiteMapNodeWithScopeParam(rawUrl);
			}
		}
		catch (InvalidOperationException)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					siteMapNode = base.FindSiteMapNode(rawUrl);
					if (siteMapNode == null)
					{
						siteMapNode = FindSiteMapNodeWithScopeParam(rawUrl);
					}
				}
			}
			catch
			{
			}
		}
		return siteMapNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNode(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException();
		}
		SiteMapNode siteMapNode = base.FindSiteMapNode(context);
		SPContext current = SPContext.Current;
		current.SiteMapNode = siteMapNode;
		return siteMapNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode FindSiteMapNodeFromKey(string key)
	{
		if (key == null)
		{
			throw new ArgumentNullException();
		}
		return base.FindSiteMapNodeFromKey(key);
	}

	private SiteMapNode FindSiteMapNodeWithSourceParam(string rawUrl)
	{
		SiteMapNode result = null;
		if (SPUtility.LocateUrlKeyValue(rawUrl, "Source", out var _, out var _))
		{
			string rawUrl2 = SPUtility.RemoveUrlKey(rawUrl, "Source");
			result = base.FindSiteMapNode(rawUrl2);
		}
		return result;
	}

	private SiteMapNode FindSiteMapNodeWithScopeParam(string rawUrl)
	{
		SiteMapNode result = null;
		string text = null;
		bool flag = false;
		SPContext current = SPContext.Current;
		int start;
		int ndx;
		if (current.Item != null)
		{
			flag = true;
		}
		else if (SPUtility.LocateUrlKeyValue(rawUrl, "RootFolder", out start, out ndx))
		{
			flag = true;
		}
		if (flag)
		{
			text = SPUtility.MakeUrlWithKeyValue(rawUrl, "Item", "1");
		}
		else if (current.List != null)
		{
			text = SPUtility.MakeUrlWithKeyValue(rawUrl, "List", "1");
		}
		else if (current.Web != null)
		{
			text = SPUtility.MakeUrlWithKeyValue(rawUrl, "Web", "1");
		}
		if (!string.IsNullOrEmpty(text))
		{
			result = base.FindSiteMapNode(text);
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
	{
		SiteMapNodeCollection childNodes = base.GetChildNodes(node);
		SiteMapNodeCollection siteMapNodeCollection = new SiteMapNodeCollection(childNodes.Count);
		SPContext current = SPContext.Current;
		foreach (SiteMapNode item in childNodes)
		{
			string text = RebaseNodeUrl(current, item);
			if (string.IsNullOrEmpty(text))
			{
				text = item.Url;
			}
			SiteMapNode value = CloneNodeWithUrl(item, text);
			siteMapNodeCollection.Add(value);
		}
		return siteMapNodeCollection;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override SiteMapNode GetParentNode(SiteMapNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException();
		}
		SiteMapNode siteMapNode = base.GetParentNode(node);
		if (siteMapNode.Url == "/")
		{
			SPContentMapProvider sPContentMapProvider = (SPContentMapProvider)SiteMap.Providers["SPContentMapProvider"];
			if (sPContentMapProvider != null)
			{
				SiteMapNode siteMapNode2 = sPContentMapProvider.CreateContextNode(SPContext.Current, bIncludeForm: false);
				if (siteMapNode2 != null)
				{
					siteMapNode = siteMapNode2;
				}
			}
		}
		else
		{
			SPContext current = SPContext.Current;
			string url = siteMapNode.Url;
			HttpContext httpRequestContext = current.HttpRequestContext;
			if (httpRequestContext != null && PageExceptions.TryGetValue(url, out var value))
			{
				int num = url.IndexOf('?');
				if (num < 0)
				{
					num = url.IndexOf('#');
				}
				if (num < 0)
				{
					num = url.Length;
				}
				string serverRelativeUrl = current.Web.ServerRelativeUrl;
				StringBuilder stringBuilder;
				if (serverRelativeUrl == "/")
				{
					stringBuilder = new StringBuilder(url, 0, num, url.Length);
				}
				else
				{
					stringBuilder = new StringBuilder(serverRelativeUrl);
					stringBuilder.Append(url, 0, num);
				}
				char value2 = '?';
				string[] array = value.Split(',');
				string[] array2 = array;
				foreach (string text in array2)
				{
					string text2 = SPRequestParameterUtility.GetValue<string>(httpRequestContext.Request, text);
					if (string.IsNullOrEmpty(text2) && current.List != null && text == "List")
					{
						text2 = current.List.InternalName;
					}
					if (!string.IsNullOrEmpty(text2))
					{
						stringBuilder.Append(value2);
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
						stringBuilder.Append('=');
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
						value2 = '&';
					}
				}
				string urlNodeNew = stringBuilder.ToString();
				SiteMapNode siteMapNode3 = CloneNodeWithUrl(siteMapNode, urlNodeNew);
				siteMapNode = siteMapNode3;
			}
			else
			{
				string text3 = RebaseNodeUrl(current, siteMapNode);
				if (text3 != null)
				{
					SiteMapNode siteMapNode4 = CloneNodeWithUrl(siteMapNode, text3);
					siteMapNode = siteMapNode4;
				}
			}
		}
		return siteMapNode;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Clear()
	{
		PageExceptions.Clear();
		PageExceptionsInitialized = false;
		base.Clear();
	}

	private string RebaseNodeUrl(SPContext spContext, SiteMapNode node)
	{
		string result = null;
		string serverRelativeUrl = spContext.Web.ServerRelativeUrl;
		if (serverRelativeUrl != "/")
		{
			StringBuilder stringBuilder = new StringBuilder(serverRelativeUrl);
			stringBuilder.Append(node.Url);
			result = stringBuilder.ToString();
		}
		return result;
	}

	private SiteMapNode CloneNodeWithUrl(SiteMapNode node, string urlNodeNew)
	{
		SiteMapNode siteMapNode = node.Clone();
		siteMapNode.Url = urlNodeNew;
		siteMapNode.ReadOnly = true;
		return siteMapNode;
	}

	private void LoadUrlParameterList()
	{
		if (PageExceptionsInitialized)
		{
			return;
		}
		using (SPInitializeOnceLock.AcquireWriterLock())
		{
			if (PageExceptionsInitialized)
			{
				return;
			}
			string strPath = PathToSiteMapFile;
			if (string.IsNullOrEmpty(strPath))
			{
				PageExceptionsInitialized = true;
				return;
			}
			strPath = (strPath.StartsWith("/") ? strPath : ("/" + strPath));
			strPath = HttpContext.Current.Server.MapPath(strPath);
			XmlDocument xmlDoc = new XmlDocument();
			SecurityContext.RunAsProcess(delegate
			{
				xmlDoc.Load(strPath);
			});
			XmlNodeList xmlNodeList = xmlDoc.SelectNodes("//siteMapNode");
			foreach (XmlNode item in xmlNodeList)
			{
				XmlAttribute xmlAttribute = item.Attributes["requiredParameters"];
				if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
				{
					XmlAttribute xmlAttribute2 = item.Attributes["url"];
					if (xmlAttribute2 != null && !string.IsNullOrEmpty(xmlAttribute2.Value))
					{
						AddPageParameters(xmlAttribute2.Value, xmlAttribute.Value);
					}
				}
			}
			PageExceptionsInitialized = true;
		}
	}

	private void AddPageParameters(string strPage, string strParameters)
	{
		try
		{
			PageExceptions.Add(strPage, strParameters);
		}
		catch (ArgumentException)
		{
		}
	}
}

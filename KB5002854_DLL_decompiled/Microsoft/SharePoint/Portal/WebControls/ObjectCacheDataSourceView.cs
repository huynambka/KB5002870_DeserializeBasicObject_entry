using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ObjectCacheDataSourceView : DataSourceView, IXPathNavigator
{
	private PortalSiteMapProvider _siteMapProvider;

	private PortalWebSiteMapNode _webNode;

	private SiteMapNodeCollection _listItemNodeCollection;

	private StringCollection viewFields = new StringCollection();

	private IDataSource _dataSourceOwner;

	private string _webUrl = "";

	private string _listName = "";

	private string _selectCommand = "";

	private uint m_RowLimit = 200u;

	protected IDataSource DataSourceOwner => _dataSourceOwner;

	public string WebUrl
	{
		get
		{
			return _webUrl;
		}
		set
		{
			_webUrl = value;
		}
	}

	public string ListName
	{
		get
		{
			return _listName;
		}
		set
		{
			_listName = value;
		}
	}

	public string SelectCommand
	{
		get
		{
			return _selectCommand;
		}
		set
		{
			_selectCommand = value;
		}
	}

	public uint RowLimit
	{
		get
		{
			return m_RowLimit;
		}
		set
		{
			m_RowLimit = value;
		}
	}

	public ObjectCacheDataSourceView(IDataSource dataSourceOwner, string viewName)
		: base(dataSourceOwner, viewName)
	{
		_dataSourceOwner = dataSourceOwner;
		_siteMapProvider = PortalSiteMapProvider.WebSiteMapProvider;
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments selectArguments)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		string text = SelectCommand;
		int num = text.IndexOf("<ViewFields>", StringComparison.OrdinalIgnoreCase);
		int num2 = 0;
		checked
		{
			if (num >= 0)
			{
				num2 = text.IndexOf("</ViewFields>", StringComparison.OrdinalIgnoreCase);
				string text2 = text.Substring(0, num);
				if (num2 >= num)
				{
					string text3 = text.Substring(num2 + "</ViewFields>".Length);
					string viewFieldsXml = SelectCommand.Substring(num, num2 - num + "</ViewFields>".Length);
					ParseViewFields(viewFieldsXml);
					text = text2 + text3;
				}
			}
			string text4 = "<Query>";
			string value = "</Query>";
			string query = string.Empty;
			int num3 = text.IndexOf(text4, StringComparison.OrdinalIgnoreCase);
			if (num3 >= 0)
			{
				int num4 = text.IndexOf(value, StringComparison.OrdinalIgnoreCase);
				if (num3 < num4)
				{
					query = text.Substring(num3 + text4.Length, num4 - (num3 + text4.Length));
				}
			}
			val.Query = query;
			val.RowLimit = RowLimit;
			ref PortalWebSiteMapNode webNode = ref _webNode;
			SiteMapNode siteMapNode = ((SiteMapProvider)(object)_siteMapProvider).FindSiteMapNode(WebUrl);
			webNode = (PortalWebSiteMapNode)(object)((siteMapNode is PortalWebSiteMapNode) ? siteMapNode : null);
			_listItemNodeCollection = _siteMapProvider.GetCachedListItemsByQuery(_webNode, ListName, val, SPContext.Current.Web);
			return _listItemNodeCollection;
		}
	}

	public XPathNavigator GetXPathNavigator(DataSourceSelectArguments selectArguments)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ExecuteSelect(selectArguments);
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("dsQueryResponse");
		XmlElement xmlElement2 = xmlDocument.CreateElement("NewDataSet");
		xmlElement.AppendChild(xmlElement2);
		foreach (PortalListItemSiteMapNode item in _listItemNodeCollection)
		{
			PortalListItemSiteMapNode val = item;
			XmlElement xmlElement3 = xmlDocument.CreateElement("Row");
			XmlAttributeCollection attributes = xmlElement3.Attributes;
			StringEnumerator enumerator2 = viewFields.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current = enumerator2.Current;
					if (!string.IsNullOrEmpty(current))
					{
						XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(current);
						if (val[current] != null)
						{
							xmlAttribute.Value = val[current].ToString();
						}
						else
						{
							xmlAttribute.Value = string.Empty;
						}
						attributes.Append(xmlAttribute);
					}
				}
			}
			finally
			{
				if (enumerator2 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			xmlElement2.AppendChild(xmlElement3);
		}
		xmlDocument.AppendChild(xmlElement);
		return xmlDocument.CreateNavigator();
	}

	private void ParseViewFields(string viewFieldsXml)
	{
		if (string.IsNullOrEmpty(viewFieldsXml))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(viewFieldsXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/ViewFields/FieldRef");
		foreach (XmlNode item in xmlNodeList)
		{
			if (item.Attributes["Name"] != null && !string.IsNullOrEmpty(item.Attributes["Name"].Value))
			{
				viewFields.Add(item.Attributes["Name"].Value);
			}
		}
	}
}

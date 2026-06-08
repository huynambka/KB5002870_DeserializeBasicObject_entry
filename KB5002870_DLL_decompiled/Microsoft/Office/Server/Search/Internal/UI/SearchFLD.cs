using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchFLD : Control
{
	private const string internalNameQueryParameterName = "SearchFLD.LocationName";

	private const string rssLink = "rsslink";

	private const string resultsLink = "resultslink";

	private const string locationName = "locationname";

	private const string WSUri = "http://schemas.microsoft.com/windows/2008/propertynamespace";

	private const string SPUri = "http://schemas.microsoft.com/SharePoint/Search/RSS";

	private const string prefixUri = "http://schemas.microsoft.com/opensearchext/2009/";

	private const string msschema = "ms-ose";

	private SPContext context;

	private SPWeb contextWeb;

	private SPSite contextSite;

	private string fileName = string.Empty;

	private string TemplateFlag = string.Empty;

	private bool IsPeopleScope;

	private string DefaultPeopleScopeTitle = SearchCommon.GetScopeNameByScopeID(0);

	public SearchFLD()
	{
		if (WebPartPlatform.Current == null)
		{
			throw new ArgumentNullException("WebPartPlatform.Current");
		}
		context = SPContext.Current;
		if (context == null)
		{
			throw new ArgumentNullException("SPContext.Current");
		}
		contextWeb = context.Web;
		if (contextWeb == null)
		{
			throw new ArgumentNullException("SPContext.Current.Web");
		}
		contextSite = context.Site;
		if (contextSite == null)
		{
			throw new ArgumentNullException("SPContext.Current.Site");
		}
		TemplateFlag = GetQueryStringVal(HttpContext.Current, "s");
	}

	private string GetQueryStringVal(HttpContext context2, string queryStringKey)
	{
		if (context2 == null)
		{
			throw new ArgumentNullException("HttpContext.Current");
		}
		HttpRequest request = context2.Request;
		if (request == null)
		{
			throw new ArgumentNullException("HttpContext.Current.Request");
		}
		NameValueCollection queryString = request.QueryString;
		if (queryString == null)
		{
			throw new ArgumentNullException("HttpContext.Current.Request.QueryString");
		}
		return queryString.Get(queryStringKey);
	}

	private NameValueCollection GetUrlParamValue(string urlKey)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(urlKey))
		{
			empty = GetQueryStringVal(HttpContext.Current, urlKey);
			if (string.IsNullOrEmpty(empty))
			{
				return null;
			}
			string[] array = empty.Split(new char[1] { '?' }, 2);
			if (array != null && array.Length > 0 && !string.IsNullOrEmpty(array[0]))
			{
				nameValueCollection.Add("pageLink", array[0]);
			}
			if (array != null && array.Length > 1 && !string.IsNullOrEmpty(array[1]))
			{
				string[] array2 = array[1].Split('&');
				string[] array3 = array2;
				foreach (string text in array3)
				{
					string[] array4 = text.Split('=');
					nameValueCollection.Add(array4[0], array4[1]);
				}
			}
			return nameValueCollection;
		}
		throw new ArgumentNullException("SearchFLD.UrlKey");
	}

	private LocationConfiguration GetLocationConfiguration()
	{
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			throw new ArgumentNullException("SPServiceContext.Current");
		}
		LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "locationname");
		if (string.IsNullOrEmpty(queryStringVal))
		{
			throw new ArgumentNullException("SearchFLD.LocationName");
		}
		locationConfigurations.TryGetLocationConfigurationByInternalName(queryStringVal, out var configuration);
		if (configuration == null)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.Federation_CannotFindLocation));
		}
		return configuration;
	}

	private bool ContainsUrl(LocationConfiguration locationConfig, string type)
	{
		XmlDocument xmlDocument = locationConfig.ExportToXml();
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Url");
		if (elementsByTagName != null)
		{
			foreach (XmlNode item in elementsByTagName)
			{
				XmlAttributeCollection attributes = item.Attributes;
				if (attributes == null)
				{
					continue;
				}
				try
				{
					if (attributes["type"].InnerText.Trim() == type)
					{
						return true;
					}
				}
				catch (Exception)
				{
				}
			}
		}
		return false;
	}

	private XmlDocument ConfigureTemplate()
	{
		LocationConfiguration locationConfiguration = GetLocationConfiguration();
		if (locationConfiguration.Type == LocationType.LocalSharepoint || locationConfiguration.Type == LocationType.FASTSearch)
		{
			string queryStringVal = GetQueryStringVal(HttpContext.Current, "rsslink");
			if (string.IsNullOrEmpty(queryStringVal))
			{
				throw new ArgumentNullException("rsslink");
			}
			string htmlUrlTemplate = string.Empty;
			string rssUrlTemplate = string.Empty;
			if (!ContainsUrl(locationConfiguration, "application/rss+xml") || !ContainsUrl(locationConfiguration, "application/xml+rss"))
			{
				rssUrlTemplate = ConfigureSharepointRssTemplate(locationConfiguration.ConnectionUrlTemplate);
			}
			if (!ContainsUrl(locationConfiguration, "text/html"))
			{
				htmlUrlTemplate = ConfigureSharepointHtmlTemplate(locationConfiguration.MoreLinkTemplate);
			}
			if (TemplateFlag == "0")
			{
				return ShortTemplate(locationConfiguration, htmlUrlTemplate);
			}
			return CreateFLD(locationConfiguration, rssUrlTemplate, htmlUrlTemplate);
		}
		string rssUrlTemplate2 = string.Empty;
		string htmlUrlTemplate2 = string.Empty;
		if (!ContainsUrl(locationConfiguration, "application/rss+xml") || !ContainsUrl(locationConfiguration, "application/xml+rss"))
		{
			rssUrlTemplate2 = locationConfiguration.ConnectionUrlTemplate.Replace("&#47;", "/").Replace("&amp;", "&");
		}
		if (!ContainsUrl(locationConfiguration, "text/html") && !string.IsNullOrEmpty(locationConfiguration.MoreLinkTemplate))
		{
			htmlUrlTemplate2 = locationConfiguration.MoreLinkTemplate.Replace("&#47;", "/").Replace("&amp;", "&");
		}
		if (TemplateFlag == "0")
		{
			return ShortTemplate(locationConfiguration, htmlUrlTemplate2);
		}
		return CreateFLD(locationConfiguration, rssUrlTemplate2, htmlUrlTemplate2);
	}

	private static XmlDocument ShortTemplate(LocationConfiguration locationConfig, string htmlUrlTemplate)
	{
		XmlDocument xmlDocument = locationConfig.ExportToXml();
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("xmlns", "ms-ose", "http://www.w3.org/2000/xmlns/");
		xmlAttribute.Value = "http://schemas.microsoft.com/opensearchext/2009/";
		documentElement.Attributes.Append(xmlAttribute);
		XmlNodeList xmlNodeList = null;
		do
		{
			try
			{
				xmlNodeList = xmlDocument.GetElementsByTagName("Visualization");
				try
				{
					if (xmlNodeList != null)
					{
						documentElement.RemoveChild(xmlNodeList[0]);
					}
				}
				catch (NullReferenceException)
				{
					break;
				}
			}
			catch (ArgumentException)
			{
				break;
			}
		}
		while (xmlNodeList != null);
		if (!string.IsNullOrEmpty(htmlUrlTemplate))
		{
			XmlNode xmlNode = xmlDocument.CreateElement("Url", "http://a9.com/-/spec/opensearch/1.1/");
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("type");
			xmlAttribute2.Value = "text/html";
			xmlNode.Attributes.Append(xmlAttribute2);
			XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("template");
			xmlAttribute3.Value = htmlUrlTemplate;
			xmlNode.Attributes.Append(xmlAttribute3);
			XmlNode xmlNode2 = null;
			try
			{
				xmlNode2 = xmlDocument.GetElementsByTagName("ConnectionUrlTemplate")[0];
				documentElement.InsertBefore(xmlNode, xmlNode2);
			}
			catch (ArgumentException)
			{
				documentElement.AppendChild(xmlNode);
			}
			catch (NullReferenceException)
			{
				documentElement.AppendChild(xmlNode);
			}
		}
		return xmlDocument;
	}

	private XmlDocument CreateFLD(LocationConfiguration locationConfig, string rssUrlTemplate, string htmlUrlTemplate)
	{
		XmlDocument xmlDocument = locationConfig.ExportToXml();
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("xmlns", "ms-ose", "http://www.w3.org/2000/xmlns/");
		xmlAttribute.Value = "http://schemas.microsoft.com/opensearchext/2009/";
		documentElement.Attributes.Append(xmlAttribute);
		if (!string.IsNullOrEmpty(rssUrlTemplate))
		{
			XmlNode xmlNode = xmlDocument.CreateElement("Url", "http://a9.com/-/spec/opensearch/1.1/");
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("type");
			xmlAttribute2.Value = "application/rss+xml";
			xmlNode.Attributes.Append(xmlAttribute2);
			XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("template");
			xmlAttribute3.Value = rssUrlTemplate;
			xmlNode.Attributes.Append(xmlAttribute3);
			XmlNode xmlNode2 = null;
			try
			{
				xmlNode2 = xmlDocument.GetElementsByTagName("ConnectionUrlTemplate")[0];
			}
			catch (Exception)
			{
				documentElement.AppendChild(xmlNode);
			}
			if (xmlNode2 != null)
			{
				try
				{
					documentElement.InsertBefore(xmlNode, xmlNode2);
				}
				catch (Exception)
				{
					documentElement.AppendChild(xmlNode);
				}
			}
		}
		if (!string.IsNullOrEmpty(htmlUrlTemplate))
		{
			XmlNode xmlNode3 = xmlDocument.CreateElement("Url", "http://a9.com/-/spec/opensearch/1.1/");
			XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("type");
			xmlAttribute4.Value = "text/html";
			xmlNode3.Attributes.Append(xmlAttribute4);
			XmlAttribute xmlAttribute5 = xmlDocument.CreateAttribute("template");
			xmlAttribute5.Value = htmlUrlTemplate;
			xmlNode3.Attributes.Append(xmlAttribute5);
			XmlNode xmlNode4 = null;
			try
			{
				xmlNode4 = xmlDocument.GetElementsByTagName("ConnectionUrlTemplate")[0];
			}
			catch (Exception)
			{
				documentElement.AppendChild(xmlNode3);
			}
			if (xmlNode4 != null)
			{
				try
				{
					documentElement.InsertBefore(xmlNode3, xmlNode4);
				}
				catch (Exception)
				{
					documentElement.AppendChild(xmlNode3);
				}
			}
		}
		fileName = contextWeb.Title;
		NameValueCollection urlParamValue = GetUrlParamValue("rsslink");
		string text = urlParamValue.Get("u");
		if (!string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.UrlKeyValueDecode(text);
			try
			{
				SPList list = contextWeb.GetList(text);
				string empty = string.Empty;
				if (list != null)
				{
					empty = " - " + list.Title;
					fileName += empty;
				}
			}
			catch (Exception)
			{
			}
		}
		XmlNode xmlNode5 = null;
		try
		{
			xmlNode5 = xmlDocument.GetElementsByTagName("ShortName")[0];
			xmlNode5.InnerXml = fileName;
		}
		catch (Exception)
		{
		}
		XmlNode xmlNode6 = null;
		string innerXml = fileName.Replace(" ", "_");
		try
		{
			xmlNode6 = xmlDocument.GetElementsByTagName("InternalName")[0];
			xmlNode6.InnerXml = innerXml;
		}
		catch (Exception)
		{
		}
		XmlNode propertyMap = CreateMapList(xmlDocument);
		CreateMapping(xmlDocument, propertyMap, "System.FileExtension", "dotfileextension");
		if (!IsPeopleScope)
		{
			CreateMapping(xmlDocument, propertyMap, "System.Search.AutoSummary", "hithighlightedsummary");
		}
		else
		{
			CreateMapping(xmlDocument, propertyMap, "System.Search.AutoSummary", "aboutme");
		}
		CreateMapping(xmlDocument, propertyMap, "System.Size", "size");
		CreateMapping(xmlDocument, propertyMap, "System.Photo.DateTaken", "datepicturetaken");
		CreateMapping(xmlDocument, propertyMap, "System.Contact.JobTitle", "jobtitle");
		CreateMapping(xmlDocument, propertyMap, "System.Contact.BusinessTelephone", "workphone");
		CreateMapping(xmlDocument, propertyMap, "System.Contact.OfficeLocation", "officenumber");
		CreateMapping(xmlDocument, propertyMap, "System.Contact.EmailAddress", "workemail");
		return xmlDocument;
	}

	private string ConfigureSharepointRssTemplate(string connectionUrlTemplate)
	{
		StringBuilder stringBuilder = new StringBuilder();
		NameValueCollection urlParamValue = GetUrlParamValue("rsslink");
		if (urlParamValue == null)
		{
			throw new ArgumentNullException("rss NameValuecCollection");
		}
		string value = urlParamValue.Get("pageLink");
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(value);
			stringBuilder.Append('?');
		}
		if (string.IsNullOrEmpty(connectionUrlTemplate))
		{
			stringBuilder.Append("k={searchTerms}");
		}
		else
		{
			stringBuilder.Append("k=");
			stringBuilder.Append(connectionUrlTemplate);
		}
		string value2 = urlParamValue.Get("s");
		if (!string.IsNullOrEmpty(value2))
		{
			stringBuilder.Append("&s=");
			stringBuilder.Append(value2);
			if (DefaultPeopleScopeTitle.Equals(value2, StringComparison.OrdinalIgnoreCase))
			{
				IsPeopleScope = true;
			}
		}
		string value3 = urlParamValue.Get("v");
		if (!string.IsNullOrEmpty(value3))
		{
			stringBuilder.Append("&v=");
			stringBuilder.Append(value3);
		}
		string value4 = urlParamValue.Get("u");
		if (!string.IsNullOrEmpty(value4))
		{
			stringBuilder.Append("&u=");
			stringBuilder.Append(value4);
		}
		string value5 = urlParamValue.Get("cs");
		if (!string.IsNullOrEmpty(value5))
		{
			stringBuilder.Append("&cs=");
			stringBuilder.Append(value5);
		}
		string value6 = urlParamValue.Get("ep");
		if (!string.IsNullOrEmpty(value6))
		{
			stringBuilder.Append("&ep=");
			stringBuilder.Append(value6);
		}
		string value7 = urlParamValue.Get("en");
		if (!string.IsNullOrEmpty(value7))
		{
			stringBuilder.Append("&en=");
			stringBuilder.Append(value7);
		}
		string value8 = urlParamValue.Get("rm");
		if (!string.IsNullOrEmpty(value6))
		{
			stringBuilder.Append("&rm=");
			stringBuilder.Append(value8);
		}
		string value9 = urlParamValue.Get("es");
		if (!string.IsNullOrEmpty(value9))
		{
			stringBuilder.Append("&es=");
			stringBuilder.Append(value9);
		}
		string value10 = urlParamValue.Get("provider");
		if (!string.IsNullOrEmpty(value10))
		{
			stringBuilder.Append("&provider=");
			stringBuilder.Append(value10);
		}
		stringBuilder.Append("&count={count?}");
		stringBuilder.Append("&start={startIndex?}");
		stringBuilder.Append("&lang={language?}");
		return stringBuilder.ToString();
	}

	private string ConfigureSharepointHtmlTemplate(string MoreLinkTemplate)
	{
		string queryStringVal = GetQueryStringVal(HttpContext.Current, "resultslink");
		if (string.IsNullOrEmpty(queryStringVal))
		{
			if (!string.IsNullOrEmpty(MoreLinkTemplate))
			{
				return MoreLinkTemplate;
			}
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		NameValueCollection urlParamValue = GetUrlParamValue("resultslink");
		if (urlParamValue == null)
		{
			throw new ArgumentNullException("html NameValuecCollection");
		}
		string value = urlParamValue.Get("pageLink");
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(value);
			stringBuilder.Append('?');
		}
		stringBuilder.Append("k={searchTerms}");
		string value2 = urlParamValue.Get("s");
		if (!string.IsNullOrEmpty(value2))
		{
			stringBuilder.Append("&s=");
			stringBuilder.Append(value2);
		}
		string value3 = urlParamValue.Get("v");
		if (!string.IsNullOrEmpty(value3))
		{
			stringBuilder.Append("&v=");
			stringBuilder.Append(value3);
		}
		string value4 = urlParamValue.Get("u");
		if (!string.IsNullOrEmpty(value4))
		{
			stringBuilder.Append("&u=");
			stringBuilder.Append(value4);
		}
		string value5 = urlParamValue.Get("cs");
		if (!string.IsNullOrEmpty(value5))
		{
			stringBuilder.Append("&cs=");
			stringBuilder.Append(value5);
		}
		if (TemplateFlag != "0")
		{
			stringBuilder.Append("&start={startIndex?}");
		}
		return stringBuilder.ToString();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		XmlDocument xmlDocument = ConfigureTemplate();
		Page.Response.ClearHeaders();
		Page.Response.ClearContent();
		fileName += ".OSDX";
		Page.Response.AddHeader("Content-Disposition", "inline; filename=" + fileName);
		Page.Response.ContentType = "application/opensearchdescription+xml";
		xmlDocument.Save(Page.Response.OutputStream);
	}

	private XmlNode CreateMapList(XmlDocument parent)
	{
		XmlNode documentElement = parent.DocumentElement;
		XmlNode xmlNode = parent.CreateElement("ms-ose", "ResultsProcessing", "http://schemas.microsoft.com/opensearchext/2009/");
		XmlAttribute xmlAttribute = parent.CreateAttribute("format");
		xmlAttribute.Value = "application/rss+xml";
		xmlNode.Attributes.Append(xmlAttribute);
		documentElement.AppendChild(xmlNode);
		XmlNode xmlNode2 = parent.CreateElement("ms-ose", "PropertyMapList", "http://schemas.microsoft.com/opensearchext/2009/");
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = parent.CreateElement("ms-ose", "PropertyMap", "http://schemas.microsoft.com/opensearchext/2009/");
		xmlNode3.Prefix = "ms-ose";
		XmlAttribute xmlAttribute2 = parent.CreateAttribute("sourceNamespaceURI");
		xmlAttribute2.Value = "http://schemas.microsoft.com/SharePoint/Search/RSS";
		xmlNode3.Attributes.Append(xmlAttribute2);
		xmlNode2.AppendChild(xmlNode3);
		if (IsPeopleScope)
		{
			XmlNode xmlNode4 = parent.CreateElement("ms-ose", "PropertyDefaultValues", "http://schemas.microsoft.com/opensearchext/2009/");
			xmlNode.AppendChild(xmlNode4);
			XmlNode xmlNode5 = parent.CreateElement("ms-ose", "Property", "http://schemas.microsoft.com/opensearchext/2009/");
			xmlNode3.Prefix = "ms-ose";
			xmlNode4.AppendChild(xmlNode5);
			XmlAttribute xmlAttribute3 = parent.CreateAttribute("name");
			xmlAttribute3.Value = "System.PropList.ContentViewModeForSearch";
			xmlNode5.Attributes.Append(xmlAttribute3);
			xmlNode5.InnerXml = "prop:~System.ItemNameDisplay;~System.Contact.BusinessTelephone;~System.Contact.EmailAddress;System.Search.AutoSummary;~System.Contact.EmailAddress;System.Contact.JobTitle;System.Contact.OfficeLocation";
			XmlNode xmlNode6 = parent.CreateElement("ms-ose", "Property", "http://schemas.microsoft.com/opensearchext/2009/");
			xmlNode3.Prefix = "ms-ose";
			xmlNode4.AppendChild(xmlNode6);
			XmlAttribute xmlAttribute4 = parent.CreateAttribute("name");
			xmlAttribute4.Value = "System.PropList.PreviewDetails";
			xmlNode6.Attributes.Append(xmlAttribute4);
			xmlNode6.InnerXml = "prop:*System.Contact.JobTitle;*System.Contact.BUsinessTelephone;*System.Contact.OfficeLocation;*System.Contact.HomeTelephone;*System.Contact.MobileTelephone;*System.Contact.EmailAddress;*System.Contact.IMAddress;*System.Company;*System.Contact.FileAsName";
		}
		return xmlNode3;
	}

	private void CreateMapping(XmlDocument parent, XmlNode propertyMap, string WSValue, string SPValue)
	{
		XmlNode xmlNode = parent.CreateElement("ms-ose", "Source", "http://schemas.microsoft.com/opensearchext/2009/");
		xmlNode.Prefix = "ms-ose";
		XmlAttribute xmlAttribute = parent.CreateAttribute("path");
		xmlAttribute.Value = SPValue;
		xmlNode.Attributes.Append(xmlAttribute);
		propertyMap.AppendChild(xmlNode);
		XmlNode xmlNode2 = parent.CreateElement("ms-ose", "Property", "http://schemas.microsoft.com/opensearchext/2009/");
		xmlNode2.Prefix = "ms-ose";
		XmlAttribute xmlAttribute2 = parent.CreateAttribute("schema");
		xmlAttribute2.Value = "http://schemas.microsoft.com/windows/2008/propertynamespace";
		xmlNode2.Attributes.Append(xmlAttribute2);
		XmlAttribute xmlAttribute3 = parent.CreateAttribute("name");
		xmlAttribute3.Value = WSValue;
		xmlNode2.Attributes.Append(xmlAttribute3);
		xmlNode.AppendChild(xmlNode2);
	}
}

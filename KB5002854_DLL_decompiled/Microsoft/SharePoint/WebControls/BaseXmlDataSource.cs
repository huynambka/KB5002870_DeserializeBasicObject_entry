using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[ProxyDesigner("Microsoft.Web.Design.Remote.FpHierarchicalDataSourceProxyDesigner, Microsoft.Web.Design.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseXmlDataSource : HierarchicalDataSourceControl, IDataSource
{
	private const string DefaultViewName = "DefaultView";

	protected XmlDocument _xmlCachedDocument;

	private static IFormatProvider s_ifp;

	private string _serverPath = string.Empty;

	private string _xmlDocPath = string.Empty;

	private string _xPath = string.Empty;

	private ParameterCollection _xmlDocPathParameters;

	private string[] _viewNames;

	private CacheObject _cache;

	private bool _cacheLookupDone;

	private Exception _lastException;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection DataFileParameters
	{
		get
		{
			if (_xmlDocPathParameters == null)
			{
				_xmlDocPathParameters = new ParameterCollection();
				if (base.IsTrackingViewState)
				{
					((IStateManager)_xmlDocPathParameters).TrackViewState();
				}
			}
			return _xmlDocPathParameters;
		}
	}

	private CacheObject Cache
	{
		get
		{
			if (_cache == null)
			{
				_cache = new CacheObject();
				_cache.Enabled = false;
				if (base.IsTrackingViewState)
				{
					((IStateManager)_cache).TrackViewState();
				}
			}
			return _cache;
		}
	}

	[DefaultValue(0)]
	[TypeConverter(typeof(DataSourceCacheDurationConverter))]
	public virtual int CacheDuration
	{
		get
		{
			return Cache.Duration;
		}
		set
		{
			Cache.Duration = value;
		}
	}

	[DefaultValue(0)]
	[TypeConverter(typeof(DataSourceCacheDurationConverter))]
	public virtual int ErrorCacheDuration
	{
		get
		{
			return Cache.ErrorDuration;
		}
		set
		{
			Cache.ErrorDuration = value;
		}
	}

	protected Exception LastException
	{
		get
		{
			return _lastException;
		}
		set
		{
			_lastException = value;
		}
	}

	[DefaultValue(DataSourceCacheExpiry.Absolute)]
	public virtual DataSourceCacheExpiry CacheExpirationPolicy
	{
		get
		{
			return Cache.ExpirationPolicy;
		}
		set
		{
			Cache.ExpirationPolicy = value;
		}
	}

	[DefaultValue("")]
	public virtual string CacheKeyDependency
	{
		get
		{
			return Cache.KeyDependency;
		}
		set
		{
			Cache.KeyDependency = value;
		}
	}

	[DefaultValue(false)]
	public virtual bool EnableCaching
	{
		get
		{
			return Cache.Enabled;
		}
		set
		{
			Cache.Enabled = value;
		}
	}

	[DefaultValue(true)]
	protected virtual bool AppendUserNameToCacheKey => true;

	public string XPath
	{
		get
		{
			return _xPath;
		}
		set
		{
			for (int num = value.IndexOf(':'); num != -1; num = value.IndexOf(':', num + 2))
			{
				if (num == value.Length - 1)
				{
					throw new Exception(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BaseXmlDataSourceXPathEndsIn"), new object[1] { ":" }));
				}
				if (value[num + 1] != ':')
				{
					throw new Exception(SPResource.GetString("BaseXmlDataSourceXPathContainsNamespacePrefix"));
				}
				if (num == value.Length - 2)
				{
					throw new Exception(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BaseXmlDataSourceXPathEndsIn"), new object[1] { "::" }));
				}
			}
			_xPath = value;
		}
	}

	protected string XmlDocPath
	{
		get
		{
			return _xmlDocPath;
		}
		set
		{
			_xmlDocPath = value;
		}
	}

	internal static IFormatProvider FormatProvider
	{
		get
		{
			if (s_ifp == null)
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				s_ifp = stringWriter.FormatProvider;
			}
			return s_ifp;
		}
	}

	event EventHandler IDataSource.DataSourceChanged
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		add
		{
			((IHierarchicalDataSource)this).DataSourceChanged += value;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		remove
		{
			((IHierarchicalDataSource)this).DataSourceChanged -= value;
		}
	}

	public BaseXmlDataSource()
	{
	}

	internal bool AllowAuthenticatedExternalDataSource()
	{
		bool result = true;
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (context != null && context.Site != null)
		{
			result = context.Site.WebApplication.IisSettings.ContainsKey(context.Site.Zone) && !context.Site.WebApplication.IisSettings[context.Site.Zone].DisableKerberos;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	DataSourceView IDataSource.GetView(string viewName)
	{
		if (viewName.Length == 0)
		{
			viewName = "DefaultView";
		}
		return new XmlDataSourceView(this, viewName);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	ICollection IDataSource.GetViewNames()
	{
		if (_viewNames == null)
		{
			_viewNames = new string[1] { "DefaultView" };
		}
		return _viewNames;
	}

	public XmlDocument GetXmlDocument()
	{
		string text = UseDataFileParameters();
		_xmlCachedDocument = null;
		string cacheKey = GetCacheKey(text);
		CachedXmlDocument cachedXmlDocument = null;
		if (!_cacheLookupDone && Cache.Enabled)
		{
			cachedXmlDocument = Cache.LoadDataFromCache(cacheKey) as CachedXmlDocument;
			_cacheLookupDone = true;
		}
		if (cachedXmlDocument != null && Cache.Enabled && cachedXmlDocument.LastCacheCheck < DateTime.Now - TimeSpan.FromSeconds(15.0) && CheckLastModifiedIsValid(text, cachedXmlDocument))
		{
			if (cachedXmlDocument.IsObjectInErrorState)
			{
				Exception exceptionObject = cachedXmlDocument.ExceptionObject;
				throw exceptionObject;
			}
			_xmlCachedDocument = cachedXmlDocument.DataDocument;
		}
		if (_xmlCachedDocument == null)
		{
			Execute(text);
			if (Cache.Enabled)
			{
				if (_xmlCachedDocument != null)
				{
					if (cachedXmlDocument == null)
					{
						cachedXmlDocument = new CachedXmlDocument();
					}
					cachedXmlDocument.DataDocument = _xmlCachedDocument;
					cachedXmlDocument.ExceptionObject = null;
					cachedXmlDocument.LastCacheCheck = DateTime.Now;
					cachedXmlDocument.LastModifiedOfDoc = GetLastModifiedTime();
					Cache.SaveDataToCache(cacheKey, cachedXmlDocument);
				}
				else if (LastException != null)
				{
					if (cachedXmlDocument == null)
					{
						cachedXmlDocument = new CachedXmlDocument();
					}
					cachedXmlDocument.DataDocument = null;
					cachedXmlDocument.ExceptionObject = LastException;
					cachedXmlDocument.LastCacheCheck = DateTime.Now;
					cachedXmlDocument.LastModifiedOfDoc = GetLastModifiedTime();
					Cache.SaveDataToCache(cacheKey, cachedXmlDocument);
					Exception lastException = LastException;
					throw lastException;
				}
			}
		}
		return _xmlCachedDocument;
	}

	internal virtual bool CheckLastModifiedIsValid(string requestUrl, CachedXmlDocument cacheDoc)
	{
		return true;
	}

	internal virtual DateTime GetLastModifiedTime()
	{
		return DateTime.MinValue;
	}

	internal static void UpdateOnXmlDocument(XmlDocument doc, IOrderedDictionary values, XmlNamespaceManager manager)
	{
		foreach (DictionaryEntry value in values)
		{
			string text = (string)value.Key;
			string innerText = value.Value.ToString();
			XmlNode xmlNode = ((manager != null) ? doc.SelectSingleNode(text, manager) : doc.SelectSingleNode(text));
			if (xmlNode == null)
			{
				xmlNode = CreateSpecificNode(doc, text, manager);
			}
			if (xmlNode != null)
			{
				xmlNode.InnerText = innerText;
			}
		}
	}

	internal static void InsertOnXmlDocument(XmlDocument doc, IOrderedDictionary keys, XmlNamespaceManager manager)
	{
		string text = null;
		XmlNode xmlNode = null;
		foreach (DictionaryEntry key in keys)
		{
			string text2 = (string)key.Key;
			string innerText = key.Value.ToString();
			if (text == null || !text2.StartsWith(text))
			{
				text = text2;
				xmlNode = CreateSpecificNode(doc, text, manager);
				if (xmlNode != null)
				{
					xmlNode.InnerText = innerText;
				}
			}
			else
			{
				string path = text2.Substring(text.Length + 1);
				XmlNode xmlNode2 = CreateContextNodeBasedNode(doc, xmlNode, path, manager);
				if (xmlNode2 != null)
				{
					xmlNode2.InnerText = innerText;
				}
			}
		}
	}

	internal static void DeleteOnXmlDocument(XmlDocument doc, IOrderedDictionary keys, XmlNamespaceManager manager)
	{
		foreach (DictionaryEntry key in keys)
		{
			string xpath = (string)key.Key;
			XmlNode xmlNode = ((manager != null) ? doc.SelectSingleNode(xpath, manager) : doc.SelectSingleNode(xpath));
			xmlNode?.ParentNode.RemoveChild(xmlNode);
		}
	}

	internal static XmlNode CreateSpecificNode(XmlDocument doc, string path, XmlNamespaceManager manager)
	{
		int num = path.LastIndexOf("/");
		if (num == -1)
		{
			return null;
		}
		string text = path.Substring(0, num);
		if (text.Length == 0)
		{
			text = "/";
		}
		string text2 = path.Substring(num + 1);
		XmlNode xmlNode = ((manager != null) ? doc.SelectSingleNode(text, manager) : doc.SelectSingleNode(text));
		if (xmlNode == null)
		{
			if (text == "/")
			{
				return null;
			}
			xmlNode = CreateSpecificNode(doc, text, manager);
		}
		if (xmlNode is XmlElement)
		{
			XmlElement xmlElement = xmlNode as XmlElement;
			if (text2.Equals("text()"))
			{
				return xmlElement;
			}
			if (text2.StartsWith("@"))
			{
				return SetAttributeOnElement(xmlElement, text2.Substring(1), manager);
			}
			return CreateChildElementOnElement(xmlElement, text2, manager);
		}
		return null;
	}

	internal static XmlNode CreateContextNodeBasedNode(XmlDocument doc, XmlNode xContextNode, string path, XmlNamespaceManager manager)
	{
		int num = path.IndexOf("/");
		if (num != -1)
		{
			string qualifiedName = path.Substring(0, num);
			string path2 = path.Substring(num + 1);
			XmlNode xContextNode2 = CreateChildElementOnElement((XmlElement)xContextNode, qualifiedName, manager);
			return CreateContextNodeBasedNode(doc, xContextNode2, path2, manager);
		}
		if (path.Equals("text()"))
		{
			return xContextNode;
		}
		if (path.StartsWith("@"))
		{
			return SetAttributeOnElement((XmlElement)xContextNode, path.Substring(1), manager);
		}
		return CreateChildElementOnElement((XmlElement)xContextNode, path, manager);
	}

	internal static XmlElement CreateChildElementOnElement(XmlElement elem, string qualifiedName, XmlNamespaceManager manager)
	{
		XmlElement xmlElement = null;
		if (manager != null)
		{
			int num = qualifiedName.IndexOf(':');
			if (num != -1)
			{
				string prefix = qualifiedName.Substring(0, num);
				string text = manager.LookupNamespace(prefix);
				if (text != null)
				{
					string localName = qualifiedName.Substring(num + 1);
					string prefixOfNamespace = elem.GetPrefixOfNamespace(text);
					xmlElement = ((prefixOfNamespace != null) ? elem.OwnerDocument.CreateElement(prefixOfNamespace, localName, text) : elem.OwnerDocument.CreateElement(qualifiedName, text));
				}
			}
		}
		if (xmlElement == null)
		{
			xmlElement = elem.OwnerDocument.CreateElement(qualifiedName);
		}
		return (XmlElement)elem.AppendChild(xmlElement);
	}

	internal static XmlAttribute SetAttributeOnElement(XmlElement elem, string name, XmlNamespaceManager manager)
	{
		if (manager != null)
		{
			int num = name.IndexOf(':');
			if (num != -1)
			{
				string prefix = name.Substring(0, num);
				string text = manager.LookupNamespace(prefix);
				if (text != null)
				{
					return elem.SetAttributeNode(name.Substring(num + 1), text);
				}
			}
		}
		return elem.SetAttributeNode(name, null);
	}

	protected virtual string UseDataFileParameters()
	{
		if (DataFileParameters.Count > 2)
		{
			return string.Empty;
		}
		if (DataFileParameters.Count == 0)
		{
			return XmlDocPath;
		}
		if (DataFileParameters.Count == 2)
		{
			StringBuilder stringBuilder = new StringBuilder();
			IOrderedDictionary values = DataFileParameters.GetValues(Context, this);
			string text = (string)values["FilePath"];
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(text);
				if (!text.EndsWith("/"))
				{
					stringBuilder.Append("/");
				}
			}
			string value = (string)values["FileName"];
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.Append(value);
			}
			if (!Uri.IsWellFormedUriString(stringBuilder.ToString(), UriKind.Absolute))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				if (contextWeb != null)
				{
					string text2 = contextWeb.Url;
					if (!text2.EndsWith("/"))
					{
						text2 += '/';
					}
					stringBuilder.Insert(0, text2);
				}
			}
			return stringBuilder.ToString();
		}
		if (DataFileParameters.Count == 1)
		{
			IOrderedDictionary values2 = DataFileParameters.GetValues(Context, this);
			string text3 = (string)values2[0];
			Uri uri = new Uri(XmlDocPath);
			UriBuilder uriBuilder = new UriBuilder(uri);
			string[] segments = uri.Segments;
			string text4 = string.Empty;
			for (int i = 0; i < segments.Length - 1; i++)
			{
				text4 += segments[i];
			}
			text4 += text3;
			uriBuilder.Path = text4;
			return uriBuilder.Uri.ToString();
		}
		return string.Empty;
	}

	protected XmlDocument Execute(string request)
	{
		SPSite spsite = null;
		try
		{
			if (!GetAdminSettings(out spsite).DataSourceControlEnabled)
			{
				throw new DataSourceControlDisabledException(SPResource.GetString("DataSourceControlDisabled"));
			}
			string text = FetchData(request);
			if (text != null && text.Length > 0)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				ULS.SendTraceTag(538019522u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BaseXmlDataSource: Setting DtdProcessing to Prohibit");
				XmlSecureResolver xmlResolver = (XmlSecureResolver)(xmlTextReader.XmlResolver = new XmlSecureResolver(new XmlUrlResolver(), request));
				XmlReader xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
				try
				{
					do
					{
						xmlReader.Read();
					}
					while (xmlReader.NodeType != XmlNodeType.Element);
				}
				catch (XmlException)
				{
					throw new Exception("<xmlurlerror>The data source you have selected is not a valid XML file.</xmlurlerror>");
				}
				_xmlCachedDocument = new XmlDocument();
				_xmlCachedDocument.XmlResolver = xmlResolver;
				_xmlCachedDocument.LoadXml(text);
			}
		}
		finally
		{
			spsite?.Close();
		}
		return _xmlCachedDocument;
	}

	protected abstract string FetchData(string requestUrl);

	private string GetCacheKey(string requestUrl)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb != null && contextWeb.CurrentUser != null && AppendUserNameToCacheKey)
		{
			return requestUrl + "\t" + contextWeb.CurrentUser.Name;
		}
		return requestUrl;
	}

	internal static SPDataRetrievalServicesSettings GetAdminSettings(out SPSite spsite)
	{
		SPDataRetrievalServicesSettings sPDataRetrievalServicesSettings = null;
		spsite = null;
		try
		{
			HttpContext current = HttpContext.Current;
			SPWeb sPWeb;
			if (current != null)
			{
				sPWeb = SPControl.GetContextWeb(current);
			}
			else
			{
				spsite = new SPSite("");
				sPWeb = spsite.OpenWeb();
			}
			return sPWeb.DataRetrievalServicesSettings;
		}
		catch
		{
			throw new SPException(string.Format(FormatProvider, "Configuration Error"));
		}
	}
}

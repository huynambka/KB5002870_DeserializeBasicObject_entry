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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002387 RID: 9095
	[PersistChildren(false)]
	[ProxyDesigner("Microsoft.Web.Design.Remote.FpHierarchicalDataSourceProxyDesigner, Microsoft.Web.Design.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")]
	[ParseChildren(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class BaseXmlDataSource : HierarchicalDataSourceControl, IDataSource
	{
		// Token: 0x0601641E RID: 91166 RVA: 0x0088710E File Offset: 0x0088530E
		public BaseXmlDataSource()
		{
		}

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x0601641F RID: 91167 RVA: 0x00887137 File Offset: 0x00885337
		// (remove) Token: 0x06016420 RID: 91168 RVA: 0x00887140 File Offset: 0x00885340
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

		// Token: 0x17006A44 RID: 27204
		// (get) Token: 0x06016421 RID: 91169 RVA: 0x00887149 File Offset: 0x00885349
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection DataFileParameters
		{
			get
			{
				if (this._xmlDocPathParameters == null)
				{
					this._xmlDocPathParameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._xmlDocPathParameters).TrackViewState();
					}
				}
				return this._xmlDocPathParameters;
			}
		}

		// Token: 0x17006A45 RID: 27205
		// (get) Token: 0x06016422 RID: 91170 RVA: 0x00887177 File Offset: 0x00885377
		private CacheObject Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new CacheObject();
					this._cache.Enabled = false;
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._cache).TrackViewState();
					}
				}
				return this._cache;
			}
		}

		// Token: 0x06016423 RID: 91171 RVA: 0x008871B4 File Offset: 0x008853B4
		internal bool AllowAuthenticatedExternalDataSource()
		{
			bool flag = true;
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.Site != null)
			{
				flag = context.Site.WebApplication.IisSettings.ContainsKey(context.Site.Zone) && !context.Site.WebApplication.IisSettings[context.Site.Zone].DisableKerberos;
			}
			return flag;
		}

		// Token: 0x17006A46 RID: 27206
		// (get) Token: 0x06016424 RID: 91172 RVA: 0x00887229 File Offset: 0x00885429
		// (set) Token: 0x06016425 RID: 91173 RVA: 0x00887236 File Offset: 0x00885436
		[DefaultValue(0)]
		[TypeConverter(typeof(DataSourceCacheDurationConverter))]
		public virtual int CacheDuration
		{
			get
			{
				return this.Cache.Duration;
			}
			set
			{
				this.Cache.Duration = value;
			}
		}

		// Token: 0x17006A47 RID: 27207
		// (get) Token: 0x06016426 RID: 91174 RVA: 0x00887244 File Offset: 0x00885444
		// (set) Token: 0x06016427 RID: 91175 RVA: 0x00887251 File Offset: 0x00885451
		[DefaultValue(0)]
		[TypeConverter(typeof(DataSourceCacheDurationConverter))]
		public virtual int ErrorCacheDuration
		{
			get
			{
				return this.Cache.ErrorDuration;
			}
			set
			{
				this.Cache.ErrorDuration = value;
			}
		}

		// Token: 0x17006A48 RID: 27208
		// (get) Token: 0x06016428 RID: 91176 RVA: 0x0088725F File Offset: 0x0088545F
		// (set) Token: 0x06016429 RID: 91177 RVA: 0x00887267 File Offset: 0x00885467
		protected Exception LastException
		{
			get
			{
				return this._lastException;
			}
			set
			{
				this._lastException = value;
			}
		}

		// Token: 0x17006A49 RID: 27209
		// (get) Token: 0x0601642A RID: 91178 RVA: 0x00887270 File Offset: 0x00885470
		// (set) Token: 0x0601642B RID: 91179 RVA: 0x0088727D File Offset: 0x0088547D
		[DefaultValue(DataSourceCacheExpiry.Absolute)]
		public virtual DataSourceCacheExpiry CacheExpirationPolicy
		{
			get
			{
				return this.Cache.ExpirationPolicy;
			}
			set
			{
				this.Cache.ExpirationPolicy = value;
			}
		}

		// Token: 0x17006A4A RID: 27210
		// (get) Token: 0x0601642C RID: 91180 RVA: 0x0088728B File Offset: 0x0088548B
		// (set) Token: 0x0601642D RID: 91181 RVA: 0x00887298 File Offset: 0x00885498
		[DefaultValue("")]
		public virtual string CacheKeyDependency
		{
			get
			{
				return this.Cache.KeyDependency;
			}
			set
			{
				this.Cache.KeyDependency = value;
			}
		}

		// Token: 0x17006A4B RID: 27211
		// (get) Token: 0x0601642E RID: 91182 RVA: 0x008872A6 File Offset: 0x008854A6
		// (set) Token: 0x0601642F RID: 91183 RVA: 0x008872B3 File Offset: 0x008854B3
		[DefaultValue(false)]
		public virtual bool EnableCaching
		{
			get
			{
				return this.Cache.Enabled;
			}
			set
			{
				this.Cache.Enabled = value;
			}
		}

		// Token: 0x17006A4C RID: 27212
		// (get) Token: 0x06016430 RID: 91184 RVA: 0x008872C1 File Offset: 0x008854C1
		[DefaultValue(true)]
		protected virtual bool AppendUserNameToCacheKey
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006A4D RID: 27213
		// (get) Token: 0x06016431 RID: 91185 RVA: 0x008872C4 File Offset: 0x008854C4
		// (set) Token: 0x06016432 RID: 91186 RVA: 0x008872CC File Offset: 0x008854CC
		public string XPath
		{
			get
			{
				return this._xPath;
			}
			set
			{
				for (int num = value.IndexOf(':'); num != -1; num = value.IndexOf(':', num + 2))
				{
					if (num == value.Length - 1)
					{
						throw new Exception(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BaseXmlDataSourceXPathEndsIn", new object[0]), new object[] { ":" }));
					}
					if (value[num + 1] != ':')
					{
						throw new Exception(SPResource.GetString("BaseXmlDataSourceXPathContainsNamespacePrefix", new object[0]));
					}
					if (num == value.Length - 2)
					{
						throw new Exception(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("BaseXmlDataSourceXPathEndsIn", new object[0]), new object[] { "::" }));
					}
				}
				this._xPath = value;
			}
		}

		// Token: 0x17006A4E RID: 27214
		// (get) Token: 0x06016433 RID: 91187 RVA: 0x0088739A File Offset: 0x0088559A
		// (set) Token: 0x06016434 RID: 91188 RVA: 0x008873A2 File Offset: 0x008855A2
		protected string XmlDocPath
		{
			get
			{
				return this._xmlDocPath;
			}
			set
			{
				this._xmlDocPath = value;
			}
		}

		// Token: 0x17006A4F RID: 27215
		// (get) Token: 0x06016435 RID: 91189 RVA: 0x008873AC File Offset: 0x008855AC
		internal static IFormatProvider FormatProvider
		{
			get
			{
				if (BaseXmlDataSource.s_ifp == null)
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					BaseXmlDataSource.s_ifp = stringWriter.FormatProvider;
				}
				return BaseXmlDataSource.s_ifp;
			}
		}

		// Token: 0x06016436 RID: 91190 RVA: 0x008873DB File Offset: 0x008855DB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		DataSourceView IDataSource.GetView(string viewName)
		{
			if (viewName.Length == 0)
			{
				viewName = "DefaultView";
			}
			return new XmlDataSourceView(this, viewName);
		}

		// Token: 0x06016437 RID: 91191 RVA: 0x008873F4 File Offset: 0x008855F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		ICollection IDataSource.GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		// Token: 0x06016438 RID: 91192 RVA: 0x00887428 File Offset: 0x00885628
		public XmlDocument GetXmlDocument()
		{
			string text = this.UseDataFileParameters();
			this._xmlCachedDocument = null;
			string cacheKey = this.GetCacheKey(text);
			CachedXmlDocument cachedXmlDocument = null;
			if (!this._cacheLookupDone && this.Cache.Enabled)
			{
				cachedXmlDocument = this.Cache.LoadDataFromCache(cacheKey) as CachedXmlDocument;
				this._cacheLookupDone = true;
			}
			if (cachedXmlDocument != null && this.Cache.Enabled && cachedXmlDocument.LastCacheCheck < DateTime.Now - TimeSpan.FromSeconds(15.0) && this.CheckLastModifiedIsValid(text, cachedXmlDocument))
			{
				if (cachedXmlDocument.IsObjectInErrorState)
				{
					Exception exceptionObject = cachedXmlDocument.ExceptionObject;
					throw exceptionObject;
				}
				this._xmlCachedDocument = cachedXmlDocument.DataDocument;
			}
			if (this._xmlCachedDocument == null)
			{
				this.Execute(text);
				if (this.Cache.Enabled)
				{
					if (this._xmlCachedDocument != null)
					{
						if (cachedXmlDocument == null)
						{
							cachedXmlDocument = new CachedXmlDocument();
						}
						cachedXmlDocument.DataDocument = this._xmlCachedDocument;
						cachedXmlDocument.ExceptionObject = null;
						cachedXmlDocument.LastCacheCheck = DateTime.Now;
						cachedXmlDocument.LastModifiedOfDoc = this.GetLastModifiedTime();
						this.Cache.SaveDataToCache(cacheKey, cachedXmlDocument);
					}
					else if (this.LastException != null)
					{
						if (cachedXmlDocument == null)
						{
							cachedXmlDocument = new CachedXmlDocument();
						}
						cachedXmlDocument.DataDocument = null;
						cachedXmlDocument.ExceptionObject = this.LastException;
						cachedXmlDocument.LastCacheCheck = DateTime.Now;
						cachedXmlDocument.LastModifiedOfDoc = this.GetLastModifiedTime();
						this.Cache.SaveDataToCache(cacheKey, cachedXmlDocument);
						Exception lastException = this.LastException;
						throw lastException;
					}
				}
			}
			return this._xmlCachedDocument;
		}

		// Token: 0x06016439 RID: 91193 RVA: 0x0088759F File Offset: 0x0088579F
		internal virtual bool CheckLastModifiedIsValid(string requestUrl, CachedXmlDocument cacheDoc)
		{
			return true;
		}

		// Token: 0x0601643A RID: 91194 RVA: 0x008875A2 File Offset: 0x008857A2
		internal virtual DateTime GetLastModifiedTime()
		{
			return DateTime.MinValue;
		}

		// Token: 0x0601643B RID: 91195 RVA: 0x008875AC File Offset: 0x008857AC
		internal static void UpdateOnXmlDocument(XmlDocument doc, IOrderedDictionary values, XmlNamespaceManager manager)
		{
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				string text2 = dictionaryEntry.Value.ToString();
				XmlNode xmlNode = ((manager != null) ? doc.SelectSingleNode(text, manager) : doc.SelectSingleNode(text));
				if (xmlNode == null)
				{
					xmlNode = BaseXmlDataSource.CreateSpecificNode(doc, text, manager);
				}
				if (xmlNode != null)
				{
					xmlNode.InnerText = text2;
				}
			}
		}

		// Token: 0x0601643C RID: 91196 RVA: 0x00887648 File Offset: 0x00885848
		internal static void InsertOnXmlDocument(XmlDocument doc, IOrderedDictionary keys, XmlNamespaceManager manager)
		{
			string text = null;
			XmlNode xmlNode = null;
			foreach (object obj in keys)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text2 = (string)dictionaryEntry.Key;
				string text3 = dictionaryEntry.Value.ToString();
				if (text == null || !text2.StartsWith(text))
				{
					text = text2;
					xmlNode = BaseXmlDataSource.CreateSpecificNode(doc, text, manager);
					if (xmlNode != null)
					{
						xmlNode.InnerText = text3;
					}
				}
				else
				{
					string text4 = text2.Substring(text.Length + 1);
					XmlNode xmlNode2 = BaseXmlDataSource.CreateContextNodeBasedNode(doc, xmlNode, text4, manager);
					if (xmlNode2 != null)
					{
						xmlNode2.InnerText = text3;
					}
				}
			}
		}

		// Token: 0x0601643D RID: 91197 RVA: 0x00887708 File Offset: 0x00885908
		internal static void DeleteOnXmlDocument(XmlDocument doc, IOrderedDictionary keys, XmlNamespaceManager manager)
		{
			foreach (object obj in keys)
			{
				string text = (string)((DictionaryEntry)obj).Key;
				XmlNode xmlNode = ((manager != null) ? doc.SelectSingleNode(text, manager) : doc.SelectSingleNode(text));
				if (xmlNode != null)
				{
					xmlNode.ParentNode.RemoveChild(xmlNode);
				}
			}
		}

		// Token: 0x0601643E RID: 91198 RVA: 0x0088778C File Offset: 0x0088598C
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
				xmlNode = BaseXmlDataSource.CreateSpecificNode(doc, text, manager);
			}
			if (!(xmlNode is XmlElement))
			{
				return null;
			}
			XmlElement xmlElement = xmlNode as XmlElement;
			if (text2.Equals("text()"))
			{
				return xmlElement;
			}
			if (text2.StartsWith("@"))
			{
				return BaseXmlDataSource.SetAttributeOnElement(xmlElement, text2.Substring(1), manager);
			}
			return BaseXmlDataSource.CreateChildElementOnElement(xmlElement, text2, manager);
		}

		// Token: 0x0601643F RID: 91199 RVA: 0x00887844 File Offset: 0x00885A44
		internal static XmlNode CreateContextNodeBasedNode(XmlDocument doc, XmlNode xContextNode, string path, XmlNamespaceManager manager)
		{
			int num = path.IndexOf("/");
			if (num != -1)
			{
				string text = path.Substring(0, num);
				string text2 = path.Substring(num + 1);
				XmlNode xmlNode = BaseXmlDataSource.CreateChildElementOnElement((XmlElement)xContextNode, text, manager);
				return BaseXmlDataSource.CreateContextNodeBasedNode(doc, xmlNode, text2, manager);
			}
			if (path.Equals("text()"))
			{
				return xContextNode;
			}
			if (path.StartsWith("@"))
			{
				return BaseXmlDataSource.SetAttributeOnElement((XmlElement)xContextNode, path.Substring(1), manager);
			}
			return BaseXmlDataSource.CreateChildElementOnElement((XmlElement)xContextNode, path, manager);
		}

		// Token: 0x06016440 RID: 91200 RVA: 0x008878CC File Offset: 0x00885ACC
		internal static XmlElement CreateChildElementOnElement(XmlElement elem, string qualifiedName, XmlNamespaceManager manager)
		{
			XmlElement xmlElement = null;
			if (manager != null)
			{
				int num = qualifiedName.IndexOf(':');
				if (num != -1)
				{
					string text = qualifiedName.Substring(0, num);
					string text2 = manager.LookupNamespace(text);
					if (text2 != null)
					{
						string text3 = qualifiedName.Substring(num + 1);
						string prefixOfNamespace = elem.GetPrefixOfNamespace(text2);
						xmlElement = ((prefixOfNamespace != null) ? elem.OwnerDocument.CreateElement(prefixOfNamespace, text3, text2) : elem.OwnerDocument.CreateElement(qualifiedName, text2));
					}
				}
			}
			if (xmlElement == null)
			{
				xmlElement = elem.OwnerDocument.CreateElement(qualifiedName);
			}
			return (XmlElement)elem.AppendChild(xmlElement);
		}

		// Token: 0x06016441 RID: 91201 RVA: 0x00887954 File Offset: 0x00885B54
		internal static XmlAttribute SetAttributeOnElement(XmlElement elem, string name, XmlNamespaceManager manager)
		{
			if (manager != null)
			{
				int num = name.IndexOf(':');
				if (num != -1)
				{
					string text = name.Substring(0, num);
					string text2 = manager.LookupNamespace(text);
					if (text2 != null)
					{
						return elem.SetAttributeNode(name.Substring(num + 1), text2);
					}
				}
			}
			return elem.SetAttributeNode(name, null);
		}

		// Token: 0x06016442 RID: 91202 RVA: 0x008879A0 File Offset: 0x00885BA0
		protected virtual string UseDataFileParameters()
		{
			if (this.DataFileParameters.Count > 2)
			{
				return string.Empty;
			}
			if (this.DataFileParameters.Count == 0)
			{
				return this.XmlDocPath;
			}
			if (this.DataFileParameters.Count == 2)
			{
				StringBuilder stringBuilder = new StringBuilder();
				IOrderedDictionary values = this.DataFileParameters.GetValues(this.Context, this);
				string text = (string)values["FilePath"];
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append(text);
					if (!text.EndsWith("/"))
					{
						stringBuilder.Append("/");
					}
				}
				string text2 = (string)values["FileName"];
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append(text2);
				}
				if (!Uri.IsWellFormedUriString(stringBuilder.ToString(), UriKind.Absolute))
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					if (contextWeb != null)
					{
						string text3 = contextWeb.Url;
						if (!text3.EndsWith("/"))
						{
							text3 += '/';
						}
						stringBuilder.Insert(0, text3);
					}
				}
				return stringBuilder.ToString();
			}
			if (this.DataFileParameters.Count == 1)
			{
				IOrderedDictionary values2 = this.DataFileParameters.GetValues(this.Context, this);
				string text4 = (string)values2[0];
				Uri uri = new Uri(this.XmlDocPath);
				UriBuilder uriBuilder = new UriBuilder(uri);
				string[] segments = uri.Segments;
				string text5 = string.Empty;
				for (int i = 0; i < segments.Length - 1; i++)
				{
					text5 += segments[i];
				}
				text5 += text4;
				uriBuilder.Path = text5;
				return uriBuilder.Uri.ToString();
			}
			return string.Empty;
		}

		// Token: 0x06016443 RID: 91203 RVA: 0x00887B54 File Offset: 0x00885D54
		protected XmlDocument Execute(string request)
		{
			SPSite spsite = null;
			try
			{
				if (!BaseXmlDataSource.GetAdminSettings(out spsite).DataSourceControlEnabled)
				{
					throw new DataSourceControlDisabledException(SPResource.GetString("DataSourceControlDisabled", new object[0]));
				}
				string text = this.FetchData(request);
				if (text != null && text.Length > 0)
				{
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					ULS.SendTraceTag(538019522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "BaseXmlDataSource: Setting DtdProcessing to Prohibit");
					XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), request);
					xmlTextReader.XmlResolver = xmlSecureResolver;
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
					this._xmlCachedDocument = new XmlDocument();
					this._xmlCachedDocument.XmlResolver = xmlSecureResolver;
					this._xmlCachedDocument.LoadXml(text);
				}
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Close();
				}
			}
			return this._xmlCachedDocument;
		}

		// Token: 0x06016444 RID: 91204
		protected abstract string FetchData(string requestUrl);

		// Token: 0x06016445 RID: 91205 RVA: 0x00887C68 File Offset: 0x00885E68
		private string GetCacheKey(string requestUrl)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb != null && contextWeb.CurrentUser != null && this.AppendUserNameToCacheKey)
			{
				return requestUrl + "\t" + contextWeb.CurrentUser.Name;
			}
			return requestUrl;
		}

		// Token: 0x06016446 RID: 91206 RVA: 0x00887CAC File Offset: 0x00885EAC
		internal static SPDataRetrievalServicesSettings GetAdminSettings(out SPSite spsite)
		{
			SPDataRetrievalServicesSettings spdataRetrievalServicesSettings = null;
			spsite = null;
			try
			{
				HttpContext httpContext = HttpContext.Current;
				SPWeb spweb;
				if (httpContext != null)
				{
					spweb = SPControl.GetContextWeb(httpContext);
				}
				else
				{
					spsite = new SPSite("");
					spweb = spsite.OpenWeb();
				}
				spdataRetrievalServicesSettings = spweb.DataRetrievalServicesSettings;
			}
			catch
			{
				throw new SPException(string.Format(BaseXmlDataSource.FormatProvider, "Configuration Error", new object[0]));
			}
			return spdataRetrievalServicesSettings;
		}

		// Token: 0x0400E3C1 RID: 58305
		private const string DefaultViewName = "DefaultView";

		// Token: 0x0400E3C2 RID: 58306
		protected XmlDocument _xmlCachedDocument;

		// Token: 0x0400E3C3 RID: 58307
		private static IFormatProvider s_ifp;

		// Token: 0x0400E3C4 RID: 58308
		private string _serverPath = string.Empty;

		// Token: 0x0400E3C5 RID: 58309
		private string _xmlDocPath = string.Empty;

		// Token: 0x0400E3C6 RID: 58310
		private string _xPath = string.Empty;

		// Token: 0x0400E3C7 RID: 58311
		private ParameterCollection _xmlDocPathParameters;

		// Token: 0x0400E3C8 RID: 58312
		private string[] _viewNames;

		// Token: 0x0400E3C9 RID: 58313
		private CacheObject _cache;

		// Token: 0x0400E3CA RID: 58314
		private bool _cacheLookupDone;

		// Token: 0x0400E3CB RID: 58315
		private Exception _lastException;
	}
}

using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/DataView")]
public sealed class DataViewWebPart : BaseXsltDataWebPart, IPostBackEventHandler, IDesignTimeHtmlProvider, IRowProvider, IFilterConsumer, IParametersInConsumer, IListWebPart
{
	private enum ListAccessType
	{
		eLATNoAccess,
		eLATOnlyMyOwn,
		eLATAllItems
	}

	private const string _rowProviderInterfaceName = "DVWPRowProviderInterface";

	private const string _filterConsumerInterfaceName = "DVWPFilterConsumerInterface";

	private const string _paramsInConsumerInterfaceName = "DVWPParamsInConsumerInterface";

	private const string _paramValuesLookupString = "ParamValues";

	private Guid _listId = Guid.Empty;

	private int _viewid;

	private PAGETYPE _pagetype = PAGETYPE.PAGE_NORMALVIEW;

	private string _xslLink;

	private string _xsl;

	private string _dataQueryString;

	private string _paramBindings;

	private string _noDefaultStyle;

	private bool _fireInitialRow = true;

	private SPList _splist;

	private bool _isPrivilegedUser;

	private string _partContent;

	private string _datafields;

	private ParameterNameValueHashtable _postbackParams;

	private string _dspqFilterField;

	private string _dspqFilterValue;

	private ArrayList _dspqSortFields;

	private STSAdapterData _stsAdapterData;

	private bool _dataRetrievalError;

	private bool _viewClicked;

	private bool _startedPreRender;

	private bool _DSPQQueryMassaged;

	private int _rowProviderConnectedCount;

	private bool _rowProviderRowReadySent;

	private string _fullConnections = string.Empty;

	private int _filterConsumerConnectedCount;

	private bool _receivedFilterValue;

	private int _paramsInConsumerConnectedCount;

	private bool _receivedParamsInValue;

	private Hashtable _nameValuesFromClick = new Hashtable();

	private Hashtable _fieldNameXPaths = new Hashtable();

	private string _fieldNameForFiltering;

	private string _fieldValueForFiltering;

	private bool _bypassXSLCache;

	private CacheKeyGenerator _cacheKeyGenerator;

	private CacheDataStorage _cacheDataStorage = CacheDataStorage.eCDSDefault;

	private int _cacheDataTimeout;

	private Storage _cacheDataStorageScheme;

	private bool _cacheXslStorage = true;

	private DataSourceType _dataSourceType = DataSourceType.eDSTUnknown;

	private bool _queryIsPerUser;

	private string _cachedXSL;

	private XmlDocument _dataQueryXml;

	private XmlNamespaceManager _nsManager;

	private string _fetchedData;

	[DefaultValue(null)]
	[WebPartStorage(Storage.None)]
	internal STSAdapterData stsAdapterData => _stsAdapterData;

	[HtmlDesigner("", HtmlEditorBuilderType = "file")]
	[Resources("DataViewWebPartXslLinkLiteral", "Miscellaneous", "DataViewWebPartXslLinkDescription")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("XSLLink", IsNullable = false)]
	public string XslLink
	{
		get
		{
			return _xslLink;
		}
		set
		{
			if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, base.Web);
				if (text != null)
				{
					value = text;
				}
			}
			Utility.SetMemberString(ref _xslLink, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	public string Xsl
	{
		get
		{
			return _xsl;
		}
		set
		{
			Utility.SetMemberString(ref _xsl, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement("XSL")]
	public XmlElement XslNode
	{
		get
		{
			return FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/DataView", Xsl);
		}
		set
		{
			Xsl = ((value == null) ? string.Empty : value.InnerText);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	public string DataQuery
	{
		get
		{
			return _dataQueryString;
		}
		set
		{
			Utility.SetMemberString(ref _dataQueryString, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement("DataQuery")]
	public XmlElement DataQueryNode
	{
		get
		{
			return FrameworkClassesToolPart.GetDataAsXmlElement("DataQuery", "http://schemas.microsoft.com/WebPart/v2/DataView", DataQuery);
		}
		set
		{
			string text = ((value == null) ? string.Empty : value.InnerText);
			if (text.StartsWith("<![CDATA[") && text.EndsWith("]]>"))
			{
				text = text.Substring(9, text.Length - 12);
			}
			DataQuery = text;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("DataFields")]
	public string DataFields
	{
		get
		{
			return Utility.GetMemberString(_datafields);
		}
		set
		{
			Utility.SetMemberString(ref _datafields, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("DisplayName")]
	public string DisplayName
	{
		get
		{
			return Utility.GetMemberString(_displayname);
		}
		set
		{
			Utility.SetMemberString(ref _displayname, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ViewFlag")]
	public string ViewFlag
	{
		get
		{
			return Utility.ConvertFromSPViewFlags(((IListWebPart)this).ViewFlags);
		}
		set
		{
			((IListWebPart)this).ViewFlags = Utility.ConvertToSPViewFlags(value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("Default")]
	public string Default
	{
		get
		{
			return Utility.GetMemberString(_default);
		}
		set
		{
			Utility.SetMemberString(ref _default, value);
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.None)]
	public string ParameterBindings
	{
		get
		{
			return _paramBindings;
		}
		set
		{
			Utility.SetMemberString(ref _paramBindings, value);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement("ParamBindings")]
	public XmlElement ParameterBindingsNode
	{
		get
		{
			return FrameworkClassesToolPart.GetDataAsXmlElement("ParamBindings", "http://schemas.microsoft.com/WebPart/v2/DataView", ParameterBindings);
		}
		set
		{
			string text = ((value == null) ? string.Empty : value.InnerText);
			if (text.StartsWith("<![CDATA[") && text.EndsWith("]]>"))
			{
				text = text.Substring(9, text.Length - 12);
			}
			ParameterBindings = text;
		}
	}

	[DefaultValue(true)]
	[Resources("DataViewWebPartFireInitialRowLiteral", "Miscellaneous", "DataViewWebPartFireInitialRowDescription")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("FireInitialRow", IsNullable = false)]
	public bool FireInitialRow
	{
		get
		{
			return _fireInitialRow;
		}
		set
		{
			_fireInitialRow = value;
		}
	}

	[Browsable(false)]
	[Resources("DataViewWebPartNoDefaultStyleLiteral", "Miscellaneous", "DataViewWebPartNoDefaultStyleDescription")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("NoDefaultStyle", IsNullable = false)]
	public string NoDefaultStyle
	{
		get
		{
			return _noDefaultStyle;
		}
		set
		{
			Utility.SetMemberString(ref _noDefaultStyle, value);
			base.UseDefaultStyles = 0 != string.Compare(_noDefaultStyle, "TRUE", ignoreCase: true, CultureInfo.InvariantCulture);
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string ListName
	{
		get
		{
			return _listName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_listName = string.Empty;
				_listId = Guid.Empty;
				return;
			}
			Guid guid = Guid.Empty;
			if (!SPUtility.TryParseGuid(value, out guid))
			{
				throw new DataViewWebPartException(WebPartPageResource.GetString("ListIdMustBeValidGuidFormat"));
			}
			_listId = guid;
			_listName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	public Guid ListId
	{
		get
		{
			return _listId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				_listId = Guid.Empty;
				_listName = string.Empty;
			}
			else
			{
				_listId = value;
				_listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(0)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public int ViewId
	{
		get
		{
			return _viewid;
		}
		set
		{
			_viewid = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(SPViewFlags.Unknown)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.Shared)]
	public SPViewFlags ViewFlags
	{
		get
		{
			return _viewflags;
		}
		set
		{
			_viewflags = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(PAGETYPE.PAGE_NORMALVIEW)]
	[WebPartStorage(Storage.Shared)]
	public PAGETYPE PageType
	{
		get
		{
			return _pagetype;
		}
		set
		{
			_pagetype = value;
		}
	}

	internal override SPList SPList
	{
		get
		{
			return _splist;
		}
		set
		{
			_splist = value;
			if (value != null)
			{
				ListName = _splist.InternalName;
			}
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.None)]
	internal string DspqFilterField => _dspqFilterField;

	[DefaultValue(null)]
	[WebPartStorage(Storage.None)]
	private ArrayList DspqSortFields => _dspqSortFields;

	[DefaultValue("")]
	[WebPartStorage(Storage.None)]
	internal bool DataRetrievalError
	{
		get
		{
			return _dataRetrievalError;
		}
		set
		{
			_dataRetrievalError = value;
		}
	}

	[DefaultValue(false)]
	[WebPartStorage(Storage.None)]
	public override bool IsPrivilegedUser => _isPrivilegedUser;

	[DefaultValue(null)]
	[WebPartStorage(Storage.None)]
	internal ParameterNameValueHashtable ParameterValues
	{
		get
		{
			ParameterNameValueHashtable parameterNameValueHashtable = (ParameterNameValueHashtable)ViewState["ParamValues"];
			if (parameterNameValueHashtable == null)
			{
				ViewState["ParamValues"] = new ParameterNameValueHashtable();
			}
			return (ParameterNameValueHashtable)ViewState["ParamValues"];
		}
		set
		{
			ViewState["ParamValues"] = value;
		}
	}

	[DefaultValue(null)]
	[WebPartStorage(Storage.None)]
	internal CacheKeyGenerator CacheKey
	{
		get
		{
			if (_cacheKeyGenerator == null)
			{
				_cacheKeyGenerator = new CacheKeyGenerator();
			}
			return _cacheKeyGenerator;
		}
	}

	[DefaultValue(CacheDataStorage.eCDSDefault)]
	[Resources("DataViewWebPartCacheDataStorageLiteral", "Miscellaneous", "DataViewWebPartCacheDataStorageDescription")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("CacheDataStorage", IsNullable = false)]
	public CacheDataStorage CacheDataStorageProperty
	{
		get
		{
			return _cacheDataStorage;
		}
		set
		{
			_cacheDataStorage = value;
		}
	}

	[DefaultValue(0)]
	[Resources("DataViewWebPartPartCacheDataTimeoutLiteral", "Miscellaneous", "DataViewWebPartPartCacheDataTimeoutDescription")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("CacheDataTimeout")]
	public int CacheDataTimeout
	{
		get
		{
			return _cacheDataTimeout;
		}
		set
		{
			_cacheDataTimeout = value;
		}
	}

	[DefaultValue(true)]
	[Resources("DataViewWebPartCacheXslStorageLiteral", "Miscellaneous", "DataViewWebPartCacheXslStorageDescription")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("CacheXslStorage", IsNullable = false)]
	public bool CacheXslStorageProperty
	{
		get
		{
			return _cacheXslStorage;
		}
		set
		{
			_cacheXslStorage = value;
		}
	}

	[DefaultValue(null)]
	[WebPartStorage(Storage.None)]
	internal DataSourceType DSType
	{
		get
		{
			if (_dataSourceType == DataSourceType.eDSTUnknown)
			{
				_dataSourceType = GetDataSourceType();
			}
			return _dataSourceType;
		}
	}

	private string XslText
	{
		get
		{
			if (_cachedXSL != null)
			{
				return _cachedXSL;
			}
			if (XslLink != null)
			{
				TryToGetFileFromDatabase((Page == null || Utility.CheckForCustomToolpane(Page)) ? new Uri(new Uri(base.Web.Url), XslLink) : GetFullURLPath(XslLink), out _cachedXSL);
				_bypassXSLCache = true;
			}
			else
			{
				_cachedXSL = Xsl;
			}
			return _cachedXSL;
		}
	}

	private XmlDocument DataQueryXml
	{
		get
		{
			if (_dataQueryXml == null)
			{
				_dataQueryXml = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(_dataQueryString));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				_dataQueryXml.Load(xmlTextReader);
			}
			return _dataQueryXml;
		}
	}

	private XmlNamespaceManager DataQueryNSMgr
	{
		get
		{
			if (_nsManager == null)
			{
				_nsManager = new XmlNamespaceManager(DataQueryXml.NameTable);
				_nsManager.AddNamespace("dsp", "http://schemas.microsoft.com/sharepoint/dsp");
				_nsManager.AddNamespace("udc", "http://schemas.microsoft.com/data/udc");
				_nsManager.AddNamespace("udcs", "http://schemas.microsoft.com/data/udc/soap");
				_nsManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
				_nsManager.AddNamespace("dataurl", "http://schemas.microsoft.com/sharepoint/dsp/xmlurl");
			}
			return _nsManager;
		}
	}

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event RowProviderInitEventHandler RowProviderInit;

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event RowReadyEventHandler RowReady;

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event FilterConsumerInitEventHandler FilterConsumerInit;

	[method: SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

	public DataViewWebPart()
	{
		base.PreRender += OnPreRender;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		_fullConnections = base.Connections;
		if (Page.IsPostBack)
		{
			string text = (string)ViewState["PreviousConnectionNameFromClick"];
			if (text != null && text.Length > 0)
			{
				RemoveUnneededProviderConnections(text);
			}
		}
	}

	private static void ThrowDataViewError(Exception innerException)
	{
		if (innerException is DataViewWebPartException)
		{
			throw innerException;
		}
		if (innerException is DataSourceControlDisabledException)
		{
			throw innerException;
		}
		if (innerException is NeedSsoCredentialsException)
		{
			throw innerException;
		}
		if (innerException is NeedHybridSsoCredentialsException)
		{
			throw innerException;
		}
		throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewGenericError"), innerException);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	public bool ShouldSerializeXslLink()
	{
		return true;
	}

	public bool ShouldSerializeXslNode()
	{
		if (Xsl != null)
		{
			return Xsl.Length > 0;
		}
		return false;
	}

	public bool ShouldSerializeDataQueryNode()
	{
		if (_dataQueryString != null)
		{
			return _dataQueryString.Length != 0;
		}
		return false;
	}

	public bool ShouldSerializeDataFields()
	{
		if (_datafields != null)
		{
			return _datafields.Length != 0;
		}
		return false;
	}

	public bool ShouldSerializeParameterBindingsNode()
	{
		if (_paramBindings != null)
		{
			return _paramBindings.Length != 0;
		}
		return false;
	}

	public bool ShouldSerializeNoDefaultStyle()
	{
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void AfterDeserialize()
	{
		try
		{
			for (int num = base.UnknownXmlElements.Count - 1; num >= 0; num--)
			{
				XmlElement xmlElement = base.UnknownXmlElements[num];
				if (xmlElement.NamespaceURI == "http://schemas.microsoft.com/WebPart/v2/DataView")
				{
					base.UnknownXmlElements.Remove(xmlElement);
					base.SaveProperties = true;
				}
			}
		}
		catch
		{
		}
	}

	public bool ShouldSerializeCacheDataStorageProperty()
	{
		return true;
	}

	public bool ShouldSerializeCacheDataTimeout()
	{
		return true;
	}

	public bool ShouldSerializeCacheXslStorageProperty()
	{
		return true;
	}

	private bool ShouldXslCacheBeUsed()
	{
		if (!_bypassXSLCache && _cacheXslStorage)
		{
			return base._cacheType == CacheType.CacheObject;
		}
		return false;
	}

	internal Storage ResolveDataCacheStorage()
	{
		if (_cacheDataStorageScheme == Storage.None)
		{
			if (base._cacheType != CacheType.CacheObject)
			{
				_cacheDataStorageScheme = Storage.None;
				return _cacheDataStorageScheme;
			}
			switch (DSType)
			{
			case DataSourceType.eDSTSQLAdapter:
				_cacheDataStorageScheme = Storage.None;
				break;
			case DataSourceType.eDSTOLEDBAdapter:
				switch (CacheDataStorageProperty)
				{
				case CacheDataStorage.eCDSPerUser:
					_cacheDataStorageScheme = Storage.Personal;
					break;
				case CacheDataStorage.eCDSShared:
				case CacheDataStorage.eCDSDefault:
					_cacheDataStorageScheme = (CheckForOLEDBDataSourceWindowsAuth() ? Storage.Personal : Storage.Shared);
					break;
				default:
					_cacheDataStorageScheme = Storage.None;
					break;
				}
				break;
			case DataSourceType.eDSTSOAPAdapter:
				switch (CacheDataStorageProperty)
				{
				case CacheDataStorage.eCDSPerUser:
					_cacheDataStorageScheme = Storage.Personal;
					break;
				case CacheDataStorage.eCDSShared:
				case CacheDataStorage.eCDSDefault:
					_cacheDataStorageScheme = Storage.Shared;
					break;
				default:
					_cacheDataStorageScheme = Storage.None;
					break;
				}
				break;
			case DataSourceType.eDSTSTSAdapter:
				switch (CacheDataStorageProperty)
				{
				case CacheDataStorage.eCDSShared:
				case CacheDataStorage.eCDSDefault:
					switch (CheckForUserRightsToList())
					{
					case ListAccessType.eLATNoAccess:
					case ListAccessType.eLATOnlyMyOwn:
						_cacheDataStorageScheme = Storage.None;
						break;
					case ListAccessType.eLATAllItems:
						_cacheDataStorageScheme = ((!_queryIsPerUser) ? Storage.Shared : Storage.None);
						break;
					}
					break;
				case CacheDataStorage.eCDSPerUser:
					_cacheDataStorageScheme = Storage.Personal;
					break;
				default:
					_cacheDataStorageScheme = Storage.None;
					break;
				}
				break;
			case DataSourceType.eDSTXMLURLAdapter:
				switch (CacheDataStorageProperty)
				{
				case CacheDataStorage.eCDSShared:
				case CacheDataStorage.eCDSDefault:
					_cacheDataStorageScheme = ((!CheckIsFileOnDifferentServer() || CheckForXmlUrlWindowsAuth()) ? Storage.Personal : Storage.Shared);
					break;
				case CacheDataStorage.eCDSPerUser:
					_cacheDataStorageScheme = Storage.Personal;
					break;
				default:
					_cacheDataStorageScheme = Storage.None;
					break;
				}
				break;
			default:
				_cacheDataStorageScheme = Storage.None;
				break;
			}
		}
		return _cacheDataStorageScheme;
	}

	private bool CheckForOLEDBDataSourceWindowsAuth()
	{
		XmlDocument dataQueryXml = DataQueryXml;
		XmlNamespaceManager dataQueryNSMgr = DataQueryNSMgr;
		XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Header/dsp:connection/dsp:connectionString", dataQueryNSMgr);
		if (xmlNode == null || xmlNode.InnerText == null || xmlNode.InnerText.Length == 0)
		{
			return false;
		}
		string innerText = xmlNode.InnerText;
		int num = innerText.IndexOf("Integrated Security");
		if (num <= 0)
		{
			return false;
		}
		num = innerText.IndexOf("=", num);
		if (num <= 0)
		{
			return false;
		}
		num++;
		int num2 = innerText.IndexOf(";", num);
		if (num2 <= 0)
		{
			num2 = innerText.Length - 1;
		}
		string text = innerText.Substring(num, num2 - num);
		if (text == "SSPI")
		{
			return true;
		}
		return false;
	}

	private bool CheckForXmlUrlWindowsAuth()
	{
		XmlDocument dataQueryXml = DataQueryXml;
		XmlNamespaceManager dataQueryNSMgr = DataQueryNSMgr;
		XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Header/dsp:authentication/dsp:windows", dataQueryNSMgr);
		if (xmlNode == null)
		{
			return false;
		}
		return true;
	}

	private ListAccessType CheckForUserRightsToList()
	{
		QueryRequest QueryRequest = null;
		string out_assemblyName = string.Empty;
		IDspAdapter dsp = null;
		try
		{
			XmlNode xmlNode = DataQueryXml.SelectSingleNode("//udc:ConnectionInfo/udcs:Location", DataQueryNSMgr);
			string innerText = xmlNode.InnerText;
			GetAssemblyInfoForAdapter(innerText, out out_assemblyName, out var _);
			if (out_assemblyName != "Microsoft.SharePoint.Dsp.Sts, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")
			{
				return ListAccessType.eLATNoAccess;
			}
			if (!DspGatherDSPandQuery(DataQueryXml, DataQueryNSMgr, base.Web, justProcessQuery: false, out dsp, out QueryRequest, out out_assemblyName))
			{
				return ListAccessType.eLATNoAccess;
			}
		}
		catch (Exception)
		{
			return ListAccessType.eLATNoAccess;
		}
		if (QueryRequest == null)
		{
			return ListAccessType.eLATNoAccess;
		}
		if (dsp.DataRoot != null && dsp.DataRoot.Root != null)
		{
			string text = dsp.DataRoot.Root;
			if (text == null || text.Trim().Length == 0)
			{
				if (base.Web == null)
				{
					return ListAccessType.eLATNoAccess;
				}
				text = base.Web.Url;
			}
			else if (text.StartsWith("/"))
			{
				if (base.Web == null)
				{
					return ListAccessType.eLATNoAccess;
				}
				Uri contextUri = SPAlternateUrl.ContextUri;
				string absoluteUri = contextUri.AbsoluteUri;
				string pathAndQuery = contextUri.PathAndQuery;
				int length = pathAndQuery.Length;
				if (text == "/")
				{
					text = text.Remove(0, 1);
				}
				text = absoluteUri.Remove(absoluteUri.Length - length, length) + text;
			}
			if (QueryRequest.DSQuery != null)
			{
				string szWeb = string.Empty;
				string szSubWeb = string.Empty;
				string szList = string.Empty;
				ProcessQuerySelect(QueryRequest.DSQuery.Select, ref szWeb, ref szSubWeb, ref szList);
				text = text.Trim('\n');
				string text2 = HttpUtility.UrlDecode(text + szSubWeb, new UTF8Encoding());
				SPSite sPSite = null;
				try
				{
					SPWeb sPWeb;
					if (base.Web == null || base.Web.Url != text2)
					{
						try
						{
							sPSite = new SPSite(text2);
						}
						catch
						{
							return ListAccessType.eLATNoAccess;
						}
						if (sPSite == null || sPSite.ID != SPContext.GetContext(HttpContext.Current).Site.ID)
						{
							return ListAccessType.eLATNoAccess;
						}
						sPWeb = sPSite.OpenWeb();
					}
					else
					{
						sPWeb = base.Web;
					}
					SPList sPList = sPWeb.Lists.ItemByInternalName(szList, bThrowException: false);
					if (sPList == null)
					{
						return ListAccessType.eLATNoAccess;
					}
					ListAccessType result = ListAccessType.eLATNoAccess;
					if (sPList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems))
					{
						DateTime lastItemModifiedDate = sPList.LastItemModifiedDate;
						CacheKey.AddNameValue("DVWPListTS", lastItemModifiedDate.ToString());
						result = ((sPList.ReadSecurity != 1) ? ListAccessType.eLATOnlyMyOwn : ListAccessType.eLATAllItems);
					}
					return result;
				}
				finally
				{
					sPSite?.Close();
				}
			}
			return ListAccessType.eLATNoAccess;
		}
		return ListAccessType.eLATNoAccess;
	}

	private bool CheckIsFileOnDifferentServer()
	{
		if (DataQueryXml == null)
		{
			return false;
		}
		try
		{
			QueryRequest QueryRequest = null;
			string assemblyName = string.Empty;
			IDspAdapter dsp = null;
			if (!DspGatherDSPandQuery(DataQueryXml, DataQueryNSMgr, base.Web, justProcessQuery: true, out dsp, out QueryRequest, out assemblyName))
			{
				return false;
			}
			string value = DataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Body/dsp:queryRequest/dsp:ptQuery/dataurl:Url/@href", DataQueryNSMgr).Value;
			return value.IndexOf(base.Web.Site.Url) < 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal int ResolveDataCacheTimeout()
	{
		if (CacheDataTimeout <= 0)
		{
			switch (DSType)
			{
			case DataSourceType.eDSTOLEDBAdapter:
			case DataSourceType.eDSTSQLAdapter:
				return 15;
			case DataSourceType.eDSTXMLURLAdapter:
				return 60;
			case DataSourceType.eDSTSOAPAdapter:
				return 60;
			case DataSourceType.eDSTSTSAdapter:
				return 15;
			default:
				return 60;
			}
		}
		return CacheDataTimeout;
	}

	internal override void RecordNameValuesFromClick(string nameValuesString)
	{
		string[] array = nameValuesString.Split('#');
		if (array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i].IndexOf('=');
			if (num == -1)
			{
				break;
			}
			string text = array[i].Substring(0, num);
			string encoded = array[i].Substring(num + 1);
			encoded = P2PConnDecode(encoded);
			encoded = encoded.Trim();
			if (text.Length > 0)
			{
				_nameValuesFromClick[text] = encoded;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArg)
	{
		if (eventArg != null && eventArg.IndexOf("NotUTF8") == -1)
		{
			eventArg = UTF8toUnicode(eventArg);
		}
		SPWeb sPWeb = null;
		bool flag = false;
		sPWeb = (SPWeb)Context.Items["HttpHandlerSPWeb"];
		if (sPWeb != null)
		{
			try
			{
				flag = sPWeb.Request.ValidateFormDigest(SPAlternateUrl.ContextUri.OriginalString, null);
			}
			catch (Exception)
			{
			}
		}
		if (!flag || eventArg == null)
		{
			return;
		}
		string[] array = eventArg.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (string.Compare(text, 0, "__connect", 0, 9, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				string commandExpr = text.Substring(11, text.Length - 12);
				base.Connections = _fullConnections;
				string text2 = RecordConnectCommand(commandExpr, save: true);
				if (text2.Length != 0)
				{
					RemoveUnneededProviderConnections(text2);
				}
				_viewClicked = true;
				continue;
			}
			if (string.Compare(text, 0, "__dspq-filter", 0, 13, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				string text3 = text.Substring(15, text.Length - 16);
				int num = text3.IndexOf('=');
				if (num == -1)
				{
					continue;
				}
				_dspqFilterField = text3.Substring(0, num);
				_dspqFilterValue = text3.Substring(num + 1);
				if (_dspqFilterField.Length == 0 || _dspqFilterValue == "##dvt_all##")
				{
					_dspqFilterField = null;
					_dspqFilterValue = null;
				}
				else
				{
					if (_dspqFilterField[0] == '@')
					{
						_dspqFilterField = _dspqFilterField.Substring(1);
					}
					if (_dspqFilterValue.Length == 0 || _dspqFilterValue == "##dvt_empty##")
					{
						_dspqFilterValue = null;
					}
				}
				ViewState["PreviousConnectionNameFromClick"] = null;
				ViewState["PreviousNameValuesFromClick"] = null;
				continue;
			}
			if (string.Compare(text, 0, "__dspq-sort", 0, 11, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				string text4 = text.Substring(13, text.Length - 14);
				string[] array3 = text4.Split(',');
				if (_dspqSortFields == null && array3.Length > 0)
				{
					_dspqSortFields = new ArrayList();
				}
				string[] array4 = array3;
				foreach (string text5 in array4)
				{
					int num2 = text5.IndexOf('=');
					if (num2 == -1)
					{
						continue;
					}
					string text6 = text5.Substring(0, num2);
					if (text6.Length > 0)
					{
						SortFieldSpec sortFieldSpec = new SortFieldSpec();
						sortFieldSpec.FieldName = text6;
						if (string.Compare(text5.Substring(num2 + 1), 0, "D", 0, 1, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							sortFieldSpec.Ascending = false;
						}
						else
						{
							sortFieldSpec.Ascending = true;
						}
						_dspqSortFields.Add(sortFieldSpec);
					}
				}
				continue;
			}
			int num3 = text.IndexOf('=');
			if (num3 == -1)
			{
				continue;
			}
			string text7 = text.Substring(0, num3);
			if (text7.Length > 0)
			{
				string value = text.Substring(num3 + 2, text.Length - num3 - 3);
				if (_postbackParams == null)
				{
					_postbackParams = new ParameterNameValueHashtable();
				}
				_postbackParams.Set(text7, value);
			}
		}
	}

	private string UTF8toUnicode(string utf8String)
	{
		string result = "";
		if (utf8String.Length == 0)
		{
			return result;
		}
		byte[] array = new byte[utf8String.Length];
		for (int i = 0; i < utf8String.Length; i++)
		{
			array[i] = (byte)utf8String[i];
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return uTF8Encoding.GetString(array);
	}

	private string P2PConnDecode(string encoded)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < encoded.Length; i++)
		{
			if (encoded[i] == '&' && i + 2 < encoded.Length)
			{
				switch (encoded.Substring(i, 3))
				{
				case "&27":
					stringBuilder.Append('\'');
					i += 2;
					break;
				case "&3B":
					stringBuilder.Append(';');
					i += 2;
					break;
				case "&2A":
					stringBuilder.Append('*');
					i += 2;
					break;
				case "&23":
					stringBuilder.Append('#');
					i += 2;
					break;
				case "&5C":
					stringBuilder.Append('\\');
					i += 2;
					break;
				case "&26":
					stringBuilder.Append('&');
					i += 2;
					break;
				default:
					stringBuilder.Append(encoded[i]);
					break;
				}
			}
			else
			{
				stringBuilder.Append(encoded[i]);
			}
		}
		return stringBuilder.ToString();
	}

	private void ResolveParameterBindingsToParameterValues()
	{
		if (ParameterBindings == null || ParameterBindings.Length == 0)
		{
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ParameterBindings));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		try
		{
			while (xmlTextReader.Read())
			{
				if (!(xmlTextReader.LocalName == "ParameterBinding") || !(xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/office/fpddw"))
				{
					continue;
				}
				string text = null;
				string text2 = null;
				string text3 = string.Empty;
				if (xmlTextReader.MoveToAttribute("Name"))
				{
					text = xmlTextReader.Value;
				}
				if (xmlTextReader.MoveToAttribute("DefaultValue"))
				{
					text2 = xmlTextReader.Value;
				}
				else if (xmlTextReader.MoveToAttribute("Default"))
				{
					text2 = xmlTextReader.Value;
				}
				if (xmlTextReader.MoveToAttribute("Location"))
				{
					text3 = xmlTextReader.Value;
				}
				string[] array = text3.Split(';');
				string[] array2 = array;
				foreach (string text4 in array2)
				{
					if (string.Compare(text4, 0, "QueryString", 0, 11, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
					{
						string name = text4.Substring(12, text4.Length - 13);
						string value = SPRequestParameterUtility.GetValue<string>(Page.Request, name);
						if (value != null)
						{
							ParameterValues.Set(text, value);
							break;
						}
					}
					else if (string.Compare(text4, 0, "Form", 0, 4, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
					{
						string name2 = text4.Substring(5, text4.Length - 6);
						string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, name2, SPRequestParameterSource.Form);
						if (value2 != null)
						{
							ParameterValues.Set(text, value2);
							break;
						}
					}
					else if (string.Compare(text4, 0, "Postback", 0, 8, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
					{
						string text5 = null;
						if (_postbackParams != null)
						{
							text5 = _postbackParams.GetAt(text);
						}
						if (text5 != null)
						{
							if (text == "dvt_filterval" && text5 == "##dvt_empty##")
							{
								text5 = "";
							}
							else if (text == "dvt_filterval")
							{
								text5 = P2PConnDecode(text5);
							}
							if ((text == "dvt_sorttype" || text == "dvt_groupsorttype") && text5 != "number")
							{
								text5 = "text";
							}
							ParameterValues.Set(text, text5);
							break;
						}
					}
					else if (string.Compare(text4, 0, "WPVariable", 0, 10, ignoreCase: false, CultureInfo.InvariantCulture) == 0)
					{
						string text6 = text4.Substring(11, text4.Length - 12);
						string text7 = ReplaceTokens(text6);
						if (text7 != null && text7 != text6)
						{
							ParameterValues.Set(text, text7);
							break;
						}
					}
					else
					{
						if (string.Compare(text4, 0, "CAMLVariable", 0, 12) == 0)
						{
							if (text == "Today")
							{
								ParameterValues.Set(text, DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
								break;
							}
							if (!(text == "UserID") || base.Web == null)
							{
								continue;
							}
							if (!SPUtilityInternal.IsUserAuthenticated)
							{
								break;
							}
							using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
							{
								try
								{
									ParameterValues.Set(text, base.Web.CurrentUser.Name);
								}
								catch
								{
								}
							}
							break;
						}
						if (text4 == "SSOTicket")
						{
							SsoHelper ssoHelper = new SsoHelper();
							string text8 = ssoHelper.SsoGetTicket();
							if (text8 != null)
							{
								ParameterValues.Set(text, text8);
								break;
							}
						}
					}
				}
				if (text != null && ParameterValues.Collection[text] == null && text2 != null)
				{
					ParameterValues.Set(text, text2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private XsltArgumentList ResolveParameterValuesToXsl()
	{
		XsltArgumentList xsltArgumentList = new XsltArgumentList();
		DdwRuntime ddwRuntime = new DdwRuntime();
		ddwRuntime.Wp = this;
		ddwRuntime.RangeExceeded = false;
		ddwRuntime.NameChangedCounter = 0;
		ddwRuntime.RecordFirstGenConnect = FireInitialRow;
		if (IsMondoCAMLWebPart() && ResolveDataCacheStorage() != Storage.None)
		{
			if (SPList == null)
			{
				SPList = (SPList)PartCacheRead(Storage.Shared, "SPList");
			}
			if (base.FormUrl == null)
			{
				base.FormUrl = (NameValueCollection)PartCacheRead(Storage.Shared, "FormURL");
			}
			if (_userEmails == null)
			{
				UserCollection userCollection = (UserCollection)PartCacheRead(Storage.Shared, "UserTable");
				if (userCollection != null)
				{
					_userEmails = userCollection.userEmails;
					_userLogins = userCollection.userLogins;
					_userIDs = userCollection.userIDs;
				}
			}
		}
		ResolveMondoCAMLParamValues(xsltArgumentList, ddwRuntime);
		xsltArgumentList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v2/DataView/runtime", ddwRuntime);
		if (ParameterValues.Collection.Count == 0)
		{
			return xsltArgumentList;
		}
		if (ParameterValues.Collection["dvt_filterval"] != null && ParameterValues.GetAt("dvt_filterval") == "##dvt_all##")
		{
			ParameterValues.Collection.Remove("dvt_filterval");
			if (ParameterValues.Collection["dvt_filterfield"] != null)
			{
				ParameterValues.Collection.Remove("dvt_filterfield");
			}
		}
		if (ParameterValues.Collection["dvt_curselkey"] != null && ParameterValues.GetAt("dvt_curselkey") == "##init##" && !FireInitialRow)
		{
			ParameterValues.Set("dvt_curselkey", "");
		}
		foreach (object item in ParameterValues.Collection)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			string name = (string)dictionaryEntry.Key;
			string parameter = (string)dictionaryEntry.Value;
			xsltArgumentList.AddParam(name, string.Empty, parameter);
		}
		return xsltArgumentList;
	}

	private void ResolveParameterValuesToQueryCPBs()
	{
		if (IsMondoCAMLWebPart() && SPUtilityInternal.IsUserAuthenticated && base.Web.CurrentUser == null)
		{
			return;
		}
		if (ParameterValues.Collection["dvt_filterfield"] != null && ParameterValues.Collection["dvt_adhocmode"] != null && ParameterValues.GetAt("dvt_adhocmode") == "false()")
		{
			ParameterValues.Set("dvt_firstrow", "1");
			ParameterValues.Collection.Remove("dvt_nextpagedata");
			ParameterValues.Collection.Remove("StartPosition");
			ParameterValues.Collection.Remove("dvt_adhocmode");
		}
		if (_postbackParams != null && (_postbackParams.GetAt("dvt_sortfield") != null || _postbackParams.GetAt("dvt_groupfield") != null))
		{
			ParameterValues.Set("dvt_firstrow", "1");
			ParameterValues.Collection.Remove("dvt_nextpagedata");
			ParameterValues.Collection.Remove("StartPosition");
		}
		try
		{
			XmlNodeList xmlNodeList = DataQueryXml.SelectNodes("/udc:ConnectionInfo/udc:ClientParameterBindings/udc:ClientParameterBinding", DataQueryNSMgr);
			foreach (XmlNode item in xmlNodeList)
			{
				XmlElement xmlElement = (XmlElement)item;
				if (xmlElement == null)
				{
					continue;
				}
				XmlAttribute xmlAttribute = item.Attributes["Name"];
				if (xmlAttribute != null && xmlAttribute.Value != null && ParameterValues.Collection[xmlAttribute.Value] != null)
				{
					xmlElement.SetAttribute("DefaultValue", ParameterValues.GetAt(xmlAttribute.Value));
					CacheKey.AddNameValue(xmlAttribute.Value, ParameterValues.GetAt(xmlAttribute.Value));
					if (xmlAttribute.Value == "UserID")
					{
						_queryIsPerUser = true;
					}
				}
			}
		}
		catch (Exception innerException)
		{
			ThrowDataViewError(innerException);
		}
	}

	private void SafeLoadAndTransform(XmlTextReader xrdrXSL, XslCompiledTransform xslt, XPathNavigator nav, XsltArgumentList argList)
	{
		try
		{
			XslCompiledTransform xslCompiledTransform = (XslCompiledTransform)PartCacheRead(Storage.Shared, "DVWPXSL");
			if (!ShouldXslCacheBeUsed() || xslCompiledTransform == null)
			{
				xslt = new XslCompiledTransform();
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xslt.Load(xmlTextReader, XsltSettings.Default, null);
				if (ShouldXslCacheBeUsed())
				{
					TimeSpan timeout = new TimeSpan(1, 0, 0, 0);
					PartCacheWrite(Storage.Shared, "DVWPXSL", xslt, timeout);
				}
			}
			else
			{
				xslt = xslCompiledTransform;
			}
			MemoryStream memoryStream = new MemoryStream();
			StreamReader streamReader = new StreamReader(memoryStream, detectEncodingFromByteOrderMarks: true);
			SeekOrigin origin = SeekOrigin.Begin;
			xslt.Transform(nav, argList, XmlWriter.Create(memoryStream), null);
			memoryStream.Seek(0L, origin);
			_partContent = streamReader.ReadToEnd();
		}
		catch (SecurityException)
		{
			_partContent = string.Format(CultureInfo.InvariantCulture, "<table border=\"0\" cellspacing=\"0\" width=\"138\"><tr><td bgcolor=\"#C0C0C0\" bordercolor=\"#000000\" height=\"48\" width=\"138\" style=\"border-style: solid; border-width: 1\" ><font face=\"Tahoma\" size=\"2\">{0}</font></td></tr></table>", new object[1] { WebPartPageResource.GetString("ScriptPermissionError") });
		}
	}

	private void ProcessDataView()
	{
		if (_dataRetrievalError)
		{
			_partContent = WebPartPageResource.GetString("DataViewGenericError");
			return;
		}
		if (XslText != null && XslText.Length != 0)
		{
			try
			{
				XPathNavigator xPathNavigator = null;
				if (ResolveDataCacheStorage() != Storage.None)
				{
					xPathNavigator = (XPathNavigator)PartCacheRead(ResolveDataCacheStorage(), CacheKey.GetCacheKey());
				}
				if (xPathNavigator == null)
				{
					if (_stsAdapterData != null && _stsAdapterData.listItems != null && _stsAdapterData.schemaCollection != null)
					{
						xPathNavigator = new ListItemNavigator(_stsAdapterData.listItems, _stsAdapterData.schemaCollection, _stsAdapterData.isLookupArray, _stsAdapterData.rowCount, _stsAdapterData.resultRoot, _stsAdapterData.resultRow);
					}
					else
					{
						XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ProcessTimeFetchData()));
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xPathNavigator = new XPathDocument(xmlTextReader).CreateNavigator();
					}
					if (ResolveDataCacheStorage() != Storage.None)
					{
						TimeSpan timeout = TimeSpan.FromSeconds(ResolveDataCacheTimeout());
						PartCacheWrite(ResolveDataCacheStorage(), CacheKey.GetCacheKey(), xPathNavigator, timeout);
						if (IsMondoCAMLWebPart())
						{
							if (SPList != null)
							{
								PartCacheWrite(Storage.Shared, "SPList", SPList, timeout);
							}
							if (base.FormUrl != null)
							{
								PartCacheWrite(Storage.Shared, "FormURL", base.FormUrl, timeout);
							}
							if (_userEmails != null)
							{
								UserCollection userCollection = new UserCollection();
								userCollection.userEmails = _userEmails;
								userCollection.userLogins = _userLogins;
								userCollection.userIDs = _userIDs;
								PartCacheWrite(Storage.Shared, "UserTable", userCollection, timeout);
							}
						}
					}
				}
				xPathNavigator.MoveToRoot();
				if (xPathNavigator.HasChildren && xPathNavigator.MoveToFirstChild() && xPathNavigator.HasChildren && xPathNavigator.MoveToFirstChild() && xPathNavigator.MoveToNext() && xPathNavigator.LocalName == "pagingInfo" && xPathNavigator.HasChildren && xPathNavigator.MoveToFirstChild() && xPathNavigator.LocalName == "next")
				{
					ParameterValues.Set("dvt_nextpagedata", xPathNavigator.Value);
				}
				xPathNavigator.MoveToRoot();
				XsltArgumentList argList = ResolveParameterValuesToXsl();
				XslCompiledTransform xslt = new XslCompiledTransform();
				StringReader input = new StringReader(XslText);
				XmlTextReader xmlTextReader2 = new XmlTextReader(input);
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				SafeLoadAndTransform(xmlTextReader2, xslt, xPathNavigator, argList);
				return;
			}
			catch (Exception)
			{
				_partContent = WebPartPageResource.GetString("DataViewBadXslXmlText");
				return;
			}
		}
		_partContent = WebPartPageResource.GetString("DataViewEmptyXslText");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		try
		{
			writer.Write(SPHttpUtility.NoEncode(_partContent));
		}
		catch (NeedSsoCredentialsException ex)
		{
			writer.Write(SPHttpUtility.NoEncode(RenderSsoNeedsCredentialsUI(ex.GetCredsUrl)));
		}
		catch (NeedHybridSsoCredentialsException ex2)
		{
			writer.Write(SPHttpUtility.NoEncode(RenderHybridSsoNeedsCredentialsUI(ex2.GetCredsUrl)));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		return "";
	}

	private bool IsLocalDataSource()
	{
		if (DataQueryXml == null)
		{
			return false;
		}
		try
		{
			string value = DataQueryXml.SelectSingleNode("/udc:ConnectionInfo/udcs:Location", DataQueryNSMgr).Value;
			if (value == "STSDataAdapter")
			{
				return true;
			}
			if (value != "XMLURLDataAdapter" && value != "CGIXMLDataAdapter")
			{
				return false;
			}
			string value2 = DataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Body/dsp:queryRequest/dsp:ptQuery/dataurl:Url/@Method", DataQueryNSMgr).Value;
			if (value2 != "GET")
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
		if (((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
		{
			return new ToolPart[3]
			{
				new DataViewToolPart(),
				webPartToolPart,
				customPropertyToolPart
			};
		}
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		return new ToolPart[2] { webPartToolPart, customPropertyToolPart };
	}

	private string ProcessTimeFetchData()
	{
		if (_fetchedData == null)
		{
			_fetchedData = DoGetData();
		}
		return _fetchedData;
	}

	private void OnPreRender(object sender, EventArgs e)
	{
		try
		{
			if (_dataQueryString == null || (_xsl == null && _xslLink == null))
			{
				if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
				{
					_partContent = FrameworkClassesToolPart.CreateDefaultMessage(this, "DataViewPartDefaultMessage");
				}
			}
			else
			{
				DoPreRender();
			}
		}
		catch (DataViewWebPartException)
		{
			_partContent = WebPartPageResource.GetString("DataViewBadXslXmlText");
		}
	}

	private void DoPreRender()
	{
		if (_startedPreRender)
		{
			return;
		}
		_startedPreRender = true;
		ResolveParameterBindingsToParameterValues();
		PreGetData();
		ProcessTimeFetchData();
		string xslText = XslText;
		if (xslText == null || xslText == string.Empty)
		{
			if (!Utility.CheckForCustomToolpane(Page))
			{
				ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewEmptyXslText"), Dvwp.ErrorCodeEmptyXslText));
			}
		}
		else
		{
			RegisterWebPartLoadTask(delegate
			{
				ProcessDataView();
			});
		}
	}

	private void MassageDspqQuery()
	{
		if (_DSPQQueryMassaged)
		{
			return;
		}
		if (_dspqFilterField == null && ParameterValues.Collection["dvt_adhocfiltermode"] != null && ParameterValues.GetAt("dvt_adhocfiltermode") == "query" && ParameterValues.Collection["dvt_filterfield"] != null)
		{
			_dspqFilterField = ParameterValues.GetAt("dvt_filterfield");
			_dspqFilterValue = ParameterValues.GetAt("dvt_filterval");
			if (_dspqFilterField.Length == 0 || _dspqFilterValue == "##dvt_all##")
			{
				_dspqFilterField = null;
				_dspqFilterValue = null;
			}
			else
			{
				if (_dspqFilterField[0] == '@')
				{
					_dspqFilterField = _dspqFilterField.Substring(1);
				}
				if (_dspqFilterValue.Length == 0 || _dspqFilterValue == "##dvt_empty##")
				{
					_dspqFilterValue = null;
				}
			}
		}
		if (_dspqFilterField == null && (_dspqSortFields == null || _dspqSortFields.Count == 0))
		{
			return;
		}
		try
		{
			XmlDocument dataQueryXml = DataQueryXml;
			XmlNamespaceManager dataQueryNSMgr = DataQueryNSMgr;
			XmlElement documentElement = dataQueryXml.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("soap:Body/dsp:queryRequest/dsp:dsQuery/dsp:Query", dataQueryNSMgr);
			if (xmlNode != null)
			{
				if (_dspqFilterField != null && _dspqFilterField.Length > 0)
				{
					AddNewDspqFilterClause(_dspqFilterField, _dspqFilterValue);
				}
				if (_dspqSortFields != null && _dspqSortFields.Count > 0)
				{
					XmlNode xmlNode2 = xmlNode.SelectSingleNode("dsp:OrderBy", dataQueryNSMgr);
					if (xmlNode2 == null)
					{
						xmlNode2 = dataQueryXml.CreateElement("dsp:OrderBy", "http://schemas.microsoft.com/sharepoint/dsp");
						xmlNode.AppendChild(xmlNode2);
					}
					Hashtable hashtable = new Hashtable();
					foreach (SortFieldSpec dspqSortField in _dspqSortFields)
					{
						if (hashtable[dspqSortField.FieldName] == null)
						{
							hashtable[dspqSortField.FieldName] = "1";
							XmlElement xmlElement = dataQueryXml.CreateElement("dsp:OrderField", "http://schemas.microsoft.com/sharepoint/dsp");
							xmlElement.SetAttribute("Name", "", dspqSortField.FieldName);
							xmlElement.SetAttribute("Direction", "", dspqSortField.Ascending ? "ASC" : "DESC");
							xmlNode2.AppendChild(xmlElement);
							CacheKey.AddNameValue("dspqSortField" + dspqSortField.FieldName, dspqSortField.Ascending ? "ASC" : "DESC");
						}
					}
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
		_DSPQQueryMassaged = true;
	}

	private void AddNewDspqFilterClause(string fieldName, string fieldValue)
	{
		XmlDocument dataQueryXml = DataQueryXml;
		XmlNamespaceManager dataQueryNSMgr = DataQueryNSMgr;
		XmlElement documentElement = dataQueryXml.DocumentElement;
		XmlNode xmlNode = documentElement.SelectSingleNode("soap:Body/dsp:queryRequest/dsp:dsQuery/dsp:Query", dataQueryNSMgr);
		if (xmlNode != null && fieldName != null && fieldName.Length > 0)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("dsp:Where", dataQueryNSMgr);
			if (xmlNode2 == null)
			{
				xmlNode2 = dataQueryXml.CreateElement("dsp:Where", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlNode.AppendChild(xmlNode2);
			}
			string text = ((fieldValue == null || fieldValue.Length == 0) ? "IsNull" : "Eq");
			XmlElement xmlElement = dataQueryXml.CreateElement("dsp:And", "http://schemas.microsoft.com/sharepoint/dsp");
			XmlElement xmlElement2 = dataQueryXml.CreateElement("dsp:" + text, "http://schemas.microsoft.com/sharepoint/dsp");
			XmlElement xmlElement3 = dataQueryXml.CreateElement("dsp:FieldRef", "http://schemas.microsoft.com/sharepoint/dsp");
			xmlElement3.SetAttribute("Name", "", fieldName);
			xmlElement2.AppendChild(xmlElement3);
			if (fieldValue != null && text != "IsNull")
			{
				XmlElement xmlElement4 = dataQueryXml.CreateElement("dsp:Value", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlElement4.SetAttribute("type", "", "xsd:string");
				xmlElement4.InnerText = fieldValue;
				xmlElement2.AppendChild(xmlElement4);
			}
			XmlNode firstChild = xmlNode2.FirstChild;
			if (firstChild != null)
			{
				xmlElement.AppendChild(xmlElement2);
				xmlElement.AppendChild(firstChild);
				xmlNode2.AppendChild(xmlElement);
			}
			else
			{
				xmlNode2.AppendChild(xmlElement2);
			}
			CacheKey.AddNameValueNoOverwrite("dspqFilterField" + fieldName, fieldValue);
		}
	}

	private void PreGetData()
	{
		ResolveParameterValuesToQueryCPBs();
		MassageDspqQuery();
	}

	private string DoGetData()
	{
		XPathNavigator xPathNavigator = null;
		if (ResolveDataCacheStorage() != Storage.None)
		{
			xPathNavigator = (XPathNavigator)PartCacheRead(ResolveDataCacheStorage(), CacheKey.GetCacheKey());
		}
		if (xPathNavigator == null)
		{
			if (!FastQuery(out var result))
			{
				return InnerDSPGetData(DataQueryXml, DataQueryNSMgr, base.Web, this);
			}
			return result;
		}
		return "<XML/>";
	}

	private static void ProcessQueryCPBs(XmlNode domQuery, XmlNode domCPBs, SPWeb web)
	{
		XmlNodeList xmlNodeList = domQuery.SelectNodes(".//*[local-name() = 'If']");
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNamedNodeMap attributes = item.Attributes;
			if (item == null)
			{
				continue;
			}
			XmlNode namedItem = attributes.GetNamedItem("ClientParameter");
			if (namedItem == null)
			{
				continue;
			}
			string value = namedItem.Value;
			string xpath = string.Format(CultureInfo.InvariantCulture, ".//*[local-name() = 'ClientParameterBinding'][@Name = '{0}']", new object[1] { value });
			XmlNode xmlNode2 = domCPBs.SelectSingleNode(xpath);
			bool flag;
			if (xmlNode2 == null)
			{
				flag = false;
			}
			else
			{
				XmlNode xmlNode3 = ((xmlNode2.Attributes != null) ? xmlNode2.Attributes.GetNamedItem("DefaultValue") : null);
				flag = ((xmlNode3 != null && xmlNode3.Value != null) ? true : false);
			}
			if (flag)
			{
				XmlNode firstChild;
				while ((firstChild = item.FirstChild) != null)
				{
					firstChild = item.RemoveChild(firstChild);
					item.ParentNode.InsertBefore(firstChild, item);
				}
				item.ParentNode.RemoveChild(item);
			}
			else
			{
				item.ParentNode.RemoveChild(item);
			}
		}
		XmlNodeList xmlNodeList2 = domQuery.SelectNodes(".//*[local-name() = 'ClientParameterValue']");
		foreach (XmlNode item2 in xmlNodeList2)
		{
			XmlNamedNodeMap attributes2 = item2.Attributes;
			if (attributes2 == null)
			{
				continue;
			}
			XmlNode namedItem2 = attributes2.GetNamedItem("Name");
			if (namedItem2 == null)
			{
				continue;
			}
			string value2 = namedItem2.Value;
			string xpath2 = string.Format(CultureInfo.InvariantCulture, ".//*[local-name() = 'ClientParameterBinding'][@Name = '{0}']", new object[1] { value2 });
			XmlNode xmlNode5 = domCPBs.SelectSingleNode(xpath2);
			if (xmlNode5 != null && xmlNode5.Attributes != null && xmlNode5.Attributes.GetNamedItem("DefaultValue") != null)
			{
				string text = xmlNode5.Attributes.GetNamedItem("DefaultValue").Value;
				if ((text == "http://localhost" || text == "http://localhost/") && value2 == "path")
				{
					text = "http://" + Environment.MachineName + "/";
				}
				if (value2 == "UserID" && text == "CurrentUserName" && SPUtilityInternal.IsUserAuthenticated && web != null && web.CurrentUser != null)
				{
					text = web.CurrentUser.Name;
				}
				else if (value2 == "Today" && text == "CurrentDate")
				{
					text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
				}
				item2.ParentNode.ReplaceChild(domQuery.OwnerDocument.CreateTextNode(text), item2);
			}
		}
		XmlNodeList xmlNodeList3 = domQuery.SelectNodes(".//*[local-name() = 'Attribute']");
		foreach (XmlNode item3 in xmlNodeList3)
		{
			if (item3.Attributes != null)
			{
				XmlNode namedItem3 = item3.Attributes.GetNamedItem("Name");
				if (namedItem3 != null)
				{
					string value3 = namedItem3.Value;
					string innerText = item3.InnerText;
					XmlAttribute xmlAttribute = domQuery.OwnerDocument.CreateAttribute(value3);
					xmlAttribute.Value = innerText;
					item3.ParentNode.Attributes.SetNamedItem(xmlAttribute);
					item3.ParentNode.RemoveChild(item3);
				}
			}
		}
	}

	internal static bool ProcessAuthenticationCPBs(string basicAuthUidType, string basicAuthUidResource, string basicAuthPassType, string basicAuthPassResource, ref string basicAuthUserName, ref string basicAuthPassword)
	{
		basicAuthUserName = string.Empty;
		basicAuthPassword = string.Empty;
		if (string.Compare(basicAuthUidResource, 0, "sso:", 0, 4, ignoreCase: false, CultureInfo.InvariantCulture) != 0 || string.Compare(basicAuthUidResource, basicAuthPassResource, ignoreCase: false, CultureInfo.InvariantCulture) != 0)
		{
			return false;
		}
		string ssoAppId = basicAuthUidResource.Substring(4, basicAuthUidResource.Length - 4);
		SsoHelper ssoHelper = new SsoHelper();
		return ssoHelper.GetSsoCredentials(ssoAppId, out basicAuthUserName, out basicAuthPassword);
	}

	internal static string DSPGetData(string dataQueryGoop, SPWeb web, DataViewWebPart wp)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(dataQueryGoop)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("dsp", "http://schemas.microsoft.com/sharepoint/dsp");
		xmlNamespaceManager.AddNamespace("udc", "http://schemas.microsoft.com/data/udc");
		xmlNamespaceManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
		xmlNamespaceManager.AddNamespace("dataurl", "http://schemas.microsoft.com/sharepoint/dsp/xmlurl");
		return InnerDSPGetData(xmlDocument, xmlNamespaceManager, web, wp);
	}

	private static string InnerDSPGetData(XmlDocument dataQueryXml, XmlNamespaceManager nsmgr, SPWeb web, DataViewWebPart wp)
	{
		QueryRequest QueryRequest = null;
		string assemblyName = string.Empty;
		IDspAdapter dsp = null;
		string result = null;
		bool isWindowsAuth = false;
		try
		{
			if (!DspGatherDSPandQuery(dataQueryXml, nsmgr, web, justProcessQuery: false, out dsp, out QueryRequest, out assemblyName, out var domainName, out var userName, out var password, out isWindowsAuth))
			{
				ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewNullResponse"), Dvwp.ErrorCodeNullResponse));
			}
			if (isWindowsAuth)
			{
				WindowsImpersonationContext windowsImpersonationContext = null;
				IntPtr phToken = IntPtr.Zero;
				try
				{
					if (!SingleDataSource.LogonUser(userName, domainName, password, 8, 0, ref phToken))
					{
						Marshal.GetLastWin32Error();
						ThrowDataViewError(null);
					}
					WindowsIdentity windowsIdentity = new WindowsIdentity(phToken);
					windowsImpersonationContext = windowsIdentity.Impersonate();
					result = GetDSPData(dsp, QueryRequest);
				}
				finally
				{
					windowsImpersonationContext?.Undo();
					if (phToken != IntPtr.Zero)
					{
						SingleDataSource.CloseHandle(phToken);
					}
				}
			}
			else
			{
				result = GetDSPData(dsp, QueryRequest);
			}
		}
		catch (Exception innerException)
		{
			if (wp != null)
			{
				wp.DataRetrievalError = true;
				result = "";
			}
			else
			{
				ThrowDataViewError(innerException);
			}
		}
		return result;
	}

	private static string GetDSPData(IDspAdapter dsp, QueryRequest QueryRequest)
	{
		if (dsp == null || QueryRequest == null)
		{
			ThrowDataViewError(null);
		}
		QueryResponse val = dsp.Query(QueryRequest);
		if (val != null)
		{
			if (val.DSResponse != null)
			{
				return val.DSResponse.DataXml;
			}
			if (val.PTResponse != null)
			{
				return val.PTResponse.DataXml;
			}
		}
		ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewNullResponse"), Dvwp.ErrorCodeNullResponse));
		return null;
	}

	public static bool DspGatherDSPandQuery(XmlDocument dataQueryXml, XmlNamespaceManager nsmgr, SPWeb web, bool justProcessQuery, out IDspAdapter dsp, out QueryRequest QueryRequest, out string assemblyName)
	{
		string domainName;
		string userName;
		string password;
		bool isWindowsAuth;
		return DspGatherDSPandQuery(dataQueryXml, nsmgr, web, justProcessQuery, out dsp, out QueryRequest, out assemblyName, out domainName, out userName, out password, out isWindowsAuth);
	}

	private static bool DspGatherDSPandQuery(XmlDocument dataQueryXml, XmlNamespaceManager nsmgr, SPWeb web, bool justProcessQuery, out IDspAdapter dsp, out QueryRequest QueryRequest, out string assemblyName, out string domainName, out string userName, out string password, out bool isWindowsAuth)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Expected O, but got Unknown
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Expected O, but got Unknown
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Expected O, but got Unknown
		//IL_0785: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Expected O, but got Unknown
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Expected O, but got Unknown
		dsp = null;
		QueryRequest = null;
		assemblyName = null;
		domainName = (userName = (password = string.Empty));
		isWindowsAuth = false;
		string empty = string.Empty;
		_ = string.Empty;
		string[] array = new string[1];
		string text = string.Empty;
		string text2 = string.Empty;
		string strA = string.Empty;
		XmlNode xmlNode = null;
		XmlNode xmlNode2 = null;
		bool flag = false;
		bool flag2 = false;
		string text3 = null;
		string basicAuthUidResource = null;
		string basicAuthPassType = null;
		string basicAuthPassResource = null;
		string basicAuthUserName = null;
		string basicAuthPassword = null;
		QueryRequest = new QueryRequest();
		Connection val = new Connection();
		try
		{
			XmlElement xmlElement = null;
			if (dataQueryXml != null)
			{
				xmlElement = dataQueryXml.SelectSingleNode("//udc:ConnectionInfo", nsmgr) as XmlElement;
			}
			if (xmlElement == null)
			{
				throw new ArgumentNullException("udc:ConnectionInfo");
			}
			if (xmlElement.Attributes != null)
			{
				XmlNode namedItem = xmlElement.Attributes.GetNamedItem("UDCVersion");
				if (namedItem != null)
				{
					string value = namedItem.Value;
					string[] array2 = value.Split('.');
					if (array2 != null && array2.Length == 2)
					{
						int num = int.Parse(array2[0], CultureInfo.InvariantCulture);
						if (num > 1)
						{
							throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), Dvwp.ErrorCodeIncompatibleDataQueryVersion));
						}
					}
				}
				namedItem = xmlElement.Attributes.GetNamedItem("SOAPVersion");
				if (namedItem != null)
				{
					string value = namedItem.Value;
					string[] array2 = value.Split('.');
					if (array2 != null && array2.Length == 2)
					{
						int num2 = int.Parse(array2[0], CultureInfo.InvariantCulture);
						if (num2 > 1)
						{
							throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), Dvwp.ErrorCodeIncompatibleDataQueryVersion));
						}
					}
				}
			}
			XmlElement xmlElement2 = xmlElement["Location", "http://schemas.microsoft.com/data/udc/soap"];
			xmlElement2.GetAttribute("href");
			empty = xmlElement2.InnerText;
			XmlElement xmlElement3 = xmlElement["Body", "http://schemas.xmlsoap.org/soap/envelope/"];
			xmlNode = xmlElement3["queryRequest", "http://schemas.microsoft.com/sharepoint/dsp"];
			XmlElement xmlElement4 = xmlElement["Header", "http://schemas.xmlsoap.org/soap/envelope/"];
			XmlElement xmlElement5 = xmlElement4["versions", "http://schemas.microsoft.com/sharepoint/dsp"];
			foreach (XmlNode childNode in xmlElement5.ChildNodes)
			{
				if (childNode.LocalName == "version" && childNode.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp")
				{
					array[0] = childNode.InnerText;
				}
			}
			if (array[0] != null)
			{
				string text4 = array[0];
				string[] array3 = text4.Split('.');
				if (array3 != null && array3.Length == 2)
				{
					int num3 = int.Parse(array3[0], CultureInfo.InvariantCulture);
					if (num3 > 1)
					{
						throw new DataViewWebPartException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewWebPartIncompatibleQueryVersion"), Dvwp.ErrorCodeIncompatibleDataQueryVersion));
					}
				}
			}
			XmlElement xmlElement6 = xmlElement4["connection", "http://schemas.microsoft.com/sharepoint/dsp"];
			if (xmlElement6 != null)
			{
				XmlElement xmlElement7 = xmlElement6["connectionString", "http://schemas.microsoft.com/sharepoint/dsp"];
				if (xmlElement7 != null)
				{
					XmlElement xmlElement8 = null;
					XmlElement xmlElement9 = null;
					XmlNodeList xmlNodeList = xmlElement7.SelectNodes("udc:CredentialValue", nsmgr);
					foreach (XmlNode item in xmlNodeList)
					{
						XmlElement xmlElement10 = (XmlElement)item;
						if (xmlElement10 == null)
						{
							continue;
						}
						string attribute = xmlElement10.GetAttribute("Class");
						if (attribute == "User ID")
						{
							xmlElement8 = xmlElement10;
							basicAuthUidResource = xmlElement8.GetAttribute("Resource");
							text3 = xmlElement8.GetAttribute("Type");
							if (string.IsNullOrEmpty(xmlElement8.InnerText))
							{
								basicAuthUserName = xmlElement8.InnerText;
							}
						}
						else if (attribute == "Password")
						{
							xmlElement9 = xmlElement10;
							basicAuthPassResource = xmlElement9.GetAttribute("Resource");
							basicAuthPassType = xmlElement9.GetAttribute("Type");
							if (string.IsNullOrEmpty(xmlElement9.InnerText))
							{
								basicAuthPassword = xmlElement9.InnerText;
							}
						}
					}
					if (xmlElement8 != null && xmlElement9 != null)
					{
						try
						{
							isWindowsAuth = ProcessAuthenticationCPBs(text3, basicAuthUidResource, basicAuthPassType, basicAuthPassResource, ref basicAuthUserName, ref basicAuthPassword);
						}
						catch (Exception innerException)
						{
							ThrowDataViewError(innerException);
						}
						if (dataQueryXml != null)
						{
							if (isWindowsAuth)
							{
								string[] array4 = basicAuthUserName.ToString().Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
								if (array4.Length != 2)
								{
									return false;
								}
								domainName = array4[0];
								userName = array4[1];
								password = basicAuthPassword;
								xmlElement7.InsertBefore(dataQueryXml.CreateTextNode("Integrated Security=SSPI;"), xmlElement7.FirstChild);
							}
							else
							{
								xmlElement7.ReplaceChild(dataQueryXml.CreateTextNode(basicAuthUserName), xmlElement8);
								xmlElement7.ReplaceChild(dataQueryXml.CreateTextNode(basicAuthPassword), xmlElement9);
							}
						}
					}
					val.ConnectionString = xmlElement7.InnerText;
					if (web != null && web.Site != null && web.Site.Protocol == "https:")
					{
						val.ConnectionString += " Encrypt=\"yes\";";
					}
				}
			}
			else
			{
				XmlElement xmlElement11 = xmlElement4["dataRoot", "http://schemas.microsoft.com/sharepoint/dsp"];
				if (xmlElement11 != null)
				{
					XmlElement xmlElement12 = xmlElement11["root", "http://schemas.microsoft.com/sharepoint/dsp"];
					text = xmlElement12.InnerText;
					text = HttpContext.Current.Server.UrlDecode(text);
				}
				XmlElement xmlElement13 = xmlElement4["authentication", "http://schemas.microsoft.com/sharepoint/dsp"];
				if (xmlElement13 != null)
				{
					XmlElement xmlElement14 = xmlElement13["windows", "http://schemas.microsoft.com/sharepoint/dsp"];
					if (xmlElement14 != null)
					{
						flag = true;
					}
					XmlElement xmlElement15 = xmlElement13["basic", "http://schemas.microsoft.com/sharepoint/dsp"];
					if (xmlElement15 != null)
					{
						XmlElement xmlElement16 = xmlElement15["useExplicit", "http://schemas.microsoft.com/sharepoint/dsp"];
						if (xmlElement16 != null)
						{
							flag2 = true;
							XmlElement xmlElement17 = xmlElement16["userId", "http://schemas.microsoft.com/sharepoint/dsp"];
							if (xmlElement17 != null)
							{
								XmlElement xmlElement18 = xmlElement17["CredentialValue", "http://schemas.microsoft.com/data/udc"];
								if (xmlElement18 != null)
								{
									basicAuthUidResource = xmlElement18.GetAttribute("Resource");
									text3 = xmlElement18.GetAttribute("Type");
								}
								if (string.IsNullOrEmpty(xmlElement17.InnerText))
								{
									basicAuthUserName = xmlElement17.InnerText;
								}
							}
							XmlElement xmlElement19 = xmlElement16["password", "http://schemas.microsoft.com/sharepoint/dsp"];
							if (xmlElement19 != null)
							{
								XmlElement xmlElement20 = xmlElement19["CredentialValue", "http://schemas.microsoft.com/data/udc"];
								if (xmlElement20 != null)
								{
									basicAuthPassResource = xmlElement20.GetAttribute("Resource");
									basicAuthPassType = xmlElement20.GetAttribute("Type");
								}
								if (string.IsNullOrEmpty(xmlElement19.InnerText))
								{
									basicAuthPassword = xmlElement19.InnerText;
								}
							}
						}
					}
				}
			}
			XmlElement xmlElement21 = xmlElement4["request", "http://schemas.microsoft.com/sharepoint/dsp"];
			if (xmlElement21 != null)
			{
				text2 = xmlElement21.GetAttribute("document");
				strA = xmlElement21.GetAttribute("method");
			}
			_ = xmlElement4["ClientParameterBindings", "http://schemas.microsoft.com/sharepoint/dsp"];
			xmlNode2 = xmlElement["ClientParameterBindings", "http://schemas.microsoft.com/data/udc"];
		}
		catch (Exception)
		{
			throw;
		}
		if (xmlNode != null && xmlNode2 != null)
		{
			ProcessQueryCPBs(xmlNode, xmlNode2, web);
		}
		if (justProcessQuery)
		{
			return true;
		}
		assemblyName = string.Empty;
		string out_className = string.Empty;
		if (!GetAssemblyInfoForAdapter(empty, out assemblyName, out out_className))
		{
			ThrowDataViewError(SoapServerException.MakeSoapException(string.Format(CultureInfo.InvariantCulture, WebPartPageResource.GetString("DataViewCannotInstantiateAdapter"), new object[1] { out_className }), Dvwp.ErrorCodeCouldNotInstantiateAdapter));
		}
		dsp = (IDspAdapter)Activator.CreateInstance(assemblyName, out_className, ignoreCase: false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, null, CultureInfo.InvariantCulture, null, null).Unwrap();
		if (dsp == null)
		{
			ThrowDataViewError(SoapServerException.MakeSoapException(string.Format(CultureInfo.InvariantCulture, WebPartPageResource.GetString("DataViewCannotInstantiateAdapter"), new object[1] { out_className }), Dvwp.ErrorCodeCouldNotInstantiateAdapter));
		}
		dsp.Connection = val;
		ParseQuery(xmlNode, nsmgr, QueryRequest);
		Authentication val2 = null;
		if (flag || flag2)
		{
			val2 = new Authentication();
			int num4 = 0;
			if (flag)
			{
				num4++;
			}
			if (flag2)
			{
				num4++;
			}
			if (num4 > 0)
			{
				val2.Authentications = new XmlElement[num4];
			}
			int num5 = 0;
			XmlDocument xmlDocument = new XmlDocument();
			if (flag)
			{
				val2.Authentications[num5++] = xmlDocument.CreateElement(null, "windows", "http://schemas.microsoft.com/sharepoint/dsp");
			}
			if (flag2)
			{
				if (text3 != null)
				{
					try
					{
						ProcessAuthenticationCPBs(text3, basicAuthUidResource, basicAuthPassType, basicAuthPassResource, ref basicAuthUserName, ref basicAuthPassword);
					}
					catch (Exception innerException2)
					{
						ThrowDataViewError(innerException2);
					}
				}
				XmlElement xmlElement22 = xmlDocument.CreateElement(null, "basic", "http://schemas.microsoft.com/sharepoint/dsp");
				XmlElement xmlElement23 = xmlDocument.CreateElement(null, "useExplicit", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlElement22.AppendChild(xmlElement23);
				XmlElement xmlElement24 = xmlDocument.CreateElement(null, "userId", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlElement24.InnerText = basicAuthUserName;
				XmlElement xmlElement25 = xmlDocument.CreateElement(null, "password", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlElement25.InnerText = basicAuthPassword;
				xmlElement23.AppendChild(xmlElement24);
				xmlElement23.AppendChild(xmlElement25);
				val2.Authentications[num5++] = xmlElement22;
			}
		}
		Versions versions = new Versions(array);
		DataRoot dataRoot = new DataRoot(text);
		if (string.Compare(strA, "query", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
		{
			ThrowDataViewError(new Exception(WebPartPageResource.GetString("MethodMustHaveValueQueryError")));
		}
		RequestHeader request = new RequestHeader((DocumentType)(text2 == "system"), (MethodType)0);
		dsp.Authentication = val2;
		dsp.Versions = versions;
		dsp.DataRoot = dataRoot;
		dsp.Request = request;
		dsp.LocalClient = true;
		return true;
	}

	private bool FastQuery(out string result)
	{
		result = null;
		QueryRequest QueryRequest = null;
		string out_assemblyName = string.Empty;
		IDspAdapter dsp = null;
		try
		{
			XmlNode xmlNode = DataQueryXml.SelectSingleNode("//udc:ConnectionInfo/udcs:Location", DataQueryNSMgr);
			string innerText = xmlNode.InnerText;
			GetAssemblyInfoForAdapter(innerText, out out_assemblyName, out var _);
			if (string.Compare(out_assemblyName, "Microsoft.SharePoint.Dsp.Sts, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				return false;
			}
			if (!DspGatherDSPandQuery(DataQueryXml, DataQueryNSMgr, base.Web, justProcessQuery: false, out dsp, out QueryRequest, out out_assemblyName))
			{
				ThrowDataViewError(SoapServerException.MakeSoapException(WebPartPageResource.GetString("DataViewNullResponse"), Dvwp.ErrorCodeNullResponse));
			}
			if (QueryRequest.DSQuery.ResultRoot == null || QueryRequest.DSQuery.ResultRoot.Length == 0 || QueryRequest.DSQuery.ResultRow == null || QueryRequest.DSQuery.ResultRow.Length == 0)
			{
				return false;
			}
		}
		catch (Exception)
		{
			return false;
		}
		if (QueryRequest == null)
		{
			ThrowDataViewError(new Exception(WebPartPageResource.GetString("RequestIsEmptyError")));
		}
		if (dsp.DataRoot != null && dsp.DataRoot.Root != null)
		{
			string text = dsp.DataRoot.Root;
			if (text == null || text.Trim().Length == 0)
			{
				if (base.Web != null)
				{
					text = base.Web.Url;
				}
				else
				{
					ThrowDataViewError(new Exception(WebPartPageResource.GetString("NoRootError")));
				}
			}
			else if (text.StartsWith("/"))
			{
				if (base.Web != null)
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					string absoluteUri = contextUri.AbsoluteUri;
					string pathAndQuery = contextUri.PathAndQuery;
					int length = pathAndQuery.Length;
					if (text == "/")
					{
						text = text.Remove(0, 1);
					}
					text = absoluteUri.Remove(absoluteUri.Length - length, length) + text;
				}
				else
				{
					ThrowDataViewError(null);
				}
			}
			if (QueryRequest.DSQuery != null)
			{
				string szWeb = string.Empty;
				string szSubWeb = string.Empty;
				string szList = string.Empty;
				ProcessQuerySelect(QueryRequest.DSQuery.Select, ref szWeb, ref szSubWeb, ref szList);
				text = text.Trim('\n');
				string text2 = HttpUtility.UrlDecode(text + szSubWeb, new UTF8Encoding());
				SPSite sPSite = null;
				try
				{
					SPWeb spweb;
					if (base.Web == null || base.Web.Url != text2)
					{
						try
						{
							sPSite = new SPSite(text2);
						}
						catch
						{
							ThrowDataViewError(null);
						}
						if (sPSite == null || sPSite.ID != SPContext.GetContext(HttpContext.Current).Site.ID)
						{
							ThrowDataViewError(null);
						}
						spweb = sPSite.OpenWeb();
					}
					else
					{
						spweb = base.Web;
					}
					DspQuery dspQuery = QueryRequest.DSQuery.DspQuery;
					if (_stsAdapterData == null)
					{
						_stsAdapterData = new STSAdapterData();
					}
					_stsAdapterData.resultRoot = QueryRequest.DSQuery.ResultRoot;
					_stsAdapterData.resultRow = QueryRequest.DSQuery.ResultRow;
					uint idwColCount;
					string s = BuildQueryAndRun(spweb, dspQuery, szList, out _stsAdapterData.listItems, out idwColCount, out _stsAdapterData.rowCount);
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					_stsAdapterData.schemaCollection = GatherFieldNames(xmlTextReader, dspQuery, idwColCount, _stsAdapterData.rowCount, ref _stsAdapterData.listItems, out _stsAdapterData.isLookupArray, out _stsAdapterData.indexArray);
				}
				finally
				{
					sPSite?.Close();
				}
			}
			else
			{
				ThrowDataViewError(null);
			}
			result = "<xml/>";
			return true;
		}
		return false;
	}

	private string[] GatherFieldNames(XmlTextReader xtr, DspQuery dspq, uint idwColCount, uint idwRowCount, ref object[,] listItems, out bool[] isLookupArray, out NameValueCollection indexArray)
	{
		string[] array = new string[idwColCount];
		isLookupArray = new bool[idwColCount];
		indexArray = new NameValueCollection();
		int num = 0;
		xtr.WhitespaceHandling = WhitespaceHandling.None;
		xtr.MoveToContent();
		while (xtr.Read())
		{
			if (!(xtr.LocalName == "Schema") || xtr.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			xtr.Read();
			xtr.Read();
			while (num < idwColCount)
			{
				array[num] = xtr.GetAttribute("name");
				if (array[num] != null)
				{
					int num2 = array[num].IndexOf("ows_");
					if (num2 != -1)
					{
						array[num] = array[num].Remove(num2, "ows_".Length);
					}
				}
				else
				{
					array[num] = string.Empty;
				}
				if (array[num] == "ID")
				{
					for (int i = 0; i < idwRowCount; i++)
					{
						indexArray[(string)listItems[num, i]] = i.ToString();
					}
				}
				xtr.Read();
				bool flag = false;
				if (dspq != null && dspq.Fields != null && dspq.Fields.FieldArray != null)
				{
					flag = true;
					Field[] fieldArray = dspq.Fields.FieldArray;
					foreach (Field val in fieldArray)
					{
						if (val.Name == array[num])
						{
							if (val.Alias != null && val.Alias.Length != 0)
							{
								string alias = val.Alias;
								alias = alias.Replace(" ", "_x0020_");
								alias = alias.Replace("(", "_x0028_");
								alias = alias.Replace(")", "_x0029_");
								array[num] = alias;
							}
							flag = false;
							break;
						}
					}
				}
				if (!flag)
				{
					string attribute = xtr.GetAttribute("dt:type");
					if (xtr.GetAttribute("dt:lookup") == "true")
					{
						isLookupArray[num] = true;
						if (SPList != null && SPList.BaseType == SPBaseType.DocumentLibrary && array[num] == "FileRef")
						{
							for (int k = 0; k < idwRowCount; k++)
							{
								string text = (string)listItems[num, k];
								string stringBeforeSeparator = BaseDdwRuntime.GetStringBeforeSeparator(text);
								text = ListItemNavigator.RemoveSeparator(text);
								listItems[num, k] = stringBeforeSeparator + ";#/" + text;
							}
						}
						if (listItems[num, 0] != null && listItems[num, 0] != DBNull.Value)
						{
							SPFieldCollection fields = SPList.Fields;
							SPField sPField = fields[0];
							int num3 = 0;
							for (int l = 0; l < fields.Count; l++)
							{
								sPField = fields[l];
								if (sPField.Type != SPFieldType.Computed || sPField.FieldReferences != null)
								{
									if (num3 == num)
									{
										break;
									}
									num3++;
								}
							}
							if (sPField.Type == SPFieldType.Calculated && ((SPFieldCalculated)sPField).OutputType == SPFieldType.DateTime)
							{
								ConvertListItems(ref listItems, SPFieldType.DateTime, num, idwRowCount, isLookupArray[num]);
							}
							if (IsMondoCAMLWebPart() && sPField.Type == SPFieldType.Lookup)
							{
								try
								{
									SPFieldLookup sPFieldLookup = (SPFieldLookup)sPField;
									string lookupList = sPFieldLookup.LookupList;
									if (base.FormUrl[lookupList] == null && IsGuid(lookupList))
									{
										SPList sPList = base.Web.Lists[new Guid(lookupList)];
										base.FormUrl[lookupList] = base.Web.Url + "/" + sPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
									}
								}
								catch (Exception)
								{
								}
							}
						}
					}
					else
					{
						isLookupArray[num] = false;
					}
					switch (attribute)
					{
					case "datetime":
						ConvertListItems(ref listItems, SPFieldType.DateTime, num, idwRowCount, isLookupArray[num]);
						break;
					case "boolean":
						ConvertListItems(ref listItems, SPFieldType.Boolean, num, idwRowCount, isLookupArray[num]);
						break;
					case "float":
						ConvertListItems(ref listItems, SPFieldType.Number, num, idwRowCount, isLookupArray[num]);
						break;
					}
				}
				else
				{
					array[num] = string.Empty;
				}
				num++;
				xtr.Read();
				xtr.Read();
			}
			break;
		}
		return array;
	}

	private void ConvertListItems(ref object[,] listItems, SPFieldType spft, int index, uint idwRowCount, bool isLookup)
	{
		for (int i = 0; i < idwRowCount; i++)
		{
			if (listItems[index, i] != null && listItems[index, i] != DBNull.Value)
			{
				string szVal = (string)listItems[index, i];
				string text = string.Empty;
				if (isLookup)
				{
					text = BaseDdwRuntime.GetStringBeforeSeparator(szVal);
					szVal = ListItemNavigator.RemoveSeparator(szVal);
				}
				ConvertStsValue(ref szVal, spft);
				listItems[index, i] = (isLookup ? (text + ";#" + szVal) : szVal);
			}
		}
	}

	private void ConvertStsValue(ref string szVal, SPFieldType spft)
	{
		string text = szVal;
		try
		{
			switch (spft)
			{
			case SPFieldType.DateTime:
				if (szVal.IndexOf(' ') == 10)
				{
					szVal = szVal.Replace(' ', 'T');
				}
				else
				{
					szVal = DateTime.Parse(szVal).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
				}
				break;
			case SPFieldType.Boolean:
			case SPFieldType.Attachments:
				if (szVal == "0")
				{
					szVal = "0";
				}
				else
				{
					szVal = "1";
				}
				break;
			case SPFieldType.Number:
				szVal = Convert.ToString(Convert.ToDouble(szVal, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				break;
			}
		}
		catch (Exception)
		{
			szVal = text;
		}
	}

	private bool ProcessQuerySelect(string szSelect, ref string szWeb, ref string szSubWeb, ref string szList)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (szSelect == null)
		{
			ThrowDataViewError(null);
		}
		num3 = szSelect.Length;
		if (num3 == 0)
		{
			ThrowDataViewError(null);
		}
		if (num3 > 1920)
		{
			ThrowDataViewError(null);
		}
		if (num3 == 1)
		{
			if (szSelect != "/")
			{
				ThrowDataViewError(null);
			}
			return true;
		}
		while (num < num3)
		{
			if (szSelect[num++] != '/')
			{
				ThrowDataViewError(null);
			}
			if (szSelect.Substring(num, 9) != "web[@id='")
			{
				break;
			}
			num += 9;
			num2 = szSelect.IndexOf('\'', num + 1);
			if (num2 == -1)
			{
				ThrowDataViewError(null);
			}
			szWeb = szWeb + "/" + szSelect.Substring(num, num2 - num);
			num = ++num2;
			if (num >= num3 || szSelect[num++] != ']')
			{
				ThrowDataViewError(null);
			}
		}
		szSubWeb = szWeb;
		if (num < num3 && szSelect.Substring(num, 10) == "list[@id='")
		{
			num += 10;
			num2 = szSelect.IndexOf('\'', num + 1);
			if (num2 == -1)
			{
				ThrowDataViewError(null);
			}
			szList = szSelect.Substring(num, num2 - num);
			num = ++num2;
			if (num >= num3 || szSelect[num++] != ']')
			{
				ThrowDataViewError(null);
			}
		}
		else if (szSelect == "/list[@name='Announcements']" && base.Web != null && base.Web.Site != null)
		{
			SPListCollection lists = base.Web.Site.RootWeb.Lists;
			lists.IncludeRootFolder = true;
			SPList = lists["Announcements"];
			szList = SPList.ID.ToString("B", NumberFormatInfo.InvariantInfo).ToUpper();
			return true;
		}
		return true;
	}

	private string BuildQueryAndRun(SPWeb spweb, DspQuery dspq, string szListName, out object[,] listItems, out uint idwColCount, out uint idwRowCount)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		if (spweb == null)
		{
			ThrowDataViewError(null);
		}
		uint rowLimit = (uint)dspq.RowLimit;
		string text = null;
		if (dspq.OrderBy != null && dspq.OrderBy.Length != 0)
		{
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				StreamWriter w = new StreamWriter(memoryStream);
				XmlTextWriter xmlTextWriter = new XmlTextWriter(w);
				xmlTextWriter.WriteStartElement("OrderBy");
				for (int i = 0; i < dspq.OrderBy.Length; i++)
				{
					xmlTextWriter.WriteStartElement("FieldRef");
					xmlTextWriter.WriteAttributeString(null, "Name", null, dspq.OrderBy[i].Name);
					if ((int)dspq.OrderBy[i].Direction == 1)
					{
						xmlTextWriter.WriteAttributeString(null, "Ascending", null, "FALSE");
					}
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.Flush();
				memoryStream.Position = 0L;
				StreamReader streamReader = new StreamReader(memoryStream);
				text = streamReader.ReadToEnd();
				xmlTextWriter.Close();
			}
			catch (Exception innerException)
			{
				ThrowDataViewError(innerException);
			}
		}
		string text2 = null;
		int iDepth = 0;
		if (dspq.WhereCondition != null)
		{
			try
			{
				MemoryStream memoryStream2 = new MemoryStream();
				StreamWriter w2 = new StreamWriter(memoryStream2);
				XmlTextWriter xmlTextWriter2 = new XmlTextWriter(w2);
				xmlTextWriter2.WriteStartElement("Where");
				BuildWhereClause(xmlTextWriter2, dspq.WhereCondition, szListName, ref iDepth);
				xmlTextWriter2.WriteEndElement();
				xmlTextWriter2.Flush();
				memoryStream2.Position = 0L;
				StreamReader streamReader2 = new StreamReader(memoryStream2);
				text2 = streamReader2.ReadToEnd();
				Console.WriteLine(text2);
				xmlTextWriter2.Close();
			}
			catch (Exception innerException2)
			{
				ThrowDataViewError(innerException2);
			}
		}
		string query = text2 + text;
		SPQuery sPQuery = new SPQuery();
		sPQuery.IncludeMandatoryColumns = true;
		sPQuery.Query = query;
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		sPQuery.RowLimit = rowLimit;
		sPQuery.AutoHyperlink = true;
		if (SPList == null)
		{
			SPList = spweb.Lists.ItemByInternalName(szListName, bThrowException: false);
			if (SPList == null)
			{
				ThrowDataViewError(null);
			}
		}
		if (IsMondoCAMLWebPart())
		{
			base.FormUrl["newform"] = SPList.Forms[PAGETYPE.PAGE_NEWFORM].Url;
			base.FormUrl["editform"] = SPList.Forms[PAGETYPE.PAGE_EDITFORM].Url;
			base.FormUrl["displayform"] = SPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
			InitializeUserTable();
			_isPrivilegedUser = spweb.UserIsWebAdmin;
		}
		spweb.Request.ClearAllVars(spweb.Url);
		SPListItemCollection items = SPList.GetItems(sPQuery);
		listItems = items.ItemsData;
		idwColCount = (uint)items.NumberOfFields;
		idwRowCount = (uint)items.Count;
		return items.XmlDataSchema;
	}

	private void BuildWhereClause(XmlTextWriter xtw, XmlNode xnRoot, string szListName, ref int iDepth)
	{
		if (xnRoot == null || xnRoot.LocalName == null)
		{
			return;
		}
		xtw.WriteStartElement(xnRoot.LocalName);
		if (xnRoot.LocalName != "And" && xnRoot.LocalName != "Or")
		{
			iDepth++;
			if (iDepth > 25)
			{
				ThrowDataViewError(null);
			}
		}
		if (xnRoot.HasChildNodes)
		{
			XmlNode nextNonWhitespaceNode = GetNextNonWhitespaceNode(xnRoot.FirstChild);
			if (nextNonWhitespaceNode.LocalName != "FieldRef" && xnRoot.LocalName != "And" && xnRoot.LocalName != "Or")
			{
				ThrowDataViewError(null);
			}
			if (nextNonWhitespaceNode.LocalName == "FieldRef")
			{
				XmlAttributeCollection attributes = nextNonWhitespaceNode.Attributes;
				XmlAttribute xmlAttribute = (XmlAttribute)attributes.GetNamedItem("Name");
				if (xmlAttribute == null)
				{
					ThrowDataViewError(null);
				}
				xtw.WriteStartElement("FieldRef");
				xtw.WriteAttributeString(null, "Name", null, xmlAttribute.Value);
				xtw.WriteEndElement();
				nextNonWhitespaceNode = GetNextNonWhitespaceNode(nextNonWhitespaceNode.NextSibling);
				if (nextNonWhitespaceNode != null && nextNonWhitespaceNode.LocalName == "Value")
				{
					XmlAttributeCollection attributes2 = nextNonWhitespaceNode.Attributes;
					XmlAttribute xmlAttribute2 = (XmlAttribute)attributes2.GetNamedItem("Type");
					if (xnRoot.LastChild.LocalName == "IsNull" || xnRoot.LastChild.LocalName == "IsNotNull")
					{
						ThrowDataViewError(null);
					}
					xtw.WriteStartElement("Value");
					string text = null;
					if (xmlAttribute2 == null)
					{
						xtw.WriteAttributeString(null, "Type", null, "Text");
					}
					else
					{
						text = xmlAttribute2.Value;
						if (text != null)
						{
							int num = text.IndexOf(":");
							if (num >= 0)
							{
								text = text.Remove(0, num + 1);
							}
							xtw.WriteAttributeString(null, "Type", null, text);
						}
					}
					if (text != null && text.ToLower() == "boolean")
					{
						if (nextNonWhitespaceNode.InnerText == "true" || nextNonWhitespaceNode.InnerText == "1")
						{
							xtw.WriteString("1");
						}
						else
						{
							xtw.WriteString("0");
						}
					}
					else
					{
						xtw.WriteString(nextNonWhitespaceNode.InnerText);
					}
					xtw.WriteEndElement();
				}
				else if (nextNonWhitespaceNode != null && xnRoot.LastChild.LocalName != "IsNull" && !(xnRoot.LastChild.LocalName != "IsNotNull"))
				{
				}
			}
			else
			{
				while (nextNonWhitespaceNode != null)
				{
					BuildWhereClause(xtw, nextNonWhitespaceNode, szListName, ref iDepth);
					nextNonWhitespaceNode = GetNextNonWhitespaceNode(nextNonWhitespaceNode.NextSibling);
				}
			}
		}
		else
		{
			ThrowDataViewError(null);
		}
		xtw.WriteEndElement();
	}

	private XmlNode GetNextNonWhitespaceNode(XmlNode xn)
	{
		while (xn != null && xn.NodeType != XmlNodeType.Element)
		{
			if (xn.LocalName != "#whitespace")
			{
				ThrowDataViewError(null);
			}
			xn = xn.NextSibling;
		}
		return xn;
	}

	private static bool ParseQuery(XmlNode in_XmlQuery, XmlNamespaceManager in_nsmanager, QueryRequest out_query)
	{
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Expected O, but got Unknown
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Expected O, but got Unknown
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Expected O, but got Unknown
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Expected O, but got Unknown
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Expected O, but got Unknown
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Expected O, but got Unknown
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Expected O, but got Unknown
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected O, but got Unknown
		if (in_XmlQuery == null || out_query == null)
		{
			return false;
		}
		if (!(in_XmlQuery is XmlElement xmlElement))
		{
			return false;
		}
		XmlElement xmlElement2 = null;
		XmlElement xmlElement3 = null;
		if ((xmlElement2 = xmlElement["dsQuery", "http://schemas.microsoft.com/sharepoint/dsp"]) != null)
		{
			out_query.DSQuery = new DSQuery();
			out_query.DSQuery.DspQuery = new DspQuery();
			out_query.DSQuery.Select = ((xmlElement2.Attributes["select"] != null) ? xmlElement2.Attributes["select"].Value : "");
			out_query.DSQuery.StartPosition = ((xmlElement2.Attributes["startPosition"] != null) ? xmlElement2.Attributes["startPosition"].Value : null);
			out_query.DSQuery.ResultRoot = ((xmlElement2.Attributes["resultRoot"] != null) ? xmlElement2.Attributes["resultRoot"].Value : null);
			out_query.DSQuery.ResultRow = ((xmlElement2.Attributes["resultRow"] != null) ? xmlElement2.Attributes["resultRow"].Value : null);
			string text = ((xmlElement2.Attributes["resultContent"] != null) ? xmlElement2.Attributes["resultContent"].Value : "");
			if (text == "schemaOnly")
			{
				out_query.DSQuery.ResultContent = (ResultContentType)1;
			}
			else if (text == "dataOnly")
			{
				out_query.DSQuery.ResultContent = (ResultContentType)2;
			}
			else
			{
				out_query.DSQuery.ResultContent = (ResultContentType)0;
			}
			string text2 = ((xmlElement2.Attributes["columnMapping"] != null) ? xmlElement2.Attributes["columnMapping"].Value : "");
			out_query.DSQuery.ColumnMapping = (ColumnMappingType)(!(text2 == "element"));
			string text3 = ((xmlElement2.Attributes["resultRoot"] != null) ? xmlElement2.Attributes["resultRoot"].Value : "");
			string text4 = ((xmlElement2.Attributes["resultRow"] != null) ? xmlElement2.Attributes["resultRow"].Value : "");
			if (text3.Length > 0)
			{
				out_query.DSQuery.ResultRoot = text3;
			}
			if (text4.Length > 0)
			{
				out_query.DSQuery.ResultRow = text4;
			}
			XmlNode xmlNode = xmlElement2.SelectSingleNode("dsp:Query", in_nsmanager);
			if (xmlNode == null)
			{
				throw new Exception(WebPartPageResource.GetString("NoQueryTagFoundBelowDSQueryTagError"));
			}
			string text5 = ((xmlNode.Attributes["RowLimit"] != null) ? xmlNode.Attributes["RowLimit"].Value : "");
			try
			{
				if (text5.Length > 0)
				{
					out_query.DSQuery.DspQuery.RowLimit = uint.Parse(text5, CultureInfo.InvariantCulture);
				}
				else
				{
					out_query.DSQuery.DspQuery.RowLimit = 30000L;
				}
			}
			catch (SystemException)
			{
			}
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("dsp:Fields/dsp:AllFields", in_nsmanager);
			if (xmlNode2 != null)
			{
				AllFields val = new AllFields();
				string text6 = ((xmlNode2.Attributes["IncludeHiddenFields"] != null) ? xmlNode2.Attributes["IncludeHiddenFields"].Value : "");
				if (text6 == "true")
				{
					val.IncludeHiddenFields = true;
				}
				out_query.DSQuery.DspQuery.Fields = new Fields(val);
			}
			else
			{
				XmlNodeList xmlNodeList = xmlNode.SelectNodes("dsp:Fields/dsp:Field", in_nsmanager);
				if (xmlNodeList == null)
				{
					ThrowDataViewError(new Exception(WebPartPageResource.GetString("NoFieldNodesFoundInQueryError")));
				}
				int count = xmlNodeList.Count;
				Field[] array = (Field[])(object)new Field[count];
				out_query.DSQuery.DspQuery.Fields = new Fields(array);
				for (int i = 0; i < xmlNodeList.Count; i++)
				{
					string text7 = ((xmlNodeList[i].Attributes["Name"] != null) ? xmlNodeList[i].Attributes["Name"].Value : "");
					string alias = ((xmlNodeList[i].Attributes["Alias"] != null) ? xmlNodeList[i].Attributes["Alias"].Value : "");
					if (text7.Length != 0)
					{
						out_query.DSQuery.DspQuery.Fields.FieldArray[i] = new Field();
						out_query.DSQuery.DspQuery.Fields.FieldArray[i].Name = text7;
						out_query.DSQuery.DspQuery.Fields.FieldArray[i].Alias = alias;
					}
				}
			}
			XmlNode xmlNode3 = xmlNode.SelectSingleNode("dsp:Where", in_nsmanager);
			if (xmlNode3 != null)
			{
				out_query.DSQuery.DspQuery.WhereCondition = xmlNode3.FirstChild;
			}
			XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("dsp:OrderBy/dsp:OrderField", in_nsmanager);
			if (xmlNodeList2 != null && xmlNodeList2.Count > 0)
			{
				int count2 = xmlNodeList2.Count;
				out_query.DSQuery.DspQuery.OrderBy = (OrderField[])(object)new OrderField[count2];
				for (int j = 0; j < count2; j++)
				{
					string text8 = ((xmlNodeList2[j].Attributes["Name"] != null) ? xmlNodeList2[j].Attributes["Name"].Value : "");
					string text9 = ((xmlNodeList2[j].Attributes["Direction"] != null) ? xmlNodeList2[j].Attributes["Direction"].Value : "");
					if (text8.Length == 0)
					{
						out_query.DSQuery.DspQuery.OrderBy[j] = null;
						continue;
					}
					bool flag = false;
					for (int k = 0; k < j; k++)
					{
						if (out_query.DSQuery.DspQuery.OrderBy[k] != null && out_query.DSQuery.DspQuery.OrderBy[k].Name == text8)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						out_query.DSQuery.DspQuery.OrderBy[j] = new OrderField();
						out_query.DSQuery.DspQuery.OrderBy[j].Name = text8;
						out_query.DSQuery.DspQuery.OrderBy[j].Direction = (OrderDirection)((text9.ToLower() == "DESC".ToLower()) ? 1 : 0);
					}
				}
				int num = 0;
				for (int l = 0; l < count2; l++)
				{
					if (out_query.DSQuery.DspQuery.OrderBy[l] == null)
					{
						num++;
					}
				}
				if (count2 == num)
				{
					out_query.DSQuery.DspQuery.OrderBy = null;
				}
				else if (num > 0)
				{
					OrderField[] array2 = (OrderField[])(object)new OrderField[count2 - num];
					int num2 = 0;
					for (int m = 0; m < count2; m++)
					{
						if (out_query.DSQuery.DspQuery.OrderBy[m] != null)
						{
							array2[num2] = out_query.DSQuery.DspQuery.OrderBy[m];
							num2++;
						}
					}
					out_query.DSQuery.DspQuery.OrderBy = array2;
				}
			}
			XmlNode xmlNode4 = xmlNode.SelectSingleNode("dsp:ServerParameterInfo", in_nsmanager);
			if (xmlNode4 != null)
			{
				out_query.DSQuery.DspQuery.Fields = null;
				out_query.DSQuery.DspQuery.ServerParameterInfo = new ServerParameterInfo();
			}
			XmlNodeList xmlNodeList3 = xmlNode.SelectNodes("dsp:ServerParameters/dsp:ServerParameter", in_nsmanager);
			if (xmlNodeList3 != null && xmlNodeList3.Count > 0)
			{
				int count3 = xmlNodeList3.Count;
				out_query.DSQuery.DspQuery.ServerParameters = (ServerParameter[])(object)new ServerParameter[count3];
				for (int n = 0; n < xmlNodeList3.Count; n++)
				{
					string text10 = ((xmlNodeList3[n].Attributes["Name"] != null) ? xmlNodeList3[n].Attributes["Name"].Value : "");
					string value = xmlNodeList3[n].Value;
					if (text10.Length != 0)
					{
						out_query.DSQuery.DspQuery.ServerParameters[n] = new ServerParameter();
						out_query.DSQuery.DspQuery.ServerParameters[n].Name = text10;
						out_query.DSQuery.DspQuery.ServerParameters[n].Value = ((value == null) ? "" : value);
					}
				}
			}
		}
		else
		{
			if ((xmlElement3 = xmlElement["ptQuery", "http://schemas.microsoft.com/sharepoint/dsp"]) == null)
			{
				throw new Exception(WebPartPageResource.GetString("NoPTQueryOrDSQueryTagFoundBelowQueryRequestTagError"));
			}
			out_query.PTQuery = new PTQuery();
			if (!xmlElement3.HasChildNodes)
			{
				throw new Exception(WebPartPageResource.GetString("PTQueryTagHasNoChildrenError"));
			}
			out_query.PTQuery = new PTQuery();
			out_query.PTQuery.Any = new XmlNode[xmlElement3.ChildNodes.Count];
			for (int num3 = 0; num3 < xmlElement3.ChildNodes.Count; num3++)
			{
				out_query.PTQuery.Any[num3] = xmlElement3.ChildNodes[num3];
			}
		}
		return true;
	}

	private static bool GetAssemblyInfoForAdapter(string in_adapter, out string out_assemblyName, out string out_className)
	{
		out_assemblyName = "";
		out_className = "";
		switch (in_adapter)
		{
		case "XMLURLDataAdapter":
		case "CGIXMLDataAdapter":
			out_assemblyName = "Microsoft.SharePoint.Dsp.XmlUrl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			out_className = "Microsoft.SharePoint.Dsp.XmlUrl.XMLUrlDataAdapter";
			return true;
		case "OLEDBDataAdapter":
			out_assemblyName = "Microsoft.SharePoint.Dsp.OleDb, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			out_className = "Microsoft.SharePoint.Dsp.OleDb.OleDbAdapter";
			return true;
		case "STSDataAdapter":
			out_assemblyName = "Microsoft.SharePoint.Dsp.Sts, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			out_className = "Microsoft.SharePoint.Dsp.Sts.StsAdapter";
			return true;
		case "SoapDataAdapter":
			out_assemblyName = "Microsoft.SharePoint.Dsp.SoapPT, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			out_className = "Microsoft.SharePoint.Dsp.SoapPT.SoapPTAdapter";
			return true;
		default:
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void EnsureInterfaces()
	{
		try
		{
			if (_dataQueryString != null && _dataQueryString != string.Empty && ((_xsl != null && _xsl != string.Empty) || (_xslLink != null && _xslLink != string.Empty)))
			{
				RegisterInterface("DVWPRowProviderInterface", "IRowProvider", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("DataViewWebPartRowDataProviderGroupLabel"), WebPartPageResource.GetString("DataViewWebPartRowDataProviderGroupDescription"), allowCrossPageConnection: true);
				if (IsMyQueryTypeDspq() || CheckIfViewDVTBased())
				{
					RegisterInterface("DVWPFilterConsumerInterface", "IFilterConsumer", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("DataViewWebPartFilterConsumerGroupLabel"), WebPartPageResource.GetString("DataViewWebPartFilterConsumerGroupDescription"), allowCrossPageConnection: true);
				}
				if (ParameterBindings != null && ParameterBindings != string.Empty)
				{
					RegisterInterface("DVWPParamsInConsumerInterface", "IParametersInConsumer", -1, ConnectionRunAt.Server, this, string.Empty, WebPartPageResource.GetString("DataViewWebPartParamsInConsumerGroupLabel"), WebPartPageResource.GetString("DataViewWebPartParamsInConsumerGroupDescription"), allowCrossPageConnection: true);
				}
			}
		}
		catch (SecurityException)
		{
			ThrowDataViewError(new Exception(WebPartPageResource.GetString("DataViewWebPartConnectionsDeniedBecauseOfCAS")));
		}
	}

	private bool CheckIfViewDVTBased()
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("xsl:template[@match='/']/xsl:call-template", xmlNamespaceManager);
			if (xmlNode == null || xmlNode.Attributes["name"] == null)
			{
				return false;
			}
			string value = xmlNode.Attributes["name"].Value;
			if (value.Length == 0)
			{
				return false;
			}
			return value.StartsWith("dvt");
		}
		catch (Exception)
		{
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool GetRequiresData()
	{
		if ((_rowProviderConnectedCount > 0 && !_viewClicked && _partContent == null) || (_filterConsumerConnectedCount > 0 && !_receivedFilterValue) || (_paramsInConsumerConnectedCount > 0 && !_receivedParamsInValue))
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetData()
	{
		if ((_filterConsumerConnectedCount <= 0 || _receivedFilterValue) && (_paramsInConsumerConnectedCount <= 0 || _receivedParamsInValue))
		{
			DoPreRender();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		if (runAt != CanRunAt())
		{
			throw new Exception();
		}
		switch (interfaceName)
		{
		case "DVWPRowProviderInterface":
			_rowProviderConnectedCount++;
			_rowProviderRowReadySent = false;
			break;
		case "DVWPFilterConsumerInterface":
			_filterConsumerConnectedCount++;
			_receivedFilterValue = false;
			break;
		case "DVWPParamsInConsumerInterface":
			_paramsInConsumerConnectedCount++;
			_receivedParamsInValue = false;
			break;
		default:
			throw new Exception();
		}
		if (FireInitialRow && connectedPart == null && interfaceName == "DVWPRowProviderInterface")
		{
			FireInitialRow = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationInit()
	{
		if (_rowProviderConnectedCount > 0)
		{
			if (this.RowProviderInit == null)
			{
				throw new Exception();
			}
			if (GetFieldNamesAndXPathsFromDataFields())
			{
				string[] array = new string[_fieldNameXPaths.Count];
				string[] array2 = new string[_fieldNameXPaths.Count];
				int num = 0;
				IDictionaryEnumerator enumerator = _fieldNameXPaths.GetEnumerator();
				while (enumerator.MoveNext())
				{
					array[num] = (string)enumerator.Value;
					array2[num] = (string)enumerator.Key;
					num++;
				}
				RowProviderInitEventArgs e = new RowProviderInitEventArgs();
				e.FieldList = array;
				e.FieldDisplayList = array2;
				this.RowProviderInit(this, e);
			}
		}
		if (_filterConsumerConnectedCount > 0)
		{
			if (this.FilterConsumerInit == null)
			{
				throw new Exception();
			}
			if (GetFieldNamesAndXPathsFromDataFields())
			{
				string[] array3 = new string[_fieldNameXPaths.Count];
				string[] array4 = new string[_fieldNameXPaths.Count];
				int num2 = 0;
				IDictionaryEnumerator enumerator2 = _fieldNameXPaths.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					array3[num2] = (string)enumerator2.Value;
					array4[num2] = (string)enumerator2.Key;
					num2++;
				}
				FilterConsumerInitEventArgs e2 = new FilterConsumerInitEventArgs();
				e2.FieldList = array3;
				e2.FieldDisplayList = array4;
				this.FilterConsumerInit(this, e2);
			}
		}
		if (_paramsInConsumerConnectedCount <= 0)
		{
			return;
		}
		if (this.ParametersInConsumerInit != null)
		{
			ArrayList paramBindingsForP2PDesignTime = GetParamBindingsForP2PDesignTime();
			if (paramBindingsForP2PDesignTime.Count > 0)
			{
				ParametersInConsumerInitEventArgs e3 = new ParametersInConsumerInitEventArgs();
				e3.ParameterInProperties = new ParameterInProperty[paramBindingsForP2PDesignTime.Count];
				for (int i = 0; i < paramBindingsForP2PDesignTime.Count; i++)
				{
					string text = (string)paramBindingsForP2PDesignTime[i];
					e3.ParameterInProperties[i] = new ParameterInProperty();
					e3.ParameterInProperties[i].ParameterName = text;
					e3.ParameterInProperties[i].ParameterDisplayName = text;
					e3.ParameterInProperties[i].Required = false;
				}
				this.ParametersInConsumerInit(this, e3);
			}
			return;
		}
		throw new Exception();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationMain()
	{
		if ((_filterConsumerConnectedCount > 0 && !_receivedFilterValue && !_viewClicked) || (_paramsInConsumerConnectedCount > 0 && !_receivedParamsInValue && !_viewClicked) || (_partContent == null && _rowProviderConnectedCount > 0 && !_viewClicked) || this.RowReady == null || _rowProviderRowReadySent)
		{
			return;
		}
		if (!_viewClicked && ViewState["PreviousNameValuesFromClick"] != null)
		{
			string text = (string)ViewState["PreviousNameValuesFromClick"];
			if (text.Length > 0)
			{
				_nameValuesFromClick.Clear();
				RecordNameValuesFromClick(text);
			}
		}
		if (_nameValuesFromClick.Count == 0)
		{
			RowReadyEventArgs e = new RowReadyEventArgs();
			e.Rows = null;
			e.SelectionStatus = "None";
			this.RowReady(this, e);
			_rowProviderRowReadySent = true;
		}
		else if (GetFieldNamesAndXPathsFromDataFields())
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			IDictionaryEnumerator enumerator = _fieldNameXPaths.GetEnumerator();
			while (enumerator.MoveNext())
			{
				dataTable.Columns.Add(new DataColumn((string)enumerator.Value, typeof(string)));
			}
			DataRow dataRow = dataTable.NewRow();
			DataRow[] array = new DataRow[1] { dataRow };
			enumerator.Reset();
			int num = 0;
			while (enumerator.MoveNext())
			{
				array[0][num] = _nameValuesFromClick[enumerator.Value];
				num++;
			}
			RowReadyEventArgs e2 = new RowReadyEventArgs();
			e2.Rows = array;
			e2.SelectionStatus = "Standard";
			this.RowReady(this, e2);
			_rowProviderRowReadySent = true;
		}
	}

	private bool GetFieldNamesAndXPathsFromDataFields()
	{
		if (_fieldNameXPaths.Count > 0)
		{
			return true;
		}
		string[] array = DataFields.Trim().Split(';');
		if (array.Length > 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length == 2 && array2[0].Length != 0 && array2[1].Length != 0)
				{
					array2[1] = array2[1].Replace("%3B", ";");
					array2[1] = array2[1].Replace("%2C", ",");
					_fieldNameXPaths[array2[1]] = array2[0];
				}
			}
		}
		return _fieldNameXPaths.Count > 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override InitEventArgs GetInitEventArgs(string interfaceName)
	{
		switch (interfaceName)
		{
		case "DVWPRowProviderInterface":
		{
			RowProviderInitEventArgs e3 = new RowProviderInitEventArgs();
			if (GetFieldNamesAndXPathsFromDataFields())
			{
				string[] array3 = new string[_fieldNameXPaths.Count];
				string[] array4 = new string[_fieldNameXPaths.Count];
				int num2 = 0;
				IDictionaryEnumerator enumerator2 = _fieldNameXPaths.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					array3[num2] = (string)enumerator2.Value;
					array4[num2] = (string)enumerator2.Key;
					num2++;
				}
				e3.FieldList = array3;
				e3.FieldDisplayList = array4;
			}
			return e3;
		}
		case "DVWPFilterConsumerInterface":
		{
			FilterConsumerInitEventArgs e2 = new FilterConsumerInitEventArgs();
			if (GetFieldNamesAndXPathsFromDataFields())
			{
				string[] array = new string[_fieldNameXPaths.Count];
				string[] array2 = new string[_fieldNameXPaths.Count];
				int num = 0;
				IDictionaryEnumerator enumerator = _fieldNameXPaths.GetEnumerator();
				while (enumerator.MoveNext())
				{
					array[num] = (string)enumerator.Value;
					array2[num] = (string)enumerator.Key;
					num++;
				}
				e2.FieldList = array;
				e2.FieldDisplayList = array2;
			}
			return e2;
		}
		case "DVWPParamsInConsumerInterface":
		{
			ArrayList paramBindingsForP2PDesignTime = GetParamBindingsForP2PDesignTime();
			ParametersInConsumerInitEventArgs e = new ParametersInConsumerInitEventArgs();
			if (paramBindingsForP2PDesignTime.Count > 0)
			{
				e.ParameterInProperties = new ParameterInProperty[paramBindingsForP2PDesignTime.Count];
				for (int i = 0; i < paramBindingsForP2PDesignTime.Count; i++)
				{
					string text = (string)paramBindingsForP2PDesignTime[i];
					e.ParameterInProperties[i] = new ParameterInProperty();
					e.ParameterInProperties[i].ParameterName = text;
					e.ParameterInProperties[i].ParameterDisplayName = text;
					e.ParameterInProperties[i].Required = false;
				}
			}
			return e;
		}
		default:
			return null;
		}
	}

	private ArrayList GetParamBindingsForP2PDesignTime()
	{
		if (ParameterBindings == null || ParameterBindings.Length == 0)
		{
			return null;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ParameterBindings));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		ArrayList arrayList = new ArrayList();
		try
		{
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.LocalName == "ParameterBinding" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/office/fpddw")
				{
					string text = null;
					string text2 = null;
					if (xmlTextReader.MoveToAttribute("Name"))
					{
						text = xmlTextReader.Value;
					}
					if (xmlTextReader.MoveToAttribute("Location"))
					{
						text2 = xmlTextReader.Value;
					}
					if (text != null && text.Length > 0 && !text.StartsWith("dvt_") && (text2 == null || text2.IndexOf("CAMLVariable") == -1))
					{
						arrayList.Add(text);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return arrayList;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs)
	{
		string[] array = null;
		if (setFilterEventArgs == null || setFilterEventArgs.FilterExpression == null)
		{
			throw new Exception(WebPartPageResource.GetString("InvalidFilterStringFormatError"));
		}
		array = setFilterEventArgs.FilterExpression.Split('&');
		if (array.Length != 2)
		{
			throw new Exception(WebPartPageResource.GetString("InvalidFilterStringFormatError"));
		}
		string[] array2 = null;
		string[] array3 = null;
		array2 = array[0].Split('=');
		array3 = array[1].Split('=');
		if (array2.Length != 2 || array3.Length != 2)
		{
			throw new Exception(WebPartPageResource.GetString("InvalidFilterStringFormatError"));
		}
		if (array3[1].Length == 0)
		{
			_fieldNameForFiltering = HttpContext.Current.Server.UrlDecode(array2[1]);
			_fieldValueForFiltering = string.Empty;
		}
		else
		{
			_fieldNameForFiltering = HttpContext.Current.Server.UrlDecode(array2[1]);
			_fieldValueForFiltering = HttpContext.Current.Server.UrlDecode(array3[1]);
		}
		_receivedFilterValue = true;
		ViewState["PreviousNameValuesFromClick"] = null;
		ViewState["PreviousConnectionNameFromClick"] = null;
		ApplyNewFilterFromConnection();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void ClearFilter(object sender, EventArgs e)
	{
		_fieldNameForFiltering = string.Empty;
		_fieldValueForFiltering = string.Empty;
		_receivedFilterValue = true;
		ViewState["PreviousConnectionNameFromClick"] = null;
		ViewState["PreviousNameValuesFromClick"] = null;
		ApplyNewFilterFromConnection();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void NoFilter(object sender, EventArgs e)
	{
		_receivedFilterValue = true;
		ApplyNewFilterFromConnection();
	}

	private void ApplyNewFilterFromConnection()
	{
		if (IsMyQueryTypeDspq())
		{
			if (_fieldNameForFiltering != null && _fieldNameForFiltering.Length > 0)
			{
				string text = _fieldNameForFiltering;
				if (text[0] == '@')
				{
					text = text.Substring(1);
				}
				AddNewDspqFilterClause(text, _fieldValueForFiltering);
			}
		}
		else if (_fieldNameForFiltering != null && _fieldNameForFiltering.Length > 0)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("xsl:template[@match='/']/xsl:call-template", xmlNamespaceManager);
			if (xmlNode == null || xmlNode.Attributes["name"] == null)
			{
				throw new Exception();
			}
			string value = xmlNode.Attributes["name"].Value;
			if (value.Length == 0)
			{
				throw new Exception();
			}
			string format = "xsl:template[@name='{0}']/xsl:variable[@name='Rows']";
			format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { value });
			XmlNode xmlNode2 = documentElement.SelectSingleNode(format, xmlNamespaceManager);
			if (xmlNode2 == null || xmlNode2.Attributes["select"] == null)
			{
				throw new Exception();
			}
			string value2 = xmlNode2.Attributes["select"].Value;
			if (value2.Length == 0)
			{
				throw new Exception();
			}
			string format2 = "[normalize-space({0}) = '{1}']";
			string fieldNameForFiltering = _fieldNameForFiltering;
			if (fieldNameForFiltering.Length == 0)
			{
				throw new Exception();
			}
			string text2 = _fieldValueForFiltering;
			if (text2.IndexOf('\'') != -1)
			{
				format2 = "[normalize-space({0}) = {1}]";
				text2 = text2.Replace("'", "&#8242;");
				text2 = string.Format(CultureInfo.InvariantCulture, "translate('{0}', '{1}', ${2})", new object[3] { text2, "&#8242;", "dvt_apos" });
			}
			format2 = string.Format(CultureInfo.InvariantCulture, format2, new object[2] { fieldNameForFiltering, text2 });
			value2 += format2;
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("select");
			xmlAttribute.Value = value2;
			xmlNode2.Attributes.SetNamedItem(xmlAttribute);
			_cachedXSL = xmlDocument.OuterXml;
			_bypassXSLCache = true;
		}
		ParameterValues.Set("dvt_firstrow", "1");
		ParameterValues.Collection.Remove("dvt_nextpagedata");
		ParameterValues.Collection.Remove("StartPosition");
		ParameterValues.Collection.Remove("dvt_filterfield");
		ParameterValues.Collection.Remove("dvt_filterval");
	}

	private bool IsMyQueryTypeDspq()
	{
		try
		{
			XmlDocument dataQueryXml = DataQueryXml;
			XmlNamespaceManager dataQueryNSMgr = DataQueryNSMgr;
			XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/soap:Body/dsp:queryRequest/dsp:dsQuery", dataQueryNSMgr);
			if (xmlNode != null)
			{
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private DataSourceType GetDataSourceType()
	{
		XmlDocument dataQueryXml = DataQueryXml;
		XmlNamespaceManager dataQueryNSMgr = DataQueryNSMgr;
		XmlNode xmlNode = dataQueryXml.SelectSingleNode("/udc:ConnectionInfo/udcs:Location", dataQueryNSMgr);
		if (xmlNode == null || xmlNode.InnerText == null || xmlNode.InnerText.Length == 0)
		{
			return DataSourceType.eDSTUnknown;
		}
		switch (xmlNode.InnerText)
		{
		case "STSDataAdapter":
			return DataSourceType.eDSTSTSAdapter;
		case "XMLURLDataAdapter":
		case "CGIXMLDataAdapter":
			return DataSourceType.eDSTXMLURLAdapter;
		case "OLEDBDataAdapter":
			return DataSourceType.eDSTOLEDBAdapter;
		case "SoapDataAdapter":
			return DataSourceType.eDSTSOAPAdapter;
		default:
			return DataSourceType.eDSTUnknown;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void NoParametersIn(object sender, EventArgs e)
	{
		_receivedParamsInValue = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void ParametersInReady(object sender, ParametersInReadyEventArgs parametersInReadyEventArgs)
	{
		ArrayList paramBindingsForP2PDesignTime = GetParamBindingsForP2PDesignTime();
		if (parametersInReadyEventArgs != null && parametersInReadyEventArgs.ParameterValues != null && parametersInReadyEventArgs.ParameterValues.Length == paramBindingsForP2PDesignTime.Count)
		{
			for (int i = 0; i < parametersInReadyEventArgs.ParameterValues.Length; i++)
			{
				if (parametersInReadyEventArgs.ParameterValues[i] != null && parametersInReadyEventArgs.ParameterValues[i].Length > 0)
				{
					ParameterValues.Set((string)paramBindingsForP2PDesignTime[i], parametersInReadyEventArgs.ParameterValues[i]);
				}
			}
			_receivedParamsInValue = true;
			return;
		}
		throw new Exception(WebPartPageResource.GetString("UnexpectedArgsInParametersInReadyError"));
	}

	internal static string RenderSsoNeedsCredentialsUI(string getCredsUrl)
	{
		return string.Format(CultureInfo.InvariantCulture, "<table><tr><td><a onclick=\"GoToLink(this);return false;\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(getCredsUrl) + "\">{0}</a></td></tr></table>", new object[1] { WebPartPageResource.GetString("ClickToAuthenticate") });
	}

	internal static string RenderHybridSsoNeedsCredentialsUI(string getCredsUrl)
	{
		return string.Format(CultureInfo.InvariantCulture, "<table><tr><td><a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(getCredsUrl) + "\">{0}</a></td></tr></table>", new object[1] { WebPartPageResource.GetString("HybridClickToAuthenticate") });
	}

	private void RemoveUnneededProviderConnections(string connectionIds)
	{
		string[] array = connectionIds.Split('#');
		if (array.Length == 0)
		{
			return;
		}
		string[] array2 = base.Connections.Split(';');
		string text = "";
		for (int i = 0; i < array2.Length; i++)
		{
			try
			{
				string[] array3 = array2[i].Split(',');
				Guid guid = new Guid(array3[0]);
				bool flag = false;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].Length > 0 && guid.Equals(new Guid(array[j])))
					{
						flag = true;
						break;
					}
				}
				if (flag || !(guid != base.ConnectionID))
				{
					if (text.Length > 0)
					{
						text += ";";
					}
					text += array2[i];
				}
			}
			catch (Exception)
			{
			}
		}
		base.Connections = text;
	}
}

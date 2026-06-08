using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowUtil;
using Microsoft.Web.Design.Server;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DataFormWebPartDesigner))]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/DataView")]
public class DataFormWebPart : BaseXsltDataWebPart, IDesignTimeHtmlProvider, IPostBackEventHandler, IWebPartRow, ICallbackEventHandler, IConnectionData, IListWebPart
{
	private class DataBindingInfo
	{
		private string _propertyName;

		private string _eventName;

		private string _keyField;

		private string _keyValue;

		private string _dataField;

		private object _origValue;

		private object _newValue;

		private bool _hasNewValue;

		private OpType _opType;

		public string PropertyName => _propertyName;

		public string EventName => _eventName;

		public string KeyField => _keyField;

		public string KeyValue => _keyValue;

		public string DataField => _dataField;

		public object OrigValue
		{
			get
			{
				return _origValue;
			}
			set
			{
				_origValue = value;
			}
		}

		public object NewValue
		{
			get
			{
				return _newValue;
			}
			set
			{
				_newValue = value;
			}
		}

		public bool HasNewValue
		{
			get
			{
				return _hasNewValue;
			}
			set
			{
				_hasNewValue = value;
			}
		}

		public OpType Op => _opType;

		public DataBindingInfo(string op, string propertyName, string eventName, string keyField, string keyValue, string dataField)
		{
			_propertyName = propertyName;
			_eventName = eventName;
			_keyField = keyField;
			_keyValue = keyValue;
			_dataField = dataField;
			switch (op)
			{
			case "u":
				_opType = OpType._opUpdate;
				break;
			case "i":
				_opType = OpType._opInsert;
				break;
			case "d":
				_opType = OpType._opDelete;
				break;
			}
		}
	}

	[Serializable]
	private class HierarchicalIntermediateFormAction
	{
		private OpType _opType;

		private OrderedDictionary _keysValues;

		public OpType Op => _opType;

		public OrderedDictionary KeysValues => _keysValues;

		public HierarchicalIntermediateFormAction(OpType op, OrderedDictionary keysValues)
		{
			_opType = op;
			_keysValues = keysValues;
		}
	}

	[Serializable]
	internal class FlatIntermediateFormAction
	{
		private OpType _opType;

		private OrderedDictionary _keys;

		private OrderedDictionary _newValues;

		private OrderedDictionary _oldValues;

		public OpType Op => _opType;

		public OrderedDictionary Keys => _keys;

		public OrderedDictionary NewValues => _newValues;

		public OrderedDictionary OldValues => _oldValues;

		public FlatIntermediateFormAction(OpType op, OrderedDictionary keys, OrderedDictionary newValues, OrderedDictionary oldValues)
		{
			_opType = op;
			_keys = keys;
			_newValues = newValues;
			_oldValues = oldValues;
		}
	}

	internal enum OpType
	{
		_opUpdate,
		_opInsert,
		_opDelete
	}

	internal class PostbackTarget : Control, IPostBackEventHandler
	{
		private UpdateProgress _updateProgress;

		internal UpdateProgress UpdateProgress
		{
			get
			{
				return _updateProgress;
			}
			set
			{
				_updateProgress = value;
			}
		}

		public void RaisePostBackEvent(string eventArgument)
		{
			Control control = this;
			while (control != null && !(control is DataFormWebPart))
			{
				control = control.Parent;
			}
			if (control != null && control is DataFormWebPart)
			{
				((DataFormWebPart)control).RaisePostBackEvent(eventArgument);
			}
		}

		protected override void Render(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
			writer.AddAttribute(HtmlTextWriterAttribute.Value, (UpdateProgress == null) ? "" : UpdateProgress.ClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}
	}

	internal const string FilterConsumerInterfaceId = "DFWP Filter Consumer ID";

	internal const string RowProviderInterfaceId = "DFWP Row Provider ID";

	internal const string ParamsInConsumerInterfaceId = "DFWP Parameter Consumer ID";

	internal const string ErrorMessageCssClass = "ms-vb";

	internal const string DVTSORTFIELD = "dvt_sortfield";

	internal const string DVT_SORTDIR = "dvt_sortdir";

	internal const string DVT_SORTQUERYSTRING = "dvt_sortquerystring";

	internal const string ROOTFOLDER = "RootFolder";

	internal const string FOLDERCTID = "FolderCTID";

	internal const string PAGEVIEW = "PageView";

	internal const string SHOWWEBPART = "ShowWebPart";

	internal const string SHOWINGRID = "ShowInGrid";

	internal const string MEMBERSHIPGRROUPID = "MembershipGroupId";

	private const string ParamValuesLookupString = "ParamValues";

	private const string NoFilterFieldString = "NoFilterField";

	private const string FilterOperationsLookupString = "FilterOperations";

	private const string ConnectionDictionaryString = "CoonnectionDictionary";

	private const string IntermediateFormActionsString = "IntermediateFormActions";

	private const string OriginalValuesString = "OriginalValues";

	private const string LastRefreshTimeString = "LastRefreshTime";

	private const string NewHierarchicalInsertContextToken = "[new]";

	private const string FlatDataRowXPath = "/dsQueryResponse/*/Row";

	private const int DayInSeconds = 86400;

	private const string FormParamString = "_form_";

	private const string OpStringUpdate = "u";

	private const string OpStringInsert = "i";

	private const string OpStringDelete = "d";

	internal const string ORIGINALDATETIMESUFFIC = "#original";

	private Guid _listId = Guid.Empty;

	private int _viewid;

	private PAGETYPE _pagetype = PAGETYPE.PAGE_NORMALVIEW;

	private CloneableHashTable _hashTable = new CloneableHashTable();

	private NameValueCollection toolbarTrimmedRibbonIds;

	internal SPView view;

	private static readonly object EventDataBound = new object();

	internal static readonly char FieldNameSeparator = '.';

	private static Regex _runatCheck;

	internal string _partContent;

	internal ListViewRenderer _listView;

	private static string[] VariantTypeToFieldType = new string[12]
	{
		SPFieldType.Text.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.Number.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.DateTime.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.Text.ToString(),
		SPFieldType.Error.ToString(),
		SPFieldType.Boolean.ToString()
	};

	protected string[] _assemblyReferences = new string[2] { "<%@ Register TagPrefix=\"SharePoint\" Namespace=\"Microsoft.Sharepoint.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>", "<%@ Register TagPrefix=\"GroupBoard\" Namespace=\"Microsoft.SharePoint.Applications.GroupBoard.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>" };

	internal static bool XSL_DEBUGGING_ENABLED;

	protected string _xsl;

	private string _xslLink;

	private string _adhocFilterName;

	internal string _cachedXSL;

	internal string _paramBindings = string.Empty;

	internal string _noDefaultStyle = string.Empty;

	internal ParameterNameValueHashtable _postbackParams;

	private string _dscText;

	private string _datafields;

	private bool _cacheXslStorage = true;

	private bool _cacheDataSource;

	internal byte[] _customizedXsl;

	private int _cacheXslTimeOut;

	private DateTime _xslLinkTime;

	private byte _xslFileLevel;

	private bool _xslFileHashUptodate;

	private string _webPartHashKey;

	private bool _useSQLDataSourcePaging = true;

	private int _pageSize = -1;

	private string _dataSourceID = string.Empty;

	internal IDataSource _dataSource;

	private string _dataSourcesString = string.Empty;

	private DataSourceCollection _dataSources;

	private bool _requiresDataBinding = true;

	private bool _connected;

	private string _sampleData;

	private bool _showWithSampleData;

	private string _viewContentTypeId;

	internal XPathNavigator _dataNavigator;

	private bool _asyncRefresh;

	private bool _manualRefresh;

	private bool _autoRefresh;

	private int _autoRefreshInterval = 60;

	private bool _editMode;

	protected Hashtable _nameValuesFromClick = new Hashtable();

	protected Hashtable _fieldNameXPaths = new Hashtable();

	protected DataTable _rowData;

	protected int _rowProviderConnectedCount;

	protected bool _fireInitialRow = true;

	private PropertyDescriptorCollection _rowSchema;

	protected Collection<IWebPartParameters> _connectedFilterProviders = new Collection<IWebPartParameters>();

	protected Collection<IDictionary> _receivedFilterData = new Collection<IDictionary>();

	private PropertyDescriptorCollection _filterSchema;

	protected Collection<IWebPartParameters> _connectedParametersProviders = new Collection<IWebPartParameters>();

	protected Collection<IDictionary> _receivedParametersData = new Collection<IDictionary>();

	private PropertyDescriptorCollection _parametersSchema;

	protected bool _viewClicked;

	protected bool _deferredXSLTBecauseOfConnections;

	protected bool _onLoadFired;

	protected bool _deferParamBinding;

	private bool _rowNotReady;

	private bool _dataSourceFromControl;

	protected bool _bypassXSLCache;

	private bool _forAJAXDropDown;

	private OrderedDictionary _dataBindingsById;

	private OrderedDictionary _dataBindingsByKey;

	private OrderedDictionary _changedKeys;

	private List<DataBindingInfo> _insertBindings;

	private Dictionary<string, SPContext> _formContexts;

	private bool _insertFieldChanged;

	private XmlNamespaceManager _namespaceManager;

	private bool? _validatorsAreValid;

	private ValidatorCollection _validators;

	private bool formUrlInitialized;

	internal SPList _splist;

	private string _listUrl;

	private string _listDisplayName;

	private Dictionary<string, FilterOperation> savedFilterOperations;

	private ParameterCollection _sqlSelectParameters;

	private string _schemaXml = string.Empty;

	private string _xmlDefinitionLink = string.Empty;

	internal bool xmlDefinitionUpdated;

	internal XmlNode _viewXml;

	public static readonly string EXCLUDESUFFIX = ".no";

	private bool canHaveServerControls;

	private PostbackTarget _postBackTarget;

	internal bool _asyncDataFetch;

	internal bool _asyncDelayed;

	internal string dfwpWPQual;

	private string dfwpWPDiv;

	private string sCallBackFunctionInvocation;

	private SPContext _itemContext;

	private bool showToolbarWithRibbon;

	private string toolbar;

	private bool calledForceDataBind;

	private bool deferXsltTransform = true;

	internal static ReaderWriterLock fileHashLock = new ReaderWriterLock();

	private Exception webPartException;

	private ArgumentClassWrapper m_arc;

	internal static string s_EmptyStyleSheet = "<xsl:stylesheet xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" version=\"1.0\"/>";

	internal static string s_EmptyStyleSheetHashKey = "1";

	internal static Guid BaseGuid = new Guid("0806B39C-31BA-11DC-BB0E-B8E555D89593");

	internal static Dictionary<string, BaseXsltInfo> _baseXsltInfo = new Dictionary<string, BaseXsltInfo>();

	internal static object g_Lock = new object();

	internal static readonly Action<XmlWriterSettings, bool> doNotEscapeUriAttributesSetter = GetDoNotEscapeAttributesSetter();

	private XmlDocument emptyXmlDoc;

	protected Guid webId = Guid.Empty;

	internal SPWeb curWeb;

	internal DataFormDdwRuntime _runtime;

	internal static readonly string DVT_FIRSTROW = "dvt_firstrow";

	internal static readonly string DVT_NEXTPAGEDATA = "dvt_nextpagedata";

	internal static readonly string DVT_PREVPAGEDATA = "dvt_prevpagedata";

	internal static readonly string DVT_STARTPOSITION = "dvt_startposition";

	internal static readonly string DVT_FILTERLINK = "FilterLink";

	internal static readonly string DVT_ROWCOUNT = "dvt_RowCount";

	internal static readonly string AGGREGATEPREFIX = "__Aggr#";

	internal static readonly string COUNTPREFIX = "__Count#";

	internal static readonly string NEWGROUPPREFIX = "__AggrNewID#";

	internal static readonly string GROUPCOLPREFIX = "__GroupCol#";

	internal static readonly string STARTPARAMBINDINGS = "<ParameterBindings>";

	internal static readonly string ENDPARAMBINDINGS = "</ParameterBindings>";

	private bool _bParameterBindingResolved;

	internal Parameter pageParam;

	internal Parameter prevPageParam;

	internal Parameter rowCountParam;

	internal string _rootFolder;

	private static Guid s_guidUseSPResourcePath = new Guid("{157fd504-0037-4801-a752-c4911ffd83c1}");

	private static Guid s_guidUseRightFieldRenderer = new Guid("{07524F75-4F6A-4C52-B11B-5AD0B06CD3B2}");

	private static Guid s_guidReturnIfNewField = new Guid("{82CD0591-CB1E-4A97-8BC6-75E2AD605D14}");

	internal static Guid s_guidSendOriginalValueKillSwitch = new Guid("{8C22AEAE-E33E-4411-A0FF-B669DC2E8E04}");

	private static Guid s_guidSendModfiiedOriginalKillSwitch = new Guid("{B28D1976-5963-45D5-BBB8-9904DA6D7592}");

	private static Guid s_guidRenderUrlEncodedKillSwitch = new Guid("{169C6155-22D7-48A5-9368-977E0B0B9A69}");

	protected string eventArgument;

	internal static readonly string RequiredWherePrefix = "<where>";

	internal static readonly string RequiredWhereSuffix = "</where>";

	private static readonly string wzDoCallBackFiltersXSL = "\r\n            <xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\"\r\n                            xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\"\r\n                            xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" >\r\n                <xsl:output method=\"html\" indent=\"no\"/>\r\n                <xsl:param name=\"dvt_apos\">'</xsl:param>\r\n                <xsl:param name=\"fieldtype\">{0}</xsl:param>\r\n                <xsl:param name=\"fieldname\">{1}</xsl:param>\r\n                <xsl:param name=\"allfields\">{2}</xsl:param>\r\n                <xsl:param name=\"LCID\">{3}</xsl:param>\r\n\r\n                <xsl:template match=\"/\">\r\n                    <xsl:variable name=\"Rows\" select=\"{4}\"/>\r\n                    <xsl:variable name=\"sorttype\">\r\n                        <xsl:choose>\r\n                            <xsl:when test=\"starts-with($fieldtype,'number')\">number</xsl:when>\r\n                            <xsl:otherwise>text</xsl:otherwise>\r\n                        </xsl:choose>\r\n                    </xsl:variable>\r\n                <xsl:variable name=\"dvt_Rows\">\r\n                    <xsl:for-each select=\"$Rows\">\r\n                        <xsl:sort select=\"{5}\" order=\"ascending\" data-type=\"{{$sorttype}}\"/>\r\n                        <xsl:copy-of select=\".\" />\r\n                    </xsl:for-each>\r\n                </xsl:variable>";

	private static readonly string wzDoCallBackFiltersXSL2 = "\r\n                    <SELECT>\r\n                    <OPTION>\r\n                    <xsl:attribute name=\"href\">javascript: <xsl:value-of select=\"ddwrt:GenFireServerEvent(concat('NotUTF8;__filter={',ddwrt:ConnEncode($fieldname),'=##dvt_all##}'))\" /></xsl:attribute><xsl:value-of select='$allfields'/></OPTION>\r\n                    <xsl:choose>\r\n                        <xsl:when test=\"starts-with($fieldname, '@')\">\r\n                            <xsl:variable name=\"dvt_FieldNameNoAtSign\" select=\"substring-after($fieldname, '@')\" />\r\n                            <xsl:for-each select=\"msxsl:node-set($dvt_Rows)/*[not(@*[name()=$dvt_FieldNameNoAtSign]=preceding-sibling::*[1]/@*[name()=$dvt_FieldNameNoAtSign])]/@*[name()=$dvt_FieldNameNoAtSign]\">\r\n                                <xsl:call-template name=\"dvt_row\"/>\r\n                            </xsl:for-each>\r\n                        </xsl:when>\r\n                        <xsl:when test=\"$fieldname = '.'\">\r\n                            <xsl:for-each select=\"msxsl:node-set($dvt_Rows)/*[not(.=preceding-sibling::*[1])]\">\r\n                                <xsl:call-template name=\"dvt_row\"/>\r\n                            </xsl:for-each>\r\n                        </xsl:when>\r\n                        <xsl:otherwise>\r\n                            <xsl:for-each select=\"msxsl:node-set($dvt_Rows)/*[not(*[name()=$fieldname]=preceding-sibling::*[1]/*[name()=$fieldname])]/*[name()=$fieldname]\">\r\n                                <xsl:call-template name=\"dvt_row\"/>\r\n                            </xsl:for-each> \r\n                        </xsl:otherwise>\r\n                    </xsl:choose>\r\n                    </SELECT>\r\n                </xsl:template>\r\n                <xsl:template name=\"dvt_row\">\r\n                    <OPTION>\r\n                        <xsl:attribute name=\"href\">javascript: <xsl:value-of select=\"ddwrt:GenFireServerEvent(concat('NotUTF8;__filter={',ddwrt:ConnEncode($fieldname),'=',ddwrt:ConnEncode(string(.)),'}'))\" />\r\n                        </xsl:attribute>\r\n\r\n                        <xsl:choose>\r\n                            <xsl:when test=\"starts-with($fieldtype,'date')\">\r\n                                <xsl:value-of select=\"ddwrt:FormatDate(string(.),number($LCID),5)\"/>\r\n                            </xsl:when>\r\n                            <xsl:otherwise>\r\n                                <xsl:value-of disable-output-escaping=\"yes\" select=\".\"/>\r\n                            </xsl:otherwise>\r\n                        </xsl:choose>\r\n                    </OPTION>\r\n                </xsl:template>\r\n            </xsl:stylesheet>";

	internal HttpContext CurrentContext => Context;

	internal SPListItem ListItem
	{
		get
		{
			try
			{
				if (_dataNavigator != null && _dataNavigator is TabularListNavigator)
				{
					TabularListNavigator tabularListNavigator = _dataNavigator as TabularListNavigator;
					if (tabularListNavigator.DataIterator != null && tabularListNavigator.DataIterator.Current is SPDataSourceViewResultItem sPDataSourceViewResultItem)
					{
						return sPDataSourceViewResultItem.ResultItem as SPListItem;
					}
				}
			}
			catch
			{
			}
			return null;
		}
	}

	internal virtual Guid ViewID => base.StorageKey;

	internal override SPList SPList
	{
		get
		{
			if (_splist == null)
			{
				EnsureList();
			}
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

	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public bool EnableOriginalValue { get; set; }

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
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

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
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
	[Personalizable(PersonalizationScope.Shared)]
	public string ViewContentTypeId
	{
		get
		{
			return Utility.GetMemberString(_viewContentTypeId);
		}
		set
		{
			Utility.SetMemberString(ref _viewContentTypeId, value);
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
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

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ListUrl
	{
		get
		{
			return _listUrl;
		}
		set
		{
			_listUrl = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ListDisplayName
	{
		get
		{
			return _listDisplayName;
		}
		set
		{
			_listDisplayName = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public virtual string ListName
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
			if (!Microsoft.SharePoint.Utilities.SPUtility.TryParseGuid(value, out guid))
			{
				throw new DataFormWebPartException(WebPartPageResource.GetString("ListIdMustBeValidGuidFormat"));
			}
			_listId = guid;
			_listName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public Guid ListId
	{
		get
		{
			EnsureList();
			if (_listId == Guid.Empty && _splist != null && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
			{
				ListName = _splist.ID.ToString("B");
				if (ViewId == 0 && ViewFlags == SPViewFlags.None)
				{
					if (_splist.DefaultView != null)
					{
						ViewId = Convert.ToInt32(_splist.DefaultView.BaseViewID, CultureInfo.InvariantCulture);
					}
					ViewFlags = SPViewFlags.Html | SPViewFlags.TabularView;
				}
			}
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

	[DefaultValue(0)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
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

	[DefaultValue(SPViewFlags.Unknown)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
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

	[DefaultValue(PAGETYPE.PAGE_NORMALVIEW)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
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

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public virtual IDataSource DataSource
	{
		get
		{
			if (_dataSource == null)
			{
				ConnectToDataSourceControl();
			}
			if (_dataSourceFromControl && _dataSource is Control { Parent: null })
			{
				AddDataSourceControls();
			}
			return _dataSource;
		}
		set
		{
			if (_dataSourceFromControl)
			{
				_dataSource.DataSourceChanged -= OnDataSourceChanged;
			}
			if (_dataSource != null)
			{
				if (_dataSource is IHierarchicalDataSource && ((IHierarchicalDataSource)_dataSource).GetHierarchicalView(string.Empty) is UpdateableHierarchicalView updateableHierarchicalView)
				{
					updateableHierarchicalView.UpdateableHierarchicalViewChanged -= OnDataSourceViewChanged;
				}
				DataSourceView dataSourceView = _dataSource.GetView(string.Empty);
				if (dataSourceView != null)
				{
					dataSourceView.DataSourceViewChanged -= OnDataSourceViewChanged;
				}
			}
			_dataSourceFromControl = false;
			_connected = value != null;
			_dataSource = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared, true)]
	[RequiresDesignerPermission]
	[WebBrowsable(false)]
	public string DataSourcesString
	{
		get
		{
			if (_dataSourcesString.Length == 0 && DataSources.Count > 0)
			{
				IDesignerHost designerHost = null;
				if (Page != null && Page.Site != null)
				{
					designerHost = Page.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
				}
				StringBuilder stringBuilder = new StringBuilder();
				Dictionary<string, object> registerDirectives = new Dictionary<string, object>();
				string text = string.Empty;
				try
				{
					if (Page != null && !base.DesignMode)
					{
						text = SPAlternateUrl.GetOriginalUriFromRequest(Page.Request).ToString();
					}
				}
				catch (HttpException)
				{
				}
				foreach (Control dataSource in DataSources)
				{
					string text2 = null;
					if (designerHost != null)
					{
						text2 = ControlPersister.PersistControl(dataSource, designerHost);
					}
					else
					{
						if (base.Web == null)
						{
							throw new Exception("DataSourceString property cannot be created without IDesignerHost or Page or Web");
						}
						text2 = WebControlMarkupService.GeneratePersistenceHtml(dataSource, text, base.Web.Url);
					}
					Type type = dataSource.GetType();
					Type typeFromHandle = typeof(WebControl);
					if (type.Namespace != typeFromHandle.Namespace || type.Assembly != typeFromHandle.Assembly)
					{
						int num = text2.IndexOf('<') + 1;
						int num2 = text2.IndexOf(':', num);
						stringBuilder.Append(GenerateRegisterDirective(text2.Substring(num, num2 - num), type, registerDirectives));
					}
					int num3 = text2.IndexOf("DataFormParameter");
					if (num3 != -1)
					{
						Type typeFromHandle2 = typeof(DataFormParameter);
						int num4 = num3 - 1;
						int num5 = num4 - 1;
						while (text2[num5 - 1] != '<')
						{
							num5--;
						}
						stringBuilder.Append(GenerateRegisterDirective(text2.Substring(num5, num4 - num5), typeFromHandle2, registerDirectives));
					}
					stringBuilder.Append(text2);
				}
				_dataSourcesString = stringBuilder.ToString();
				if (base.Web != null)
				{
					EditingPageParser.VerifyControlOnSafeList(_dataSourcesString.Trim(), null, base.Web, blockServerSideIncludes: true);
				}
			}
			return _dataSourcesString;
		}
		set
		{
			if (_dataSourcesString.Length > 0 && _dataSourcesString != value)
			{
				DfwpCacheInvalidate(Storage.Shared, "DfwpDataSourcesCache", forceSharedAppCache: false);
			}
			_dataSourcesString = value;
		}
	}

	[Browsable(false)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[WebPartStorage(Storage.None)]
	public virtual DataSourceCollection DataSources
	{
		get
		{
			if (_dataSources == null)
			{
				_dataSources = new DataSourceCollection();
			}
			if (_dataSources.Count == 0 && _dataSourcesString.Length > 0 && Page != null)
			{
				DataSourceCollection dataSourceCollection = (ShouldCacheDataSource ? ((DataSourceCollection)DfwpCacheRead(Storage.Shared, "DfwpDataSourcesCache", forceSharedAppCache: false)) : null);
				if (dataSourceCollection != null)
				{
					for (int i = 0; i < dataSourceCollection.Count; i++)
					{
						if (dataSourceCollection[i] is ICloneable cloneable)
						{
							object obj = cloneable.Clone();
							if (obj is IDataSource)
							{
								_dataSources.Add((IDataSource)obj);
								continue;
							}
							_dataSources.Clear();
							dataSourceCollection = null;
							break;
						}
						_dataSources.Clear();
						dataSourceCollection = null;
						break;
					}
				}
				if (dataSourceCollection == null)
				{
					if (base.Web != null)
					{
						EditingPageParser.VerifyControlOnSafeList(_dataSourcesString.Trim(), null, base.Web, blockServerSideIncludes: true);
					}
					bool flag = false;
					if (Page.AppRelativeVirtualPath == null)
					{
						Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
					}
					string content = _dataSourcesString.Trim();
					Control control;
					using (new AllowUnsafeControlsOverride())
					{
						control = Page.ParseControl(content, ignoreParserFilter: false);
					}
					foreach (Control control2 in control.Controls)
					{
						if (control2 is IDataSource)
						{
							_dataSources.Add((IDataSource)control2);
						}
						if (!(control2 is ICloneable))
						{
							flag = true;
						}
					}
					if (ShouldCacheDataSource && !flag)
					{
						DfwpCacheWrite(Storage.Shared, "DfwpDataSourcesCache", forceSharedAppCache: false, _dataSources, CacheXslTimeOut);
					}
				}
			}
			return _dataSources;
		}
	}

	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public int PageSize
	{
		get
		{
			return _pageSize;
		}
		set
		{
			_pageSize = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public bool UseSQLDataSourcePaging
	{
		get
		{
			return _useSQLDataSourcePaging;
		}
		set
		{
			_useSQLDataSourcePaging = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public string DataSourceID
	{
		get
		{
			return _dataSourceID;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			if (value != null && value.CompareTo(_dataSourceID) != 0)
			{
				_dataSourceID = value;
				_requiresDataBinding = true;
				_connected = false;
				_partContent = string.Empty;
			}
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared, true)]
	[Resources("DataViewWebPartSampleDataLiteral", "Miscellaneous", "DataViewWebPartSampleDataDescription")]
	[WebBrowsable(true)]
	public string SampleData
	{
		get
		{
			return _sampleData;
		}
		set
		{
			_sampleData = value;
			if (!string.IsNullOrEmpty(_sampleData) && _sampleData.StartsWith("\r\n"))
			{
				_sampleData = _sampleData.Substring(2);
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public bool ShowWithSampleData
	{
		get
		{
			return _showWithSampleData;
		}
		set
		{
			_showWithSampleData = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[RequiresDesignerPermission]
	[Resources("XslLiteral", "Miscellaneous", "Xsl")]
	[WebBrowsable(false)]
	public virtual string Xsl
	{
		get
		{
			return _xsl;
		}
		set
		{
			if (_xsl != null && _xsl != value && (value == null || value.Trim() != _xsl.Trim()))
			{
				ResetXslCache();
			}
			Utility.SetMemberString(ref _xsl, value);
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared, true)]
	[WebBrowsable(false)]
	public string DataFields
	{
		get
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<data>" + Utility.GetMemberString(_datafields) + "</data>"));
			xmlTextReader.MoveToContent();
			return xmlTextReader.ReadString();
		}
		set
		{
			Utility.SetMemberString(ref _datafields, value);
		}
	}

	[Browsable(false)]
	public string FilterField => null;

	[Browsable(false)]
	public string FilterValue => null;

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartAsyncRefresh", "DataFormWebPartAJAXOptions", "DataFormWebPartAsyncRefreshDescription")]
	[WebBrowsable(true)]
	public virtual bool AsyncRefresh
	{
		get
		{
			return _asyncRefresh;
		}
		set
		{
			_asyncRefresh = value;
			if (!_asyncRefresh)
			{
				_manualRefresh = false;
			}
		}
	}

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartManualRefresh", "DataFormWebPartAJAXOptions", "DataFormWebPartManualRefreshDescription")]
	[WebBrowsable(true)]
	public virtual bool ManualRefresh
	{
		get
		{
			return _manualRefresh;
		}
		set
		{
			_manualRefresh = value;
			if (_manualRefresh)
			{
				_asyncRefresh = true;
			}
		}
	}

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartAutoRefresh", "DataFormWebPartAJAXOptions", "DataFormWebPartAutoRefreshDescription")]
	[WebBrowsable(true)]
	public virtual bool AutoRefresh
	{
		get
		{
			if (_autoRefresh)
			{
				if (!(SPWebService.ContentService == null))
				{
					return SPWebService.ContentService.DFWPAutoRefreshEnabled;
				}
				return true;
			}
			return false;
		}
		set
		{
			_autoRefresh = value;
			if (_autoRefresh)
			{
				_asyncRefresh = true;
			}
		}
	}

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartAutoRefreshInterval", "DataFormWebPartAJAXOptions", "DataFormWebPartAutoRefreshIntervalDescription")]
	[WebBrowsable(true)]
	public virtual int AutoRefreshInterval
	{
		get
		{
			return _autoRefreshInterval;
		}
		set
		{
			if (value >= 15)
			{
				_autoRefreshInterval = value;
				return;
			}
			throw new NotSupportedException();
		}
	}

	internal bool EditMode
	{
		get
		{
			return _editMode;
		}
		set
		{
			_editMode = value;
		}
	}

	public override bool IsPrivilegedUser => false;

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataViewWebPartNoDefaultStyleLiteral", "Miscellaneous", "DataViewWebPartNoDefaultStyleDescription")]
	[WebBrowsable(false)]
	public virtual string NoDefaultStyle
	{
		get
		{
			return _noDefaultStyle;
		}
		set
		{
			Utility.SetMemberString(ref _noDefaultStyle, value);
			base.UseDefaultStyles = 0 != string.Compare(_noDefaultStyle, "TRUE", StringComparison.OrdinalIgnoreCase);
		}
	}

	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataViewWebPartParameterBindingsLiteral", "Miscellaneous", "DataViewWebPartParameterBindingsDescription")]
	[WebBrowsable(false)]
	public virtual string ParameterBindings
	{
		get
		{
			return _paramBindings;
		}
		set
		{
			Utility.SetMemberString(ref _paramBindings, value);
			_bParameterBindingResolved = false;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ParameterNameValueHashtable ParameterValues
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
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public string NoFilterField
	{
		get
		{
			return (string)ViewState["NoFilterField"];
		}
		set
		{
			ViewState["NoFilterField"] = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ParameterNameValueHashtable FilterValues
	{
		get
		{
			ParameterNameValueHashtable parameterNameValueHashtable = new ParameterNameValueHashtable();
			foreach (string key in FilterOperations.Keys)
			{
				parameterNameValueHashtable.Set(key, FilterOperations[key].FilterValue);
			}
			return parameterNameValueHashtable;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public Dictionary<string, FilterOperation> FilterOperations
	{
		get
		{
			Dictionary<string, FilterOperation> dictionary = (Dictionary<string, FilterOperation>)ViewState["FilterOperations"];
			if (dictionary == null)
			{
				ViewState["FilterOperations"] = new Dictionary<string, FilterOperation>();
			}
			return (Dictionary<string, FilterOperation>)ViewState["FilterOperations"];
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public Dictionary<string, string> ConnectionFilters
	{
		get
		{
			Dictionary<string, string> dictionary = (Dictionary<string, string>)ViewState["CoonnectionDictionary"];
			if (dictionary == null)
			{
				ViewState["CoonnectionDictionary"] = new Dictionary<string, string>();
			}
			return (Dictionary<string, string>)ViewState["CoonnectionDictionary"];
		}
	}

	internal Dictionary<string, FilterOperation> SavedFilterOperations
	{
		get
		{
			if (savedFilterOperations == null)
			{
				savedFilterOperations = new Dictionary<string, FilterOperation>();
			}
			return savedFilterOperations;
		}
	}

	[HtmlDesigner("", HtmlEditorBuilderType = "file")]
	[ManagedLink(Fixup = true)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[RequiresDesignerPermission]
	[Resources("DataViewWebPartXslLinkLiteral", "Miscellaneous", "DataFormWebPartXslLinkDescription")]
	[WebBrowsable(true)]
	public string XslLink
	{
		get
		{
			return _xslLink;
		}
		set
		{
			Utility.SetMemberString(ref _xslLink, value);
			_cachedXSL = null;
			_customizedXsl = null;
			_bypassXSLCache = false;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataViewWebPartCacheXslStorageLiteral", "Miscellaneous", "DataViewWebPartCacheXslStorageDescription")]
	[WebBrowsable(true)]
	public bool CacheXslStorage
	{
		get
		{
			return _cacheXslStorage;
		}
		set
		{
			_cacheXslStorage = value;
			_cacheDataSource = value;
		}
	}

	[DefaultValue(86400)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartXSLTCacheTimeoutLiteral", "Miscellaneous", "DataFormWebPartXSLTCacheTimeoutDescription")]
	[WebBrowsable(true)]
	public int CacheXslTimeOut
	{
		get
		{
			if (_cacheXslTimeOut > 0)
			{
				return _cacheXslTimeOut;
			}
			return 86400;
		}
		set
		{
			_cacheXslTimeOut = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartFireInitialRowLiteral", "Miscellaneous", "DataFormWebPartFireInitialRowDescription")]
	[WebBrowsable(true)]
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

	private string DscText
	{
		get
		{
			return _dscText;
		}
		set
		{
			if (value == null || _dscText == null)
			{
				_dscText = value;
			}
		}
	}

	private ParameterCollection SqlSelectParameters
	{
		get
		{
			return _sqlSelectParameters;
		}
		set
		{
			if (value == null)
			{
				_sqlSelectParameters = null;
			}
			else
			{
				if (_sqlSelectParameters != null)
				{
					return;
				}
				_sqlSelectParameters = new ParameterCollection();
				foreach (Parameter item in value)
				{
					_sqlSelectParameters.Add(item);
				}
			}
		}
	}

	internal string WebPartHashKey
	{
		get
		{
			if (_webPartHashKey == null)
			{
				string text = null;
				if (base.WebPartManager != null)
				{
					text = base.WebPartManager.RequestedFileHash;
				}
				else if (HttpContext.Current != null)
				{
					SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(HttpContext.Current, allowCreate: false);
					if (requestData != null && requestData.RequestedFile != null)
					{
						text = requestData.RequestedFile.GetVirtualPathProviderFileHash(HttpContext.Current, requestData);
					}
				}
				_webPartHashKey = ((text != null) ? (text + UniqueID) : string.Empty);
			}
			return _webPartHashKey;
		}
	}

	private bool RequiresDataBinding
	{
		get
		{
			return _requiresDataBinding;
		}
		set
		{
			_requiresDataBinding = value;
		}
	}

	private static Regex RunatChecker
	{
		get
		{
			if (_runatCheck == null)
			{
				_runatCheck = new Regex("runat=\"server\"", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
			}
			return _runatCheck;
		}
	}

	protected internal virtual bool ShouldCacheTransform
	{
		get
		{
			if (!_bypassXSLCache && !XSL_DEBUGGING_ENABLED && _cacheXslStorage)
			{
				if (!IsGhosted && SPFileLevel.Published != _fileLevel && _fileLevel != 0)
				{
					return !string.IsNullOrEmpty(XslLink);
				}
				return true;
			}
			return false;
		}
	}

	protected virtual bool ShouldCacheDataSource => _cacheDataSource;

	internal virtual string XslText
	{
		get
		{
			if (_cachedXSL != null)
			{
				return _cachedXSL;
			}
			if (XslLink != null)
			{
				int num = XslLink.ToLower(CultureInfo.InvariantCulture).IndexOf("/_layouts/");
				if (num >= 0)
				{
					Uri uri = new Uri(Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPathBase());
					string text = HostingEnvironment.MapPath(XslLink);
					Uri uri2 = new Uri(text);
					if (!uri.IsBaseOf(uri2))
					{
						throw new InvalidOperationException();
					}
					using StreamReader streamReader = new StreamReader(text);
					_cachedXSL = streamReader.ReadToEnd();
				}
				else
				{
					TryToGetFileAndTimeLevelFromDatabase((Page == null || Utility.CheckForCustomToolpane(Page)) ? new Uri(new Uri(base.Web.Url), XslLink) : GetFullURLPath(XslLink), out _cachedXSL, out _xslLinkTime, out _xslFileLevel);
				}
			}
			else
			{
				_cachedXSL = Xsl;
			}
			return _cachedXSL;
		}
	}

	private OrderedDictionary DataBindingsById
	{
		get
		{
			if (_dataBindingsById == null)
			{
				_dataBindingsById = new OrderedDictionary();
			}
			return _dataBindingsById;
		}
		set
		{
			_dataBindingsById = value;
		}
	}

	private OrderedDictionary DataBindingsByKey
	{
		get
		{
			if (_dataBindingsByKey == null)
			{
				_dataBindingsByKey = new OrderedDictionary();
			}
			return _dataBindingsByKey;
		}
		set
		{
			_dataBindingsByKey = value;
		}
	}

	private OrderedDictionary ChangedKeys
	{
		get
		{
			if (_changedKeys == null)
			{
				_changedKeys = new OrderedDictionary();
			}
			return _changedKeys;
		}
	}

	private List<DataBindingInfo> InsertBindings
	{
		get
		{
			if (_insertBindings == null)
			{
				_insertBindings = new List<DataBindingInfo>();
			}
			return _insertBindings;
		}
	}

	private Dictionary<string, object> OriginalValues
	{
		get
		{
			if (ViewState["OriginalValues"] == null)
			{
				ViewState["OriginalValues"] = new Dictionary<string, object>();
			}
			return (Dictionary<string, object>)ViewState["OriginalValues"];
		}
	}

	internal Dictionary<string, SPContext> FormContexts
	{
		get
		{
			if (_formContexts == null)
			{
				_formContexts = new Dictionary<string, SPContext>();
			}
			return _formContexts;
		}
	}

	private bool InsertFieldChanged
	{
		get
		{
			return _insertFieldChanged;
		}
		set
		{
			_insertFieldChanged = value;
		}
	}

	private bool UsingHierarchicalDataSource => DataSource is IHierarchicalDataSource;

	protected ArrayList IntermediateFormActions
	{
		get
		{
			if (ViewState["IntermediateFormActions"] == null)
			{
				ViewState["IntermediateFormActions"] = new ArrayList();
			}
			return (ArrayList)ViewState["IntermediateFormActions"];
		}
	}

	private XmlNamespaceManager NamespaceManager
	{
		get
		{
			if (_namespaceManager == null)
			{
				_namespaceManager = new XmlNamespaceManager(new NameTable());
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XPathNavigator xPathNavigator = xmlDocument.DocumentElement.CreateNavigator();
				if (xPathNavigator.MoveToFirstNamespace(XPathNamespaceScope.All))
				{
					do
					{
						_namespaceManager.AddNamespace(xPathNavigator.LocalName, xPathNavigator.Value);
					}
					while (xPathNavigator.MoveToNextNamespace(XPathNamespaceScope.All));
				}
			}
			return _namespaceManager;
		}
	}

	private bool ValidatorsAreValid
	{
		get
		{
			if (_validatorsAreValid.HasValue)
			{
				return _validatorsAreValid.Value;
			}
			_validatorsAreValid = true;
			foreach (IValidator validator in Validators)
			{
				validator.Validate();
				if (_validatorsAreValid.Value && !validator.IsValid)
				{
					_validatorsAreValid = false;
				}
			}
			return _validatorsAreValid.Value;
		}
	}

	private ValidatorCollection Validators
	{
		get
		{
			if (_validators == null)
			{
				_validators = new ValidatorCollection();
			}
			return _validators;
		}
		set
		{
			_validators = value;
		}
	}

	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	public virtual string XmlDefinition
	{
		get
		{
			return _schemaXml;
		}
		set
		{
			_schemaXml = value;
			_viewXml = null;
		}
	}

	[DefaultValue("")]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	public string XmlDefinitionLink
	{
		get
		{
			return _xmlDefinitionLink;
		}
		set
		{
			_xmlDefinitionLink = value;
		}
	}

	internal virtual XmlNode ListViewXmlDom
	{
		get
		{
			if (_viewXml == null)
			{
				string output = null;
				if (!string.IsNullOrEmpty(XmlDefinition))
				{
					output = XmlDefinition;
				}
				else if (!string.IsNullOrEmpty(XmlDefinitionLink))
				{
					TryToGetFileAndTimeLevelFromDatabase(new Uri(new Uri(base.Web.Url), XmlDefinitionLink), out output, out var _, out var _);
				}
				else if (view != null)
				{
					output = view.ListViewXml;
				}
				else if (SPList != null && SPList.DefaultView != null)
				{
					output = ((SPList.BaseTemplate != SPListTemplateType.Events || SPList.Views.Count <= 0) ? SPList.DefaultView.ListViewXml : SPList.Views[0].ListViewXml);
				}
				if (!string.IsNullOrEmpty(output))
				{
					try
					{
						XmlDocument xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(output)))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader);
						}
						_viewXml = xmlDocument.DocumentElement;
					}
					catch (Exception soapException)
					{
						throw new DataFormWebPartException(WebPartPageResource.GetString("InvalidXml"), soapException);
					}
				}
			}
			return _viewXml;
		}
	}

	protected virtual bool ShouldToolPartShowXslEditor => true;

	protected virtual bool ShouldToolPartShowDataSourceID => false;

	protected virtual bool ShouldToolPartShowParameterBindings => true;

	public virtual bool AllowXSLTEditing => base.IsDesignTime;

	internal virtual bool UseSchemaXmlToolbar => false;

	internal virtual ViewToolBar ToolbarControl => null;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	public virtual bool CanHaveServerControls
	{
		get
		{
			if (!canHaveServerControls)
			{
				return !IsGhosted;
			}
			return true;
		}
		set
		{
			canHaveServerControls = value;
		}
	}

	internal SPWeb CurrentWeb
	{
		get
		{
			if (SPList != null)
			{
				return SPList.ParentWeb;
			}
			return base.Web;
		}
	}

	private bool IsForm => _pagetype >= PAGETYPE.PAGE_DISPLAYFORM;

	internal PostbackTarget PostBackObject
	{
		get
		{
			return _postBackTarget;
		}
		set
		{
			_postBackTarget = value;
		}
	}

	[PersistenceMode(PersistenceMode.Attribute)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataFormWebPartAsyncDataFetch", "DataFormWebPartAJAXOptions", "DataFormWebPartAsyncDataFetchDescription")]
	[WebBrowsable(true)]
	public virtual bool InitialAsyncDataFetch
	{
		get
		{
			return _asyncDataFetch;
		}
		set
		{
			_asyncDataFetch = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebPartStorage(Storage.None)]
	public SPContext ItemContext
	{
		get
		{
			SPControlMode sPControlMode = ListFormWebPart.PageTypeToControlMode(((IListWebPart)this).PageType);
			if (_itemContext == null && sPControlMode != SPControlMode.Invalid && Context != null && DataSource != null)
			{
				_itemContext = SPContext.GetContext(Context, (sPControlMode != SPControlMode.New) ? ((SPDataSource)DataSource).ListItemID : 0, SPList.ID, base.Web);
				_itemContext.FormContext.FormMode = sPControlMode;
				_itemContext.FormContext.SetFormMode(sPControlMode, forceSettingFormMlode: true);
			}
			return _itemContext;
		}
		set
		{
			_itemContext = value;
		}
	}

	[Browsable(true)]
	[DefaultValue(false)]
	[ReadOnly(false)]
	[Resources("ShowToolbarWithRibbon", "", "ShowToolbarWithRibbon")]
	[WebPartStorage(Storage.Shared)]
	public bool ShowToolbarWithRibbon
	{
		get
		{
			if (ItemContext == null || ItemContext.InSavePostBack || base.Web.UIVersion <= 3)
			{
				return false;
			}
			return showToolbarWithRibbon;
		}
		set
		{
			if (base.Web.UIVersion <= 3)
			{
				showToolbarWithRibbon = false;
			}
			else
			{
				showToolbarWithRibbon = value;
			}
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string Toolbar
	{
		get
		{
			return Utility.GetMemberString(toolbar);
		}
		set
		{
			Utility.SetMemberString(ref toolbar, value);
		}
	}

	internal NameValueCollection ToolbarTrimmedRibbonIds
	{
		get
		{
			if (toolbarTrimmedRibbonIds == null)
			{
				toolbarTrimmedRibbonIds = new NameValueCollection();
				int num = FormToolBar.ribbonIdCmds.Length;
				for (int i = 0; i < num; i++)
				{
					toolbarTrimmedRibbonIds.Add(FormToolBar.ribbonIdCmds[i][0], FormToolBar.ribbonIdCmds[i][1]);
				}
			}
			return toolbarTrimmedRibbonIds;
		}
	}

	public Exception WebPartException => webPartException;

	internal ArgumentClassWrapper Arc => m_arc;

	internal virtual byte[] CustomizedXsl
	{
		get
		{
			if (IsGhosted)
			{
				return null;
			}
			if (_customizedXsl == null)
			{
				FetchCustomizedXsl(out _customizedXsl, out var hashKey);
				if (_customizedXsl != null && !string.IsNullOrEmpty(hashKey))
				{
					_hashTable.CreateHashTable(hashKey);
				}
			}
			if (_customizedXsl == null)
			{
				BaseXsltInfo baseXsltInfo = GetBaseXsltInfo(SharedXsl, SharedXslHashKey);
				DeltaCompilationResult deltaCompilationResult = GenerateCustomizedXsl(XslText, baseXsltInfo, base.Web.Url, GetKnownXsl());
				if (deltaCompilationResult != null)
				{
					_customizedXsl = deltaCompilationResult._customXslBinary;
					_hashTable = new CloneableHashTable();
					_hashTable.CreateHashTable(deltaCompilationResult._hashKey);
					SaveCustomizedXsl(_customizedXsl, deltaCompilationResult._hashKey);
				}
			}
			return _customizedXsl;
		}
	}

	public virtual string SharedXsl => s_EmptyStyleSheet;

	public virtual string SharedXslHashKey => s_EmptyStyleSheetHashKey;

	internal XPathNavigator EmptyXPathNavigator
	{
		get
		{
			if (emptyXmlDoc == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (emptyXmlDoc == null)
					{
						emptyXmlDoc = new XmlDocument();
						emptyXmlDoc.LoadXml("<dsQueryResponse><Rows/></dsQueryResponse>");
					}
				}
			}
			return emptyXmlDoc.CreateNavigator();
		}
	}

	internal virtual DataFormDdwRuntime RunTime
	{
		get
		{
			if (_runtime == null)
			{
				_runtime = new DataFormDdwRuntime();
				_runtime.Wp = this;
				_runtime.RecordFirstGenConnect = FireInitialRow;
			}
			else
			{
				_runtime.InternalCounter = 0u;
				_runtime.RangeExceeded = false;
			}
			return _runtime;
		}
	}

	internal string FilterFields
	{
		get
		{
			string text = string.Empty;
			if (FilterOperations.Count > 0)
			{
				text = ";";
				foreach (string key in FilterOperations.Keys)
				{
					text = text + key + ";";
				}
			}
			return text;
		}
	}

	PropertyDescriptorCollection IWebPartRow.Schema
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return Schema;
		}
	}

	protected PropertyDescriptorCollection Schema
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (_rowSchema == null)
			{
				_rowSchema = GetSchema((DataRowView)RowData);
			}
			return _rowSchema;
		}
	}

	private object RowData
	{
		get
		{
			if (_rowData != null && _rowData.DefaultView.Count > 0 && _rowData.DefaultView[0] != null)
			{
				return _rowData.DefaultView[0];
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
			return ConnectionProviderDataTable.DefaultView[0];
		}
	}

	internal virtual DataTable ConnectionProviderDataTable
	{
		get
		{
			if (_rowData != null)
			{
				return _rowData;
			}
			_rowData = new DataTable();
			_rowData.Locale = CultureInfo.InvariantCulture;
			IDictionaryEnumerator enumerator = XPathToFieldInfoMapFromDataFields.GetEnumerator();
			while (enumerator.MoveNext())
			{
				_rowData.Columns.Add(new DataColumn((string)enumerator.Key, typeof(string)));
			}
			DataRow dataRow = _rowData.NewRow();
			enumerator.Reset();
			while (enumerator.MoveNext())
			{
				dataRow[(string)enumerator.Key] = _nameValuesFromClick[(string)enumerator.Key];
			}
			_rowData.Rows.Add(dataRow);
			return _rowData;
		}
	}

	protected PropertyDescriptorCollection ParametersPropertyDescriptorCollection
	{
		get
		{
			if (_parametersSchema != null)
			{
				return _parametersSchema;
			}
			ArrayList paramBindingsForP2PDesignTime = GetParamBindingsForP2PDesignTime();
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			if (paramBindingsForP2PDesignTime != null && paramBindingsForP2PDesignTime.Count > 0)
			{
				for (int i = 0; i < paramBindingsForP2PDesignTime.Count; i++)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.ColumnName = (string)paramBindingsForP2PDesignTime[i];
					try
					{
						dataTable.Columns.Add(dataColumn);
					}
					catch (DuplicateNameException)
					{
					}
				}
			}
			DataRow row = dataTable.NewRow();
			dataTable.Rows.Add(row);
			try
			{
				_parametersSchema = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
			}
			catch (Exception)
			{
				_parametersSchema = new PropertyDescriptorCollection(null);
			}
			return _parametersSchema;
		}
	}

	protected PropertyDescriptorCollection FilterPropertyDescriptorCollection
	{
		get
		{
			if (_filterSchema != null)
			{
				return _filterSchema;
			}
			Hashtable xPathToFieldInfoMapFromDataFields = XPathToFieldInfoMapFromDataFields;
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			if (SPList != null)
			{
				SPFieldCollection fields = SPList.Fields;
				foreach (SPField item in fields)
				{
					if (item is SPFieldLookup sPFieldLookup && Microsoft.SharePoint.Utilities.SPUtility.DoesFieldSupportIsRelationship(sPFieldLookup) && !xPathToFieldInfoMapFromDataFields.ContainsKey(sPFieldLookup.InternalName))
					{
						xPathToFieldInfoMapFromDataFields.Add(sPFieldLookup.InternalName, new DataFormFieldInfo(sPFieldLookup.Title, isFieldLookup: true));
					}
				}
			}
			if (xPathToFieldInfoMapFromDataFields != null && xPathToFieldInfoMapFromDataFields.Count > 0)
			{
				IDictionaryEnumerator enumerator2 = xPathToFieldInfoMapFromDataFields.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (base.IsDesignTime && DataSource is SPDataSource)
					{
						try
						{
							string text = (string)enumerator2.Key;
							if (text.Length > 0 && text[0] == '@')
							{
								text = text.Substring(1);
							}
							SPField sPField2 = ((SPList != null) ? SPList.Fields.GetFieldByInternalName(text) : null);
							if (sPField2 != null && (sPField2.Type == SPFieldType.Note || sPField2.Type == SPFieldType.MultiChoice || sPField2.Type == SPFieldType.GridChoice))
							{
								continue;
							}
						}
						catch (Exception)
						{
							continue;
						}
					}
					dataTable.Columns.Add(new DataColumn((string)enumerator2.Key, typeof(string)));
				}
			}
			dataTable.Rows.Add(dataTable.NewRow());
			try
			{
				propertyDescriptorCollection = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
			}
			catch (Exception)
			{
				return new PropertyDescriptorCollection(null);
			}
			_filterSchema = new PropertyDescriptorCollection(null);
			foreach (PropertyDescriptor item2 in propertyDescriptorCollection)
			{
				DataFormFieldInfo dataFormFieldInfo = (DataFormFieldInfo)XPathToFieldInfoMapFromDataFields[item2.Name];
				if (dataFormFieldInfo == null)
				{
					_filterSchema.Add(item2);
					continue;
				}
				string fieldDisplayName = dataFormFieldInfo.FieldDisplayName;
				if (string.IsNullOrEmpty(fieldDisplayName))
				{
					_filterSchema.Add(item2);
				}
				else
				{
					_filterSchema.Add(new SPPropertyDescriptor(item2, fieldDisplayName, dataFormFieldInfo.IsFieldLookup));
				}
			}
			return _filterSchema;
		}
	}

	internal virtual Hashtable XPathToFieldInfoMapFromDataFields
	{
		get
		{
			if (_fieldNameXPaths.Count > 0)
			{
				return _fieldNameXPaths;
			}
			string[] array = DataFields.Trim().Split(';');
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(',');
					if (array2.Length != 0 && array2.Length <= 2 && array2[0].Length != 0)
					{
						if (array2.Length == 1)
						{
							_fieldNameXPaths[array2[0]] = new DataFormFieldInfo(array2[0]);
						}
						else if (array2[1].Length != 0)
						{
							array2[1] = array2[1].Replace("%3B", ";");
							array2[1] = array2[1].Replace("%2C", ",");
							_fieldNameXPaths[array2[0]] = new DataFormFieldInfo(array2[1]);
						}
					}
				}
			}
			return _fieldNameXPaths;
		}
	}

	internal string RootFolder
	{
		get
		{
			if (_rootFolder == null)
			{
				if (_rootFolder == null && !string.IsNullOrEmpty(ParameterValues.GetAt("RootFolder")))
				{
					_rootFolder = ParameterValues.GetAt("RootFolder");
				}
				if (_rootFolder == null)
				{
					_rootFolder = string.Empty;
				}
			}
			return _rootFolder;
		}
		set
		{
			_rootFolder = value;
		}
	}

	internal SPResourcePath RootFolderPath
	{
		get
		{
			if (SPKillSwitch.IsActivated(s_guidUseSPResourcePath, "09/08/2016", "DataFormWebPart.UseSPResourcePath"))
			{
				return SPResourcePath.FromNonCanonicalUrl(RootFolder);
			}
			return SPResourcePath.FromDecodedUrlUnsafe(RootFolder);
		}
	}

	internal uint GroupLimit { get; set; }

	protected virtual string ErrorMessageClass => "ms-vb";

	protected event RowCallback DeferredRowDelegates;

	internal void InitializeFormUrl()
	{
		if (formUrlInitialized || ListItem == null)
		{
			return;
		}
		formUrlInitialized = true;
		foreach (SPField field in ListItem.Fields)
		{
			if (field is SPFieldLookup)
			{
				SPFieldLookup sPFieldLookup = (SPFieldLookup)field;
				string lookupList = sPFieldLookup.LookupList;
				if (IsGuid(lookupList) && base.FormUrl[lookupList] == null)
				{
					SPList sPList = base.Web.Lists[new Guid(lookupList)];
					base.FormUrl[lookupList] = base.Web.Url + "/" + sPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	internal bool NeedUTCDateTime(SPList list)
	{
		if (!EnableOriginalValue && list.BaseTemplate != SPListTemplateType.Posts && list.BaseTemplate != SPListTemplateType.Categories && list.BaseTemplate != SPListTemplateType.Comments)
		{
			return list.BaseTemplate == SPListTemplateType.Circulation;
		}
		return true;
	}

	private string GenerateRegisterDirective(string tagPrefix, Type type, Dictionary<string, object> registerDirectives)
	{
		string result = string.Empty;
		string key = (tagPrefix + type.Namespace + type.Assembly.FullName).ToLower(CultureInfo.InvariantCulture);
		if (!registerDirectives.ContainsKey(key))
		{
			registerDirectives.Add(key, null);
			result = "<%@ Register TagPrefix=\"";
			result += tagPrefix;
			result += "\" Namespace=\"";
			result += type.Namespace;
			result += "\" Assembly=\"";
			result += type.Assembly.FullName;
			result += "\" %>";
		}
		return result;
	}

	protected void ResetXslCache()
	{
		_cachedXSL = null;
		_customizedXsl = null;
		if (base.IsDesignTime)
		{
			return;
		}
		if (Page == null)
		{
			if (base.Web != null && base.Web.Site != null)
			{
				MemoryPartCache.ClearCachedData(HttpContext.Current, base.Web.Site.ID, this);
			}
			return;
		}
		DfwpCacheInvalidate(Storage.Shared, "DfwpXslFilesHashCache", forceSharedAppCache: true);
		if (XslLink != null && XslLink.Length > 0)
		{
			DfwpCacheInvalidate(Storage.Shared, GetXSLLinkKey(XslLink), forceSharedAppCache: true);
		}
		else
		{
			DfwpCacheInvalidate(Storage.Shared, "DfwpXslCache", forceSharedAppCache: false);
		}
	}

	private void ResetPagingParams()
	{
		ParameterValues.Set(DVT_FIRSTROW, "1");
		ParameterValues.Collection.Remove(DVT_NEXTPAGEDATA);
		ParameterValues.Collection.Remove(DVT_PREVPAGEDATA);
		ParameterValues.Collection.Remove(DVT_STARTPOSITION);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		_deferParamBinding = false;
		bool flag = false;
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb != null)
		{
			try
			{
				flag = contextWeb.Request.ValidateFormDigest(SPAlternateUrl.GetOriginalUriFromRequest(Context.Request).ToString(), null);
			}
			catch (Exception)
			{
			}
		}
		if (!flag)
		{
			return;
		}
		if (eventArgument != null && eventArgument.IndexOf("NotUTF8") == -1 && string.Compare(Context.Request.Browser.Browser, "Firefox", ignoreCase: true, CultureInfo.InvariantCulture) != 0 && string.Compare(Context.Request.Browser.Browser, "Netscape", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
		{
			eventArgument = UTF8toUnicode(eventArgument);
		}
		PreprocessPostBackEvent(ref eventArgument);
		string[] array = null;
		string text = null;
		string text2 = null;
		if (eventArgument != null)
		{
			array = eventArgument.Split(';');
		}
		for (int i = 0; i < array.Length; i++)
		{
			string text3 = array[i];
			string modifiedCommandStr;
			if (text != null && text2 != null)
			{
				text = ((i != array.Length - 1) ? (text + ';' + text3) : (text + ';' + text3.Substring(0, text3.Length - 1)));
				if (!FilterOperations.ContainsKey(text2))
				{
					FilterOperations[text2] = new FilterOperation();
				}
				FilterOperations[text2].FilterValue = text;
			}
			else if (DoesPostbackEqualEvent(text3, "__connect", checkForEqualsBracket: true, out modifiedCommandStr))
			{
				_nameValuesFromClick.Clear();
				_receivedConsumers.Clear();
				string connectionIds = RecordConnectCommand(modifiedCommandStr, save: true);
				_viewClicked = true;
				RemoveUnneededProviderConnections(connectionIds);
			}
			else if (DoesPostbackEqualEvent(text3, "__update", checkForEqualsBracket: false, out modifiedCommandStr))
			{
				if (!ValidatorsAreValid)
				{
					ClearNonFormFieldControlValues();
					return;
				}
				PerformUpdate();
				ForceTransformRerun();
			}
			else if (DoesPostbackEqualEvent(text3, "__insert", checkForEqualsBracket: false, out modifiedCommandStr))
			{
				if (!ValidatorsAreValid)
				{
					ClearNonFormFieldControlValues();
					return;
				}
				PerformInsertCore();
			}
			else if (DoesPostbackEqualEvent(text3, "__commit", checkForEqualsBracket: false, out modifiedCommandStr))
			{
				if (!ValidatorsAreValid)
				{
					ClearNonFormFieldControlValues();
					return;
				}
				HandleOnSave(this, EventArgs.Empty);
				ForceTransformRerun();
			}
			else if (DoesPostbackEqualEvent(text3, "__cancel", checkForEqualsBracket: false, out modifiedCommandStr))
			{
				PerformCancel();
			}
			else if (DoesPostbackEqualEvent(text3, "__refresh", checkForEqualsBracket: false, out modifiedCommandStr))
			{
				ForceTransformRerun();
			}
			else if (string.Compare(text3, 0, "__filter", 0, 8, StringComparison.Ordinal) == 0)
			{
				string text4 = text3.Substring(10, text3.Length - 11);
				int num = text4.IndexOf('=');
				if (num == -1)
				{
					continue;
				}
				string text5 = text4.Substring(0, num);
				if (text5.Length <= 0)
				{
					continue;
				}
				string text6 = text4.Substring(num + 1, text4.Length - num - 1);
				string text7 = (text5.StartsWith("@") ? text5.Substring(1) : text5);
				if (text6 == "##dvt_all##")
				{
					FilterOperations.Remove(text5);
					ParameterValues.Set(text7 + EXCLUDESUFFIX, "1");
					NoFilterField = text7;
				}
				else
				{
					text = P2PConnDecode(text6, expanded: true);
					text2 = text5;
					if (!FilterOperations.ContainsKey(text2))
					{
						FilterOperations[text2] = new FilterOperation();
					}
					FilterOperations[text2].FilterValue = text;
					ParameterValues.Collection.Remove(text7 + EXCLUDESUFFIX);
					if (!string.IsNullOrEmpty(NoFilterField))
					{
						NoFilterField = null;
					}
					text += text3[text3.Length - 1];
				}
				ResetPagingParams();
				ForceTransformRerun();
			}
			else if (DoesPostbackEqualEvent(text3, "__delete", checkForEqualsBracket: true, out modifiedCommandStr))
			{
				int num2 = modifiedCommandStr.IndexOf('=');
				if (num2 != -1 && num2 < modifiedCommandStr.Length - 1)
				{
					string keyField = modifiedCommandStr.Substring(0, num2);
					string keyValue = modifiedCommandStr.Substring(num2 + 1);
					PerformDeleteSingleRecord(keyField, keyValue);
					ChangedKeys.Clear();
					InsertBindings.Clear();
				}
			}
			else if (DoesPostbackEqualEvent(text3, "__redirectsource", checkForEqualsBracket: false, out modifiedCommandStr))
			{
				PerformRedirectSource();
			}
			else if (DoesPostbackEqualEvent(text3, "__redirectToList", checkForEqualsBracket: true, out modifiedCommandStr))
			{
				SPList sPList = null;
				if (string.IsNullOrEmpty(modifiedCommandStr))
				{
					PerformRedirect(base.Web.Url);
				}
				try
				{
					Guid uniqueID = new Guid(modifiedCommandStr);
					sPList = base.Web.Lists[uniqueID];
				}
				catch
				{
				}
				if (sPList == null)
				{
					sPList = base.Web.Lists[modifiedCommandStr];
				}
				if (sPList != null)
				{
					string commandSubString = base.Web.Site.MakeFullUrl(sPList.DefaultViewUrl);
					PerformRedirect(commandSubString);
				}
			}
			else if (DoesPostbackEqualEvent(text3, "__redirect", checkForEqualsBracket: true, out modifiedCommandStr))
			{
				PerformRedirect(modifiedCommandStr);
			}
			else if (DoesPostbackEqualEvent(text3, "__workflowStart", checkForEqualsBracket: true, out modifiedCommandStr))
			{
				string[] array2 = modifiedCommandStr.Split(',');
				if (array2.Length != 4)
				{
					continue;
				}
				string text8 = array2[0];
				string text9 = array2[1];
				string text10 = array2[2];
				string text11 = array2[3];
				text8 = text8.Trim();
				text9 = text9.Trim();
				text10 = text10.Trim();
				text11 = text11.Trim();
				string[] array3 = text11.Split('*');
				Hashtable hashtable = new Hashtable();
				try
				{
					for (int j = 0; j < array3.Length; j++)
					{
						string[] array4 = array3[j].Split('=');
						if (array4.Length == 2)
						{
							string key = array4[0];
							string text12 = array4[1];
							string value;
							if (text12.StartsWith("/"))
							{
								EnsureDataBound();
								XPathNavigator xPathNavigator = _dataNavigator.SelectSingleNode(text12);
								value = xPathNavigator.Value;
							}
							else if (text12.StartsWith("{"))
							{
								string id = text12.Substring(1, text12.Length - 2);
								Control control = FindControl(id);
								object formControlValue = GetFormControlValue(control);
								value = ((formControlValue != null) ? formControlValue.ToString() : string.Empty);
							}
							else
							{
								value = text12;
							}
							hashtable[key] = value;
						}
					}
				}
				catch
				{
					throw new ApplicationException("Could not alter one of the parameters from inParameters.");
				}
				SPList sPList2 = null;
				if (!string.IsNullOrEmpty(text8))
				{
					try
					{
						Guid uniqueID2 = new Guid(text8);
						sPList2 = base.Web.Lists[uniqueID2];
					}
					catch (FormatException)
					{
						sPList2 = base.Web.Lists[text8];
					}
				}
				SPListItem sPListItem = null;
				if (!string.IsNullOrEmpty(text9))
				{
					if (string.Compare(text9, "new", StringComparison.OrdinalIgnoreCase) == 0)
					{
						sPListItem = sPList2.AddItem();
						sPListItem.Update();
					}
					else
					{
						sPListItem = sPList2.GetItemById(Convert.ToInt32(text9, CultureInfo.InvariantCulture));
					}
				}
				if (sPList2 != null && sPList2.BaseType == SPBaseType.DocumentLibrary)
				{
					string text13 = (string)sPListItem["Name"];
					int num3 = text13.LastIndexOf('.');
					if (num3 > 0)
					{
						text13 = text13.Substring(0, num3);
					}
				}
				else if (sPListItem != null)
				{
					string text13 = (string)sPListItem["Title"];
				}
				Guid baseTemplateId = new Guid(text10);
				SPWorkflowAssociation sPWorkflowAssociation = null;
				sPWorkflowAssociation = ((sPList2 == null) ? base.Web.WorkflowAssociations.GetAssociationByBaseID(baseTemplateId) : sPList2.WorkflowAssociations.GetAssociationByBaseID(baseTemplateId));
				SPWorkflowManager workflowManager = SPControl.GetContextSite(Context).WorkflowManager;
				if (sPListItem != null)
				{
					workflowManager.StartWorkflow(sPListItem, sPWorkflowAssociation, Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable));
				}
				else
				{
					workflowManager.StartWorkflow(null, sPWorkflowAssociation, Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable), SPWorkflowRunOptions.Synchronous);
				}
			}
			else if (DoesPostbackEqualEvent(text3, "__workflowTaskComplete", checkForEqualsBracket: true, out modifiedCommandStr))
			{
				string[] array5 = modifiedCommandStr.Split('*');
				if (array5.Length != 2)
				{
					continue;
				}
				string text14 = array5[0];
				string text15 = array5[1];
				text14 = text14.Trim();
				text15 = text15.Trim();
				Guid uniqueID3 = new Guid(text15);
				SPList sPList3 = base.Web.Lists[uniqueID3];
				if (sPList3 == null)
				{
					throw new ApplicationException("todoListId");
				}
				SPListItem itemById = sPList3.GetItemById(Convert.ToInt32(text14, CultureInfo.InvariantCulture));
				if (itemById == null)
				{
					throw new ArgumentException("todoId");
				}
				string internalName = itemById.Fields[SPBuiltInFieldId.FormData].InternalName;
				string value2 = null;
				if (itemById[SPBuiltInFieldId.FormData] != null)
				{
					value2 = itemById[SPBuiltInFieldId.FormData].ToString();
				}
				string value3 = "Completed";
				FlatIntermediateFormAction flatIntermediateFormAction = null;
				foreach (FlatIntermediateFormAction intermediateFormAction in IntermediateFormActions)
				{
					if (intermediateFormAction.Keys.Contains("ID") && intermediateFormAction.Keys["ID"] != null && intermediateFormAction.Keys["ID"].ToString() == text14)
					{
						flatIntermediateFormAction = intermediateFormAction;
					}
				}
				if (flatIntermediateFormAction != null)
				{
					if (flatIntermediateFormAction.NewValues.Contains(internalName))
					{
						flatIntermediateFormAction.NewValues[internalName] = value3;
						continue;
					}
					flatIntermediateFormAction.NewValues[internalName] = value3;
					flatIntermediateFormAction.OldValues[internalName] = value2;
				}
				else
				{
					itemById[SPBuiltInFieldId.FormData] = value3;
					itemById.Update();
				}
			}
			else
			{
				if (PreprocessSinglePostBackEvent(text3))
				{
					continue;
				}
				int num4 = text3.IndexOf('=');
				if (num4 == -1)
				{
					continue;
				}
				string text16 = text3.Substring(0, num4);
				if (text16.Length > 0)
				{
					string value4 = text3.Substring(num4 + 2, text3.Length - num4 - 3);
					if (_postbackParams == null)
					{
						_postbackParams = new ParameterNameValueHashtable();
					}
					_postbackParams.Set(text16, value4);
					if (text16 == "dvt_sortfield")
					{
						ResetPagingParams();
					}
					ForceTransformRerun();
				}
			}
		}
		EnsureChildControlForPostBack();
		CleanUpDataSource();
	}

	public virtual void CleanUpDataSource()
	{
	}

	internal virtual void EnsureChildControlForPostBack()
	{
		EnsureChildControls();
	}

	protected virtual bool PreprocessSinglePostBackEvent(string command)
	{
		return false;
	}

	protected internal bool DoesPostbackEqualEvent(string postbackValue, string eventName, bool checkForEqualsBracket, out string modifiedCommandStr)
	{
		if (checkForEqualsBracket)
		{
			eventName += "={";
		}
		int length = eventName.Length;
		modifiedCommandStr = string.Empty;
		bool flag = string.Compare(postbackValue, 0, eventName, 0, length, StringComparison.Ordinal) == 0;
		if (checkForEqualsBracket && flag)
		{
			modifiedCommandStr = postbackValue.Substring(length, postbackValue.Length - (length + 1));
		}
		return flag;
	}

	protected virtual void PreprocessPostBackEvent(ref string eventArg)
	{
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
				new DataFormToolPart(ShouldToolPartShowXslEditor, ShouldToolPartShowDataSourceID, ShouldToolPartShowParameterBindings),
				webPartToolPart,
				customPropertyToolPart
			};
		}
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		return new ToolPart[1] { webPartToolPart };
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetDesignTimeHtml()
	{
		if (AllowXSLTEditing)
		{
			return WebPartPageResource.GetString("DataFormWebPartNoDesignTimeHtml");
		}
		EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		RenderControl(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		RenderChildren(output);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (!Visible)
		{
			return;
		}
		if (!AreAllConsumerInterfacesFulfilled())
		{
			_deferredXSLTBecauseOfConnections = true;
		}
		else
		{
			if ((base.DesignMode && AllowXSLTEditing) || _forAJAXDropDown)
			{
				return;
			}
			if (IsMondoCAMLWebPart() && !base.DesignMode && !string.IsNullOrEmpty(ListName) && !IsForm)
			{
				SPContext context = SPContext.GetContext(Context, base.StorageKey, new Guid(ListName), CurrentWeb);
				if (context != null)
				{
					SPViewContext viewContext = context.ViewContext;
					if (this is BaseXsltListWebPart)
					{
						BaseXsltListWebPart baseXsltListWebPart = this as BaseXsltListWebPart;
						if (baseXsltListWebPart.view != null)
						{
							viewContext.View = baseXsltListWebPart.view;
						}
					}
					if (viewContext != null && base.RenderMode != RenderMode.Design && base.RenderMode != RenderMode.Preview)
					{
						viewContext.RedirectIfNecessary();
					}
				}
			}
			if (_dataSources != null && _dataSources.Count > 0 && base.Web != null)
			{
				string dataSourcesString = DataSourcesString;
				if (!string.IsNullOrEmpty(dataSourcesString))
				{
					EditingPageParser.VerifyControlOnSafeList(dataSourcesString, null, base.Web, blockServerSideIncludes: true);
				}
			}
			base.CreateChildControls();
			AddDataSourceControls();
			UpdatePanel updatePanel = null;
			if (AsyncRefresh)
			{
				CreateAsyncPostBackControls(ref updatePanel);
				AddAutoRefreshTimer(updatePanel);
			}
			if (base.DesignMode || !InitialAsyncDataFetch || Page == null || Page.IsCallback)
			{
				EnsureDataBound();
			}
			else
			{
				_asyncDelayed = true;
				if (SPList != null && SPList.HasExternalDataSource)
				{
					deferXsltTransform = false;
					EnsureDataBound();
				}
				string text = Utility.MakeLayoutsRootServerRelative("images/gears_an.gif");
				string text2 = WebPartPageResource.GetString("DataFormWebPartRefreshing");
				_partContent = _partContent + "<div id=\"" + dfwpWPDiv + "\" style=\"padding-top:5px;\">";
				string partContent = _partContent;
				_partContent = partContent + "<center><img src='" + text + "' alt='" + text2 + "' style='border-width:0px;' /></center>";
				_partContent += "</div>";
			}
			EditMode = false;
			if (_partContent != null)
			{
				if (IsForm && DataSource is SPDataSource && base.PageComponent != null && ItemContext != null)
				{
					ItemContext.CurrentPageComponent = base.PageComponent;
				}
				bool flag = view != null && base.PageComponent != null;
				if ((IsGhosted || flag) && !UseSchemaXmlToolbar && ToolbarControl != null)
				{
					if (base.PageComponent != null)
					{
						ToolbarControl.RenderContext.CurrentPageComponent = base.PageComponent;
					}
					if ((view == null || !view.IsGroupRender) && (!_asyncDelayed || flag))
					{
						if (AsyncRefresh && updatePanel != null)
						{
							updatePanel.ContentTemplateContainer.Controls.Add(ToolbarControl);
						}
						else
						{
							Controls.Add(ToolbarControl);
						}
					}
				}
				else
				{
					CanHaveServerControls = true;
				}
				if (CanHaveServerControls && RunatChecker.IsMatch(_partContent))
				{
					if (_assemblyReferences != null && _partContent != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						for (int i = 0; i < _assemblyReferences.Length; i++)
						{
							stringBuilder.Append(_assemblyReferences[i]);
						}
						stringBuilder.Append(_partContent);
						_partContent = stringBuilder.ToString();
					}
					if (base.Web != null)
					{
						EditingPageParser.VerifyControlOnSafeList(_partContent, null, base.Web, blockServerSideIncludes: true);
					}
					if (Page.AppRelativeVirtualPath == null)
					{
						Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
					}
					Control control;
					using (new AllowUnsafeControlsOverride())
					{
						control = Page.ParseControl(_partContent, ignoreParserFilter: false);
					}
					SPDataSource sPDataSource = DataSource as SPDataSource;
					bool flag2 = false;
					if (view != null && !string.IsNullOrEmpty(view.InlineEdit))
					{
						flag2 = view.InlineEdit.Equals("true", StringComparison.OrdinalIgnoreCase);
					}
					SPContext sPContext = null;
					if (sPDataSource != null && base.Web != null && (sPDataSource.DataSourceMode == SPDataSourceMode.ListItem || (sPDataSource.DataSourceMode == SPDataSourceMode.List && flag2)))
					{
						string text3 = null;
						if (sPDataSource.DataSourceMode == SPDataSourceMode.List)
						{
							string text4 = (string)ParameterValues.Collection["dvt_form_key"];
							text3 = text4;
						}
						else
						{
							text3 = sPDataSource.ListItemID.ToString(CultureInfo.InvariantCulture);
						}
						if (text3 != null)
						{
							if (FormContexts.ContainsKey(text3))
							{
								sPContext = FormContexts[text3];
							}
							else
							{
								sPContext = SPContext.GetContext(Context, text3, ((IListWebPart)this).ListId, CurrentWeb);
								FormContexts[text3] = sPContext;
							}
						}
					}
					foreach (Control control4 in control.Controls)
					{
						RecursivelyAddFormFieldContext(control4, sPContext);
					}
					if (sPContext != null && sPDataSource != null)
					{
						sPDataSource.ItemContext = sPContext;
					}
					if (AsyncRefresh && updatePanel != null)
					{
						updatePanel.ContentTemplateContainer.Controls.Add(control);
					}
					else
					{
						AddParsedSubObject(control);
					}
					foreach (Control control5 in control.Controls)
					{
						RecursivelyProcessChildFormControls(control5);
					}
				}
				else if (AsyncRefresh && updatePanel != null)
				{
					if (_listView != null)
					{
						updatePanel.ContentTemplateContainer.Controls.Add(_listView);
					}
					else
					{
						Literal literal = new Literal();
						literal.Text = _partContent;
						updatePanel.ContentTemplateContainer.Controls.Add(literal);
					}
				}
				else if (_listView != null)
				{
					AddParsedSubObject(_listView);
				}
				else
				{
					Literal literal2 = new Literal();
					literal2.Text = _partContent;
					AddParsedSubObject(literal2);
				}
				RemoveViewStateIfEmpty("ParamValues");
				RemoveViewStateIfEmpty("FilterOperations");
				RemoveViewStateIfEmpty("IntermediateFormActions");
				RemoveViewStateIfEmpty("OriginalValues");
				_partContent = null;
				_listView = null;
			}
			_asyncDelayed = false;
		}
	}

	internal void CreateAsyncPostBackControls(ref UpdatePanel updatePanel)
	{
		updatePanel = new UpdatePanel();
		updatePanel.ID = "updatePanel" + ClientID;
		updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
		Controls.Add(updatePanel);
		PostBackObject = new PostbackTarget();
		updatePanel.ContentTemplateContainer.Controls.Add(_postBackTarget);
	}

	internal void AddAutoRefreshTimer(UpdatePanel updatePanel)
	{
		if (updatePanel != null && AutoRefresh && !EditMode)
		{
			System.Web.UI.Timer timer = new System.Web.UI.Timer();
			timer.Interval = AutoRefreshInterval * 1000;
			updatePanel.ContentTemplateContainer.Controls.Add(timer);
			timer.ID = "timer" + UniqueID;
		}
	}

	private void RemoveViewStateIfEmpty(string viewStateKey)
	{
		object obj = ViewState[viewStateKey];
		if (obj == null)
		{
			return;
		}
		if (obj is ParameterNameValueHashtable parameterNameValueHashtable)
		{
			if (parameterNameValueHashtable.Collection.Count == 0)
			{
				ViewState.Remove(viewStateKey);
			}
		}
		else if (obj is ArrayList arrayList)
		{
			if (arrayList.Count == 0)
			{
				ViewState.Remove(viewStateKey);
			}
		}
		else if (obj is Dictionary<string, object> { Count: 0 })
		{
			ViewState.Remove(viewStateKey);
		}
	}

	protected virtual void AddDataSourceControls()
	{
		foreach (Control dataSource in DataSources)
		{
			Controls.Add(dataSource);
			if (dataSource is SPDataSource sPDataSource)
			{
				SPDataSourceView sPDataSourceView = sPDataSource.GetView();
				if (sPDataSourceView != null)
				{
					sPDataSourceView.dfwp = this;
				}
			}
		}
	}

	protected internal virtual void RegisterFilterCallback()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                            function DoCallBack(filterText)\r\n                            {");
		stringBuilder.Append(Page.ClientScript.GetCallbackEventReference(this, "filterText", "UpdateFilterCallback", "0", "CallBackError", useAsync: true));
		stringBuilder.Append("\r\n                            }\r\n                            function CallBackError(result, clientsideString)\r\n                            {                \r\n                            }\r\n                        ");
		SPPageContentManager.RegisterClientScriptBlock(Page, Page.GetType(), "dataFormWebPartClientCallBackScript", stringBuilder.ToString());
	}

	internal override SPWebPartPageComponent CreateWebPartPageComponent()
	{
		if (IsForm)
		{
			return new SPListFormWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
		}
		return base.CreateWebPartPageComponent();
	}

	internal bool ShowRibbon()
	{
		if (base.Web.UIVersion > 3 && IsForm && DataSource is SPDataSource && ItemContext != null && !ItemContext.InSavePostBack && ItemContext.FormContext != null && ItemContext.FormContext.Form != null)
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		_onLoadFired = true;
		RegisterFilterCallback();
		if (InitialAsyncDataFetch)
		{
			dfwpWPQual = "DFWP_" + ClientID;
			dfwpWPDiv = "DFWPDiv_" + ClientID;
			sCallBackFunctionInvocation = Page.ClientScript.GetCallbackEventReference(this, "arg", dfwpWPQual + "_DFWPClientCallBack", "'" + dfwpWPDiv + "'", "OnError", useAsync: true);
			SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), dfwpWPQual + "_DFWPClientCallBack", GetScriptForFetchDataCallBack());
			SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), "OnError", GetScriptForOnDataFetchError());
		}
		base.OnLoad(e);
		Page.PreRenderComplete += TrimFormRibbons;
		if (Page.IsPostBack)
		{
			string text = (string)ViewState["PreviousConnectionNameFromClick"];
			if (text != null && text.Length > 0)
			{
				RemoveUnneededProviderConnections(text);
			}
		}
	}

	private string GetScriptForFetchDataCallBack()
	{
		return "                 \r\n                        function " + dfwpWPQual + "_pageReady()\r\n                        {\r\n                             if (typeof(EscapeFormAction) == \"function\")\r\n                                EscapeFormAction();\r\n                             var arg='__fetchData'; \r\n                             if(document.getElementById('" + dfwpWPDiv + "') != null)\r\n                             {\r\n                                 " + sCallBackFunctionInvocation + ";\r\n                             }\r\n                        \r\n                        }                             \r\n\r\n                        function " + dfwpWPQual + "_DFWPClientCallBack(htmlToRender, context) \r\n                        {\r\n                            var displayDiv = document.getElementById('" + dfwpWPDiv + "');\r\n                            if(displayDiv != null)\r\n                            {\r\n                                displayDiv.innerHTML=htmlToRender;\r\n                            }\r\n                            if (typeof(RefreshInplViewState) == \"function\")\r\n                                RefreshInplViewState();\r\n                        }                        \r\n\r\n                        " + dfwpWPQual + "_pageReady();";
	}

	private string GetScriptForOnDataFetchError()
	{
		string scriptLiteralToEncode = FormatErrorMessage(WebPartPageResource.GetString("DataViewBadXslXmlText"));
		return "\r\n                function OnError(message, context) \r\n                {\r\n                    var webpartDiv = document.getElementById(context);\r\n                    webpartDiv.innerHTML = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "'; \r\n                }";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (base.WebPartManager == null)
		{
			ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
			HtcMenuClientFiles.RegisterScript(Page);
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(SPWebPartManager), "OpenWebPartMenu", scriptBuilder.ScriptText);
		}
		if (_postbackParams != null && _postbackParams.Collection["dvt_inlineedit"] != null)
		{
			SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), "dvt_inlineedit", string.Concat("_inlineEditString = '", _postbackParams.Collection["dvt_inlineedit"], "';"));
		}
		ScriptLink.RegisterOnDemand(Page, "sp.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "sp.runtime.js", localizable: false);
		ScriptLink.RegisterOnDemand(Page, "datepicker.js", localizable: false);
		string text = "onLoadEventHandlerForDFWP";
		if (AsyncRefresh && !SPPageContentManager.IsClientScriptBlockRegistered(Page, text))
		{
			ScriptLink.RegisterCore(Page, defer: true);
			ScriptBuilder scriptBuilder2 = new ScriptBuilder(includeScriptTags: false);
			scriptBuilder2.DeferScript = false;
			scriptBuilder2.AddVariable("onLoadEvent", "window.onload");
			ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder2.AddFunction(text);
			scriptFunction.AddStatement("if(onLoadEvent)  { onLoadEvent(); }");
			scriptFunction.AddStatement("if (typeof(_spBodyOnLoadWrapper) != 'undefined' && typeof(_spBodyOnLoadCalled) != 'undefined' && !_spBodyOnLoadCalled) _spBodyOnLoadWrapper();");
			scriptBuilder2.AddStatement("window.onload = " + text + ";");
			SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), text, scriptBuilder2.ScriptText);
		}
		text = "initPageRequestManagerForDFWP";
		if (AsyncRefresh && !SPPageContentManager.IsClientScriptBlockRegistered(Page, text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("_spBodyOnLoadFunctionNames.push('");
			stringBuilder.Append(text);
			stringBuilder.Append("');\n");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(DataFormWebPart), text, stringBuilder.ToString());
		}
		if (RequiresDataBinding)
		{
			EnsureChildControls();
		}
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null && ShowRibbon())
		{
			current.CommandUIVisible = true;
			current.EnableVisibilityContext("WSSNonSpecialFormVisibilityContext");
			current.Minimized = false;
			if (PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				current.MakeTabAvailable("Ribbon.ListForm.Display", "WSSNonSpecialFormVisibilityContext");
				current.InitialTabId = "Ribbon.ListForm.Display";
			}
			else
			{
				current.MakeTabAvailable("Ribbon.ListForm.Edit", "WSSNonSpecialFormVisibilityContext");
				current.InitialTabId = "Ribbon.ListForm.Edit";
			}
			current.ServerRendered = true;
			current.Minimized = false;
			current.TrimById("Ribbon.FormatText.PageState");
			string script = "\r\n                    var topBar = document.getElementById(\"listFormToolBarTop\");\r\n                    if (topBar != null)\r\n                        topBar.style.display = \"none\";";
			SPPageContentManager.RegisterStartupScript(Page, typeof(ListFormWebPart), "toolbarbuttons", script);
			ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
			ScriptLink.RegisterOnDemand(Page, "core.js", Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel < 15);
			ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
		}
	}

	private void TrimFormRibbons(object sender, EventArgs e)
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || toolbarTrimmedRibbonIds == null)
		{
			return;
		}
		foreach (string toolbarTrimmedRibbonId in toolbarTrimmedRibbonIds)
		{
			current.TrimById(toolbarTrimmedRibbonId);
		}
	}

	protected void ForceTransformRerun()
	{
		base.ChildControlsCreated = false;
		RequiresDataBinding = true;
		if (!_viewClicked)
		{
			_receivedConsumers.Clear();
			_nameValuesFromClick.Clear();
		}
	}

	private void ClearFormMetaData()
	{
		DataBindingsById = null;
		DataBindingsByKey = null;
		_validatorsAreValid = null;
		Validators = null;
		foreach (SPContext value in FormContexts.Values)
		{
			value.ResetItem();
		}
		if (_onLoadFired)
		{
			ViewState.Remove("OriginalValues");
		}
	}

	public override void AddDataBinding(string op, string controlId, string propertyName, string eventName, string keyField, string keyValue, string dataField)
	{
		DataBindingInfo dataBindingInfo = new DataBindingInfo(op, propertyName, eventName, keyField, keyValue, dataField);
		DataBindingsById.Add(controlId, dataBindingInfo);
		switch (dataBindingInfo.Op)
		{
		case OpType._opUpdate:
			if (keyValue != null && !string.IsNullOrEmpty(eventName))
			{
				List<DataBindingInfo> list = DataBindingsByKey[keyValue] as List<DataBindingInfo>;
				if (list == null)
				{
					list = new List<DataBindingInfo>();
					DataBindingsByKey.Add(keyValue, list);
				}
				list.Add(dataBindingInfo);
			}
			break;
		case OpType._opInsert:
			if (!string.IsNullOrEmpty(eventName))
			{
				InsertBindings.Add(dataBindingInfo);
			}
			break;
		case OpType._opDelete:
			break;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void DataBind()
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "DataBinding DataFormWebPart ({0})", new object[1] { WebPart.GetEffectiveTitleUnencoded(this) }), TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (!AreAllConsumerInterfacesFulfilled())
			{
				_deferredXSLTBecauseOfConnections = true;
			}
			else if (RequiresDataBinding)
			{
				PerformSelect();
			}
		}
	}

	public void ForceDataBind()
	{
		ForceDataBind(deferXsltTransform);
	}

	public void ForceDataBind(bool bDefer)
	{
		calledForceDataBind = true;
		ForceTransformRerun();
		deferXsltTransform = bDefer;
		DataBind();
		deferXsltTransform = true;
		EnsureChildControls();
	}

	private void EnsureDataBound()
	{
		if (RequiresDataBinding)
		{
			DataBind();
		}
	}

	private void PerformSelect()
	{
		OnDataBinding(EventArgs.Empty);
		SetDataSourceProperties();
		PrepareAndPerformTransform(deferXsltTransform);
		RequiresDataBinding = false;
		OnDataBound(EventArgs.Empty);
	}

	protected virtual bool PopulateFileHashDetails(Hashtable fileHashTable)
	{
		if (fileHashTable == null)
		{
			return false;
		}
		if (_xslFileHashUptodate)
		{
			return true;
		}
		Hashtable hashtable = new Hashtable();
		fileHashLock.AcquireReaderLock(-1);
		try
		{
			IDictionaryEnumerator enumerator = fileHashTable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (!(enumerator.Key is string text))
				{
					return false;
				}
				string output = null;
				if (!TryToGetFileAndTimeLevelFromDatabase(new Uri(text, UriKind.Absolute), out output, out var modifiedTime, out var level))
				{
					return false;
				}
				hashtable[text] = new Pair(modifiedTime, level);
			}
		}
		finally
		{
			fileHashLock.ReleaseReaderLock();
		}
		fileHashLock.AcquireWriterLock(-1);
		try
		{
			IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
			while (enumerator.MoveNext())
			{
				fileHashTable[enumerator.Key] = enumerator.Value;
			}
		}
		finally
		{
			fileHashLock.ReleaseWriterLock();
		}
		return true;
	}

	internal virtual string GetXSLLinkKey(string xslLink)
	{
		return "DfwpXslCache" + GetFullURLPath(xslLink);
	}

	protected virtual bool HandleRuntimeException(Exception ex)
	{
		return false;
	}

	protected virtual bool HandleXslException(Exception ex)
	{
		return false;
	}

	protected virtual bool HandleGeneralException(Exception e, out string msg)
	{
		return HandleGeneralExceptionInner(base.Web, SPList, e, out msg);
	}

	internal static bool HandleGeneralExceptionInner(SPWeb web, SPList list, Exception e, out string msg)
	{
		Exception ex = e;
		msg = string.Empty;
		ULS.SendTraceTag(943284529u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", "Error while executing web part: " + e.ToString());
		while (ex != null)
		{
			if (ex is NeedSsoCredentialsException)
			{
				msg = DataViewWebPart.RenderSsoNeedsCredentialsUI(((NeedSsoCredentialsException)ex).GetCredsUrl);
				break;
			}
			if (ex is NeedHybridSsoCredentialsException)
			{
				msg = DataViewWebPart.RenderHybridSsoNeedsCredentialsUI(((NeedHybridSsoCredentialsException)ex).GetCredsUrl);
				break;
			}
			if (ex is UnauthorizedAccessException || ex is SecureStoreCredentialsNotFoundException)
			{
				msg = SPResource.GetString("RequestAccessMessage1");
				break;
			}
			if (ex is ExceededLimitException)
			{
				SPTenantLogUtility.WriteLogEntry(1001, 1, ex.Message);
				msg = SPHttpUtility.HtmlEncode(ex.Message);
				msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid") + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
				break;
			}
			if (ex is BdcException)
			{
				SPTenantLogUtility.WriteLogEntry(1001, 1, ex.Message);
			}
			else
			{
				if (ex is SecureStoreTargetApplicationNotFoundException)
				{
					msg = SPHttpUtility.HtmlEncode(ex.Message);
					msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid") + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
					break;
				}
				if (ex is SPQueryThrottledException)
				{
					msg = Microsoft.SharePoint.Utilities.SPUtility.ThrottleErrorMessage(web, list, (SPQueryThrottledException)ex);
					break;
				}
				if (ex is SPException)
				{
					msg = SPHttpUtility.HtmlEncode(ex.Message);
					msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid") + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
					break;
				}
			}
			ex = ex.InnerException;
		}
		return !string.IsNullOrEmpty(msg);
	}

	private string DfwpCacheProcessKey(Storage storage, string key)
	{
		string result = key;
		if (storage != Storage.Shared)
		{
			if (!SPUtilityInternal.IsUserAuthenticated || base.Web == null || base.Web.CurrentUser == null)
			{
				return null;
			}
			result = key + "_" + base.Web.CurrentUser.Name;
		}
		return result;
	}

	protected virtual object DfwpCacheRead(Storage storage, string key, bool forceSharedAppCache)
	{
		if (forceSharedAppCache)
		{
			string key2;
			if ((key2 = DfwpCacheProcessKey(storage, key)) == null)
			{
				return null;
			}
			return HttpContext.Current.Cache.Get(key2);
		}
		if (Utility.IsLayoutsRequest() && Page != null)
		{
			string text;
			if ((text = DfwpCacheProcessKey(storage, key)) == null)
			{
				return null;
			}
			return HttpContext.Current.Cache.Get(Page.GetType().GetHashCode() + UniqueID + text);
		}
		if (base.WebPartManager != null && base.CacheType == CacheType.CacheObject)
		{
			return PartCacheRead(storage, key);
		}
		if (WebPartHashKey.Length > 0)
		{
			string text2;
			if ((text2 = DfwpCacheProcessKey(storage, key)) == null)
			{
				return null;
			}
			return HttpContext.Current.Cache.Get(WebPartHashKey + text2);
		}
		return null;
	}

	internal DateTime GetCacheExpirationDateTime(TimeSpan delay)
	{
		try
		{
			return DateTime.Now + delay;
		}
		catch (OverflowException)
		{
			return DateTime.MaxValue;
		}
		catch (ArgumentOutOfRangeException)
		{
			return DateTime.MaxValue;
		}
	}

	protected virtual void DfwpCacheWrite(Storage storage, string key, bool forceSharedAppCache, object value, int timeoutSecs)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(timeoutSecs);
		DateTime cacheExpirationDateTime = GetCacheExpirationDateTime(timeSpan);
		string text2;
		if (forceSharedAppCache)
		{
			string key2;
			if ((key2 = DfwpCacheProcessKey(storage, key)) != null)
			{
				HttpContext.Current.Cache.Insert(key2, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
			}
		}
		else if (Utility.IsLayoutsRequest() && Page != null)
		{
			string text;
			if ((text = DfwpCacheProcessKey(storage, key)) != null)
			{
				HttpContext.Current.Cache.Insert(Page.GetType().GetHashCode() + UniqueID + text, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
			}
		}
		else if (base.WebPartManager != null && base.CacheType == CacheType.CacheObject)
		{
			PartCacheWrite(storage, key, value, timeSpan);
		}
		else if (WebPartHashKey.Length > 0 && (text2 = DfwpCacheProcessKey(storage, key)) != null)
		{
			HttpContext.Current.Cache.Insert(WebPartHashKey + text2, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
		}
	}

	private void DfwpCacheInvalidate(Storage storage, string key, bool forceSharedAppCache)
	{
		PartCacheInvalidate(storage, key);
		string text2;
		if (forceSharedAppCache)
		{
			string key2;
			if ((key2 = DfwpCacheProcessKey(storage, key)) != null)
			{
				HttpContext.Current.Cache.Remove(key2);
			}
		}
		else if (Utility.IsLayoutsRequest() && Page != null)
		{
			string text;
			if ((text = DfwpCacheProcessKey(storage, key)) != null)
			{
				HttpContext.Current.Cache.Remove(Page.GetType().GetHashCode() + UniqueID + text);
			}
		}
		else if (WebPartHashKey.Length > 0 && (text2 = DfwpCacheProcessKey(storage, key)) != null)
		{
			HttpContext.Current.Cache.Remove(WebPartHashKey + text2);
		}
	}

	internal void PrepareTransform()
	{
		webPartException = null;
		ClearFormMetaData();
		ResolveParameterBindingsToParameterValues();
		ResolveQueryStringsToParameterValues();
		ResolveParameterValuesToQueryCPBs();
		PostProcessCPBs();
		if (!HasSqlDistinctStatement())
		{
			SetSqlFilterClause((string)ParameterValues.Collection["dvt_filterfield"], (string)ParameterValues.Collection["dvt_filterval"]);
			string text = (string)ParameterValues.Collection["dvt_groupfield"];
			string text2 = (string)ParameterValues.Collection["dvt_sortfield"];
			SetAdHocSortClause(text, (string)ParameterValues.Collection["dvt_groupdir"]);
			if (string.Compare(text, text2, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				SetAdHocSortClause(text2, (string)ParameterValues.Collection["dvt_sortdir"]);
			}
		}
		ApplyFilters();
	}

	internal void PrepareAndPerformTransform()
	{
		PrepareAndPerformTransform(bDeferExecuteTransform: false);
	}

	internal void PrepareAndPerformTransform(bool bDeferExecuteTransform)
	{
		PrepareTransform();
		ApplyPagingParams();
		if (_useSQLDataSourcePaging && _pageSize > 0)
		{
			SetSqlPaging((string)ParameterValues.Collection[DVT_FIRSTROW], _pageSize);
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				try
				{
					if (IntermediateFormActions.Count > 0)
					{
						_dataNavigator = (UsingHierarchicalDataSource ? GetModifiedHierarchicalDataXPathNavigator(string.Empty) : GetModifiedFlatDataXPathNavigator());
					}
					else
					{
						_dataNavigator = GetXPathNavigator(string.Empty);
					}
				}
				catch (Exception ex)
				{
					if (!HandleRuntimeException(ex))
					{
						throw;
					}
				}
				PostQueryPagingProcess();
				try
				{
					XslCompiledTransform xslCompiledTransform = GetXslCompiledTransform();
					ULS.SendTraceTag(6624014u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "DataFormWebPart.PrepareAndPerformTransform: Finished performing GetXslCompiledTransform method.");
					m_arc = new ArgumentClassWrapper();
					m_arc.SetXmlMode();
					m_arc = ResolveParameterValuesToXsl(m_arc);
					ModifyXsltArgumentList(m_arc);
					XsltArgumentList xmlArguments = m_arc.GetXmlArguments();
					bool flag = this is XsltListViewWebPart xsltListViewWebPart && xsltListViewWebPart.IsModernUI;
					if (_dataNavigator != null && !flag)
					{
						using (new SPMonitoredScope("DataFormWebPart.PrepareAndPerformTransform: Executing method ExecuteTransform.", 100u))
						{
							ExecuteTransform(xslCompiledTransform, xmlArguments, bDeferExecuteTransform);
						}
					}
				}
				catch (Exception ex2)
				{
					if (!HandleXslException(ex2))
					{
						throw;
					}
				}
			}
			catch (Exception ex3)
			{
				Exception ex4 = (webPartException = ex3);
				if (!HandleGeneralException(ex4, out var msg))
				{
					msg = FormatErrorMessage(WebPartPageResource.GetString("DataViewBadXslXmlText"));
					msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid") + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
				}
				_partContent = msg;
				int num = 1;
				for (Exception innerException = ex4.InnerException; innerException != null; innerException = innerException.InnerException)
				{
					ULS.SendTraceTag(943284530u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", "InnerException " + num + ": " + innerException.ToString());
					num++;
				}
			}
		}
		if (this.DeferredRowDelegates != null && _rowProviderConnectedCount > 0)
		{
			if (!_viewClicked)
			{
				DisableCrossPageConnectionAboutToBeFired();
			}
			this.DeferredRowDelegates(RowData);
			_rowNotReady = false;
		}
		RevertFromEarlyFilters();
		_bParameterBindingResolved = false;
	}

	internal void ExpandXmlDefinition()
	{
		try
		{
			ArgumentClassWrapper argumentClassWrapper = new ArgumentClassWrapper();
			argumentClassWrapper.SetXmlMode();
			argumentClassWrapper = ResolveParameterValuesToXsl(argumentClassWrapper);
			ModifyXsltArgumentList(argumentClassWrapper);
		}
		catch (Exception ex)
		{
			if (!HandleRuntimeException(ex))
			{
				Exception ex2 = ex;
				while (ex2 != null && ex2.InnerException != null)
				{
					ex2 = ex2.InnerException;
				}
				_partContent = FormatErrorMessage(WebPartPageResource.GetString("DataViewBadXslXmlText"));
				int num = 1;
				for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
				{
					ULS.SendTraceTag(1919645025u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "InnerException " + num + ": " + innerException.ToString());
					num++;
				}
			}
		}
	}

	internal void DebugLoadXslCompiledTransform(XslCompiledTransform xslCompiledTransform, WSSXmlUrlResolver someXmlResolver)
	{
		using (SecurityContext.RevertToSelf())
		{
			if (File.Exists("c:\\temp\\myxsl.xsl"))
			{
				File.Delete("c:\\temp\\myxsl.xsl");
			}
			StreamWriter streamWriter = File.CreateText("c:\\temp\\myxsl.xsl");
			streamWriter.Write(XslText);
			streamWriter.Close();
			XmlTextReader xmlTextReader = new XmlTextReader("c:\\\\temp\\\\myxsl.xsl");
			try
			{
				xslCompiledTransform.Load(xmlTextReader, XsltSettings.Default, someXmlResolver);
			}
			finally
			{
				xmlTextReader.Close();
			}
		}
	}

	internal virtual XslCompiledTransform LoadXslCompiledTransform(WSSXmlUrlResolver someXmlResolver)
	{
		XslCompiledTransform xslCompiledTransform = new XslCompiledTransform(XSL_DEBUGGING_ENABLED);
		if (XSL_DEBUGGING_ENABLED)
		{
			DebugLoadXslCompiledTransform(xslCompiledTransform, someXmlResolver);
		}
		else
		{
			try
			{
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowFasterXsltCompilation) && CustomizedXsl != null)
				{
					BaseXsltInfo baseXsltInfo = GetBaseXsltInfo(SharedXsl, SharedXslHashKey);
					STransform sTransform = baseXsltInfo.DeserializeCustomXsl(CustomizedXsl);
					return sTransform.GetCompiledTransform();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7098379u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Exception while getting CustomXsl: {0}", ex);
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xslCompiledTransform.Load(xmlTextReader, XsltSettings.Default, someXmlResolver);
		}
		return xslCompiledTransform;
	}

	internal static BaseXsltInfo GetBaseXsltInfo(string xsl, string xslHashKey)
	{
		if (!_baseXsltInfo.ContainsKey(xslHashKey))
		{
			lock (g_Lock)
			{
				if (!_baseXsltInfo.ContainsKey(xslHashKey))
				{
					CloneableHashTable hashTable = new CloneableHashTable();
					XmlResolver xmlResolver = new WSSXmlUrlResolver(null, hashTable, addFileHash: true);
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xsl));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					STransform sTransform = STransform.CreateBaseTransform(xmlTextReader, XsltSettings.Default, xmlResolver, BaseGuid);
					BaseXsltInfo baseXsltInfo = new BaseXsltInfo();
					baseXsltInfo.baseXslt = sTransform;
					STransformResolver sTransformResolver = new STransformResolver();
					sTransformResolver.AddTransform(sTransform);
					baseXsltInfo.delterFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.All, sTransformResolver));
					_baseXsltInfo[xslHashKey] = baseXsltInfo;
				}
			}
		}
		return _baseXsltInfo[xslHashKey];
	}

	public virtual void FetchCustomizedXsl(out byte[] customizedXsl, out string hashKey)
	{
		customizedXsl = null;
		hashKey = string.Empty;
	}

	public virtual void SaveCustomizedXsl(byte[] customizedXsl, string hashKey)
	{
	}

	internal static string ApplyXslTransform(XPathNavigator dataNavigator, XslCompiledTransform xslCompiledTransform, XsltArgumentList xmlArguments)
	{
		string text = null;
		using MemoryStream memoryStream = new MemoryStream();
		using StreamReader streamReader = new StreamReader(memoryStream, detectEncodingFromByteOrderMarks: true);
		XmlWriterSettings xmlWriterSettings = xslCompiledTransform.OutputSettings.Clone();
		xmlWriterSettings.CheckCharacters = false;
		if (doNotEscapeUriAttributesSetter != null)
		{
			doNotEscapeUriAttributesSetter(xmlWriterSettings, arg2: true);
		}
		xslCompiledTransform.Transform(dataNavigator, xmlArguments, XmlWriter.Create(memoryStream, xmlWriterSettings), null);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return streamReader.ReadToEnd();
	}

	internal static DeltaCompilationResult GenerateCustomizedXsl(string xsl, BaseXsltInfo baseXsltInfo, string webUrl, Dictionary<string, Tuple<string, DateTime, byte>> dict = null)
	{
		if (baseXsltInfo != null)
		{
			ULS.SendTraceTag(6873571u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Entering into app domain call for generating XSL");
			DeltaCompilationResult result = AppDomainHelper.DoSerializeEx(baseXsltInfo.baseXslt, webUrl, xsl, dict, string.Empty, string.Empty, string.Empty, CustomizedXslWorker);
			ULS.SendTraceTag(6873600u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Returned from app domain call for generating XSL");
			return result;
		}
		return null;
	}

	private static DeltaCompilationResult CustomizedXslWorker(STransform baseXslt, string webUrl, string Xsl, string baseViewID, string templateType, string viewStyleID)
	{
		DeltaCompilationResult result = null;
		if (baseXslt != null)
		{
			CloneableHashTable cloneableHashTable = new CloneableHashTable();
			using WSSXmlUrlResolver wSSXmlUrlResolver = new WSSXmlUrlResolver(null, cloneableHashTable);
			wSSXmlUrlResolver._webUrl = webUrl;
			STransform graph;
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Xsl)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				graph = STransform.CreateDeltaTransform(baseViewID, templateType, viewStyleID, xmlTextReader, XsltSettings.Default, wSSXmlUrlResolver, baseXslt);
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			byte[] array = null;
			using (new BinaryReader(memoryStream))
			{
				binaryFormatter.Serialize(memoryStream, graph);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				array = new byte[memoryStream.Length];
				memoryStream.Read(array, 0, array.Length);
			}
			result = new DeltaCompilationResult(array, cloneableHashTable.GetHashKey());
		}
		return result;
	}

	private XslCompiledTransform GetXslCompiledTransform()
	{
		XslCompiledTransform xslCompiledTransform = null;
		XsltCacheEntry xsltCacheEntry = null;
		string empty = string.Empty;
		if (ShouldCacheTransform)
		{
			CloneableHashTable cloneableHashTable = (CloneableHashTable)DfwpCacheRead(Storage.Shared, "DfwpXslFilesHashCache", forceSharedAppCache: false);
			if (cloneableHashTable != null && PopulateFileHashDetails(cloneableHashTable))
			{
				empty = cloneableHashTable.GetHashKey();
				string text;
				if (XslLink != null && XslLink.Length > 0)
				{
					text = GetXSLLinkKey(XslLink) + empty;
					xsltCacheEntry = (XsltCacheEntry)DfwpCacheRead(Storage.Shared, text, forceSharedAppCache: true);
				}
				else
				{
					text = "DfwpXslCache" + empty;
					xsltCacheEntry = (XsltCacheEntry)DfwpCacheRead(Storage.Shared, text, forceSharedAppCache: false);
				}
				if (xsltCacheEntry != null)
				{
					xslCompiledTransform = xsltCacheEntry._xslCompiledTransform;
					ULS.SendTraceTag(7098380u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Xslt cache read hit with cache Hashkey: {0}", text);
				}
				else
				{
					ULS.SendTraceTag(7098381u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Xslt cache read miss with cache Hashkey: {0}", text);
				}
			}
		}
		if (XSL_DEBUGGING_ENABLED || xslCompiledTransform == null || xsltCacheEntry == null)
		{
			_hashTable = new CloneableHashTable();
			WSSXmlUrlResolver someXmlResolver = new WSSXmlUrlResolver(this, _hashTable);
			xslCompiledTransform = LoadXslCompiledTransform(someXmlResolver);
			if (ShouldCacheTransform)
			{
				if (XslLink != null && XslLink.Length > 0 && XslLink.ToLower(CultureInfo.InvariantCulture).IndexOf("/_layouts/") < 0)
				{
					_hashTable[GetFullURLPath(XslLink).AbsoluteUri] = new Pair(_xslLinkTime, _xslFileLevel);
				}
				xsltCacheEntry = new XsltCacheEntry(xslCompiledTransform, _hashTable);
				DfwpCacheWrite(Storage.Shared, "DfwpXslFilesHashCache", forceSharedAppCache: false, _hashTable, CacheXslTimeOut);
				_xslFileHashUptodate = true;
				if (PopulateFileHashDetails(_hashTable))
				{
					empty = _hashTable.GetHashKey();
					string text2;
					if (XslLink != null && XslLink.Length > 0)
					{
						text2 = GetXSLLinkKey(XslLink) + empty;
						DfwpCacheWrite(Storage.Shared, text2, forceSharedAppCache: true, xsltCacheEntry, CacheXslTimeOut);
					}
					else
					{
						text2 = "DfwpXslCache" + empty;
						DfwpCacheWrite(Storage.Shared, text2, forceSharedAppCache: false, xsltCacheEntry, CacheXslTimeOut);
					}
					ULS.SendTraceTag(7098382u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Xslt cache Write with cache Hashkey: {0}", text2);
				}
				_xslFileHashUptodate = false;
			}
		}
		return xslCompiledTransform;
	}

	private static Action<XmlWriterSettings, bool> GetDoNotEscapeAttributesSetter()
	{
		PropertyInfo property = typeof(XmlWriterSettings).GetProperty("DoNotEscapeUriAttributes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property != null)
		{
			MethodInfo setMethod = property.GetSetMethod(nonPublic: false);
			if (setMethod == null)
			{
				setMethod = property.GetSetMethod(nonPublic: true);
			}
			if (setMethod != null)
			{
				return (Action<XmlWriterSettings, bool>)Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, bool>), setMethod);
			}
		}
		return null;
	}

	private void ExecuteTransform(XslCompiledTransform xslCompiledTransform, XsltArgumentList xmlArguments, bool bDeferExecuteTransform)
	{
		if (bDeferExecuteTransform && !CanHaveServerControls)
		{
			_listView = new ListViewRenderer(xslCompiledTransform, xmlArguments, _dataNavigator);
			_partContent = string.Empty;
		}
		else
		{
			XPathNavigator dataNavigator = _dataNavigator;
			_partContent = ApplyXslTransform(dataNavigator, xslCompiledTransform, xmlArguments);
		}
	}

	protected internal virtual void EnsureList()
	{
		if (_splist != null)
		{
			return;
		}
		SPWeb sPWeb = base.Web;
		if (webId != Guid.Empty && webId != base.Web.ID && string.IsNullOrEmpty(ListName))
		{
			sPWeb = (curWeb = sPWeb.Site.OpenWeb(webId));
		}
		if (Context != null && sPWeb == null)
		{
			sPWeb = SPControl.GetContextWeb(Context);
		}
		if (sPWeb == null || (string.IsNullOrEmpty(ListName) && string.IsNullOrEmpty(ListUrl) && string.IsNullOrEmpty(ListDisplayName) && (SPContext.Current == null || SPContext.Current.List == null)))
		{
			return;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				if (string.IsNullOrEmpty(ListName))
				{
					_splist = Microsoft.SharePoint.Utilities.SPUtility.GetSPListFromName((HttpContext.Current == null) ? null : SPContext.GetContext(HttpContext.Current), sPWeb, webId, ListName, ListUrl, ListDisplayName);
				}
				else
				{
					_splist = sPWeb.Lists.ItemByInternalName(webId, ListName);
				}
				if (!base.DesignMode && _splist != null && string.IsNullOrEmpty(ListName))
				{
					ListName = _splist.ID.ToString("B");
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (ArgumentException)
			{
				try
				{
					SPListCollection sPListCollection = new SPListCollection(base.Web);
					if (!string.IsNullOrEmpty(ListName))
					{
						_splist = sPListCollection.ItemByInternalName(ListName);
					}
					else if (!string.IsNullOrEmpty(ListDisplayName))
					{
						_splist = sPListCollection[ListDisplayName];
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
	}

	protected virtual XPathNavigator GetXPathNavigator(string viewPath)
	{
		if (!_connected && !ConnectToDataSourceControl())
		{
			if (DataSourceID == null || DataSourceID.Length == 0)
			{
				return EmptyXPathNavigator;
			}
			return null;
		}
		return SingleDataSource.GetXPathNavigator(DataSource, DataSource is SqlDataSource && _forAJAXDropDown);
	}

	protected virtual bool ConnectToDataSourceControl()
	{
		if (_dataSource != null && _dataSourceFromControl)
		{
			_dataSource.DataSourceChanged -= OnDataSourceChanged;
			if (_dataSource is IHierarchicalDataSource && ((IHierarchicalDataSource)_dataSource).GetHierarchicalView(string.Empty) is UpdateableHierarchicalView updateableHierarchicalView)
			{
				updateableHierarchicalView.UpdateableHierarchicalViewChanged -= OnDataSourceViewChanged;
			}
			DataSourceView dataSourceView = _dataSource.GetView(string.Empty);
			if (dataSourceView != null)
			{
				dataSourceView.DataSourceViewChanged -= OnDataSourceViewChanged;
			}
		}
		_connected = false;
		_dataSource = null;
		_dataSource = GetDataSource();
		if (_dataSource != null)
		{
			_connected = true;
			_dataSourceFromControl = true;
			_dataSource.DataSourceChanged += OnDataSourceChanged;
			if (_dataSource is IHierarchicalDataSource && ((IHierarchicalDataSource)_dataSource).GetHierarchicalView(string.Empty) is UpdateableHierarchicalView updateableHierarchicalView2)
			{
				updateableHierarchicalView2.UpdateableHierarchicalViewChanged += OnDataSourceViewChanged;
			}
			DataSourceView dataSourceView2 = _dataSource.GetView(string.Empty);
			if (dataSourceView2 != null)
			{
				dataSourceView2.DataSourceViewChanged += OnDataSourceViewChanged;
			}
			return true;
		}
		return false;
	}

	public virtual IDataSource GetDataSource()
	{
		IDataSource dataSource = null;
		if (DataSourceID.Length != 0)
		{
			Control control = null;
			foreach (Control dataSource2 in DataSources)
			{
				if (dataSource2.ID == DataSourceID)
				{
					control = dataSource2;
					break;
				}
			}
			if (control == null)
			{
				control = FindControlInNamingContainerStack(this, DataSourceID);
			}
			if (control == null)
			{
				if (Page is WebPartPage)
				{
					throw new Exception("Control with ID \"" + DataSourceID + "\" cannot be found.");
				}
			}
			else
			{
				dataSource = control as IDataSource;
				if (dataSource == null && Page is WebPartPage)
				{
					throw new Exception("Control with ID \"" + DataSourceID + "\" is not an IDataSource.");
				}
			}
		}
		else if (DataSources.Count > 0)
		{
			dataSource = DataSources[0];
		}
		if (_splist == null && dataSource is SPDataSource)
		{
			SPDataSource sPDataSource = dataSource as SPDataSource;
			_splist = sPDataSource.List;
			if (_splist != null)
			{
				ListName = _splist.InternalName;
			}
		}
		return dataSource;
	}

	private void OnDataPropertyChanged()
	{
		RequiresDataBinding = true;
		_connected = false;
	}

	private void OnDataSourceChanged(object sender, EventArgs e)
	{
		RequiresDataBinding = true;
	}

	private void OnDataSourceViewChanged(object sender, EventArgs e)
	{
		ForceTransformRerun();
	}

	private void OnDataBound(EventArgs e)
	{
		if (base.Events[EventDataBound] is EventHandler eventHandler)
		{
			eventHandler(this, e);
		}
	}

	private void PerformUpdate()
	{
		if (UsingHierarchicalDataSource)
		{
			HierarchicalUpdate();
		}
		else
		{
			FlatUpdate();
		}
	}

	private void PerformInsertCore()
	{
		if (UsingHierarchicalDataSource)
		{
			HierarchicalInsertCore();
		}
		else
		{
			FlatInsertCore();
		}
	}

	private void HierarchicalUpdate()
	{
		if (ChangedKeys.Count > 0)
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (string key2 in ChangedKeys.Keys)
			{
				List<DataBindingInfo> list = DataBindingsByKey[key2] as List<DataBindingInfo>;
				foreach (DataBindingInfo item in list)
				{
					string key = (item.DataField.StartsWith("/") ? item.DataField : (key2 + "/" + item.DataField));
					object value = (item.HasNewValue ? item.NewValue : item.OrigValue);
					orderedDictionary[key] = value;
				}
			}
			IntermediateFormActions.Add(new HierarchicalIntermediateFormAction(OpType._opUpdate, orderedDictionary));
			ChangedKeys.Clear();
		}
		if (InsertFieldChanged)
		{
			HierarchicalInsert();
		}
	}

	private void HierarchicalInsert()
	{
		if (InsertBindings.Count > 0)
		{
			HierarchicalInsertCore();
		}
	}

	private void HierarchicalInsertCore()
	{
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		string text = null;
		foreach (DataBindingInfo insertBinding in InsertBindings)
		{
			string keyValue = insertBinding.KeyValue;
			int num = keyValue.IndexOf("[new]");
			if (num != -1)
			{
				string text2 = keyValue.Substring(0, num);
				if (text != text2)
				{
					text = text2;
					orderedDictionary.Add(text, string.Empty);
				}
				string key = text + "/" + insertBinding.DataField;
				object value = (insertBinding.HasNewValue ? insertBinding.NewValue : insertBinding.OrigValue);
				orderedDictionary[key] = value;
			}
		}
		IntermediateFormActions.Add(new HierarchicalIntermediateFormAction(OpType._opInsert, orderedDictionary));
		InsertBindings.Clear();
	}

	private void FlatUpdate()
	{
		if (ChangedKeys.Count > 0)
		{
			foreach (string key3 in ChangedKeys.Keys)
			{
				OrderedDictionary orderedDictionary = new OrderedDictionary();
				OrderedDictionary orderedDictionary2 = new OrderedDictionary();
				OrderedDictionary orderedDictionary3 = new OrderedDictionary();
				List<DataBindingInfo> list = DataBindingsByKey[key3] as List<DataBindingInfo>;
				foreach (DataBindingInfo item in list)
				{
					if (!item.HasNewValue && SPList != null && DataSource is SPDataSource)
					{
						continue;
					}
					if (orderedDictionary.Count == 0)
					{
						string[] array = item.KeyField.Split(',');
						string[] array2 = item.KeyValue.Split(',');
						for (int i = 0; i < array.Length; i++)
						{
							string key2 = UnEscapeDelims(array[i]);
							string value = UnEscapeDelims(array2[i]);
							orderedDictionary[key2] = value;
						}
					}
					string text = item.DataField;
					object obj = (item.HasNewValue ? item.NewValue : item.OrigValue);
					if (text.StartsWith("@"))
					{
						text = text.Substring(1);
					}
					if (!orderedDictionary.Contains(text))
					{
						if (DateTimeFieldNeedsFixup(text, obj) && DateTime.TryParse(obj.ToString(), DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out var result))
						{
							obj = result;
						}
						orderedDictionary2[text] = obj;
						orderedDictionary3[text] = item.OrigValue;
					}
				}
				IntermediateFormActions.Add(new FlatIntermediateFormAction(OpType._opUpdate, orderedDictionary, orderedDictionary2, orderedDictionary3));
			}
			ChangedKeys.Clear();
		}
		if (InsertFieldChanged)
		{
			FlatInsert();
		}
	}

	private void FlatInsert()
	{
		if (InsertBindings.Count > 0)
		{
			FlatInsertCore();
		}
	}

	private void FlatInsertCore()
	{
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		foreach (DataBindingInfo insertBinding in InsertBindings)
		{
			string text = insertBinding.DataField;
			object obj = (insertBinding.HasNewValue ? insertBinding.NewValue : insertBinding.OrigValue);
			if (text.StartsWith("@"))
			{
				text = text.Substring(1);
			}
			if (DateTimeFieldNeedsFixup(text, obj) && DateTime.TryParse(obj.ToString(), DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out var result))
			{
				obj = result;
			}
			orderedDictionary[text] = obj;
		}
		IntermediateFormActions.Add(new FlatIntermediateFormAction(OpType._opInsert, null, orderedDictionary, null));
		InsertBindings.Clear();
	}

	private bool CheckValidationException(Exception ex)
	{
		if (ex is SPListDataValidationException ex2 && ItemContext != null)
		{
			SPFormContext formContext = ItemContext.FormContext;
			formContext.FieldValidationFailures = ex2.FieldFailures;
			formContext.ItemValidationFailure = ex2.ItemFailure;
			return true;
		}
		if (ex is SPDuplicateValuesFoundException ex3 && ItemContext != null)
		{
			ItemContext.FormContext.UniqueFieldsWithDuplicateValues = ex3.UniqueFieldsWithDuplicateValues;
			return true;
		}
		return false;
	}

	private bool UpdateCallback(int affectedRecords, Exception ex)
	{
		if (CheckValidationException(ex))
		{
			return true;
		}
		if (ex is SPException || ex is SPFieldValidationException)
		{
			throw ex;
		}
		if (ex is InvalidOperationException)
		{
			throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
		}
		if (ex != null)
		{
			if (!HandleGeneralException(ex, out var msg))
			{
				msg = WebPartPageResource.GetString("DataFormWebPartUpdateFailed");
				msg = msg + " " + ULS.CorrelationGetVisibleID().ToString();
			}
			throw new DataFormWebPartException(msg, ex);
		}
		return true;
	}

	private bool InsertCallback(int affectedRecords, Exception ex)
	{
		if (CheckValidationException(ex))
		{
			return true;
		}
		if (ex is SPException)
		{
			throw ex;
		}
		if (ex is InvalidOperationException)
		{
			throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
		}
		if (ex != null)
		{
			if (!HandleGeneralException(ex, out var msg))
			{
				msg = WebPartPageResource.GetString("DataFormWebPartInsertFailed");
				msg = msg + " " + ULS.CorrelationGetVisibleID().ToString();
			}
			throw new DataFormWebPartException(msg, ex);
		}
		return true;
	}

	private void PerformDeleteSingleRecord(string keyField, string keyValue)
	{
		if (UsingHierarchicalDataSource)
		{
			HierarchicalDeleteSingleRecord(keyField, keyValue);
		}
		else
		{
			FlatDeleteSingleRecord(keyField, keyValue);
		}
		ForceTransformRerun();
	}

	private void HierarchicalDeleteSingleRecord(string keyField, string keyValue)
	{
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		orderedDictionary[keyValue] = null;
		IntermediateFormActions.Add(new HierarchicalIntermediateFormAction(OpType._opDelete, orderedDictionary));
	}

	private void FlatDeleteSingleRecord(string keyField, string keyValue)
	{
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		string[] array = keyField.Split(',');
		string[] array2 = keyValue.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = UnEscapeDelims(array[i]);
			string value = UnEscapeDelims(array2[i]);
			if (text.Length > 0)
			{
				orderedDictionary[text] = value;
			}
		}
		if (orderedDictionary.Count > 0)
		{
			IntermediateFormActions.Add(new FlatIntermediateFormAction(OpType._opDelete, orderedDictionary, null, null));
		}
	}

	private bool DeleteSingleRecordCallback(int affectedRecords, Exception ex)
	{
		if (ex is SPException)
		{
			throw ex;
		}
		if (ex is InvalidOperationException)
		{
			throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
		}
		if (ex != null)
		{
			if (!HandleGeneralException(ex, out var msg))
			{
				msg = WebPartPageResource.GetString("DataFormWebPartDeleteFailed");
				msg = msg + " " + ULS.CorrelationGetVisibleID().ToString();
			}
			throw new DataFormWebPartException(msg, ex);
		}
		return true;
	}

	private void PerformCommit()
	{
		if (UsingHierarchicalDataSource)
		{
			HierarchicalCommit();
		}
		else
		{
			FlatCommit();
		}
	}

	private void CleanFormStates()
	{
		ClearFormParameters();
		IntermediateFormActions.Clear();
	}

	private void PerformCancel()
	{
		CleanFormStates();
		ForceTransformRerun();
	}

	private void HierarchicalCommit()
	{
		if (!(((IHierarchicalDataSource)DataSource).GetHierarchicalView(string.Empty) is UpdateableHierarchicalView updateableHierarchicalView))
		{
			throw new NotSupportedException();
		}
		try
		{
			foreach (HierarchicalIntermediateFormAction intermediateFormAction in IntermediateFormActions)
			{
				switch (intermediateFormAction.Op)
				{
				case OpType._opUpdate:
					updateableHierarchicalView.Update(intermediateFormAction.KeysValues, NamespaceManager);
					break;
				case OpType._opInsert:
					updateableHierarchicalView.Insert(intermediateFormAction.KeysValues, NamespaceManager);
					break;
				case OpType._opDelete:
					updateableHierarchicalView.Delete(intermediateFormAction.KeysValues, NamespaceManager);
					break;
				}
			}
		}
		catch (InvalidOperationException soapException)
		{
			throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), soapException);
		}
		IntermediateFormActions.Clear();
	}

	private void FlatCommit()
	{
		DataSourceView dataSourceView = DataSource.GetView(string.Empty);
		if (dataSourceView == null)
		{
			return;
		}
		foreach (FlatIntermediateFormAction intermediateFormAction in IntermediateFormActions)
		{
			switch (intermediateFormAction.Op)
			{
			case OpType._opUpdate:
				dataSourceView.Update(intermediateFormAction.Keys, intermediateFormAction.NewValues, intermediateFormAction.OldValues, UpdateCallback);
				break;
			case OpType._opInsert:
				dataSourceView.Insert(intermediateFormAction.NewValues, InsertCallback);
				break;
			case OpType._opDelete:
				dataSourceView.Delete(intermediateFormAction.Keys, intermediateFormAction.Keys, DeleteSingleRecordCallback);
				break;
			}
		}
		IntermediateFormActions.Clear();
	}

	private bool HasSqlDistinctStatement()
	{
		if (!(DataSource is SqlDataSource { SelectCommand: var selectCommand }))
		{
			return false;
		}
		return selectCommand.IndexOf("DISTINCT") != -1;
	}

	private void SetSqlFilterParam(ref Parameter param, string paramName, string paramValue)
	{
		SqlDataSource sqlDataSource = DataSource as SqlDataSource;
		Regex regex = new Regex("[^a-zA-Z0-9_]");
		paramName = regex.Replace(paramName, "");
		foreach (Parameter selectParameter in sqlDataSource.SelectParameters)
		{
			if (selectParameter.Name == paramName)
			{
				param = selectParameter;
				break;
			}
		}
		if (param == null && paramValue != null)
		{
			param = new Parameter();
			param.Name = paramName;
			param.DefaultValue = paramValue;
			SqlSelectParameters = sqlDataSource.SelectParameters;
			sqlDataSource.SelectParameters.Add(param);
		}
		if (paramValue == "##dvt_all##")
		{
			paramValue = null;
			sqlDataSource.SelectParameters.Remove(param);
			param = null;
		}
		if (!string.IsNullOrEmpty(paramValue) && param != null)
		{
			param.DefaultValue = paramValue;
		}
	}

	private void SetSqlFilterClause(string filterField, string filterValue)
	{
		if (DataSource is SqlDataSource sqlDataSource && !string.IsNullOrEmpty(filterField) && filterValue != null)
		{
			Parameter param = null;
			SetSqlFilterParam(ref param, "FilterParam_" + filterValue, filterValue);
			if (filterField != null && filterField.Length > 0 && filterField[0] == '@')
			{
				filterField = filterField.Substring(1);
			}
			XmlDocument out_doc = null;
			if (SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out out_doc) && SqlMethods.SetWhere(out_doc, SqlMethods.BuildSimpleWhereString(filterField, param)) && SqlMethods.XmlToSqlQuery(out_doc, out var out_result))
			{
				DscText = sqlDataSource.SelectCommand;
				sqlDataSource.SelectCommand = out_result;
			}
		}
	}

	private void SetAdHocSortClause(string sortField, string sortDir)
	{
		if (string.IsNullOrEmpty(sortField))
		{
			return;
		}
		if (DataSource is SPDataSource)
		{
			string text = string.Empty;
			SPDataSource sPDataSource = DataSource as SPDataSource;
			if (sPDataSource != null)
			{
				text = sPDataSource.SelectCommand;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement xmlElement = SetAdHocSortClauseForSPDataSource(sortField, sortDir, text);
			DscText = text;
			if (sPDataSource != null)
			{
				sPDataSource.SelectCommand = xmlElement.OuterXml;
			}
			ForceTransformRerun();
		}
		else if (DataSource is SqlDataSource)
		{
			SqlDataSource sqlDataSource = DataSource as SqlDataSource;
			if (sortField != null && sortField.Length > 0 && sortField[0] == '@')
			{
				sortField = sortField.Substring(1);
			}
			XmlDocument out_doc = null;
			if (SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out out_doc) && SqlMethods.SetOrderBy(out_doc, SqlMethods.BuildSimpleOrderByString(sortField, sortDir)) && SqlMethods.Canonicalize(out_doc) && SqlMethods.XmlToSqlQuery(out_doc, out var out_result))
			{
				DscText = sqlDataSource.SelectCommand;
				sqlDataSource.SelectCommand = out_result;
			}
		}
	}

	internal static XmlElement SetAdHocSortClauseForSPDataSource(string sortField, string sortDir, string selectCommand)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(selectCommand)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDocument.NameTable);
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlNode xmlNode = documentElement.SelectSingleNode("Query", nsmgr);
		if (xmlNode == null)
		{
			xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "", "Query", "");
			xmlNode = documentElement.AppendChild(xmlNode);
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("OrderBy", nsmgr);
		if (xmlNode2 == null)
		{
			xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "OrderBy", "");
			xmlNode2 = xmlNode.AppendChild(xmlNode2);
		}
		XmlNode xmlNode3 = xmlNode2.SelectSingleNode("FieldRef", nsmgr);
		if (xmlNode3 == null || xmlNode3.Attributes["Name"] == null || xmlNode3.Attributes["Name"].Value != sortField)
		{
			xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
			xmlNode3 = xmlNode2.InsertBefore(xmlNode3, xmlNode2.FirstChild);
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
			xmlAttribute.Value = sortField;
			xmlNode3.Attributes.SetNamedItem(xmlAttribute);
		}
		XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Ascending");
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		if (string.IsNullOrEmpty(sortDir) || (sortDir.ToLower(currentCulture) != "descending" && sortDir.ToLower(currentCulture) != "false"))
		{
			xmlAttribute2.Value = "TRUE";
		}
		else
		{
			xmlAttribute2.Value = "FALSE";
		}
		xmlNode3.Attributes.SetNamedItem(xmlAttribute2);
		return documentElement;
	}

	private void SetSqlPaging(string strStartRow, int iPageSize)
	{
		if (SetSqlPaging(DataSource as SqlDataSource, strStartRow, iPageSize, out var oldSelectCommand))
		{
			DscText = oldSelectCommand;
		}
	}

	internal static bool SetSqlPaging(SqlDataSource sqlDs, string strStartRow, int iPageSize, out string oldSelectCommand)
	{
		oldSelectCommand = string.Empty;
		if (sqlDs == null)
		{
			return false;
		}
		XmlDocument out_doc = null;
		if (!SqlMethods.SqlQueryToXml(sqlDs.SelectCommand, out out_doc))
		{
			return false;
		}
		if (!SqlMethods.IsSelectStatement(out_doc) || SqlMethods.HasTopStatement(out_doc))
		{
			return false;
		}
		int num = 1;
		if (!string.IsNullOrEmpty(strStartRow))
		{
			num = int.Parse(strStartRow, CultureInfo.InvariantCulture);
		}
		if (!SqlMethods.SetTop(out_doc, SqlMethods.BuildSimpleTopString(num + iPageSize, bPercent: false, bWithTies: false)))
		{
			return false;
		}
		if (SqlMethods.XmlToSqlQuery(out_doc, out var out_result))
		{
			oldSelectCommand = sqlDs.SelectCommand;
			sqlDs.SelectCommand = out_result;
			return true;
		}
		return false;
	}

	private XPathNavigator GetModifiedHierarchicalDataXPathNavigator(string viewPath)
	{
		XmlDocument xmlDocument = (XmlDocument)SingleDataSource.GetXMLDom(DataSource, (ResultContentType)2).Clone();
		foreach (HierarchicalIntermediateFormAction intermediateFormAction in IntermediateFormActions)
		{
			switch (intermediateFormAction.Op)
			{
			case OpType._opUpdate:
				BaseXmlDataSource.UpdateOnXmlDocument(xmlDocument, intermediateFormAction.KeysValues, NamespaceManager);
				break;
			case OpType._opInsert:
				BaseXmlDataSource.InsertOnXmlDocument(xmlDocument, intermediateFormAction.KeysValues, NamespaceManager);
				break;
			case OpType._opDelete:
				BaseXmlDataSource.DeleteOnXmlDocument(xmlDocument, intermediateFormAction.KeysValues, NamespaceManager);
				break;
			}
		}
		return xmlDocument.CreateNavigator();
	}

	private XPathNavigator GetModifiedFlatDataXPathNavigator()
	{
		XmlDocument xMLDom = SingleDataSource.GetXMLDom(DataSource, (ResultContentType)2);
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		foreach (FlatIntermediateFormAction intermediateFormAction in IntermediateFormActions)
		{
			switch (intermediateFormAction.Op)
			{
			case OpType._opUpdate:
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				foreach (DictionaryEntry key in intermediateFormAction.Keys)
				{
					if (stringBuilder3.Length > 0)
					{
						stringBuilder3.Append(" and ");
					}
					stringBuilder3.Append('@');
					stringBuilder3.Append(key.Key);
					stringBuilder3.Append("='");
					stringBuilder3.Append(key.Value);
					stringBuilder3.Append('\'');
				}
				foreach (DictionaryEntry newValue in intermediateFormAction.NewValues)
				{
					StringBuilder stringBuilder4 = new StringBuilder("/dsQueryResponse/*/Row");
					stringBuilder4.Append('[');
					stringBuilder4.Append(stringBuilder3);
					stringBuilder4.Append("]/@");
					stringBuilder4.Append(newValue.Key);
					orderedDictionary.Add(stringBuilder4.ToString(), newValue.Value);
				}
				BaseXmlDataSource.UpdateOnXmlDocument(xMLDom, orderedDictionary, NamespaceManager);
				break;
			}
			case OpType._opInsert:
				orderedDictionary.Add("/dsQueryResponse/*/Row", string.Empty);
				foreach (DictionaryEntry newValue2 in intermediateFormAction.NewValues)
				{
					StringBuilder stringBuilder5 = new StringBuilder("/dsQueryResponse/*/Row");
					stringBuilder5.Append("/@");
					stringBuilder5.Append(newValue2.Key);
					orderedDictionary.Add(stringBuilder5.ToString(), newValue2.Value);
				}
				BaseXmlDataSource.InsertOnXmlDocument(xMLDom, orderedDictionary, NamespaceManager);
				break;
			case OpType._opDelete:
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (DictionaryEntry key2 in intermediateFormAction.Keys)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append('@');
					stringBuilder.Append(key2.Key);
					stringBuilder.Append("='");
					stringBuilder.Append(key2.Value);
					stringBuilder.Append('\'');
				}
				StringBuilder stringBuilder2 = new StringBuilder("/dsQueryResponse/*/Row");
				stringBuilder2.Append('[');
				stringBuilder2.Append(stringBuilder);
				stringBuilder2.Append(']');
				orderedDictionary.Add(stringBuilder2.ToString(), null);
				BaseXmlDataSource.DeleteOnXmlDocument(xMLDom, orderedDictionary, NamespaceManager);
				break;
			}
			}
			orderedDictionary.Clear();
		}
		return xMLDom.CreateNavigator();
	}

	private void ClearFormParameters()
	{
		ArrayList arrayList = new ArrayList();
		foreach (DictionaryEntry item in ParameterValues.Collection)
		{
			string text = item.Key as string;
			if (text.IndexOf("_form_") != -1)
			{
				arrayList.Add(text);
			}
		}
		foreach (string item2 in arrayList)
		{
			ParameterValues.Collection.Remove(item2);
		}
	}

	private void PerformRedirectSource()
	{
		if (SPContext.Current != null && SPContext.Current.IsPopUI)
		{
			SendResponseForPopUI();
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Source");
		if (value != null && value.Length > 0)
		{
			Microsoft.SharePoint.Utilities.SPUtility.Redirect(string.Empty, SPRedirectFlags.UseSource, Context);
		}
	}

	private void SendResponseForPopUI()
	{
		Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
		Context.Response.Flush();
		Context.Response.End();
	}

	private void PerformRedirect(string commandSubString)
	{
		if (!base.DesignMode)
		{
			Uri uri = new Uri(SPAlternateUrl.ContextUri, UnEscapeDelims(commandSubString));
			Microsoft.SharePoint.Utilities.SPUtility.Redirect(uri.AbsoluteUri, SPRedirectFlags.Trusted | SPRedirectFlags.DoNotEncodeUrl, Context);
		}
	}

	private void RecursivelyProcessChildFormControls(Control control)
	{
		if ((control is IPostBackDataHandler || control is FormField) && control.ID != null && DataBindingsById.Contains(control.ID))
		{
			DataBindingInfo dataBindingInfo = DataBindingsById[control.ID] as DataBindingInfo;
			if (!_onLoadFired)
			{
				if (OriginalValues.ContainsKey(control.ID))
				{
					AddFormControlEventHandler(control, dataBindingInfo.EventName);
					object origValue = OriginalValues[control.ID];
					dataBindingInfo.OrigValue = origValue;
				}
			}
			else
			{
				object obj = null;
				if (control is FormField)
				{
					obj = ((FormField)control).ItemFieldValue;
					if (obj != null && !IsSimpleType(obj.GetType()))
					{
						obj = obj.ToString();
					}
				}
				else
				{
					obj = GetFormControlValue(control, dataBindingInfo.PropertyName);
				}
				OriginalValues[control.ID] = obj;
			}
		}
		if (control is IValidator)
		{
			Validators.Add((IValidator)control);
		}
		if (control is FormField)
		{
			BaseFieldControl childControl = ((FormField)control).ChildControl;
			if (childControl != null)
			{
				if (childControl != null)
				{
					Validators.Add(childControl);
				}
				childControl.EnsureChildControlsInternal();
				foreach (Control control4 in childControl.TemplateContainer.Controls)
				{
					if (control4 is IValidator)
					{
						Validators.Add((IValidator)control4);
					}
				}
			}
		}
		if (control is SPControl)
		{
			return;
		}
		foreach (Control control5 in control.Controls)
		{
			RecursivelyProcessChildFormControls(control5);
		}
	}

	internal void RecursivelyAddFormFieldContext(Control control, SPContext itemContext)
	{
		if (control is FormField)
		{
			EditMode = true;
			FormField formField = control as FormField;
			if (itemContext == null && DataSource is SPDataSource)
			{
				if (FormContexts.ContainsKey(formField.ItemIdAsString))
				{
					itemContext = FormContexts[formField.ItemIdAsString];
				}
				else
				{
					itemContext = SPContext.GetContext(Context, formField.ItemIdAsString, ((IListWebPart)this).ListId, CurrentWeb);
					FormContexts[formField.ItemIdAsString] = itemContext;
				}
			}
			if (itemContext != null)
			{
				if (itemContext.FormContext.FormMode == SPControlMode.Invalid)
				{
					itemContext.FormContext.FormMode = formField.ControlMode;
				}
				if (itemContext.FormContext.OnSaveHandler == null)
				{
					itemContext.FormContext.OnSaveHandler = HandleOnSave;
				}
				formField.ItemContext = itemContext;
			}
			return;
		}
		if (control is FormComponent)
		{
			EditMode = true;
			FormComponent formComponent = control as FormComponent;
			if (DataSource is SPDataSource)
			{
				formComponent.ListId = ((IListWebPart)this).ListId;
			}
			if (itemContext != null)
			{
				formComponent.ItemContext = itemContext;
				formComponent.RenderContext = itemContext;
			}
			if (formComponent.ItemContext != null)
			{
				formComponent.ItemContext.FormContext.OnSaveHandler = HandleOnSave;
			}
			return;
		}
		if (control is ToolBarMenuButton)
		{
			ToolBarMenuButton toolBarMenuButton = control as ToolBarMenuButton;
			if (DataSource is SPDataSource)
			{
				itemContext = SPContext.GetContext(Context, ViewID, ((IListWebPart)this).ListId, CurrentWeb);
				itemContext.IsInsideDataView = true;
			}
			if (itemContext != null)
			{
				toolBarMenuButton.RenderContext = itemContext;
			}
			return;
		}
		if (control is FormToolBar)
		{
			if (itemContext != null)
			{
				FormToolBar formToolBar = control as FormToolBar;
				itemContext.FormContext.FormMode = formToolBar.ControlMode;
				formToolBar.ItemContext = itemContext;
			}
			return;
		}
		if (control is AttachmentUpload)
		{
			EditMode = true;
			if (itemContext != null)
			{
				AttachmentUpload attachmentUpload = control as AttachmentUpload;
				attachmentUpload.ItemContext = itemContext;
			}
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			RecursivelyAddFormFieldContext(control2, itemContext);
		}
	}

	internal void HandleOnSave(object sender, EventArgs e)
	{
		PerformUpdate();
		PerformCommit();
		CleanFormStates();
	}

	internal void HandleChangedField(object sender, EventArgs e)
	{
		Control control = sender as Control;
		if (control != null)
		{
			while (control.ID == null)
			{
				control = control.Parent;
			}
			if (!(DataBindingsById[control.ID] is DataBindingInfo { HasNewValue: false } dataBindingInfo))
			{
				return;
			}
			object formControlValue = GetFormControlValue(control, dataBindingInfo.PropertyName);
			if (((formControlValue == null && dataBindingInfo.OrigValue == null) || (formControlValue != null && formControlValue.Equals(dataBindingInfo.OrigValue)) || (formControlValue != null && dataBindingInfo.OrigValue != null && string.Equals(formControlValue.ToString(), dataBindingInfo.OrigValue.ToString()))) && (!(sender is BaseFieldControl) || ((BaseFieldControl)sender).ControlMode == SPControlMode.Edit))
			{
				return;
			}
			dataBindingInfo.NewValue = formControlValue;
			dataBindingInfo.HasNewValue = true;
			switch (dataBindingInfo.Op)
			{
			case OpType._opUpdate:
				if (!ChangedKeys.Contains(dataBindingInfo.KeyValue))
				{
					ChangedKeys.Add(dataBindingInfo.KeyValue, null);
				}
				break;
			case OpType._opInsert:
				InsertFieldChanged = true;
				break;
			case OpType._opDelete:
				break;
			}
		}
		else
		{
			if (!(sender is Triplet triplet))
			{
				return;
			}
			string op = (((SPControlMode)triplet.First == SPControlMode.Edit) ? "u" : "i");
			if (!(triplet.Third is Pair pair))
			{
				return;
			}
			DataBindingInfo dataBindingInfo2 = new DataBindingInfo(op, string.Empty, string.Empty, string.Empty, pair.First as string, (string)triplet.Second);
			dataBindingInfo2.NewValue = pair.Second as string;
			dataBindingInfo2.OrigValue = null;
			dataBindingInfo2.HasNewValue = true;
			if (dataBindingInfo2.Op == OpType._opUpdate)
			{
				if (dataBindingInfo2.KeyValue != null)
				{
					List<DataBindingInfo> list = DataBindingsByKey[dataBindingInfo2.KeyValue] as List<DataBindingInfo>;
					if (list == null)
					{
						list = new List<DataBindingInfo>();
						DataBindingsByKey.Add(dataBindingInfo2.KeyValue, list);
					}
					list.Add(dataBindingInfo2);
				}
			}
			else if (dataBindingInfo2.Op == OpType._opInsert)
			{
				InsertFieldChanged = true;
				InsertBindings.Add(dataBindingInfo2);
			}
		}
	}

	private object GetFormControlValue(Control control)
	{
		if (DataBindingsById[control.ID] is DataBindingInfo dataBindingInfo)
		{
			return GetFormControlValue(control, dataBindingInfo.PropertyName);
		}
		return null;
	}

	private object GetFormControlValue(Control control, string propertyName)
	{
		if (control is FormField)
		{
			return ((FormField)control).Value;
		}
		if (propertyName != null)
		{
			PropertyInfo property = control.GetType().GetProperty(propertyName);
			if (property != null)
			{
				MethodInfo getMethod = property.GetGetMethod();
				if (getMethod != null)
				{
					return getMethod.Invoke(control, null);
				}
			}
		}
		return null;
	}

	private void ClearNonFormFieldControlValues()
	{
		foreach (object key in DataBindingsById.Keys)
		{
			Control control = FindControl((string)key);
			if (control != null && !(control is FormField))
			{
				try
				{
					SetFormControlValue(control, null);
				}
				catch (ArgumentException)
				{
				}
			}
		}
	}

	private void SetFormControlValue(Control control, object propertyValue)
	{
		if (DataBindingsById[control.ID] is DataBindingInfo dataBindingInfo)
		{
			SetFormControlValue(control, dataBindingInfo.PropertyName, propertyValue);
		}
	}

	private void SetFormControlValue(Control control, string propertyName, object propertyValue)
	{
		if (control is FormField formField)
		{
			formField.Value = propertyValue;
		}
		else
		{
			if (propertyName == null)
			{
				return;
			}
			PropertyInfo property = control.GetType().GetProperty(propertyName);
			if (property != null)
			{
				MethodInfo setMethod = property.GetSetMethod();
				if (setMethod != null)
				{
					setMethod.Invoke(control, new object[1] { propertyValue });
				}
			}
		}
	}

	private void AddFormControlEventHandler(Control control, string eventName)
	{
		if (control is FormField)
		{
			((FormField)control).ValueChanged += HandleChangedField;
		}
		else
		{
			if (eventName == null)
			{
				return;
			}
			EventInfo eventInfo = control.GetType().GetEvent(eventName);
			if (eventInfo != null)
			{
				MethodInfo addMethod = eventInfo.GetAddMethod();
				if (addMethod != null)
				{
					object[] parameters = new object[1]
					{
						new EventHandler(HandleChangedField)
					};
					addMethod.Invoke(control, parameters);
				}
			}
		}
	}

	private string UnEscapeDelims(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str);
		stringBuilder.Replace("_x002C_", ",");
		stringBuilder.Replace("_x003D_", "=");
		stringBuilder.Replace("_x003B_", ";");
		stringBuilder.Replace("_x0027_", "'");
		stringBuilder.Replace("_x007B_", "{");
		stringBuilder.Replace("_x007D_", "}");
		stringBuilder.Replace("_x0022_", "\"");
		return stringBuilder.ToString();
	}

	private bool DateTimeFieldNeedsFixup(string fieldname, object fieldValue)
	{
		if (SPList != null && DataSource is SPDataSource && !string.IsNullOrEmpty(fieldname) && fieldValue != null)
		{
			SPField field = SPList.Fields.GetField(fieldname);
			if (field != null && field.FieldValueType == typeof(DateTime) && fieldValue.GetType() == typeof(string))
			{
				return true;
			}
		}
		return false;
	}

	private string P2PConnDecode(string encoded)
	{
		return P2PConnDecode(encoded, expanded: false);
	}

	private string P2PConnDecode(string encoded, bool expanded)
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
				case "&22":
					if (expanded)
					{
						stringBuilder.Append('"');
						i += 2;
					}
					break;
				case "&3C":
					if (expanded)
					{
						stringBuilder.Append("<");
						i += 2;
					}
					break;
				case "&3E":
					if (expanded)
					{
						stringBuilder.Append(">");
						i += 2;
					}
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

	protected virtual Dictionary<string, Tuple<string, DateTime, byte>> GetKnownXsl()
	{
		return null;
	}

	protected virtual void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		if (!string.IsNullOrEmpty(XmlDefinition) || !string.IsNullOrEmpty(XmlDefinitionLink))
		{
			argList.AddParameter("XmlDefinition", string.Empty, ListViewXmlDom);
		}
		RegisterPageManager(argList.XslArguments);
		RegisterPageManager(argList.XmlArguments);
	}

	protected internal ArgumentClassWrapper ResolveParameterValuesToXsl(ArgumentClassWrapper argList)
	{
		DataFormDdwRuntime runTime = RunTime;
		if (IsMondoCAMLWebPart())
		{
			if (!IsGhosted && SPList != null)
			{
				if (SPList.Forms[PAGETYPE.PAGE_NEWFORM] != null)
				{
					base.FormUrl["newform"] = SPList.Forms[PAGETYPE.PAGE_NEWFORM].Url;
				}
				if (SPList.Forms[PAGETYPE.PAGE_EDITFORM] != null)
				{
					base.FormUrl["editform"] = SPList.Forms[PAGETYPE.PAGE_EDITFORM].Url;
				}
				if (SPList.Forms[PAGETYPE.PAGE_DISPLAYFORM] != null)
				{
					base.FormUrl["displayform"] = SPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
				}
			}
			ResolveMondoCAMLParamValues(argList.GetXmlArguments(), runTime);
		}
		argList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v2/DataView/runtime", runTime);
		if (ParameterValues.Collection.Count == 0)
		{
			return argList;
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
			ParameterValues.Set("dvt_curselkey", string.Empty);
		}
		foreach (object item in ParameterValues.Collection)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			string localName = (string)dictionaryEntry.Key;
			string text = (string)dictionaryEntry.Value;
			if (text != null)
			{
				argList.AddParameter(localName, string.Empty, text);
			}
		}
		if (argList.GetParameter("dvt_filterfields", string.Empty) == null)
		{
			argList.AddParameter("dvt_filterfields", string.Empty, FilterFields);
		}
		if (argList.GetParameter("dvt_partguid", string.Empty) == null && !string.IsNullOrEmpty(UniqueID))
		{
			argList.AddParameter("dvt_partguid", string.Empty, UniqueID);
		}
		return argList;
	}

	protected virtual void PostProcessCPBs()
	{
	}

	private void ResolveParameterValuesToQueryCPBs()
	{
		if (ParameterValues.Collection["dvt_filterfield"] != null && ParameterValues.Collection["dvt_adhocmode"] != null && ParameterValues.GetAt("dvt_adhocmode") == "false()")
		{
			ResetPagingParams();
			ParameterValues.Collection.Remove("dvt_adhocmode");
		}
	}

	internal virtual void ResolveQueryStringsToParameterValues()
	{
	}

	private void OnPageLoadComplete(object sender, EventArgs e)
	{
		if (_deferParamBinding)
		{
			_deferParamBinding = false;
			InvalidateView();
		}
	}

	internal void ResolveParameterBindingsToParameterValues(bool isDataSourceBinding = false)
	{
		if (_bParameterBindingResolved || string.IsNullOrEmpty(ParameterBindings))
		{
			return;
		}
		_bParameterBindingResolved = true;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(STARTPARAMBINDINGS + ParameterBindings + ENDPARAMBINDINGS));
		try
		{
			while (xmlTextReader.Read())
			{
				if (!(xmlTextReader.LocalName == "ParameterBinding"))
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
					if (isDataSourceBinding && string.Compare(text4, 0, "QueryString", 0, 11, StringComparison.Ordinal) != 0)
					{
						if (text != null && text2 != null && ParameterValues.Collection[text] == null)
						{
							ParameterValues.Set(text, text2);
						}
					}
					else if (string.Compare(text4, 0, "Postback", 0, 8, StringComparison.Ordinal) == 0)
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
								text5 = string.Empty;
							}
							else if (text == "dvt_filterval")
							{
								text5 = P2PConnDecode(text5);
							}
							if ((text == "dvt_sorttype" || text == "dvt_groupsorttype") && text5 != "number")
							{
								text5 = "text";
							}
							if (text == "dvt_sortdir")
							{
								char[] trimChars = new char[1] { '\'' };
								text5 = text5.Trim(trimChars);
							}
							ParameterValues.Set(text, text5);
							break;
						}
					}
					else
					{
						if (string.Compare(text4, 0, "Connection", 0, 8, StringComparison.Ordinal) == 0)
						{
							continue;
						}
						if (string.Compare(text4, 0, "Resource", 0, 8, StringComparison.Ordinal) == 0)
						{
							if (ParameterValues.Collection[text] != null)
							{
								continue;
							}
							string text6 = text4.Substring(9, text4.Length - 10);
							int num = text6.IndexOf(',');
							if (num < 0)
							{
								if (Page != null && !string.IsNullOrEmpty(Page.AppRelativeVirtualPath))
								{
									ParameterValues.Set(text, (string)HttpContext.GetLocalResourceObject(Page.AppRelativeVirtualPath, text6, null));
								}
								continue;
							}
							string text7 = text6.Substring(0, num);
							string resourceKey = text6.Substring(num + 1);
							if (string.Compare(text7, "core", StringComparison.OrdinalIgnoreCase) == 0)
							{
								ParameterValues.Set(text, Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:" + text6, "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
								continue;
							}
							if (string.Compare(text7, "spscore", StringComparison.OrdinalIgnoreCase) == 0)
							{
								ParameterValues.Set(text, Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:" + text6, "spscore", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
								continue;
							}
							string text8 = (string)HttpContext.GetGlobalResourceObject(text7, resourceKey, CultureInfo.CurrentUICulture);
							int num2 = ((!string.IsNullOrEmpty(text8)) ? text8.IndexOf("<ListProperty Select=\"Title\" HTMLEncode=\"TRUE\" />", StringComparison.Ordinal) : 0);
							if (num2 > 0 && SPList != null)
							{
								string text9 = text8.Substring(0, num2) + SPList.Title + text8.Substring(num2 + "<ListProperty Select=\"Title\" HTMLEncode=\"TRUE\" />".Length);
								text8 = text9;
							}
							ParameterValues.Set(text, text8);
						}
						else if (string.Compare(text4, 0, "CAMLVariable", 0, 12, StringComparison.Ordinal) == 0)
						{
							if (text == "Today")
							{
								ParameterValues.Set(text, DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
								break;
							}
							if (text == "UserID" && base.Web != null)
							{
								if (SPUtilityInternal.IsUserAuthenticated)
								{
									ParameterValues.Set(text, (base.Web.CurrentUser == null) ? "" : base.Web.CurrentUser.Name);
								}
								break;
							}
						}
						else if (string.Compare(text4, 0, "WPVariable", 0, 10, StringComparison.Ordinal) == 0)
						{
							string text10 = text4.Substring(11, text4.Length - 12);
							string text11 = ReplaceTokens(text10);
							if (text11 != null && text11 != text10)
							{
								ParameterValues.Set(text, text11);
								break;
							}
						}
						else if (string.Compare(text4, 0, "QueryString", 0, 11, StringComparison.Ordinal) == 0)
						{
							string name = text4.Substring(12, text4.Length - 13);
							string text12 = null;
							if (!base.IsDesignTime)
							{
								if (Page != null)
								{
									text12 = SPRequestParameterUtility.GetValue<string>(Page.Request, name);
								}
								else if (Context != null)
								{
									text12 = SPRequestParameterUtility.GetValue<string>(Context.Request, name);
								}
							}
							if (text12 != null)
							{
								ParameterValues.Set(text, text12);
								break;
							}
						}
						else if (string.Compare(text4, 0, "Form", 0, 4, StringComparison.Ordinal) == 0)
						{
							string name2 = text4.Substring(5, text4.Length - 6);
							string text13 = ((Page == null) ? null : SPRequestParameterUtility.GetValue<string>(Page.Request, name2, SPRequestParameterSource.Form));
							if (text13 != null)
							{
								ParameterValues.Set(text, text13);
								break;
							}
						}
						else if (string.Compare(text4, 0, "WPProperty", 0, 10, StringComparison.Ordinal) == 0)
						{
							try
							{
								string text14 = text4.Substring(11, text4.Length - 12);
								Type type = GetType();
								string text15 = type.InvokeMember(text14, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, this, null).ToString();
								string text16 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Portal.WebControls.RSSAggregatorWebPart, Microsoft.SharePoint.Portal, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
								{
									SPConstant.WSSCurrentStartBuildVersion.ToString(),
									"71e9bce111e9429c"
								});
								if (text15 != null && ((text14 == "FeedUrl" && type.AssemblyQualifiedName == text16) || Microsoft.SharePoint.Utilities.SPUtility.IsAllowedWPProperty(type.AssemblyQualifiedName, text14)))
								{
									ParameterValues.Set(text, text15);
									break;
								}
								ULS.SendTraceTag(8741659u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "WPProperty has been blocked for security reason. blocked AssemblyQualifiedName is {0} | blocked property name is {1}", type.AssemblyQualifiedName, text14);
							}
							catch (Exception)
							{
							}
						}
						else
						{
							if (string.Compare(text4, 0, "Control", 0, 7, StringComparison.Ordinal) != 0)
							{
								continue;
							}
							int num3 = text4.IndexOf(',');
							string text17;
							string text18;
							if (num3 >= 0)
							{
								text17 = text4.Substring(8, num3 - 8);
								text18 = text4.Substring(num3 + 1, text4.Length - num3 - 2);
								text18 = text18.Trim();
							}
							else
							{
								text17 = text4.Substring(8, text4.Length - 9);
								text18 = "Text";
							}
							Control control = FindControlInNamingContainerStack((base.Zone != null) ? ((Control)base.Zone) : ((Control)this), text17);
							if (control == null)
							{
								SPWebPartManager webPartManager = base.WebPartManager;
								if (webPartManager != null)
								{
									foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in webPartManager.WebParts)
									{
										if (webPart is WikiContentWebpart wikiContentWebpart)
										{
											control = wikiContentWebpart.FindControl(text17);
											if (control != null)
											{
												break;
											}
										}
									}
								}
							}
							if (control == null)
							{
								continue;
							}
							if (Page != null && Page.IsPostBack && !_onLoadFired)
							{
								Page.LoadComplete += OnPageLoadComplete;
								_deferParamBinding = true;
								continue;
							}
							Type type2 = control.GetType();
							PropertyInfo[] properties = type2.GetProperties();
							PropertyInfo[] array3 = properties;
							foreach (PropertyInfo propertyInfo in array3)
							{
								if (string.Equals(propertyInfo.Name, text18, StringComparison.InvariantCultureIgnoreCase) && propertyInfo.CanRead)
								{
									object value = propertyInfo.GetValue(control, null);
									if (value != null)
									{
										ParameterValues.Set(text, value.ToString());
										break;
									}
								}
							}
						}
					}
				}
				if (text != null && text2 != null && ParameterValues.Collection[text] == null)
				{
					ParameterValues.Set(text, text2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	[SPConnectionProvider("DataFormWebPartRowProviderConnectionPointDisplayName", "DFWP Row Provider ID", typeof(DataFormProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IWebPartRow GetProviderInterface()
	{
		_rowProviderConnectedCount++;
		EnsureNecessaryFields();
		return this;
	}

	internal virtual void EnsureNecessaryFields()
	{
	}

	public virtual bool ShouldProvideRows()
	{
		return true;
	}

	internal PropertyDescriptorCollection GetSchema(DataRowView view)
	{
		PropertyDescriptorCollection propertyDescriptorCollection = null;
		try
		{
			propertyDescriptorCollection = TypeDescriptor.GetProperties(view);
		}
		catch (Exception)
		{
			return new PropertyDescriptorCollection(null);
		}
		PropertyDescriptorCollection propertyDescriptorCollection2 = new PropertyDescriptorCollection(null);
		foreach (PropertyDescriptor item in propertyDescriptorCollection)
		{
			DataFormFieldInfo dataFormFieldInfo = (DataFormFieldInfo)XPathToFieldInfoMapFromDataFields[item.Name];
			if (dataFormFieldInfo != null)
			{
				string fieldDisplayName = dataFormFieldInfo.FieldDisplayName;
				if (!string.IsNullOrEmpty(fieldDisplayName))
				{
					propertyDescriptorCollection2.Add(new SPPropertyDescriptor(item, fieldDisplayName, dataFormFieldInfo.IsFieldLookup));
				}
			}
		}
		return propertyDescriptorCollection2;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartRow.GetRowData(RowCallback callback)
	{
		GetRowData(callback);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected void GetRowData(RowCallback callback)
	{
		if (!base.ChildControlsCreated && string.IsNullOrEmpty(_partContent) && _rowProviderConnectedCount > 0 && !_viewClicked && (FireInitialRow || this is BaseXsltListWebPart))
		{
			DeferredRowDelegates += callback;
			_rowNotReady = true;
		}
		else if (_viewClicked || !IsCrossPageConnectionAboutToBeFired())
		{
			callback(RowData);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	bool IConnectionData.GetRequiresData()
	{
		return _rowNotReady;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IConnectionData.GetData()
	{
		if (AreAllConsumerInterfacesFulfilled() && this.DeferredRowDelegates != null)
		{
			EnsureChildControls();
		}
	}

	protected bool IsCrossPageConnectionAboutToBeFired()
	{
		IDictionaryEnumerator enumerator = _receivedConsumers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPWebPartConnection sPWebPartConnectionByID = GetSPWebPartConnectionByID((string)enumerator.Key);
			if (sPWebPartConnectionByID != null && sPWebPartConnectionByID.IsCrossPage)
			{
				return true;
			}
		}
		return false;
	}

	protected void DisableCrossPageConnectionAboutToBeFired()
	{
		IDictionaryEnumerator enumerator = _receivedConsumers.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPWebPartConnection sPWebPartConnectionByID = GetSPWebPartConnectionByID((string)enumerator.Key);
			if (sPWebPartConnectionByID != null && sPWebPartConnectionByID.IsCrossPage)
			{
				sPWebPartConnectionByID.IsEnabled = false;
			}
		}
	}

	protected SPWebPartConnection GetSPWebPartConnectionByID(string connectionID)
	{
		SPWebPartManager webPartManager = base.WebPartManager;
		if (webPartManager == null || string.IsNullOrEmpty(connectionID))
		{
			return null;
		}
		for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
		{
			SPWebPartConnection sPWebPartConnection = webPartManager.SPWebPartConnections[i];
			if (sPWebPartConnection.ConsumerID.Equals(connectionID) && (sPWebPartConnection.ConsumerID.Equals(ID) || sPWebPartConnection.ProviderID.Equals(ID)))
			{
				return sPWebPartConnection;
			}
		}
		return null;
	}

	[SPConnectionConsumer("DataFormWebPartParamConsumerConnectionPointDisplayName", "DFWP Parameter Consumer ID", typeof(DataFormConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetConnectedParametersProvider(IWebPartParameters provider)
	{
		_connectedParametersProviders.Add(provider);
		if (provider != null)
		{
			provider.SetConsumerSchema(ParametersPropertyDescriptorCollection);
			provider.GetParametersData(GetParametersData);
		}
	}

	public virtual bool ShouldConsumeParameters()
	{
		return true;
	}

	public void GetParametersData(IDictionary parametersData)
	{
		_receivedParametersData.Add(parametersData);
		if (AreAllConsumerInterfacesFulfilled())
		{
			ApplyReceivedConsumerData();
		}
	}

	protected void ApplyReceivedParametersData()
	{
		foreach (IDictionary receivedParametersDatum in _receivedParametersData)
		{
			if (receivedParametersDatum == null)
			{
				continue;
			}
			foreach (string key in receivedParametersDatum.Keys)
			{
				if (receivedParametersDatum[key] == null)
				{
					continue;
				}
				string value = receivedParametersDatum[key].ToString();
				if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
				{
					ParameterValues.Set(key, value);
					if (string.Compare(key, "ListItemId", StringComparison.OrdinalIgnoreCase) == 0 && DataSource is SPDataSource sPDataSource)
					{
						sPDataSource.ResetListItemID();
					}
				}
			}
		}
	}

	[SPConnectionConsumer("DataFormWebPartFilterConsumerConnectionPointDisplayName", "DFWP Filter Consumer ID", typeof(DataFormConsumerConnectionPoint), AllowsMultipleConnections = true)]
	public void SetConnectedFilterProvider(IWebPartParameters provider)
	{
		_connectedFilterProviders.Add(provider);
		if (provider != null)
		{
			provider.SetConsumerSchema(FilterPropertyDescriptorCollection);
			provider.GetParametersData(GetFilterData);
		}
	}

	public void GetFilterData(IDictionary parametersData)
	{
		_receivedFilterData.Add(parametersData);
		if (AreAllConsumerInterfacesFulfilled())
		{
			ApplyReceivedConsumerData();
		}
	}

	protected void ApplyReceivedConsumerData()
	{
		ApplyReceivedParametersData();
		ApplyReceivedFilterData();
		ForceTransformRerun();
		if (_deferredXSLTBecauseOfConnections)
		{
			EnsureChildControls();
		}
	}

	protected bool AreAllConsumerInterfacesFulfilled()
	{
		if (_connectedParametersProviders.Count == _receivedParametersData.Count)
		{
			return _connectedFilterProviders.Count == _receivedFilterData.Count;
		}
		return false;
	}

	protected void ApplyReceivedFilterData()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (IDictionary receivedFilterDatum in _receivedFilterData)
		{
			if (receivedFilterDatum == null)
			{
				continue;
			}
			foreach (string key in receivedFilterDatum.Keys)
			{
				if (receivedFilterDatum[key] == null)
				{
					continue;
				}
				string text2 = key;
				string text3 = receivedFilterDatum[text2].ToString();
				if (SPList != null && !string.IsNullOrEmpty(text2) && text2[0] == '@')
				{
					text2 = text2.Substring(1);
				}
				if (!string.IsNullOrEmpty(key) && text3 != null)
				{
					if (!FilterOperations.ContainsKey(key))
					{
						FilterOperations[key] = new FilterOperation();
					}
					FilterOperations[key].IsFromQueryString = true;
					FilterOperations[key].IsFromConnection = true;
					if (receivedFilterDatum is SPConnectionParametersDictionary sPConnectionParametersDictionary && sPConnectionParametersDictionary.ValueAttributes.Contains(key) && ((SPConnectionValueInformation)sPConnectionParametersDictionary.ValueAttributes[key]).IsValueLookupId)
					{
						FilterOperations[key].IsFieldLookupId = true;
					}
					FilterOperations[key].FilterValue = text3;
					if (!SavedFilterOperations.ContainsKey(key))
					{
						SavedFilterOperations[key] = FilterOperations[key];
					}
					dictionary.Add(text2, text3);
				}
			}
		}
		bool flag = false;
		if (dictionary.Count != ConnectionFilters.Count)
		{
			flag = true;
		}
		else
		{
			IDictionaryEnumerator dictionaryEnumerator = dictionary.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				if (!ConnectionFilters.ContainsKey((string)dictionaryEnumerator.Key) || !string.Equals(ConnectionFilters[(string)dictionaryEnumerator.Key], (string)dictionaryEnumerator.Value, StringComparison.Ordinal))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			ResetPagingParams();
			ConnectionFilters.Clear();
			IDictionaryEnumerator dictionaryEnumerator2 = dictionary.GetEnumerator();
			while (dictionaryEnumerator2.MoveNext())
			{
				ConnectionFilters.Add((string)dictionaryEnumerator2.Key, (string)dictionaryEnumerator2.Value);
			}
		}
	}

	private ArrayList GetParamBindingsForP2PDesignTime()
	{
		if (string.IsNullOrEmpty(ParameterBindings))
		{
			return null;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(STARTPARAMBINDINGS + ParameterBindings + ENDPARAMBINDINGS));
		ArrayList arrayList = new ArrayList();
		try
		{
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.LocalName == "ParameterBinding")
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
					if (text != null && text.Length > 0 && !text.StartsWith("dvt_") && (text2 == null || (text2.IndexOf("CAMLVariable") == -1 && text2.IndexOf("Resource(") == -1 && text2.IndexOf("WPProperty[") == -1)))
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
				return;
			}
			string text = array[i].Substring(0, num);
			string encoded = array[i].Substring(num + 1);
			encoded = P2PConnDecode(encoded);
			encoded = encoded.Trim();
			if (text.Length > 0 && _nameValuesFromClick[text] == null)
			{
				_nameValuesFromClick[text] = encoded;
			}
		}
		_rowData = null;
	}

	private void RemoveUnneededProviderConnections(string connectionIds)
	{
		string[] array = connectionIds.Split('#');
		if (array.Length == 0 || Page == null)
		{
			return;
		}
		SPWebPartManager webPartManager = base.WebPartManager;
		if (webPartManager == null)
		{
			return;
		}
		for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
		{
			SPWebPartConnection sPWebPartConnection = webPartManager.SPWebPartConnections[i];
			if (sPWebPartConnection.Provider != this || sPWebPartConnection.Consumer == null)
			{
				continue;
			}
			bool isEnabled = false;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].Length > 0 && sPWebPartConnection.ConsumerID.Equals(array[j]))
				{
					isEnabled = true;
					break;
				}
			}
			sPWebPartConnection.IsEnabled = isEnabled;
		}
	}

	protected override void InvalidateConnecteeViewState(Hashtable mapAlreadySeen)
	{
		if (mapAlreadySeen != null && mapAlreadySeen.ContainsKey(ID))
		{
			return;
		}
		ViewState["PreviousConnectionNameFromClick"] = null;
		ViewState["PreviousNameValuesFromClick"] = null;
		if (mapAlreadySeen == null)
		{
			mapAlreadySeen = new Hashtable();
		}
		mapAlreadySeen.Add(ID, null);
		SPWebPartManager webPartManager = base.WebPartManager;
		if (webPartManager == null)
		{
			return;
		}
		for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
		{
			SPWebPartConnection sPWebPartConnection = webPartManager.SPWebPartConnections[i];
			if (sPWebPartConnection.Provider == this && sPWebPartConnection.Consumer != null && !sPWebPartConnection.IsCrossPage && webPartManager.FindWebPartByEitherID(sPWebPartConnection.ConsumerID) is DataFormWebPart dataFormWebPart)
			{
				dataFormWebPart.InvalidateConnecteeViewState(mapAlreadySeen);
				dataFormWebPart.ResetPagingParams();
			}
		}
	}

	private bool GetNodeRowsVariable(out XmlDocument domXsl, out XmlNode nodeRowsVariable)
	{
		domXsl = new XmlDocument();
		nodeRowsVariable = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			domXsl.Load(xmlTextReader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(domXsl.NameTable);
		xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
		XmlElement documentElement = domXsl.DocumentElement;
		XmlNode xmlNode = documentElement.SelectSingleNode("xsl:template[@match='/']//xsl:call-template", xmlNamespaceManager);
		if (xmlNode == null || xmlNode.Attributes["name"] == null)
		{
			return false;
		}
		string value = xmlNode.Attributes["name"].Value;
		if (value.Length == 0)
		{
			return false;
		}
		string format = "xsl:template[@name='{0}']//xsl:variable[@name='Rows']";
		format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { value });
		nodeRowsVariable = documentElement.SelectSingleNode(format, xmlNamespaceManager);
		if (nodeRowsVariable == null || nodeRowsVariable.Attributes["select"] == null)
		{
			return false;
		}
		return true;
	}

	private bool ApplyFiltersToXSL(Dictionary<string, FilterOperation> filterOps)
	{
		if (!GetNodeRowsVariable(out var domXsl, out var nodeRowsVariable))
		{
			return false;
		}
		if (nodeRowsVariable == null || nodeRowsVariable.Attributes["select"] == null)
		{
			return false;
		}
		string text = nodeRowsVariable.Attributes["select"].Value;
		if (text.Length == 0 || filterOps.Count == 0)
		{
			return false;
		}
		foreach (string key in filterOps.Keys)
		{
			string format = "[{0} = '{1}']";
			string text2 = key;
			if (string.IsNullOrEmpty(text2) || !filterOps.ContainsKey(key))
			{
				throw new Exception();
			}
			FilterOperation filterOperation = filterOps[key];
			string text3 = filterOperation.FilterValue;
			if (text3.IndexOf('\'') != -1)
			{
				format = "[{0} = {1}]";
				text3 = text3.Replace("'", "&#8242;");
				text3 = string.Format(CultureInfo.InvariantCulture, "translate('{0}', '{1}', ${2})", new object[3] { text3, "&#8242;", "dvt_apos" });
			}
			format = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text2, text3 });
			text += format;
			XmlAttribute xmlAttribute = domXsl.CreateAttribute("select");
			xmlAttribute.Value = text;
			nodeRowsVariable.Attributes.SetNamedItem(xmlAttribute);
		}
		_cachedXSL = domXsl.OuterXml;
		_customizedXsl = null;
		return true;
	}

	internal static string EscapeEncode(string szData)
	{
		return EscapeEncode(szData, expanded: true);
	}

	internal static string EscapeEncode(string szData, bool expanded)
	{
		StringBuilder stringBuilder = new StringBuilder(szData);
		stringBuilder.Replace("&#39;", "&27");
		stringBuilder.Replace("&#59;", "&3B");
		stringBuilder.Replace("&#42;", "&2A");
		stringBuilder.Replace("&#35;", "&23");
		stringBuilder.Replace("&#92;", "&5C");
		stringBuilder.Replace("&#38;", "&26");
		stringBuilder.Replace("&lt;", "&3C");
		stringBuilder.Replace("&gt;", "&3E");
		stringBuilder.Replace("&quot;", "&22");
		if (expanded)
		{
			stringBuilder.Replace("\\", "&5c");
		}
		return stringBuilder.ToString();
	}

	internal static string EscapeEncodeDisplayName(string szData)
	{
		StringBuilder stringBuilder = new StringBuilder(szData);
		stringBuilder.Replace("&#39;", "'");
		stringBuilder.Replace("&#59;", ";");
		stringBuilder.Replace("&#42;", "*");
		stringBuilder.Replace("&#35;", "#");
		stringBuilder.Replace("&#92;", "\\");
		stringBuilder.Replace("&#38;", "&");
		stringBuilder.Replace("&lt;", "<");
		stringBuilder.Replace("&gt;", ">");
		stringBuilder.Replace("&quot;", "\"");
		stringBuilder.Replace("&amp;", "&");
		return stringBuilder.ToString();
	}

	private void RevertFromEarlyFilters()
	{
		if (DscText == null)
		{
			return;
		}
		if (DataSource is SPDataSource)
		{
			SPDataSource sPDataSource = DataSource as SPDataSource;
			sPDataSource.SelectCommand = DscText;
		}
		else if (DataSource is SqlDataSource)
		{
			SqlDataSource sqlDataSource = DataSource as SqlDataSource;
			sqlDataSource.SelectCommand = DscText;
			if (SqlSelectParameters != null)
			{
				sqlDataSource.SelectParameters.Clear();
				foreach (Parameter sqlSelectParameter in SqlSelectParameters)
				{
					sqlDataSource.SelectParameters.Add(sqlSelectParameter);
				}
				SqlSelectParameters = null;
			}
		}
		else
		{
			_cachedXSL = DscText;
			_customizedXsl = null;
		}
		DscText = null;
	}

	private void ApplyDistinctFilterForCallback(string fieldName)
	{
		try
		{
			if (DataSource is SqlDataSource)
			{
				SqlDataSource sqlDataSource = DataSource as SqlDataSource;
				XmlDocument out_doc = null;
				if (SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out out_doc) && SqlMethods.SetDistinct(out_doc, fieldName) && SqlMethods.XmlToSqlQuery(out_doc, out var out_result))
				{
					sqlDataSource.SelectCommand = out_result;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal virtual void ApplyPagingParams()
	{
		try
		{
			pageParam = null;
			if (!(DataSource is SPDataSource))
			{
				return;
			}
			ParameterCollection parameterCollection = null;
			if (DataSource is SPDataSource sPDataSource)
			{
				parameterCollection = sPDataSource.SelectParameters;
			}
			foreach (Parameter item in parameterCollection)
			{
				if (item.Name.ToLower(Thread.CurrentThread.CurrentCulture) == "startrowindex")
				{
					if (ParameterValues.Collection[DVT_FIRSTROW] != null)
					{
						item.DefaultValue = (string)ParameterValues.Collection[DVT_FIRSTROW];
					}
					else
					{
						item.DefaultValue = "0";
					}
				}
				else if (item.Name.ToLower(Thread.CurrentThread.CurrentCulture) == "nextpagedata")
				{
					pageParam = item;
					string text = (string)ParameterValues.Collection[DVT_STARTPOSITION];
					string text2 = (string)ParameterValues.Collection[DVT_FIRSTROW];
					if (string.IsNullOrEmpty(text))
					{
						pageParam.DefaultValue = "1";
						continue;
					}
					pageParam.DefaultValue = string.Format(CultureInfo.InvariantCulture, "{0}&PageFirstRow={1}", new object[2] { text, text2 });
				}
			}
		}
		catch
		{
		}
	}

	private void AddFilterLinkParam(StringBuilder sb, string paramName)
	{
		if (!string.IsNullOrEmpty(ParameterValues.GetAt(paramName)))
		{
			sb.Append(paramName);
			sb.Append('=');
			sb.Append(SPEncode.UrlEncode(ParameterValues.GetAt(paramName)));
			sb.Append('&');
		}
	}

	internal void PostQueryPagingProcess()
	{
		if (pageParam != null)
		{
			bool flag = SPList != null && SPList.BaseTemplate == SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15;
			int? num = null;
			if (SPList != null && SPList.BaseTemplate == SPListTemplateType.Comments && base.Web.UIVersion < 15 && SPRequestParameterUtility.IsNotNull(Context.Request))
			{
				num = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "ID", SPRequestParameterSource.QueryStringValues);
			}
			if (!string.IsNullOrEmpty(pageParam.DefaultValue))
			{
				string text = pageParam.DefaultValue;
				if (flag)
				{
					text = SPEncode.UrlEncode(text);
				}
				else if (num.HasValue)
				{
					text = text + "&ID=" + SPHttpUtility.UrlKeyValueEncode(num.Value);
				}
				ParameterValues.Set(DVT_NEXTPAGEDATA, text);
			}
			else
			{
				ParameterValues.Collection.Remove(DVT_NEXTPAGEDATA);
			}
			if (prevPageParam != null && !string.IsNullOrEmpty(prevPageParam.DefaultValue))
			{
				string text2 = prevPageParam.DefaultValue;
				uint num2 = 0u;
				if (GroupLimit != 0 && view != null && !view.IsGroupRender)
				{
					num2 = GroupLimit;
				}
				else if (view != null)
				{
					num2 = view.RowLimit;
				}
				if (SPRequestParameterUtility.IsNotNull(Context.Request))
				{
					int? num3 = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "PageFirstRow", SPRequestParameterSource.QueryStringValues);
					if (view != null && num3.HasValue && num3.Value <= num2 + 1)
					{
						string[] array = text2.Split('&');
						for (int i = 0; i < array.Length; i++)
						{
							if (array[i].StartsWith("pagedprev=", StringComparison.OrdinalIgnoreCase) || array[i].StartsWith("paged=", StringComparison.OrdinalIgnoreCase) || array[i].StartsWith("p_id=", StringComparison.OrdinalIgnoreCase))
							{
								array[i] = string.Empty;
							}
						}
						text2 = string.Join("&", array);
					}
				}
				if (flag)
				{
					text2 = SPEncode.UrlEncode(text2);
				}
				else if (num.HasValue)
				{
					text2 = text2 + "&ID=" + SPHttpUtility.UrlKeyValueEncode(num.Value);
				}
				ParameterValues.Set(DVT_PREVPAGEDATA, text2);
			}
			else
			{
				ParameterValues.Collection.Remove(DVT_PREVPAGEDATA);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('?');
		if (!string.IsNullOrEmpty(RootFolder))
		{
			stringBuilder.Append("RootFolder");
			stringBuilder.Append('=');
			stringBuilder.Append(SPEncode.UrlEncode(RootFolder));
			stringBuilder.Append('&');
		}
		if (FilterOperations.Count > 0)
		{
			string value = FilterOperation.EncodeAsQstring(FilterOperations);
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.Append(value);
				stringBuilder.Append('&');
			}
		}
		if (!string.IsNullOrEmpty(ParameterValues.GetAt("dvt_sortfield")))
		{
			stringBuilder.Append("SortField");
			stringBuilder.Append('=');
			stringBuilder.Append(SPEncode.UrlEncode(ParameterValues.GetAt("dvt_sortfield")));
			stringBuilder.Append('&');
		}
		if (!string.IsNullOrEmpty(ParameterValues.GetAt("dvt_sortdir")))
		{
			stringBuilder.Append("SortDir");
			stringBuilder.Append('=');
			if (string.Compare(ParameterValues.GetAt("dvt_sortdir"), "ascending", StringComparison.OrdinalIgnoreCase) == 0)
			{
				stringBuilder.Append("Asc");
			}
			else
			{
				stringBuilder.Append("Desc");
			}
			stringBuilder.Append('&');
		}
		if (ParameterValues.Collection.ContainsKey(DVT_FIRSTROW) && ParameterValues.Collection.ContainsKey(DVT_STARTPOSITION))
		{
			stringBuilder.Append(ParameterValues.Collection[DVT_STARTPOSITION]);
			stringBuilder.Append("&PageFirstRow=");
			stringBuilder.Append(string.Concat(ParameterValues.Collection[DVT_FIRSTROW], "&"));
		}
		AddFilterLinkParam(stringBuilder, "FolderCTID");
		AddFilterLinkParam(stringBuilder, "PageView");
		AddFilterLinkParam(stringBuilder, "ShowWebPart");
		AddFilterLinkParam(stringBuilder, "ShowInGrid");
		AddFilterLinkParam(stringBuilder, "MembershipGroupId");
		ParameterValues.Set(DVT_FILTERLINK, stringBuilder.ToString());
	}

	internal string ApplyFilterToSelectCommand(string selectCommand)
	{
		Dictionary<string, FilterOperation> filterOperations = FilterOperations;
		bool bCalledForceDataBind = calledForceDataBind;
		string adhocFilterName = _adhocFilterName;
		SPList sPList = SPList;
		return ApplyFilterToSelectCommandHelper(selectCommand, filterOperations, bCalledForceDataBind, adhocFilterName, sPList);
	}

	internal static string ApplyFilterToSelectCommandHelper(string selectCommand, Dictionary<string, FilterOperation> fos, bool bCalledForceDataBind, string adhocFilterName, SPList list)
	{
		if (fos.Count == 0)
		{
			return selectCommand;
		}
		if (bCalledForceDataBind)
		{
			return selectCommand;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(selectCommand)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDocument.NameTable);
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlNode xmlNode = documentElement.SelectSingleNode("Query", nsmgr);
		if (xmlNode == null)
		{
			xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "", "Query", "");
			xmlNode = documentElement.AppendChild(xmlNode);
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("Where", nsmgr);
		if (xmlNode2 == null)
		{
			xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Where", "");
			xmlNode2 = xmlNode.AppendChild(xmlNode2);
		}
		foreach (string key in fos.Keys)
		{
			string text = key;
			if (string.IsNullOrEmpty(text) || !fos.ContainsKey(text) || adhocFilterName == text)
			{
				continue;
			}
			FilterOperation filterOperation = fos[text];
			if (filterOperation.IsMultipleFilter)
			{
				continue;
			}
			string valueString = filterOperation.FilterValue;
			bool isFieldLookupId = filterOperation.IsFieldLookupId;
			string fieldType = (filterOperation.IsFieldLookupId ? "Integer" : null);
			string text2 = (string.IsNullOrEmpty(filterOperation.OperationType) ? "Eq" : filterOperation.OperationType);
			if (text2 == "In")
			{
				text2 = "Eq";
			}
			if (text.Length > 0 && text[0] == '@')
			{
				text = text.Substring(1);
			}
			if (adhocFilterName == text)
			{
				continue;
			}
			GetValueStringAndFieldType(list, text, filterOperation, ref valueString, ref fieldType);
			XmlNode xmlNode3 = null;
			if (xmlNode2.FirstChild != null)
			{
				xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
				xmlNode3 = xmlNode2.AppendChild(xmlNode3);
				xmlNode3.AppendChild(xmlNode2.FirstChild);
			}
			else
			{
				xmlNode3 = xmlNode2;
			}
			if (string.IsNullOrEmpty(valueString))
			{
				XmlNode newChild = xmlDocument.CreateNode(XmlNodeType.Element, "", "IsNull", "");
				newChild = xmlNode3.AppendChild(newChild);
				XmlNode newChild2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
				newChild2 = newChild.AppendChild(newChild2);
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
				xmlAttribute.Value = text;
				newChild2.Attributes.SetNamedItem(xmlAttribute);
				continue;
			}
			XmlNode newChild3 = xmlDocument.CreateNode(XmlNodeType.Element, "", text2, "");
			newChild3 = xmlNode3.AppendChild(newChild3);
			XmlNode newChild4 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
			newChild4 = newChild3.AppendChild(newChild4);
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Name");
			xmlAttribute2.Value = text;
			newChild4.Attributes.SetNamedItem(xmlAttribute2);
			if (isFieldLookupId)
			{
				XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("LookupId");
				xmlAttribute3.Value = "TRUE";
				newChild4.Attributes.SetNamedItem(xmlAttribute3);
			}
			XmlNode newChild5 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Value", "");
			newChild5 = newChild3.AppendChild(newChild5);
			xmlAttribute2 = xmlDocument.CreateAttribute("Type");
			xmlAttribute2.Value = fieldType;
			newChild5.Attributes.SetNamedItem(xmlAttribute2);
			valueString = valueString.Replace("&5c", "\\");
			XmlNode newChild6 = xmlDocument.CreateTextNode(valueString);
			newChild5.AppendChild(newChild6);
		}
		return documentElement.OuterXml;
	}

	private static string GetCalculatedFieldFilterValueAndType(string valueString, ref string fieldType)
	{
		int num = valueString.IndexOf('_');
		if (num > 0)
		{
			string s = valueString.Substring(0, num);
			if (ushort.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result < VariantTypeToFieldType.Length)
			{
				fieldType = VariantTypeToFieldType[result];
			}
			return valueString.Substring(num + 1);
		}
		return valueString;
	}

	internal static void GetValueStringAndFieldType(SPList list, string fieldXpath, FilterOperation op, ref string valueString, ref string fieldType, bool bMultiFilter = false)
	{
		if (list == null)
		{
			return;
		}
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldXpath, bThrowException: false);
		SPFieldCalculated sPFieldCalculated = fieldByInternalName as SPFieldCalculated;
		if (sPFieldCalculated != null)
		{
			if (bMultiFilter)
			{
				List<string> list2 = SPFieldMultiColumnValue.ParseMultiColumnValue(valueString, SPGlobal.DelimiterType.Internal, bIncludeEmpty: true);
				List<string> list3 = new List<string>();
				foreach (string item in list2)
				{
					list3.Add(GetCalculatedFieldFilterValueAndType(item, ref fieldType));
				}
				valueString = Microsoft.SharePoint.Utilities.SPUtility.ConvertMultiColumnValueToString(list3, bAddLeadingTailingDelimiter: false);
			}
			else
			{
				valueString = GetCalculatedFieldFilterValueAndType(valueString, ref fieldType);
			}
		}
		if (fieldType != null)
		{
			return;
		}
		SPFieldDecimal sPFieldDecimal = fieldByInternalName as SPFieldDecimal;
		if (fieldByInternalName != null && (fieldByInternalName.Type != SPFieldType.Invalid || sPFieldDecimal != null))
		{
			if (sPFieldCalculated != null)
			{
				fieldType = sPFieldCalculated.OutputType.ToString();
			}
			else
			{
				fieldType = fieldByInternalName.TypeAsString;
			}
			if (fieldByInternalName.IsDateTimeField)
			{
				if (DateTime.TryParse(valueString, op.IsFromConnection ? CultureInfo.CurrentCulture : CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
				{
					valueString = result.ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
				}
			}
			else if (sPFieldDecimal != null)
			{
				if (decimal.TryParse(valueString, NumberStyles.Number, op.IsFromConnection ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture, out var result2))
				{
					valueString = result2.ToString(CultureInfo.InvariantCulture);
				}
				fieldType = "Text";
			}
		}
		else
		{
			fieldType = "Text";
		}
	}

	private void ApplyFilters()
	{
		if (FilterOperations == null || FilterOperations.Count <= 0)
		{
			return;
		}
		try
		{
			if (DataSource is SPDataSource)
			{
				string text = string.Empty;
				SPDataSource sPDataSource = DataSource as SPDataSource;
				if (sPDataSource != null)
				{
					text = sPDataSource.SelectCommand;
				}
				string selectCommand = ApplyFilterToSelectCommand(text);
				DscText = text;
				if (sPDataSource != null)
				{
					sPDataSource.SelectCommand = selectCommand;
				}
				ForceTransformRerun();
			}
			else if (DataSource is SqlDataSource)
			{
				SqlDataSource sqlDataSource = DataSource as SqlDataSource;
				XmlDocument out_doc = null;
				if (!SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out out_doc))
				{
					return;
				}
				foreach (string key in FilterOperations.Keys)
				{
					string text2 = key;
					if (string.IsNullOrEmpty(text2) || !FilterOperations.ContainsKey(text2))
					{
						throw new Exception();
					}
					FilterOperation filterOperation = FilterOperations[text2];
					string filterValue = filterOperation.FilterValue;
					if (text2.Length > 0 && text2[0] == '@')
					{
						text2 = text2.Substring(1);
					}
					Parameter param = null;
					SetSqlFilterParam(ref param, "FilterParam_" + filterValue, filterValue);
					SqlMethods.SetWhere(out_doc, SqlMethods.BuildSimpleWhereString(text2, param));
				}
				if (SqlMethods.XmlToSqlQuery(out_doc, out var out_result))
				{
					DscText = sqlDataSource.SelectCommand;
					sqlDataSource.SelectCommand = out_result;
					ForceTransformRerun();
				}
			}
			else
			{
				DscText = XslText;
				if (ApplyFiltersToXSL(FilterOperations))
				{
					ForceTransformRerun();
					_bypassXSLCache = true;
				}
				else
				{
					DscText = null;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private string FormatErrorMessage(string originalError)
	{
		return string.Format(CultureInfo.InvariantCulture, "<div class=\"{0}\">{1}</div>", new string[2] { ErrorMessageClass, originalError });
	}

	public static ArrayList GetSchema(PagedDataSource dataSource)
	{
		if (dataSource == null)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		PropertyDescriptorCollection propertyDescriptorCollection = null;
		propertyDescriptorCollection = ((ITypedList)dataSource).GetItemProperties(new PropertyDescriptor[0]);
		if (propertyDescriptorCollection == null)
		{
			Type type = null;
			object obj = null;
			IEnumerable dataSource2 = dataSource.DataSource;
			Type type2 = dataSource2.GetType();
			PropertyInfo property = type2.GetProperty("Item", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, new Type[1] { typeof(int) }, null);
			if (property != null)
			{
				type = property.PropertyType;
			}
			if (type == null || type == typeof(object))
			{
				IEnumerator enumerator = dataSource.GetEnumerator();
				if (enumerator.MoveNext())
				{
					obj = enumerator.Current;
				}
				if (obj != null)
				{
					type = obj.GetType();
				}
			}
			if (obj is SPDataSourceViewResultItem && obj is SPDataSourceViewResultItem { ResultItem: not null } sPDataSourceViewResultItem && sPDataSourceViewResultItem.ResultItem is SPListItem)
			{
				propertyDescriptorCollection = sPDataSourceViewResultItem.GetPropertyCollection();
				SPListItem sPListItem = sPDataSourceViewResultItem.ResultItem as SPListItem;
				{
					foreach (PropertyDescriptor item in propertyDescriptorCollection)
					{
						Type propertyType = item.PropertyType;
						if (item is SPDataSourceViewPropertyDescriptor { IsSystemProperty: false })
						{
							SPField field = sPListItem.Fields.GetField(item.Name);
							Type type3 = ((field.Type != SPFieldType.Calculated || ((SPFieldCalculated)field).OutputType != SPFieldType.DateTime) ? propertyType : typeof(DateTime));
							if (field is SPFieldLookup && field.ReadOnlyField && !((SPFieldLookup)field).IsDependentLookup)
							{
								((SPFieldLookup)field).HasPrefix = false;
							}
							SchemaFieldInfo value = new SchemaFieldInfo(item.Name, type3);
							arrayList.Add(value);
						}
					}
					return arrayList;
				}
			}
			if (obj != null && obj is ICustomTypeDescriptor)
			{
				propertyDescriptorCollection = TypeDescriptor.GetProperties(obj);
			}
			else if (type != null)
			{
				propertyDescriptorCollection = TypeDescriptor.GetProperties(type);
			}
		}
		if (propertyDescriptorCollection != null && propertyDescriptorCollection.Count != 0)
		{
			foreach (PropertyDescriptor item2 in propertyDescriptorCollection)
			{
				Type propertyType2 = item2.PropertyType;
				SchemaFieldInfo value2 = new SchemaFieldInfo(item2.Name, propertyType2);
				arrayList.Add(value2);
			}
		}
		return arrayList;
	}

	internal static OrderedDictionary GetSchema(SPFieldCollection fields, SPListItem listItem, PropertyDescriptorCollection propDescs, List<Pair> aggregateList, ref string groupName, ref string groupName2, ref SchemaFieldInfo groupInfo1, ref SchemaFieldInfo groupInfo2, BaseXsltListWebPart webpart, bool bUseServerDataFormat, SPList list, bool bHasExternalDataSource)
	{
		bool flag = true;
		OrderedDictionary orderedDictionary = new OrderedDictionary();
		XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
		bool flag2 = xsltListViewWebPart?.ClientRender ?? false;
		bool flag3 = xsltListViewWebPart != null && xsltListViewWebPart.ClientRender && xsltListViewWebPart.HasCustomFormatter;
		foreach (PropertyDescriptor propDesc in propDescs)
		{
			if (!(propDesc is SPDataSourceViewPropertyDescriptor { IsSystemProperty: false }))
			{
				continue;
			}
			Type propertyType = propDesc.PropertyType;
			SPField fieldByInternalName = fields.GetFieldByInternalName(propDesc.Name);
			SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(type: (fieldByInternalName.Type != SPFieldType.Calculated || ((SPFieldCalculated)fieldByInternalName).OutputType != SPFieldType.DateTime) ? propertyType : typeof(DateTime), name: propDesc.Name);
			schemaFieldInfo.spField = fieldByInternalName;
			bool flag4 = false;
			schemaFieldInfo.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName, bThrowException: false);
			if (schemaFieldInfo.fieldIndex < 0 && (!bHasExternalDataSource || !fieldByInternalName.InternalName.StartsWith("bdil", StringComparison.Ordinal)))
			{
				schemaFieldInfo.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName + "#original", bThrowException: false);
				if (schemaFieldInfo.fieldIndex < 0)
				{
					continue;
				}
				flag4 = true;
			}
			schemaFieldInfo.schemaIndex = orderedDictionary.Count;
			schemaFieldInfo.ComputeFieldValueType(list, listItem, bUseServerDataFormat, flag2, webpart);
			if (webpart == null || !webpart.expandForClient || !SPDataSourceView.IsFieldExcluded(fieldByInternalName, bCheckDesignTime: false))
			{
				orderedDictionary.Add(propDesc.Name, schemaFieldInfo);
			}
			else
			{
				bool flag5 = false;
				for (int i = 1; i < SingleDataSource.exceptionFieldArray.Length; i++)
				{
					if (SingleDataSource.exceptionFieldArray[i] == fieldByInternalName.InternalName)
					{
						flag5 = true;
						break;
					}
				}
				if (flag5)
				{
					orderedDictionary.Add(propDesc.Name, schemaFieldInfo);
				}
			}
			if (!flag)
			{
				continue;
			}
			bool flag6 = fieldByInternalName is SPFieldNumber && (fieldByInternalName.Type == SPFieldType.Number || fieldByInternalName.Type == SPFieldType.Integer);
			bool flag7 = fieldByInternalName is SPFieldCurrency && fieldByInternalName.Type == SPFieldType.Currency;
			if (!bHasExternalDataSource)
			{
				if (fieldByInternalName.LimitLength || (list.BaseTemplate == SPListTemplateType.PictureLibrary && (fieldByInternalName.InternalName == "Title" || fieldByInternalName.InternalName == "Description") && fieldByInternalName.InternalName != groupName && fieldByInternalName.InternalName != groupName2))
				{
					SchemaFieldInfo schemaFieldInfo2 = schemaFieldInfo.Clone();
					schemaFieldInfo2.bDotField = true;
					schemaFieldInfo2.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "urlencoded";
					schemaFieldInfo2.fieldRenderer = new SPEncodeFieldRenderWorker();
					orderedDictionary.Add(schemaFieldInfo2.fieldName, schemaFieldInfo2);
				}
				if (fieldByInternalName is SPFieldUser)
				{
					if (webpart != null && webpart.view != null && webpart.view.StyleWithVanillaUserField && (xsltListViewWebPart == null || !xsltListViewWebPart.IsModernUI))
					{
						schemaFieldInfo.virtualField = VirtualFieldType.UserVanilla;
					}
					if (!flag2)
					{
						SchemaFieldInfo schemaFieldInfo3 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "id", schemaFieldInfo.fieldType);
						schemaFieldInfo3.virtualField = VirtualFieldType.UserID;
						schemaFieldInfo3.spField = fieldByInternalName;
						schemaFieldInfo3.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo3.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo3.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo3.fieldName, schemaFieldInfo3);
						SchemaFieldInfo schemaFieldInfo4 = schemaFieldInfo3.Clone();
						schemaFieldInfo4.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "title";
						schemaFieldInfo4.virtualField = VirtualFieldType.UserTitle;
						schemaFieldInfo4.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo4.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo4.fieldName, schemaFieldInfo4);
						SchemaFieldInfo schemaFieldInfo5 = schemaFieldInfo3.Clone();
						schemaFieldInfo5.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "span";
						schemaFieldInfo5.virtualField = VirtualFieldType.UserVanilla;
						schemaFieldInfo5.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo5.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo5.fieldName, schemaFieldInfo5);
						SchemaFieldInfo schemaFieldInfo6 = schemaFieldInfo3.Clone();
						schemaFieldInfo6.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "email";
						schemaFieldInfo6.virtualField = VirtualFieldType.UserEmail;
						schemaFieldInfo6.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo6.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo6.fieldName, schemaFieldInfo6);
						SchemaFieldInfo schemaFieldInfo7 = schemaFieldInfo3.Clone();
						schemaFieldInfo7.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "sip";
						schemaFieldInfo7.virtualField = VirtualFieldType.UserSip;
						schemaFieldInfo7.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo7.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo7.fieldName, schemaFieldInfo7);
						SchemaFieldInfo schemaFieldInfo8 = schemaFieldInfo3.Clone();
						schemaFieldInfo8.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "jobTitle";
						schemaFieldInfo8.virtualField = VirtualFieldType.JobTitle;
						schemaFieldInfo8.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo8.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo8.fieldName, schemaFieldInfo8);
						SchemaFieldInfo schemaFieldInfo9 = schemaFieldInfo3.Clone();
						schemaFieldInfo9.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "department";
						schemaFieldInfo9.virtualField = VirtualFieldType.Department;
						schemaFieldInfo9.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo9.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo9.fieldName, schemaFieldInfo9);
						SchemaFieldInfo schemaFieldInfo10 = schemaFieldInfo3.Clone();
						schemaFieldInfo10.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "picture";
						schemaFieldInfo10.virtualField = VirtualFieldType.UserPicture;
						schemaFieldInfo10.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo10.fieldRenderer = new SPUserFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo10.fieldName, schemaFieldInfo10);
					}
					else if (flag2 && (schemaFieldInfo.fieldName == groupName || schemaFieldInfo.fieldName == groupName2))
					{
						SchemaFieldInfo schemaFieldInfo11 = schemaFieldInfo.Clone();
						schemaFieldInfo11.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "span";
						schemaFieldInfo11.virtualField = VirtualFieldType.UserVanilla;
						schemaFieldInfo11.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo11.fieldRenderer = new SPUserFieldRenderWorker(bGroupRender: true);
						orderedDictionary.Add(schemaFieldInfo11.fieldName, schemaFieldInfo11);
					}
				}
				else if (fieldByInternalName is SPFieldUrl)
				{
					int columnNumber = listItem.GetColumnNumber(fieldByInternalName.InternalName + "#desc", bThrowException: false);
					if (columnNumber >= 0)
					{
						SchemaFieldInfo schemaFieldInfo12 = schemaFieldInfo.Clone();
						schemaFieldInfo12.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "desc";
						schemaFieldInfo12.fieldIndex = columnNumber;
						schemaFieldInfo12.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo12.fieldRenderer = new SPFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo12.fieldName, schemaFieldInfo12);
					}
				}
				else if (fieldByInternalName is SPFieldDateTime)
				{
					if (((flag4 | (!SPKillSwitch.IsActivated(s_guidSendModfiiedOriginalKillSwitch, "10/24/2017", "DataFormWebPart.SendOringalValueToClient") && xsltListViewWebPart != null && xsltListViewWebPart.IsModernUI && xsltListViewWebPart.RenderListDataParameters != null && !xsltListViewWebPart.RenderListDataParameters.DatesInUtc && fieldByInternalName.InternalName == "Modified")) || flag3) && schemaFieldInfo.fieldRenderer is SPDateTimeFieldRenderWorker)
					{
						SPDateTimeFieldRenderWorker sPDateTimeFieldRenderWorker = schemaFieldInfo.fieldRenderer as SPDateTimeFieldRenderWorker;
						if (SPKillSwitch.IsActivated(s_guidSendModfiiedOriginalKillSwitch, "10/24/2017", "DataFormWebPart.SendOringalValueToClient") || fieldByInternalName.InternalName != "Modified")
						{
							sPDateTimeFieldRenderWorker.m_originalValue = true;
						}
						if (((SPFieldDateTime)schemaFieldInfo.spField).DisplayFormat == SPDateTimeFieldFormatType.DateOnly)
						{
							schemaFieldInfo.virtualField = VirtualFieldType.DateOnly;
						}
						SchemaFieldInfo schemaFieldInfo13 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator, schemaFieldInfo.fieldType);
						schemaFieldInfo13.spField = fieldByInternalName;
						schemaFieldInfo13.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo13.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo13.fieldRenderer = new SPFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo13.fieldName, schemaFieldInfo13);
					}
					if (webpart != null && webpart.NeedUTCDateTime(list))
					{
						SchemaFieldInfo schemaFieldInfo14 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "DateOnly", schemaFieldInfo.fieldType);
						schemaFieldInfo14.virtualField = VirtualFieldType.DateOnly;
						schemaFieldInfo14.spField = fieldByInternalName;
						schemaFieldInfo14.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo14.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo14.fieldRenderer = schemaFieldInfo.fieldRenderer;
						orderedDictionary.Add(schemaFieldInfo14.fieldName, schemaFieldInfo14);
						SchemaFieldInfo schemaFieldInfo15 = schemaFieldInfo14.Clone();
						schemaFieldInfo15.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "TimeOnly";
						schemaFieldInfo15.virtualField = VirtualFieldType.TimeOnly;
						schemaFieldInfo15.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo15.fieldRenderer = schemaFieldInfo.fieldRenderer;
						orderedDictionary.Add(schemaFieldInfo15.fieldName, schemaFieldInfo15);
						SchemaFieldInfo schemaFieldInfo16 = schemaFieldInfo14.Clone();
						schemaFieldInfo16.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "ISO8601";
						schemaFieldInfo16.virtualField = VirtualFieldType.ISO8601;
						schemaFieldInfo16.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo16.fieldRenderer = schemaFieldInfo.fieldRenderer;
						orderedDictionary.Add(schemaFieldInfo16.fieldName, schemaFieldInfo16);
						SchemaFieldInfo schemaFieldInfo17 = schemaFieldInfo14.Clone();
						schemaFieldInfo17.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "MonthDayOnly";
						schemaFieldInfo17.virtualField = VirtualFieldType.MonthDayOnly;
						schemaFieldInfo17.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo17.fieldRenderer = schemaFieldInfo.fieldRenderer;
						orderedDictionary.Add(schemaFieldInfo17.fieldName, schemaFieldInfo17);
						SchemaFieldInfo schemaFieldInfo18 = schemaFieldInfo14.Clone();
						schemaFieldInfo18.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "MonthYearOnly";
						schemaFieldInfo18.virtualField = VirtualFieldType.MonthYearOnly;
						schemaFieldInfo18.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo18.fieldRenderer = schemaFieldInfo.fieldRenderer;
						orderedDictionary.Add(schemaFieldInfo18.fieldName, schemaFieldInfo18);
						SchemaFieldInfo schemaFieldInfo19 = schemaFieldInfo14.Clone();
						schemaFieldInfo19.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "LongDate";
						schemaFieldInfo19.virtualField = VirtualFieldType.LongDate;
						schemaFieldInfo19.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo19.fieldRenderer = schemaFieldInfo.fieldRenderer;
						orderedDictionary.Add(schemaFieldInfo19.fieldName, schemaFieldInfo19);
					}
					if (flag2)
					{
						SchemaFieldInfo schemaFieldInfo20 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "FriendlyDisplay", schemaFieldInfo.fieldType);
						schemaFieldInfo20.virtualField = VirtualFieldType.FriendlyDisplay;
						schemaFieldInfo20.spField = fieldByInternalName;
						schemaFieldInfo20.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo20.schemaIndex = orderedDictionary.Count;
						if (!SPKillSwitch.IsActivated(s_guidUseRightFieldRenderer, "10/30/2016", "DataFormWebPart.UseRightDateTimeRender"))
						{
							schemaFieldInfo20.fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
						}
						else
						{
							schemaFieldInfo20.fieldRenderer = schemaFieldInfo.fieldRenderer;
						}
						orderedDictionary.Add(schemaFieldInfo20.fieldName, schemaFieldInfo20);
					}
				}
				else if (fieldByInternalName is SPFieldBoolean)
				{
					SchemaFieldInfo schemaFieldInfo21 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "value", schemaFieldInfo.fieldType);
					schemaFieldInfo21.spField = fieldByInternalName;
					schemaFieldInfo21.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo21.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo21.fieldRenderer = new SPFieldRenderWorker();
					orderedDictionary.Add(schemaFieldInfo21.fieldName, schemaFieldInfo21);
				}
				else if ((fieldByInternalName is SPFieldLookup && !fieldByInternalName.ReadOnlyField && !flag2) || fieldByInternalName is SPFieldModStat || ((flag6 || flag7) && (!SPKillSwitch.IsActivated(s_guidSendOriginalValueKillSwitch, "05/04/2017", "DataFormWebPart.SendOringalValueToClient") || xsltListViewWebPart == null || !xsltListViewWebPart.IsModernUI)))
				{
					SchemaFieldInfo schemaFieldInfo22 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator, schemaFieldInfo.fieldType);
					schemaFieldInfo22.virtualField = VirtualFieldType.OriginalValue;
					schemaFieldInfo22.spField = fieldByInternalName;
					schemaFieldInfo22.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo22.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo22.fieldRenderer = new SPFieldRenderWorker();
					orderedDictionary.Add(schemaFieldInfo22.fieldName, schemaFieldInfo22);
				}
				if (fieldByInternalName.InternalName == "Created_x0020_Date")
				{
					if (flag2 && !webpart.hasCreateDateField)
					{
						orderedDictionary.RemoveAt(orderedDictionary.Count - 1);
					}
					if (!SPKillSwitch.IsActivated(s_guidUseSPResourcePath, "09/08/2016", "DataFormWebPart.UseSPResourcePath") || xsltListViewWebPart == null || !xsltListViewWebPart.IsModernUI)
					{
						SchemaFieldInfo schemaFieldInfo23 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "ifnew", schemaFieldInfo.fieldType);
						schemaFieldInfo23.virtualField = VirtualFieldType.IfNew;
						schemaFieldInfo23.spField = fieldByInternalName;
						schemaFieldInfo23.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo23.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo23.fieldRenderer = new SPIfNewFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo23.fieldName, schemaFieldInfo23);
					}
				}
				else if (fieldByInternalName.InternalName == "File_x0020_Type")
				{
					int columnNumber2 = listItem.GetColumnNumber("HTML_x0020_File_x0020_Type", bThrowException: false);
					SchemaFieldInfo schemaFieldInfo24 = new SchemaFieldInfo("HTML_x0020_File_x0020_Type.File_x0020_Type.mapall", typeof(string));
					schemaFieldInfo24.virtualField = VirtualFieldType.MapToAll;
					schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo24.fieldIndex2 = schemaFieldInfo.fieldIndex;
					schemaFieldInfo24.fieldIndex = columnNumber2;
					SPMapFieldRenderWorker sPMapFieldRenderWorker = new SPMapFieldRenderWorker(webpart);
					sPMapFieldRenderWorker.fieldIndexFSObjType = listItem.GetColumnNumber("FSObjType", bThrowException: false);
					schemaFieldInfo24.fieldRenderer = sPMapFieldRenderWorker;
					if (!flag2 || webpart.ecbmode)
					{
						orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
					}
					else
					{
						schemaFieldInfo24.fieldName = "File_x0020_Type.mapapp";
						schemaFieldInfo24.virtualField = VirtualFieldType.MapToApp;
						orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
					}
					SchemaFieldInfo schemaFieldInfo25 = schemaFieldInfo24.Clone();
					schemaFieldInfo25.fieldName = "HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon";
					schemaFieldInfo25.virtualField = VirtualFieldType.MapToControl;
					schemaFieldInfo25.fieldRenderer = schemaFieldInfo24.fieldRenderer;
					schemaFieldInfo25.schemaIndex = orderedDictionary.Count;
					orderedDictionary.Add(schemaFieldInfo25.fieldName, schemaFieldInfo25);
					SchemaFieldInfo schemaFieldInfo26 = schemaFieldInfo24.Clone();
					schemaFieldInfo26.fieldName = "HTML_x0020_File_x0020_Type.File_x0020_Type.mapico";
					schemaFieldInfo26.virtualField = VirtualFieldType.MapToIcon;
					schemaFieldInfo26.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo26.fieldRenderer = schemaFieldInfo24.fieldRenderer;
					orderedDictionary.Add(schemaFieldInfo26.fieldName, schemaFieldInfo26);
					if (list is SPDocumentLibrary)
					{
						schemaFieldInfo24 = new SchemaFieldInfo("serverurl.progid", typeof(string));
						schemaFieldInfo24.fieldIndex2 = columnNumber2;
						schemaFieldInfo24.fieldIndex = listItem.GetColumnNumber("FileRef", bThrowException: false);
						schemaFieldInfo24.fieldIndex3 = listItem.GetColumnNumber("UniqueId", bThrowException: false);
						schemaFieldInfo24.fieldIndex4 = listItem.GetColumnNumber("ProgId", bThrowException: false);
						schemaFieldInfo24.fieldIndex5 = listItem.GetColumnNumber("NoExecute", bThrowException: false);
						schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo24.fieldRenderer = new ServerUrlFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
						schemaFieldInfo24 = new SchemaFieldInfo("ServerRedirectedEmbedUrl", typeof(string));
						schemaFieldInfo24.fieldIndex2 = columnNumber2;
						schemaFieldInfo24.fieldIndex = listItem.GetColumnNumber("FileRef", bThrowException: false);
						schemaFieldInfo24.fieldIndex3 = listItem.GetColumnNumber("UniqueId", bThrowException: false);
						schemaFieldInfo24.fieldIndex4 = listItem.GetColumnNumber("ProgId", bThrowException: false);
						schemaFieldInfo24.fieldIndex5 = listItem.GetColumnNumber("NoExecute", bThrowException: false);
						schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo24.fieldRenderer = new ServerRedirectedEmbedUrlFieldRenderWorker();
						orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
						schemaFieldInfo24 = new SchemaFieldInfo("File_x0020_Type.progid", typeof(string));
						schemaFieldInfo24.virtualField = VirtualFieldType.ProgID;
						schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo24.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo24.fieldRenderer = new SPProgIDFieldRenderWorker(webpart);
						orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
						schemaFieldInfo24 = new SchemaFieldInfo("File_x0020_Type.url", typeof(string));
						schemaFieldInfo24.virtualField = VirtualFieldType.HandleUrl;
						schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo24.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo24.fieldRenderer = new SPHandleUrlFieldRenderWorker(webpart);
						orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
					}
				}
				else if (fieldByInternalName.InternalName == "IconOverlay")
				{
					if (list is SPDocumentLibrary)
					{
						SchemaFieldInfo schemaFieldInfo27 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "mapico", typeof(string));
						schemaFieldInfo27.virtualField = VirtualFieldType.MapToIcon;
						schemaFieldInfo27.schemaIndex = orderedDictionary.Count;
						schemaFieldInfo27.fieldIndex = schemaFieldInfo.fieldIndex;
						schemaFieldInfo27.fieldRenderer = new SPMapFieldOverrideRenderWorker(webpart);
						orderedDictionary.Add(schemaFieldInfo27.fieldName, schemaFieldInfo27);
						SchemaFieldInfo schemaFieldInfo28 = schemaFieldInfo27.Clone();
						schemaFieldInfo28.fieldName = schemaFieldInfo.fieldName + FieldNameSeparator + "mapoly";
						schemaFieldInfo28.virtualField = VirtualFieldType.MapToOverlay;
						schemaFieldInfo28.fieldRenderer = schemaFieldInfo27.fieldRenderer;
						schemaFieldInfo28.schemaIndex = orderedDictionary.Count;
						orderedDictionary.Add(schemaFieldInfo28.fieldName, schemaFieldInfo28);
					}
				}
				else if (fieldByInternalName.InternalName == "FileLeafRef" && !flag2)
				{
					SchemaFieldInfo schemaFieldInfo29 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "Name", schemaFieldInfo.fieldType);
					schemaFieldInfo29.spField = fieldByInternalName;
					schemaFieldInfo29.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo29.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo29.fieldRenderer = new SPFileNameRenderWorker();
					orderedDictionary.Add(schemaFieldInfo29.fieldName, schemaFieldInfo29);
					schemaFieldInfo29 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "Suffix", schemaFieldInfo.fieldType);
					schemaFieldInfo29.spField = fieldByInternalName;
					schemaFieldInfo29.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo29.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo29.fieldRenderer = new SPFileSuffixRenderWorker();
					orderedDictionary.Add(schemaFieldInfo29.fieldName, schemaFieldInfo29);
				}
				else if (fieldByInternalName.InternalName == "FileRef" && !flag2)
				{
					SchemaFieldInfo schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "urlencode", schemaFieldInfo.fieldType);
					schemaFieldInfo30.spField = fieldByInternalName;
					schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo30.fieldRenderer = new SPUrlEncodeRenderWorker();
					orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
					schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "urlencodeasurl", schemaFieldInfo.fieldType);
					schemaFieldInfo30.spField = fieldByInternalName;
					schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo30.fieldRenderer = new SPUrlEncodeAsUrlRenderWorker();
					orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
					schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "urlencoding", schemaFieldInfo.fieldType);
					schemaFieldInfo30.spField = fieldByInternalName;
					schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo30.fieldRenderer = new SPUrlEncodeAsUrlFlightRenderWorker();
					orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
					schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator + "scriptencodeasurl", schemaFieldInfo.fieldType);
					schemaFieldInfo30.spField = fieldByInternalName;
					schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
					schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo30.fieldRenderer = new SPUrlScriptEncodeAsUrlRenderWorker();
					orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
				}
			}
			else if (flag6 || flag7)
			{
				SchemaFieldInfo schemaFieldInfo31 = new SchemaFieldInfo(schemaFieldInfo.fieldName + FieldNameSeparator, schemaFieldInfo.fieldType);
				schemaFieldInfo31.virtualField = VirtualFieldType.OriginalValue;
				schemaFieldInfo31.spField = fieldByInternalName;
				schemaFieldInfo31.fieldIndex = schemaFieldInfo.fieldIndex;
				schemaFieldInfo31.schemaIndex = orderedDictionary.Count;
				schemaFieldInfo31.fieldRenderer = new SPFieldRenderWorker();
				orderedDictionary.Add(schemaFieldInfo31.fieldName, schemaFieldInfo31);
			}
		}
		if (list is SPDocumentLibrary && (webpart == null || (!webpart.expandForClient && !flag2)))
		{
			SchemaFieldInfo schemaFieldInfo32 = new SchemaFieldInfo("ecb.dispex", typeof(string));
			schemaFieldInfo32.virtualField = VirtualFieldType.ECB;
			schemaFieldInfo32.schemaIndex = orderedDictionary.Count;
			schemaFieldInfo32.fieldRenderer = new SPECBFieldRenderWorker();
			orderedDictionary.Add(schemaFieldInfo32.fieldName, schemaFieldInfo32);
		}
		AddInGroupAttribute(fields, listItem, ref groupName, ref groupInfo1, orderedDictionary, group2: false, null, bHasExternalDataSource, webpart);
		if (!(groupName == groupName2) || string.IsNullOrEmpty(groupName))
		{
			AddInGroupAttribute(fields, listItem, ref groupName2, ref groupInfo2, orderedDictionary, group2: true, groupName, bHasExternalDataSource, webpart);
		}
		if (aggregateList != null && aggregateList.Count > 0)
		{
			foreach (Pair aggregate in aggregateList)
			{
				Type type = typeof(object);
				string text = (string)aggregate.First;
				string text2 = null;
				SPField fieldByInternalName2 = fields.GetFieldByInternalName(text, bThrowException: false);
				SchemaFieldInfo schemaFieldInfo33 = null;
				SchemaFieldInfo schemaFieldInfo34 = null;
				if (!list.HasExternalDataSource)
				{
					if (fieldByInternalName2 != null && !string.IsNullOrEmpty(fieldByInternalName2.DisplayNameSrcField))
					{
						text2 = fieldByInternalName2.DisplayNameSrcField;
					}
					schemaFieldInfo34 = new SchemaFieldInfo(text + FieldNameSeparator + aggregate.Second, type);
					schemaFieldInfo34.realFieldName = text2;
					schemaFieldInfo33 = (SchemaFieldInfo)orderedDictionary[string.IsNullOrEmpty(text2) ? text : text2];
					int columnNumber3 = listItem.GetColumnNumber(AGGREGATEPREFIX + text + "#0", bThrowException: false);
					if (columnNumber3 >= 0)
					{
						schemaFieldInfo34.fieldIndex = columnNumber3;
						schemaFieldInfo34.fieldRenderer = new SPAggValueFieldRenderWorker();
						if (list.BaseTemplate == SPListTemplateType.DiscussionBoard && webpart.view != null && webpart.view.IncludeRootFolder && listItem.ListItems.m_coll2 != null && listItem.ListItems.m_coll2.Count > 0)
						{
							if ((string)aggregate.Second == "COUNT")
							{
								((SPAggValueFieldRenderWorker)schemaFieldInfo34.fieldRenderer).m_queryType = SPAggValueFieldRenderWorker.MultiQueryType.Count;
							}
							else
							{
								((SPAggValueFieldRenderWorker)schemaFieldInfo34.fieldRenderer).m_queryType = SPAggValueFieldRenderWorker.MultiQueryType.Other;
							}
						}
					}
					else
					{
						schemaFieldInfo34.fieldIndex = listItem.GetColumnNumber(string.IsNullOrEmpty(text2) ? text : text2, bThrowException: false);
						schemaFieldInfo34.fieldRenderer = new SPAggregateFieldRenderWorker();
					}
				}
				else
				{
					text2 = text;
					schemaFieldInfo34 = new SchemaFieldInfo(text + FieldNameSeparator + aggregate.Second, type);
					schemaFieldInfo33 = (SchemaFieldInfo)orderedDictionary[text];
					schemaFieldInfo34.fieldRenderer = new SPAggregateFieldRenderWorker();
				}
				if (schemaFieldInfo33 != null)
				{
					type = schemaFieldInfo33.fieldType;
				}
				schemaFieldInfo34.virtualField = VirtualFieldType.Aggregate;
				schemaFieldInfo34.spField = fieldByInternalName2;
				schemaFieldInfo34.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo34.fieldName, schemaFieldInfo34);
				if (!string.IsNullOrEmpty(groupName))
				{
					CreateGroupFieldInfo(listItem, text, (string)aggregate.Second, type, text2, orderedDictionary, fieldByInternalName2, schemaFieldInfo34, "agg", "#1", VirtualFieldType.Group, null);
				}
				if (!string.IsNullOrEmpty(groupName2))
				{
					CreateGroupFieldInfo(listItem, text, (string)aggregate.Second, type, text2, orderedDictionary, fieldByInternalName2, schemaFieldInfo34, "agg2", "#2", VirtualFieldType.Group2, groupName);
				}
			}
		}
		if (xsltListViewWebPart != null && xsltListViewWebPart.RenderListDataParameters != null && SPContext.Current != null && xsltListViewWebPart.RenderListDataParameters.RenderOptions.HasFlag(SPRenderListDataOptions.FileSystemItemId))
		{
			SchemaFieldInfo schemaFieldInfo35 = new SchemaFieldInfo("name.FileSystemItemId", typeof(string));
			schemaFieldInfo35.virtualField = VirtualFieldType.None;
			schemaFieldInfo35.fieldIndex = listItem.GetColumnNumber("UniqueId", bThrowException: false);
			schemaFieldInfo35.schemaIndex = orderedDictionary.Count;
			schemaFieldInfo35.fieldRenderer = new FileSystemItemIdRenderWorker(SPContext.Current.Site.ID, SPContext.Current.Web.ID);
			orderedDictionary.Add(schemaFieldInfo35.fieldName, schemaFieldInfo35);
		}
		bool flag8 = true;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListDataRenderOptionChange))
		{
			flag8 = xsltListViewWebPart != null && xsltListViewWebPart.RenderListDataParameters != null && xsltListViewWebPart.RenderListDataParameters.RenderOptions.HasFlag(SPRenderListDataOptions.EnableMediaTAUrls);
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailGetList) && webpart != null && webpart.SPList != null && webpart.SPList.BaseType == SPBaseType.DocumentLibrary && flag8)
		{
			MediaTAUrlFieldRenderWorker fieldRenderer = new MediaTAUrlFieldRenderWorker(SPContext.Current, listItem);
			SchemaFieldInfo schemaFieldInfo36 = new SchemaFieldInfo(".spItemUrl", typeof(string));
			schemaFieldInfo36.fieldIndex = listItem.GetColumnNumber("UniqueId", bThrowException: false);
			schemaFieldInfo36.fieldIndex2 = listItem.GetColumnNumber("File_x0020_Type", bThrowException: false);
			schemaFieldInfo36.fieldIndex3 = listItem.GetColumnNumber("_Level", bThrowException: false);
			schemaFieldInfo36.schemaIndex = orderedDictionary.Count;
			schemaFieldInfo36.fieldRenderer = fieldRenderer;
			orderedDictionary.Add(schemaFieldInfo36.fieldName, schemaFieldInfo36);
			SchemaFieldInfo schemaFieldInfo37 = schemaFieldInfo36.Clone();
			schemaFieldInfo37.fieldName = ".fileType";
			schemaFieldInfo37.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo37.fieldName, schemaFieldInfo37);
			SchemaFieldInfo schemaFieldInfo38 = schemaFieldInfo36.Clone();
			schemaFieldInfo38.fieldName = ".hasThumbnail";
			schemaFieldInfo38.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo38.fieldName, schemaFieldInfo38);
			SchemaFieldInfo schemaFieldInfo39 = schemaFieldInfo36.Clone();
			schemaFieldInfo39.fieldName = ".hasVideoManifest";
			schemaFieldInfo39.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo39.fieldName, schemaFieldInfo39);
			SchemaFieldInfo schemaFieldInfo40 = schemaFieldInfo36.Clone();
			schemaFieldInfo40.fieldName = ".hasPdf";
			schemaFieldInfo40.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo40.fieldName, schemaFieldInfo40);
			SchemaFieldInfo schemaFieldInfo41 = schemaFieldInfo36.Clone();
			schemaFieldInfo41.fieldName = ".hasOfficePreview";
			schemaFieldInfo41.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo41.fieldName, schemaFieldInfo41);
			SchemaFieldInfo schemaFieldInfo42 = schemaFieldInfo36.Clone();
			schemaFieldInfo42.fieldName = ".hasBxf";
			schemaFieldInfo42.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo42.fieldName, schemaFieldInfo42);
			SchemaFieldInfo schemaFieldInfo43 = schemaFieldInfo36.Clone();
			schemaFieldInfo43.fieldName = ".hasGlb";
			schemaFieldInfo43.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo43.fieldName, schemaFieldInfo43);
			SchemaFieldInfo schemaFieldInfo44 = schemaFieldInfo36.Clone();
			schemaFieldInfo44.fieldName = ".hasHtml";
			schemaFieldInfo44.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo44.fieldName, schemaFieldInfo44);
			SchemaFieldInfo schemaFieldInfo45 = schemaFieldInfo36.Clone();
			schemaFieldInfo45.fieldIndex4 = listItem.GetColumnNumber("ContentVersion", bThrowException: false);
			schemaFieldInfo45.fieldName = ".ctag";
			schemaFieldInfo45.schemaIndex = orderedDictionary.Count;
			orderedDictionary.Add(schemaFieldInfo45.fieldName, schemaFieldInfo45);
		}
		return orderedDictionary;
	}

	private static void CreateGroupFieldInfo(SPListItem listItem, string fieldName, string operationName, Type fieldType, string realFieldName, OrderedDictionary generatedFields, SPField field, SchemaFieldInfo fieldInfo, string groupName, string groupID, VirtualFieldType virtualFieldType, string groupName1)
	{
		SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(fieldName + FieldNameSeparator + operationName + FieldNameSeparator + groupName, fieldType);
		if (!generatedFields.Contains(schemaFieldInfo.fieldName))
		{
			schemaFieldInfo.realFieldName = realFieldName;
			schemaFieldInfo.spField = field;
			schemaFieldInfo.virtualField = virtualFieldType;
			schemaFieldInfo.schemaIndex = generatedFields.Count;
			int columnNumber = listItem.GetColumnNumber(AGGREGATEPREFIX + fieldName + groupID, bThrowException: false);
			if (columnNumber >= 0)
			{
				schemaFieldInfo.fieldIndex = columnNumber;
				schemaFieldInfo.fieldRenderer = new SPAggValueFieldRenderWorker();
			}
			else
			{
				schemaFieldInfo.fieldIndex = fieldInfo.fieldIndex;
				schemaFieldInfo.fieldRenderer = new SPAggregateFieldRenderWorker
				{
					GroupName1 = groupName1
				};
			}
			generatedFields.Add(schemaFieldInfo.fieldName, schemaFieldInfo);
		}
	}

	private static void AddInGroupAttribute(SPFieldCollection fields, SPListItem listItem, ref string groupName, ref SchemaFieldInfo groupInfo, OrderedDictionary generatedFields, bool group2, string groupName1, bool bHasExternalDataSource, BaseXsltListWebPart webpart)
	{
		if (string.IsNullOrEmpty(groupName))
		{
			return;
		}
		SPField fieldByInternalName = fields.GetFieldByInternalName(groupName, bThrowException: false);
		if (fieldByInternalName == null)
		{
			return;
		}
		SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(groupName + FieldNameSeparator + (group2 ? "COUNT.group2" : "COUNT.group"), typeof(decimal));
		schemaFieldInfo.spField = fieldByInternalName;
		string text = null;
		int fieldIndex = -1;
		int columnNumber = listItem.GetColumnNumber(COUNTPREFIX + (group2 ? "2" : "1"), bThrowException: false);
		if (columnNumber >= 0)
		{
			fieldIndex = columnNumber;
			schemaFieldInfo.fieldRenderer = new SPFieldRenderWorker();
		}
		else
		{
			if (fieldByInternalName.Type != SPFieldType.Computed || fieldByInternalName.HasFieldReferences)
			{
				fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName, bThrowException: false);
			}
			schemaFieldInfo.fieldRenderer = new SPAggregateFieldRenderWorker
			{
				_grouping = true
			};
			if (group2)
			{
				((SPAggregateFieldRenderWorker)schemaFieldInfo.fieldRenderer).GroupName1 = groupName1;
			}
			if (fieldByInternalName != null)
			{
				if (bHasExternalDataSource)
				{
					schemaFieldInfo.realFieldName = fieldByInternalName.InternalName;
				}
				else if (!string.IsNullOrEmpty(fieldByInternalName.DisplayNameSrcField))
				{
					text = (schemaFieldInfo.realFieldName = fieldByInternalName.DisplayNameSrcField);
				}
			}
		}
		int columnNumber2 = listItem.GetColumnNumber(GROUPCOLPREFIX + (group2 ? "2" : "1"), bThrowException: false);
		bool flag = false;
		if (columnNumber2 < 0)
		{
			flag = true;
			if (fieldByInternalName != null && fieldByInternalName.Type == SPFieldType.User)
			{
				columnNumber2 = listItem.GetColumnNumber(groupName + " Title", bThrowException: false);
			}
			if (columnNumber2 < 0)
			{
				columnNumber2 = listItem.GetColumnNumber(groupName, bThrowException: false);
			}
			if (!SPKillSwitch.IsActivated(s_guidRenderUrlEncodedKillSwitch, "03/14/2018", "DataFormWebPart.RenderUrlEncoded") && columnNumber2 < 0 && fieldByInternalName != null && fieldByInternalName.FieldReferences != null && fieldByInternalName.FieldReferences.Length > 0)
			{
				columnNumber2 = listItem.GetColumnNumber(fieldByInternalName.FieldReferences[0], bThrowException: false);
			}
		}
		if (columnNumber2 >= 0)
		{
			SchemaFieldInfo schemaFieldInfo2 = new SchemaFieldInfo(groupName + FieldNameSeparator + "urlencoded", typeof(object));
			schemaFieldInfo2.fieldIndex = columnNumber2;
			schemaFieldInfo2.schemaIndex = generatedFields.Count;
			schemaFieldInfo2.fieldRenderer = new SPUrlEncodeFieldRenderWorker(webpart);
			schemaFieldInfo2.spField = fieldByInternalName;
			schemaFieldInfo2.bMayContainLookupId = flag;
			schemaFieldInfo2.bDotField = true;
			if (group2)
			{
				schemaFieldInfo2.fieldIndex2 = listItem.GetColumnNumber(GROUPCOLPREFIX + "1", bThrowException: false);
				SPField sPField = (schemaFieldInfo2.spfield2 = fields.GetFieldByInternalName(groupName1, bThrowException: false));
				if (schemaFieldInfo2.fieldIndex2 < 0 && groupName1 != null)
				{
					if (sPField != null && sPField.Type == SPFieldType.User)
					{
						schemaFieldInfo2.fieldIndex2 = listItem.GetColumnNumber(groupName1 + " Title", bThrowException: false);
					}
					if (schemaFieldInfo2.fieldIndex2 < 0)
					{
						schemaFieldInfo2.fieldIndex2 = listItem.GetColumnNumber(groupName1, bThrowException: false);
					}
				}
			}
			else
			{
				schemaFieldInfo2.fieldIndex2 = -1;
			}
			generatedFields.Add(schemaFieldInfo2.fieldName, schemaFieldInfo2);
		}
		schemaFieldInfo.virtualField = (group2 ? VirtualFieldType.Group2 : VirtualFieldType.Group);
		schemaFieldInfo.fieldIndex = fieldIndex;
		schemaFieldInfo.schemaIndex = generatedFields.Count;
		generatedFields.Add(schemaFieldInfo.fieldName, schemaFieldInfo);
		SchemaFieldInfo schemaFieldInfo3 = new SchemaFieldInfo(groupName + FieldNameSeparator + "newgroup", typeof(decimal));
		schemaFieldInfo3.realFieldName = text;
		schemaFieldInfo3.spField = fieldByInternalName;
		schemaFieldInfo3.virtualField = VirtualFieldType.NewGroup;
		schemaFieldInfo3.fieldRenderer = new SPNewGroupFieldRenderWorker();
		schemaFieldInfo3.fieldIndex = fieldIndex;
		schemaFieldInfo3.fieldType = fieldByInternalName.FieldValueType;
		int columnNumber3 = listItem.GetColumnNumber(NEWGROUPPREFIX + (group2 ? "2" : "1"), bThrowException: false);
		if (columnNumber3 < 0)
		{
			columnNumber3 = listItem.GetColumnNumber(groupName, bThrowException: false);
		}
		else
		{
			schemaFieldInfo3.realFieldName = NEWGROUPPREFIX + (group2 ? "2" : "1");
		}
		if (columnNumber3 >= 0)
		{
			groupInfo = schemaFieldInfo3;
			schemaFieldInfo3.fieldIndex = columnNumber3;
		}
		schemaFieldInfo3.schemaIndex = generatedFields.Count;
		generatedFields.Add(schemaFieldInfo3.fieldName, schemaFieldInfo3);
		if (!string.IsNullOrEmpty(text))
		{
			groupName = text;
		}
		SchemaFieldInfo schemaFieldInfo4 = new SchemaFieldInfo(groupName + FieldNameSeparator + (group2 ? "groupindex2" : "groupindex"), typeof(decimal));
		schemaFieldInfo4.realFieldName = text;
		schemaFieldInfo4.spField = fieldByInternalName;
		schemaFieldInfo4.virtualField = (group2 ? VirtualFieldType.GroupIndex2 : VirtualFieldType.GroupIndex);
		schemaFieldInfo4.fieldIndex = fieldIndex;
		if (group2)
		{
			schemaFieldInfo4.fieldRenderer = new SPGroupIndex2FieldRenderWorker();
		}
		else
		{
			schemaFieldInfo4.fieldRenderer = new SPGroupIndexFieldRenderWorker();
		}
		schemaFieldInfo4.schemaIndex = generatedFields.Count;
		generatedFields.Add(schemaFieldInfo4.fieldName, schemaFieldInfo4);
		if (!fieldByInternalName.IsDateTimeField)
		{
			return;
		}
		SchemaFieldInfo schemaFieldInfo5 = new SchemaFieldInfo(groupName + FieldNameSeparator + "groupdisp", typeof(string));
		schemaFieldInfo5.spField = fieldByInternalName;
		schemaFieldInfo5.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName, bThrowException: false);
		if (schemaFieldInfo5.fieldIndex < 0)
		{
			schemaFieldInfo5.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName + "#original", bThrowException: false);
		}
		schemaFieldInfo5.fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
		schemaFieldInfo5.bGroupDisp = (webpart as XsltListViewWebPart)?.ModernGroupInUTC ?? false;
		bool flag2 = true;
		bool flag3 = false;
		if (fieldByInternalName is SPFieldDateTime sPFieldDateTime)
		{
			flag3 = SPRelativeDateTime.isFriendlyDateTimeEnabled(sPFieldDateTime);
			if (flag && !bHasExternalDataSource)
			{
				flag2 = sPFieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			}
		}
		if (!flag2 || flag3)
		{
			schemaFieldInfo5.virtualField = VirtualFieldType.DateOnly;
		}
		schemaFieldInfo5.schemaIndex = generatedFields.Count;
		generatedFields.Add(schemaFieldInfo5.fieldName, schemaFieldInfo5);
	}

	internal static bool IsSimpleType(Type type)
	{
		if (!(type == null) && !type.IsPrimitive && !(type == typeof(SPFieldUrlValue)) && !(type == typeof(string)) && !(type == typeof(DateTime)) && !(type == typeof(decimal)))
		{
			return type == typeof(Guid);
		}
		return true;
	}

	internal static XmlDocument GetHierarchicalDocument(IHierarchicalDataSource ds)
	{
		if (!(ds is BaseXmlDataSource baseXmlDataSource) || !string.IsNullOrEmpty(baseXmlDataSource.XPath))
		{
			return HierarchicalViewToXmlDocument(ds.GetHierarchicalView(string.Empty));
		}
		return baseXmlDataSource.GetXmlDocument();
	}

	internal static XPathNavigator GetHierarchicalXPathNavigator(IHierarchicalDataSource ds)
	{
		return GetHierarchicalDocument(ds).CreateNavigator();
	}

	internal static XmlDocument HierarchicalViewToXmlDocument(HierarchicalDataSourceView hierView)
	{
		IHierarchicalEnumerable hierarchicalEnumerable = hierView.Select();
		List<XmlNode> list = null;
		XmlDocument xmlDocument = null;
		if (hierarchicalEnumerable is XmlHierarchicalEnumerable)
		{
			list = new List<XmlNode>();
			foreach (IHierarchyData item in hierarchicalEnumerable)
			{
				XmlNode xmlNode = (XmlNode)item.Item;
				if (xmlNode.OwnerDocument != null && xmlNode == xmlNode.OwnerDocument.DocumentElement)
				{
					return xmlNode.OwnerDocument;
				}
				if (xmlDocument == null)
				{
					xmlDocument = xmlNode.OwnerDocument;
				}
				list.Add(xmlNode);
			}
			xmlDocument.LoadXml("<dataRoot />");
			for (int i = 0; i < list.Count; i++)
			{
				xmlDocument.DocumentElement.AppendChild(list[i]);
			}
		}
		else
		{
			Hashtable nameTable = new Hashtable();
			xmlDocument = new XmlDocument();
			list = HierarchicalDataToXmlHelper(hierarchicalEnumerable, xmlDocument, nameTable);
			if (list.Count == 1)
			{
				xmlDocument.AppendChild(list[0]);
			}
			else
			{
				xmlDocument.LoadXml("<dataRoot />");
				for (int j = 0; j < list.Count; j++)
				{
					xmlDocument.DocumentElement.AppendChild(list[j]);
				}
			}
		}
		return xmlDocument;
	}

	private static List<XmlNode> HierarchicalDataToXmlHelper(IHierarchicalEnumerable hierData, XmlDocument parentDoc, Hashtable nameTable)
	{
		IEnumerator enumerator = hierData.GetEnumerator();
		List<XmlNode> list = new List<XmlNode>();
		Hashtable hashtable = nameTable;
		bool flag = false;
		while (enumerator.MoveNext())
		{
			if (flag)
			{
				hashtable = nameTable;
				flag = false;
			}
			IHierarchyData hierarchyData = hierData.GetHierarchyData(enumerator.Current);
			INavigateUIData navigateUIData = hierarchyData as INavigateUIData;
			string text = null;
			PropertyDescriptor defaultProperty = TypeDescriptor.GetDefaultProperty(hierarchyData);
			if (defaultProperty != null)
			{
				text = defaultProperty.GetValue(hierarchyData).ToString();
			}
			else
			{
				if (navigateUIData == null)
				{
					continue;
				}
				text = "NavigateUIData";
			}
			int num = text.IndexOf(':');
			string text2 = string.Empty;
			string text3 = text;
			string empty = string.Empty;
			if (num > -1)
			{
				text2 = text.Substring(0, num);
				text3 = text.Substring(num + 1);
			}
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(hierarchyData);
			for (int i = 0; i < properties.Count; i++)
			{
				PropertyDescriptor propertyDescriptor = properties[i];
				string text4 = propertyDescriptor.Name;
				num = text4.IndexOf(':');
				string key = string.Empty;
				if (num > -1)
				{
					key = text4.Substring(num + 1);
					text4 = text4.Substring(0, num);
				}
				if (string.Compare(text4, "xmlns", StringComparison.Ordinal) != 0)
				{
					continue;
				}
				string text5 = propertyDescriptor.GetValue(hierarchyData).ToString();
				if (!hashtable.Contains(key) || !(text5 == (string)hashtable[key]))
				{
					if (!flag)
					{
						hashtable = (Hashtable)nameTable.Clone();
						flag = true;
					}
					if (hashtable.Contains(key))
					{
						hashtable.Remove(key);
					}
					hashtable.Add(key, text5);
				}
			}
			empty = (string)hashtable[text2];
			if (text3.Length == 0)
			{
				continue;
			}
			XmlNode xmlNode;
			if (text3.Substring(0, 1) == "#")
			{
				xmlNode = parentDoc.CreateNode(XmlNodeType.CDATA, text2, text3, empty);
				for (int j = 0; j < properties.Count; j++)
				{
					PropertyDescriptor propertyDescriptor2 = properties[j];
					if (propertyDescriptor2.Name.Length >= 6 && propertyDescriptor2.Name.Substring(0, 6) == "#Value")
					{
						xmlNode.Value = propertyDescriptor2.GetValue(hierarchyData).ToString();
					}
				}
			}
			else
			{
				xmlNode = parentDoc.CreateNode(XmlNodeType.Element, text2, text3, empty);
				XmlElement node = (XmlElement)xmlNode;
				if (hierarchyData is ISPHierarchyData iSPHierarchyData)
				{
					iSPHierarchyData.AddAttributes(parentDoc, ref node);
				}
				else if (navigateUIData != null)
				{
					if (navigateUIData.Name != null)
					{
						XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "Name", null) as XmlAttribute;
						xmlAttribute.Value = navigateUIData.Name;
						node.SetAttributeNode(xmlAttribute);
					}
					if (navigateUIData.Value != null)
					{
						XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "Value", null) as XmlAttribute;
						xmlAttribute.Value = navigateUIData.Value;
						node.SetAttributeNode(xmlAttribute);
					}
					if (navigateUIData.NavigateUrl != null)
					{
						XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "NavigateUrl", null) as XmlAttribute;
						xmlAttribute.Value = navigateUIData.NavigateUrl;
						node.SetAttributeNode(xmlAttribute);
					}
					if (navigateUIData.Description != null)
					{
						XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "Description", null) as XmlAttribute;
						xmlAttribute.Value = navigateUIData.Description;
						node.SetAttributeNode(xmlAttribute);
					}
				}
				else
				{
					properties = TypeDescriptor.GetProperties(hierarchyData);
					for (int k = 0; k < properties.Count; k++)
					{
						PropertyDescriptor propertyDescriptor3 = properties[k];
						if (propertyDescriptor3.Name.Length >= 5 && propertyDescriptor3.Name.Substring(0, 5) == "#Text")
						{
							XmlNode xmlNode2 = parentDoc.CreateNode(XmlNodeType.Text, propertyDescriptor3.Name, null);
							xmlNode2.Value = propertyDescriptor3.GetValue(hierarchyData).ToString();
							xmlNode.AppendChild(xmlNode2);
						}
						else if (propertyDescriptor3.Name.Length >= 1 && !(propertyDescriptor3.Name.Substring(0, 1) == "#"))
						{
							string text6 = propertyDescriptor3.Name;
							num = text6.IndexOf(':');
							string text7 = string.Empty;
							if (num > -1)
							{
								text7 = text6.Substring(0, num);
								text6 = text6.Substring(num + 1);
							}
							if ((text7.Length <= 0 || !(text7 == "xmlns")) && (text7.Length != 0 || !(text6 == "xmlns")))
							{
								string namespaceURI = (string)hashtable[text7];
								XmlAttribute xmlAttribute2 = parentDoc.CreateNode(XmlNodeType.Attribute, text7, text6, namespaceURI) as XmlAttribute;
								xmlAttribute2.Value = propertyDescriptor3.GetValue(hierarchyData).ToString();
								node.SetAttributeNode(xmlAttribute2);
							}
						}
					}
				}
			}
			if (hierarchyData.HasChildren)
			{
				List<XmlNode> list2 = HierarchicalDataToXmlHelper(hierarchyData.GetChildren(), parentDoc, hashtable);
				for (int l = 0; l < list2.Count; l++)
				{
					xmlNode.AppendChild(list2[l]);
				}
			}
			list.Add(xmlNode);
		}
		return list;
	}

	private string UTF8toUnicode(string utf8String)
	{
		string empty = string.Empty;
		if (utf8String.Length == 0)
		{
			return empty;
		}
		byte[] array = new byte[utf8String.Length];
		for (int i = 0; i < utf8String.Length; i++)
		{
			array[i] = (byte)utf8String[i];
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return uTF8Encoding.GetString(array);
	}

	public static XPathNavigator ConstructXPathNavigator(IEnumerable dataEnumeration, ArrayList attributes, string dataCollectionName, string dataItemName)
	{
		return new TabularListNavigator(dataEnumeration, attributes, dataCollectionName, dataItemName);
	}

	public static Control FindControlInNamingContainerStack(Control control, string controlId)
	{
		if (control == null || string.IsNullOrEmpty(controlId))
		{
			return null;
		}
		Control control2 = null;
		for (Control control3 = ((control is INamingContainer) ? control : control.NamingContainer); control3 != null; control3 = control3.NamingContainer)
		{
			control2 = control3.FindControl(controlId);
			if (control2 != null)
			{
				break;
			}
		}
		return control2;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaiseCallbackEvent(string eventArgument)
	{
		this.eventArgument = eventArgument;
	}

	protected virtual void SetDataSourceProperties()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual string GetCallbackResult()
	{
		if (string.Compare(eventArgument, 0, "__filter", 0, 8, StringComparison.Ordinal) == 0)
		{
			string filterStr = eventArgument.Substring(10, eventArgument.Length - 11);
			return DoCallBackFilters(filterStr);
		}
		if (string.Compare(eventArgument, 0, "__fetchData", 0, 8, StringComparison.Ordinal) == 0)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			AsyncRefresh = false;
			InitialAsyncDataFetch = false;
			EnsureChildControls();
			RenderControl(writer);
			return stringWriter.ToString();
		}
		return string.Empty;
	}

	public void InvalidateView()
	{
		ForceTransformRerun();
		EnsureChildControls();
	}

	internal static string UpdateRootFolderQuery(string queryString, SPResourcePath rootFolder)
	{
		if (!SPResourcePath.IsNullOrEmpty(rootFolder))
		{
			int num = queryString.IndexOf("<Where>", StringComparison.OrdinalIgnoreCase);
			int num2 = queryString.IndexOf("</Where>", StringComparison.OrdinalIgnoreCase);
			if (num2 > num && num >= 0)
			{
				queryString = queryString.Substring(0, num) + queryString.Substring(num2 + "</Where>".Length);
			}
			queryString = queryString + "<Where><Eq><FieldRef Name=\"FileRef\"/><Value Type=\"Text\">" + rootFolder.DecodedUrl + "</Value></Eq></Where>";
		}
		return queryString;
	}

	private string DoCallBackFilters(string filterStr)
	{
		char value = ' ';
		string text = string.Empty;
		string text2 = string.Empty;
		int num = filterStr.LastIndexOf(value);
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		int num2 = currentCulture.LCID;
		_forAJAXDropDown = true;
		string text3 = null;
		if (num > 0)
		{
			text3 = filterStr.Substring(num + 1, filterStr.Length - num - 1);
			if (UniqueID != text3)
			{
				Control control = null;
				for (Control control2 = Parent; control2 != null; control2 = control2.NamingContainer)
				{
					control = control2.FindControl(text3);
					if (control != null)
					{
						break;
					}
				}
				while (control != null && control != this && !(control is DataFormWebPart))
				{
					control = control.Parent;
				}
				if (control != this && control != null)
				{
					DataFormWebPart dataFormWebPart = control as DataFormWebPart;
					dataFormWebPart.RaiseCallbackEvent("__filter={" + filterStr + "}");
					return dataFormWebPart.GetCallbackResult();
				}
			}
			filterStr = filterStr.Substring(0, num);
		}
		num = filterStr.LastIndexOf(value);
		if (num > 0)
		{
			text2 = filterStr.Substring(num + 1, filterStr.Length - num - 1);
			if (text2.IndexOf(':') > 0)
			{
				text2 = text2.Substring(text2.IndexOf(':') + 1);
			}
			int num3;
			if ((num3 = text2.IndexOf(';')) > 0)
			{
				try
				{
					num2 = Convert.ToInt32(text2.Substring(num3 + 1), CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
				if (num2 <= 0)
				{
					num2 = currentCulture.LCID;
				}
				text2 = text2.Substring(0, num3);
			}
			text2 = text2.ToLower(currentCulture);
			switch (text2)
			{
			case "int":
			case "float":
			case "double":
				text2 = "number";
				break;
			}
			filterStr = filterStr.Substring(0, num);
		}
		num = filterStr.LastIndexOf(value);
		if (num > 0)
		{
			text = filterStr.Substring(num + 1, filterStr.Length - num - 1);
			filterStr = filterStr.Substring(0, num);
		}
		string text4 = string.Empty;
		bool flag = FilterOperations.ContainsKey(text);
		bool flag2 = text2.ToLower(currentCulture) == "datetime";
		string text5 = text;
		if (text5.StartsWith("@"))
		{
			text5 = text5.Substring(1);
		}
		_adhocFilterName = text5;
		SPDataSource sPDataSource = DataSource as SPDataSource;
		if (DscText == null)
		{
			if (sPDataSource != null)
			{
				ApplyFilters();
			}
			ApplyDistinctFilterForCallback(text);
		}
		if (sPDataSource != null)
		{
			string empty = string.Empty;
			string selectCommand = sPDataSource.SelectCommand;
			try
			{
				DataFormDdwRuntime dataFormDdwRuntime = new DataFormDdwRuntime();
				dataFormDdwRuntime.Wp = this;
				SPQuery sPQuery = new SPQuery();
				string text6 = GetFilterQuery(this, selectCommand);
				string text7 = "1";
				string text8 = string.Empty;
				if (sPDataSource.List.HasExternalDataSource)
				{
					text7 = int.MaxValue.ToString(CultureInfo.InvariantCulture);
					text8 = view.Method;
					text6 = text6 + "<OrderBy><FieldRef Name=\"" + text5 + "\"/></OrderBy>";
				}
				string text9 = ((sPDataSource == null || !sPDataSource.IncludeRootFolder) ? "<View>" : "<View IncludeRootFolder=\"TRUE\">");
				string text10 = text9;
				text9 = text10 + "<Query>" + text6 + "</Query><ViewFields><FieldRef Name='" + SPHttpUtility.HtmlEncode(text5) + "'/></ViewFields><RowLimit> " + text7 + "</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty>" + text8 + "</View>";
				sPQuery.ViewXml = text9;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<SELECT>");
				AddOptionTag(stringBuilder, dataFormDdwRuntime, text3, text, flag);
				string hrefValue = string.Empty;
				string text11 = string.Empty;
				if (sPDataSource.List != null && sPDataSource.List.HasExternalDataSource)
				{
					stringBuilder.Append(SPExternalList.RenderFilterOptions(sPQuery, base.Web, SPList, text, dataFormDdwRuntime, text3, clientRender: false));
				}
				else
				{
					base.Web.Request.SetVar(base.Web.Url, "Filter", "1");
					base.Web.Request.SetVar(base.Web.Url, "FilterOnly", "1");
					empty = SPList.RenderAsHtml(sPQuery);
					int num4 = -1;
					int num5 = empty.IndexOf("</OPTION", num4 + 1);
					if (num5 == -1)
					{
						return string.Empty;
					}
					for (num5 = empty.IndexOf("<OPTION", num5 + 1); num5 >= 0; num5 = empty.IndexOf("<OPTION", num5 + 1))
					{
						int num6 = empty.IndexOf('"', num5);
						int num7 = empty.IndexOf('"', num6 + 1);
						if (num6 > 0 && num7 > num6)
						{
							hrefValue = empty.Substring(num6 + 1, num7 - num6 - 1);
						}
						num6 = empty.IndexOf('>', num7 + 1);
						num7 = empty.IndexOf('<', num6);
						if (num7 > num6 && num6 > 0)
						{
							text11 = empty.Substring(num6 + 1, num7 - num6 - 1);
						}
						if (text5 == "_ModerationStatus")
						{
							hrefValue = text11;
						}
						AddOptionTag(stringBuilder, dataFormDdwRuntime, text3, text, flag, text11, hrefValue, clientRender: false);
					}
				}
				stringBuilder.Append("</SELECT>");
				return stringBuilder.ToString();
			}
			catch (Exception)
			{
			}
		}
		if (string.IsNullOrEmpty(text4))
		{
			if (!GetNodeRowsVariable(out var _, out var nodeRowsVariable))
			{
				return "";
			}
			if (nodeRowsVariable == null || nodeRowsVariable.Attributes["select"] == null)
			{
				return "";
			}
			text4 = nodeRowsVariable.Attributes["select"].Value;
			if (string.IsNullOrEmpty(text))
			{
				num = text4.LastIndexOf('/');
				if (num > 0)
				{
					text = text4.Substring(num + 1, text4.Length - num - 1);
				}
			}
		}
		string text12 = text;
		if (flag2)
		{
			text12 = "ddwrt:DateTimeTick(" + text + ")";
		}
		_cachedXSL = string.Format(CultureInfo.InvariantCulture, wzDoCallBackFiltersXSL, text2, text, flag ? "1" : "", num2, text4, text12) + wzDoCallBackFiltersXSL2;
		_customizedXsl = null;
		_bypassXSLCache = true;
		SetDataSourceProperties();
		PrepareAndPerformTransform();
		_forAJAXDropDown = false;
		return EscapeEncode(_partContent, expanded: false);
	}

	internal static string GetFilterQuery(DataFormWebPart webPart, string selectCommand)
	{
		string query = string.Empty;
		int num = selectCommand.IndexOf(RequiredWherePrefix, StringComparison.OrdinalIgnoreCase);
		int num2 = selectCommand.IndexOf(RequiredWhereSuffix, StringComparison.OrdinalIgnoreCase);
		if (num >= 0 && num2 > num)
		{
			query = selectCommand.Substring(num, num2 - num + RequiredWhereSuffix.Length);
		}
		webPart.ResolveParameterBindingsToParameterValues();
		SortedList<string, object> sortedList = new SortedList<string, object>();
		foreach (object item in webPart.ParameterValues.Collection)
		{
			DictionaryEntry dictionaryEntry = (DictionaryEntry)item;
			sortedList.Add((string)dictionaryEntry.Key, dictionaryEntry.Value);
		}
		return SPDataSourceView.ReplaceCAMLParametersWithValues(sortedList, query, webPart);
	}

	internal void AddOptionTag(StringBuilder sb, DataFormDdwRuntime runtime, string guidStr, string fieldName, bool filterInUse)
	{
		string text = "NotUTF8;__filter={" + EscapeEncode(fieldName) + "=##dvt_all##}";
		sb.Append("<OPTION href=\"");
		if (!string.IsNullOrEmpty(guidStr) && guidStr != UniqueID)
		{
			sb.Append("__doPostBack('");
			sb.Append(guidStr);
			sb.Append("','");
			sb.Append(text);
			sb.Append("')");
		}
		else
		{
			sb.Append(runtime.GenFireServerEvent(text));
		}
		sb.Append("\">");
		if (filterInUse)
		{
			sb.Append("1");
		}
		sb.Append("</OPTION>");
	}

	internal static void AddOptionTag(StringBuilder sb, DataFormDdwRuntime runtime, string guidStr, string fieldName, bool filterInUse, string fieldValue, string hrefValue, bool clientRender)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		sb.Append("<OPTION");
		if (!clientRender)
		{
			string text = "NotUTF8;__filter={" + EscapeEncode(fieldName) + "=" + EscapeEncode(hrefValue) + "}";
			sb.Append(" href=\"");
			if (!string.IsNullOrEmpty(guidStr) && guidStr != runtime.wp.UniqueID)
			{
				sb.Append("__doPostBack('");
				sb.Append(guidStr);
				sb.Append("','");
				sb.Append(text);
				sb.Append("')");
			}
			else
			{
				sb.Append(runtime.GenFireServerEvent(text));
			}
			sb.Append("\"");
		}
		else
		{
			sb.Append(" value=\"");
			sb.Append(EscapeEncodeDisplayName(fieldValue));
			sb.Append("\"");
		}
		if (filterInUse && ((DataFormWebPart)runtime.wp).FilterOperations.ContainsKey(fieldName) && string.Compare(hrefValue, ((DataFormWebPart)runtime.wp).FilterOperations[fieldName].FilterValue, StringComparison.Ordinal) == 0)
		{
			sb.Append(" selected");
		}
		sb.Append(">");
		sb.Append(EscapeEncodeDisplayName(fieldValue));
		sb.Append("</OPTION>");
	}
}

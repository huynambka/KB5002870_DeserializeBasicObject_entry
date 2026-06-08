using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Caching;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ListView")]
public abstract class BaseXsltListWebPart : DataFormWebPart, IWebPartPageComponentProvider, ITrackingPersonalizable
{
	internal enum FieldFlag
	{
		NORMAL,
		TEXTFIELD,
		DATETIMEORIGINAL,
		LOOKUP
	}

	private const string SELECTEDID = "SelectedID";

	internal const string FILTERDATA = "FilterData";

	internal const int FILTERDATALENGTH = 10;

	private const string GlobalXslKey = "Global$Xsl";

	internal bool ecbmode;

	internal bool expandForClient;

	private string _baseXsltHashKey;

	private bool _hasCustomizedXsl;

	protected string _jsLink;

	private string _ghostedXslLink;

	private string _ghostedXsl;

	private ViewToolBar m_toolbar;

	private bool useSchemaXmlToolbar;

	private bool useSchemaXmlToolbarInitialized;

	private bool autoMode;

	private string _cssStyleSheet;

	private string _xslFileName;

	protected string defaultXSLName = string.Empty;

	private string viewguid;

	internal ViewType viewType = ViewType.Html;

	protected int _viewCount = int.MinValue;

	internal string _firstRow;

	internal int _pageFirstRow;

	internal bool _rootFolderSetByMeetingInfo;

	internal static readonly string FILTERFIELD = "FilterField";

	internal static readonly int FILTERFIELDLENGTH = FILTERFIELD.Length;

	internal static readonly string FILTERFIELDS = "FilterFields";

	internal static readonly int FILTERFIELDSLENGTH = FILTERFIELDS.Length;

	internal static readonly string FILTERVALUE = "FilterValue";

	internal static readonly int FILTERVALUELENGTH = FILTERVALUE.Length;

	internal static readonly string FILTERVALUES = "FilterValues";

	internal static readonly int FILTERVALUESLENGTH = FILTERVALUES.Length;

	internal static readonly string FILTERLOOKUPID = "FilterLookupId";

	internal static readonly int FILTERLOOKUPIDLENGTH = FILTERLOOKUPID.Length;

	internal static readonly string FILTEROP = "FilterOp";

	internal static readonly int FILTEROPLENGTH = FILTEROP.Length;

	internal static readonly string XslOneString = "1";

	internal static readonly string XslZeroString = "0";

	internal static readonly string SORTFIELD = "SortField";

	internal static readonly string SORTDIR = "SortDir";

	internal static readonly string ASCENDING = "ascending";

	internal static readonly string ASC = "Asc";

	internal static readonly string DESCENDING = "descending";

	internal static readonly string DESC = "Desc";

	internal List<QueryStringParameter> _queryStringParamers;

	private bool? autoFire;

	internal SPWeb m_realWeb;

	internal Guid realViewID = Guid.Empty;

	internal bool m_hasEffectiveList;

	private bool m_effectiveListChecked;

	private string m_rootFolderOverride;

	private bool _queryStringResolved;

	private static readonly Guid queryStringRootFolderUrlKillSwitch = new Guid("7E72DC15-3B00-4A1C-9B12-9F98929D9B9D");

	internal bool hasCreateDateField;

	internal SingleDataSource _singleDataSource;

	private static object c_globalXsltCompiledObject = null;

	internal SPRenderListDataParameters RenderListDataParameters { get; set; }

	internal SPRenderListDataOverrideParameters RenderListDataOverrideParameters { get; set; }

	[ManagedLink(Fixup = true)]
	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[RequiresDesignerPermission]
	public string JSLink
	{
		get
		{
			return _jsLink;
		}
		set
		{
			Utility.SetMemberString(ref _jsLink, value);
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string BaseXsltHashKey
	{
		get
		{
			if (_baseXsltHashKey == null)
			{
				BaseXsltInfo baseXsltInfo = BaseXsltInfo(XslFileName);
				if (baseXsltInfo != null)
				{
					_baseXsltHashKey = ComputeBaseXslHashKey(baseXsltInfo.hashKey);
				}
			}
			return _baseXsltHashKey;
		}
		set
		{
			_baseXsltHashKey = value;
		}
	}

	internal override byte[] CustomizedXsl
	{
		get
		{
			if (!_hasCustomizedXsl && !IsGhosted)
			{
				bool flag = false;
				if (_customizedXsl == null)
				{
					if (SPUtilityInternal.IsUserAuthenticated)
					{
						BaseXsltInfo baseXsltInfo = BaseXsltInfo(XslFileName);
						_customizedXsl = GenerateCustomizedXsl(baseXsltInfo);
						flag = true;
					}
				}
				else
				{
					BaseXsltInfo baseXsltInfo2 = BaseXsltInfo(XslFileName);
					if (baseXsltInfo2 != null && ComputeBaseXslHashKey(baseXsltInfo2.hashKey) != BaseXsltHashKey)
					{
						if (SPUtilityInternal.IsUserAuthenticated)
						{
							_customizedXsl = GenerateCustomizedXsl(baseXsltInfo2);
							flag = true;
							BaseXsltHashKey = ComputeBaseXslHashKey(baseXsltInfo2.hashKey);
						}
						else
						{
							_customizedXsl = null;
						}
					}
				}
				if (flag && _customizedXsl != null && _customizedXsl.Length > 0 && base.WebPartManager != null && base.Zone != null)
				{
					if (!string.IsNullOrEmpty(SingleDataSource._baseViewId))
					{
						base.ViewId = Convert.ToInt32(SingleDataSource._baseViewId, CultureInfo.InvariantCulture);
					}
					base.WebPartManager.SaveChanges(base.StorageKey);
					base.WebPartManager.CacheWriteInternal(base.StorageKey, _customizedXsl, Storage.Shared);
				}
				_hasCustomizedXsl = true;
			}
			return _customizedXsl;
		}
	}

	public override bool IsGhosted
	{
		get
		{
			if (string.IsNullOrEmpty(Xsl))
			{
				return string.IsNullOrEmpty(base.XslLink);
			}
			return false;
		}
	}

	[Browsable(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebPartStorage(Storage.Shared)]
	public Guid WebId
	{
		get
		{
			return webId;
		}
		set
		{
			webId = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared, true)]
	public bool IsClientRender { get; set; }

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string GhostedXslLink
	{
		get
		{
			if (!string.IsNullOrEmpty(_ghostedXslLink))
			{
				return _ghostedXslLink;
			}
			if (!IsClientRender)
			{
				EnsureView();
			}
			if (view != null)
			{
				_ghostedXslLink = view.XslLink;
			}
			if (string.IsNullOrEmpty(_ghostedXslLink))
			{
				return defaultXSLName;
			}
			return _ghostedXslLink;
		}
		set
		{
			Utility.SetMemberString(ref _ghostedXslLink, value);
		}
	}

	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public string GhostedXsl
	{
		get
		{
			if (_ghostedXsl == null && view != null)
			{
				_ghostedXsl = view.Xsl;
			}
			return _ghostedXsl;
		}
		set
		{
			Utility.SetMemberString(ref _ghostedXsl, value);
		}
	}

	internal override Hashtable XPathToFieldInfoMapFromDataFields
	{
		get
		{
			if (_fieldNameXPaths.Count > 0)
			{
				return _fieldNameXPaths;
			}
			if (SPList == null)
			{
				return base.XPathToFieldInfoMapFromDataFields;
			}
			if (NeedVirtualDocUrlField())
			{
				ListViewRowProviderInterface.GetDocumentUrlFieldInfo(SPList, out var name, out var display);
				_fieldNameXPaths[name] = new DataFormFieldInfo(display);
			}
			foreach (SPField field in SPList.Fields)
			{
				if (!SPDataSourceView.IsFieldExcluded(field, bCheckDesignTime: false) && (field.Fields.List.HasExternalDataSource || !field.Hidden))
				{
					_fieldNameXPaths[field.InternalName] = new DataFormFieldInfo(field.Title + field.AuthoringInfo, field.Type == SPFieldType.Lookup);
				}
			}
			return _fieldNameXPaths;
		}
	}

	internal virtual string ParameterValueSelectId => "SelectedID";

	internal override DataTable ConnectionProviderDataTable
	{
		get
		{
			if (_rowData != null)
			{
				return _rowData;
			}
			if (base.DesignMode || Page == null || Page.Request == null || SPList == null)
			{
				return base.ConnectionProviderDataTable;
			}
			ResolveQueryStringsToParameterValues();
			string text = base.ParameterValues.GetAt(ParameterValueSelectId);
			SPListItem sPListItem = null;
			if (string.IsNullOrEmpty(text) || text == "-1")
			{
				if (_dataNavigator == null)
				{
					EnsureChildControls();
				}
				SPListNavigator sPListNavigator = _dataNavigator as SPListNavigator;
				if (sPListNavigator == null && AutoFire && SPList.HasExternalDataSource)
				{
					sPListNavigator = SingleDataSource.GetXPathNavigator() as SPListNavigator;
				}
				if (!AutoFire || sPListNavigator == null || sPListNavigator.ListItems == null || sPListNavigator.ListItems.Count <= 0)
				{
					return base.ConnectionProviderDataTable;
				}
				try
				{
					sPListItem = sPListNavigator.ListItems[0];
					text = Convert.ToString(SPList.HasExternalDataSource ? sPListItem["BdcIdentity"] : sPListItem["ID"], CultureInfo.InvariantCulture);
					base.ParameterValues.Set("SelectedID", text);
				}
				catch (ArgumentException)
				{
					return base.ConnectionProviderDataTable;
				}
			}
			try
			{
				int result = 0;
				if (int.TryParse(text, out result))
				{
					sPListItem = SPList.GetItemById(result, cacheRowsetAndId: false);
				}
				if (SPList.HasExternalDataSource)
				{
					SPList.Items.SetOnlyListItemsStateAsDirty();
					sPListItem = SPList.DataSource.GetListItemByBdcIdentity(SPList.Items, text);
				}
				if (sPListItem == null)
				{
					return base.ConnectionProviderDataTable;
				}
			}
			catch (ArgumentException)
			{
				return base.ConnectionProviderDataTable;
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
			bool flag = NeedVirtualDocUrlField();
			while (enumerator.MoveNext())
			{
				if (flag)
				{
					flag = false;
					string s = text;
					if (!int.TryParse(s, out var result2))
					{
						throw new InvalidOperationException();
					}
					string text2 = SPList.ParentWeb.ServerRelativeUrl;
					if (!text2.EndsWith("/"))
					{
						text2 += "/";
					}
					ListViewRowProviderInterface.GetDocumentUrlFieldInfo(SPList, out var name, out var _);
					dataRow[name] = text2 + SPList.GetItemById(result2).Url;
					continue;
				}
				string text3 = (string)enumerator.Key;
				try
				{
					SPField field = sPListItem.Fields.GetField(text3, bThrowException: false);
					if (field != null)
					{
						if ((field is SPFieldLookup && !(field as SPFieldLookup).AllowMultipleValues) || field is SPFieldCalculated)
						{
							field.IsXLVWPConnection = true;
							dataRow[(string)enumerator.Key] = field.GetFieldValueAsText(sPListItem[text3]);
							field.IsXLVWPConnection = false;
						}
						else
						{
							dataRow[(string)enumerator.Key] = sPListItem.GetValue(field, -1, (SPList.HasExternalDataSource || field is SPFieldBoolean) ? true : false, bThrowException: false);
						}
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1880518u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Failed to get Field value from FieldName {0}", text3);
				}
			}
			_rowData.Rows.Add(dataRow);
			return _rowData;
		}
	}

	internal int AppropriateBaseViewId
	{
		get
		{
			EnsureView();
			if (view != null && view.IsListView && SPList != null)
			{
				return Convert.ToInt32(view.BaseViewID, CultureInfo.InvariantCulture);
			}
			if (ListViewXmlDom != null)
			{
				XmlNode xmlNode = ListViewXmlDom.SelectSingleNode("/View");
				if (xmlNode != null && xmlNode.Attributes["BaseViewID"] != null)
				{
					return Convert.ToInt32(xmlNode.Attributes["BaseViewID"].Value, CultureInfo.InvariantCulture);
				}
			}
			if (SPList != null)
			{
				SPListTemplateType baseTemplate = SPList.BaseTemplate;
				if (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid)
				{
					SPView defaultView = SPList.DefaultView;
					if (defaultView != null)
					{
						return Convert.ToInt32(defaultView.BaseViewID, CultureInfo.InvariantCulture);
					}
				}
			}
			return 0;
		}
	}

	internal string AppropriateBaseViewGuid
	{
		get
		{
			EnsureView();
			if (view != null && view.IsListView && SPList != null)
			{
				return view.InternalName;
			}
			if (SPList != null)
			{
				SPListTemplateType baseTemplate = SPList.BaseTemplate;
				if (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid)
				{
					SPView defaultView = SPList.DefaultView;
					if (defaultView != null)
					{
						return defaultView.InternalName;
					}
				}
			}
			return null;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("DataViewWebPartNoDefaultStyleLiteral", "Miscellaneous", "DataViewWebPartNoDefaultStyleDescription")]
	[WebBrowsable(false)]
	public override string NoDefaultStyle
	{
		get
		{
			return _noDefaultStyle;
		}
		set
		{
			Utility.SetMemberString(ref _noDefaultStyle, value);
			base.UseDefaultStyles = 0 == string.Compare(_noDefaultStyle, "false", StringComparison.OrdinalIgnoreCase);
		}
	}

	internal string ToolbarType
	{
		get
		{
			EnsureView();
			if (view != null)
			{
				return view.ToolbarType;
			}
			return null;
		}
	}

	internal override ViewToolBar ToolbarControl
	{
		get
		{
			try
			{
				if (m_toolbar == null && !UseSchemaXmlToolbar)
				{
					EnsureView();
					if (SPList != null && view != null)
					{
						m_toolbar = ListViewWebPart.CreateViewToolBar(base.Web, SPList, view, base.PageComponent, viewType, base.Qualifier);
						if (!string.IsNullOrEmpty(view.ToolbarTemplateName))
						{
							m_toolbar.TemplateName = view.ToolbarTemplateName;
						}
					}
				}
			}
			catch (ArgumentException)
			{
			}
			return m_toolbar;
		}
	}

	internal override bool UseSchemaXmlToolbar
	{
		get
		{
			if (useSchemaXmlToolbarInitialized)
			{
				return useSchemaXmlToolbar;
			}
			EnsureView();
			if (_splist != null && view != null && (view.UseSchemaXmlToolbar || (view.ToolbarType != "Standard" && view.ToolbarType != "ShowToolbar")))
			{
				useSchemaXmlToolbar = true;
			}
			useSchemaXmlToolbarInitialized = true;
			return useSchemaXmlToolbar;
		}
	}

	internal bool AutoMode
	{
		get
		{
			return autoMode;
		}
		set
		{
			autoMode = value;
		}
	}

	public override bool CanHaveServerControls
	{
		get
		{
			if (!base.CanHaveServerControls && !UseSchemaXmlToolbar && ToolbarControl != null)
			{
				if (AutoMode && Page != null)
				{
					return Page.IsPostBack;
				}
				return false;
			}
			return true;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public override string CssStyleSheet
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (string.IsNullOrEmpty(_cssStyleSheet))
			{
				if (_splist != null && view != null)
				{
					_cssStyleSheet = view.CssStyleSheet;
				}
				else
				{
					_cssStyleSheet = string.Empty;
				}
			}
			return _cssStyleSheet;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			_cssStyleSheet = value;
		}
	}

	internal string XslFileName
	{
		get
		{
			if (string.IsNullOrEmpty(_xslFileName))
			{
				if (view != null)
				{
					_xslFileName = view.XslLink;
					if (string.IsNullOrEmpty(_xslFileName))
					{
						_xslFileName = defaultXSLName;
					}
				}
				else
				{
					_xslFileName = GhostedXslLink;
				}
			}
			return _xslFileName;
		}
	}

	internal override string XslText
	{
		get
		{
			if (string.IsNullOrEmpty(base.XslText))
			{
				string text = null;
				if (view != null)
				{
					text = view.XslLink;
					if (string.IsNullOrEmpty(text))
					{
						text = defaultXSLName;
					}
					else if (view.CanHaveServerControl)
					{
						CanHaveServerControls = true;
					}
					if (!string.IsNullOrEmpty(text))
					{
						_cachedXSL = view.Xsl;
						if (!string.IsNullOrEmpty(_cachedXSL))
						{
							_cachedXSL.Trim();
							if (_cachedXSL.StartsWith("<![CDATA[") && _cachedXSL.EndsWith("]]>"))
							{
								_cachedXSL = _cachedXSL.Substring(9, _cachedXSL.Length - 12);
							}
							return _cachedXSL;
						}
					}
				}
				else
				{
					text = GhostedXslLink;
				}
				ULS.SendTraceTag(1768516961u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Getting XSLText from {0}", text);
				string text2 = Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsSetupPath(Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel) + Path.DirectorySeparatorChar + "xsl" + Path.DirectorySeparatorChar;
				string path = text2 + text;
				if (string.IsNullOrEmpty(_cachedXSL))
				{
					using StreamReader streamReader = new StreamReader(path);
					_cachedXSL = streamReader.ReadToEnd();
				}
			}
			return _cachedXSL;
		}
	}

	[WebPartStorage(Storage.None)]
	public string ViewGuid
	{
		get
		{
			return Utility.GetMemberString(viewguid);
		}
		set
		{
			Utility.SetMemberString(ref viewguid, value);
			view = null;
		}
	}

	internal override Guid ViewID
	{
		get
		{
			if (Microsoft.SharePoint.Utilities.SPUtility.TryParseGuid(ViewGuid, out var guid))
			{
				return guid;
			}
			return base.ViewID;
		}
	}

	protected internal override bool ShouldCacheTransform => !_bypassXSLCache;

	private bool AutoFire
	{
		get
		{
			if (autoFire.HasValue)
			{
				return autoFire.Value;
			}
			autoFire = _fireInitialRow;
			SPWebPartManager webPartManager = base.WebPartManager;
			if (webPartManager != null && autoFire == true)
			{
				for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
				{
					SPWebPartConnection sPWebPartConnection = webPartManager.SPWebPartConnections[i];
					if (sPWebPartConnection.Provider == this && sPWebPartConnection.IsCrossPage)
					{
						autoFire = false;
						break;
					}
				}
			}
			return autoFire.Value;
		}
	}

	internal string GroupName { get; set; }

	internal bool HasGroupBy { get; set; }

	internal bool HasCustomFormatter { get; set; }

	protected override SPView ContextView
	{
		get
		{
			EnsureView();
			return view;
		}
	}

	internal SingleDataSource SingleDataSource
	{
		get
		{
			if (_singleDataSource == null)
			{
				_singleDataSource = new SingleDataSource(GetDataSource());
				if (ListViewXmlDom != null)
				{
					XmlNode xmlNode = ListViewXmlDom.SelectSingleNode("ViewStyle");
					if (xmlNode != null && xmlNode.Attributes["ID"] != null)
					{
						_singleDataSource._viewStyleId = xmlNode.Attributes["ID"].Value;
					}
					xmlNode = ListViewXmlDom.SelectSingleNode("/View");
					if (xmlNode != null && xmlNode.Attributes["BaseViewID"] != null)
					{
						_singleDataSource._baseViewId = xmlNode.Attributes["BaseViewID"].Value;
					}
					if (SPList != null)
					{
						xmlNode = ListViewXmlDom.SelectSingleNode("RowLimit");
						if (xmlNode != null && xmlNode.FirstChild != null)
						{
							_singleDataSource._rowLimit = xmlNode.FirstChild.Value;
						}
						List<Pair> list = new List<Pair>();
						XmlNode xmlNode2 = ListViewXmlDom.SelectSingleNode("Aggregations[not(@Value='Off')]");
						if (xmlNode2 != null)
						{
							XmlNodeList xmlNodeList = xmlNode2.SelectNodes("FieldRef");
							foreach (XmlNode item in xmlNodeList)
							{
								XmlAttribute xmlAttribute = item.Attributes["Name"];
								XmlAttribute xmlAttribute2 = item.Attributes["Type"];
								if (xmlAttribute != null && xmlAttribute2 != null && !string.IsNullOrEmpty(xmlAttribute.Value))
								{
									list.Add(new Pair(xmlAttribute.Value, xmlAttribute2.Value));
								}
							}
							_singleDataSource._aggregateString = xmlNode2.OuterXml;
						}
						if (list.Count > 0)
						{
							_singleDataSource._aggregateList = list;
						}
						XmlNodeList xmlNodeList2 = ListViewXmlDom.SelectNodes("Query/GroupBy/FieldRef");
						if (xmlNodeList2.Count > 0)
						{
							XmlNode xmlNode4 = xmlNodeList2[0];
							if (xmlNode4 != null && xmlNode4.Attributes["Name"] != null)
							{
								_singleDataSource._groupName = xmlNode4.Attributes["Name"].Value;
							}
							if (xmlNodeList2.Count > 1)
							{
								xmlNode4 = xmlNodeList2[1];
								if (xmlNode4 != null && xmlNode4.Attributes["Name"] != null)
								{
									_singleDataSource._groupName2 = xmlNode4.Attributes["Name"].Value;
								}
							}
						}
						else if (!string.IsNullOrEmpty(GroupName))
						{
							_singleDataSource._groupName = GroupName;
						}
						_singleDataSource._xslLvwp = this;
						_singleDataSource._templateType = Convert.ToInt32(SPList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
					}
				}
			}
			return _singleDataSource;
		}
	}

	public virtual WebPartContextualInfo WebPartContextualInfo => ListViewWebPart.GetListViewWebPartContextualInfo(this, SPList, view, ToolbarControl == null);

	public bool TracksChanges
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	protected BaseXsltListWebPart()
	{
		base.UseDefaultStyles = false;
		ChromeType = PartChromeType.Default;
		ExportMode = WebPartExportMode.None;
	}

	internal BaseXsltInfo BaseXsltInfo(string xslFileName)
	{
		if (string.IsNullOrEmpty(xslFileName) || IsGhosted)
		{
			return null;
		}
		int num = ((SPList != null) ? SPList.ParentWeb.Site.CompatibilityLevel : Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel);
		string key = VersionedXslFileName(xslFileName, num);
		if (!DataFormWebPart._baseXsltInfo.ContainsKey(key))
		{
			lock (DataFormWebPart.g_Lock)
			{
				if (!DataFormWebPart._baseXsltInfo.ContainsKey(key))
				{
					string path = Microsoft.SharePoint.Utilities.SPUtility.GetLayoutsSetupPath(num) + Path.DirectorySeparatorChar + "xsl" + Path.DirectorySeparatorChar + xslFileName;
					string s = null;
					using (StreamReader streamReader = new StreamReader(path))
					{
						s = streamReader.ReadToEnd();
					}
					CloneableHashTable cloneableHashTable = new CloneableHashTable();
					XmlResolver xmlResolver = new WSSXmlUrlResolver(this, cloneableHashTable, addFileHash: true, useFileHash: true);
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					STransform sTransform = STransform.CreateBaseTransform(xmlTextReader, XsltSettings.Default, xmlResolver, DataFormWebPart.BaseGuid);
					BaseXsltInfo baseXsltInfo = new BaseXsltInfo();
					baseXsltInfo.baseXslt = sTransform;
					baseXsltInfo.hashKey = cloneableHashTable.GetHashKey();
					STransformResolver sTransformResolver = new STransformResolver();
					sTransformResolver.AddTransform(sTransform);
					baseXsltInfo.delterFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.All, sTransformResolver));
					DataFormWebPart._baseXsltInfo.Add(key, baseXsltInfo);
				}
			}
		}
		return DataFormWebPart._baseXsltInfo[key];
	}

	private string ComputeBaseXslHashKey(string hashKey)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(hashKey);
		stringBuilder.Append(' ');
		stringBuilder.Append(SingleDataSource._baseViewId);
		stringBuilder.Append(' ');
		stringBuilder.Append(SingleDataSource._templateType);
		stringBuilder.Append(' ');
		stringBuilder.Append(SingleDataSource._viewStyleId);
		stringBuilder.Append(' ');
		stringBuilder.Append(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString());
		return stringBuilder.ToString();
	}

	private byte[] GenerateCustomizedXsl(BaseXsltInfo baseXsltInfo)
	{
		if (baseXsltInfo != null)
		{
			lock (DataFormWebPart.g_Lock)
			{
				return AppDomainHelper.DoSerialize(baseXsltInfo.baseXslt, XslText, string.IsNullOrEmpty(SingleDataSource._baseViewId) ? string.Empty : SingleDataSource._baseViewId, string.IsNullOrEmpty(SingleDataSource._templateType) ? string.Empty : SingleDataSource._templateType, string.IsNullOrEmpty(SingleDataSource._viewStyleId) ? string.Empty : SingleDataSource._viewStyleId, CustomizedXslWorker);
			}
		}
		return null;
	}

	private static byte[] CustomizedXslWorker(STransform baseXslt, string Xsl, string baseViewID, string templateType, string viewStyleID)
	{
		if (baseXslt != null)
		{
			CloneableHashTable hashTable = new CloneableHashTable();
			using WSSXmlUrlResolver wSSXmlUrlResolver = new WSSXmlUrlResolver(null, hashTable);
			wSSXmlUrlResolver._forXlv = true;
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
			return array;
		}
		return null;
	}

	internal override void PartCacheUpdate(SPWebPartManager manager, byte[] webPartAllUsers, byte[] webPartPerUser)
	{
		if (webPartAllUsers != null)
		{
			_hasCustomizedXsl = false;
			_customizedXsl = webPartAllUsers;
		}
	}

	internal override bool IsMondoCAMLWebPart()
	{
		return true;
	}

	private bool NeedVirtualDocUrlField()
	{
		if (SPList != null)
		{
			return SPList.BaseType == SPBaseType.DocumentLibrary;
		}
		return false;
	}

	public bool ShouldSerializeWebId()
	{
		if (!base.SerializeAll)
		{
			if (WebId != Guid.Empty)
			{
				if (base.Web != null)
				{
					return !(base.Web.ID == WebId);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	internal void InvalidateViewInfo()
	{
		useSchemaXmlToolbarInitialized = false;
		useSchemaXmlToolbar = false;
		m_toolbar = null;
	}

	internal override XslCompiledTransform LoadXslCompiledTransform(WSSXmlUrlResolver someXmlResolver)
	{
		if (CustomizedXsl != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			STransform sTransform = null;
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write(CustomizedXsl);
				binaryWriter.Flush();
				memoryStream.Position = 0L;
				sTransform = (STransform)BaseXsltInfo(XslFileName).delterFormatter.Deserialize(memoryStream);
			}
			return sTransform.GetCompiledTransform();
		}
		if (this is XsltListViewWebPart lvwp && IsGhosted)
		{
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform(DataFormWebPart.XSL_DEBUGGING_ENABLED);
			if (DataFormWebPart.XSL_DEBUGGING_ENABLED)
			{
				DebugLoadXslCompiledTransform(xslCompiledTransform, someXmlResolver);
			}
			else
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(XslText));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
				XPathNavigator xPathNavigator = someXmlResolver.ConvertGhostedXsl(xmlDocument, lvwp, isFldType: false);
				if (xPathNavigator != null)
				{
					xslCompiledTransform.Load(xPathNavigator, XsltSettings.Default, someXmlResolver);
				}
				else
				{
					XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(XslText));
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xslCompiledTransform.Load(xmlTextReader2, XsltSettings.Default, someXmlResolver);
				}
			}
			return xslCompiledTransform;
		}
		return base.LoadXslCompiledTransform(someXmlResolver);
	}

	internal virtual void OutputECB(HtmlTextWriter output)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (SPList != null)
		{
			base.RenderChildren(output);
			OutputECB(output);
		}
		else
		{
			output.Write(SPResource.GetString("RequestAccessMessage1"));
		}
		if (curWeb != null)
		{
			curWeb.Close();
		}
	}

	protected void FillInFieldsDictionary(Dictionary<string, int> fieldsDictionary, Dictionary<string, bool> computerdFieldsDictionary, SPField field, int flag)
	{
		if (field == null)
		{
			return;
		}
		if (!field.HasFieldReferences || field.InternalName == "EventDate" || field.InternalName == "EndDate")
		{
			if (!fieldsDictionary.ContainsKey(field.InternalName))
			{
				fieldsDictionary.Add(field.InternalName, flag);
				if (field.InternalName == "CheckoutUser" && !fieldsDictionary.ContainsKey("CheckedOutUserId"))
				{
					fieldsDictionary.Add("CheckedOutUserId", flag);
				}
			}
			else if (flag != 0 && fieldsDictionary[field.InternalName] == 0)
			{
				fieldsDictionary[field.InternalName] = flag;
			}
			return;
		}
		XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
		if ((field.Type != SPFieldType.Computed || (xsltListViewWebPart != null && xsltListViewWebPart.InGridMode) || field.InternalName == "PrincipalCount") && !fieldsDictionary.ContainsKey(field.InternalName))
		{
			fieldsDictionary.Add(field.InternalName, flag);
		}
		if (field.HasFieldReferences)
		{
			if (computerdFieldsDictionary.ContainsKey(field.InternalName))
			{
				return;
			}
			computerdFieldsDictionary.Add(field.InternalName, value: true);
		}
		string[] internalFieldReferences = field.InternalFieldReferences;
		string[] array = internalFieldReferences;
		foreach (string text in array)
		{
			try
			{
				flag = 0;
				string text2 = text;
				if (ecbmode && text2 == "_EditMenuTableStart2")
				{
					text2 = "_EditMenuTableStart";
				}
				SPField fieldByInternalName = field.Fields.GetFieldByInternalName(text2, bThrowException: false);
				if (fieldByInternalName != null || !text2.EndsWith("#original", StringComparison.Ordinal))
				{
					goto IL_01a2;
				}
				string strName = text2.Substring(0, text2.Length - "#original".Length);
				fieldByInternalName = field.Fields.GetFieldByInternalName(strName, bThrowException: false);
				if (fieldByInternalName != null)
				{
					flag = 2;
					goto IL_01a2;
				}
				goto end_IL_012c;
				IL_01a2:
				FillInFieldsDictionary(fieldsDictionary, computerdFieldsDictionary, fieldByInternalName, flag);
				end_IL_012c:;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1953786988u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to get Field from FieldName {0}", text);
			}
		}
	}

	protected Parameter AddDataSourceParameters(ParameterCollection selectParameters, string name, string defaultValue)
	{
		Parameter parameter = new Parameter();
		parameter.Name = name;
		parameter.DefaultValue = defaultValue;
		selectParameters.Add(parameter);
		return parameter;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
		webPartToolPart.Hide(WebPartToolPart.Properties.ExportControlledProperties);
		SPWebPartManager sPWebPartManager = null;
		if (base.WebPartManager != null)
		{
			sPWebPartManager = base.WebPartManager;
		}
		ToolPart[] result;
		if (sPWebPartManager == null || sPWebPartManager.toolPane == null || (!sPWebPartManager.toolPane.InCustomToolPane && (sPWebPartManager == null || !sPWebPartManager.PersonalizationMode || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && SPList.BaseTemplate != SPListTemplateType.TextBox))
		{
			result = ((!(this is XsltListViewWebPart)) ? new ToolPart[2] { webPartToolPart, customPropertyToolPart } : new ToolPart[3]
			{
				new XsltListViewToolPart(),
				webPartToolPart,
				customPropertyToolPart
			});
		}
		else
		{
			result = (sPWebPartManager.toolPane.InCustomToolPane ? new ToolPart[2] { webPartToolPart, customPropertyToolPart } : new ToolPart[2]
			{
				new MessageToolPart(WebPartPageResource.GetString("ListViewToolPartTitle"), WebPartPageResource.GetString("NoPersonalListViewToolPart")),
				webPartToolPart
			});
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		}
		return result;
	}

	private void CleanupOperations()
	{
		Dictionary<string, FilterOperation> dictionary = new Dictionary<string, FilterOperation>();
		foreach (string key in base.FilterOperations.Keys)
		{
			FilterOperation filterOperation = base.FilterOperations[key];
			if (!filterOperation.IsFromQueryString)
			{
				dictionary.Add(key, filterOperation);
			}
		}
		base.FilterOperations.Clear();
		foreach (string key2 in dictionary.Keys)
		{
			FilterOperation value = dictionary[key2];
			base.FilterOperations.Add(key2, value);
		}
		foreach (string key3 in base.SavedFilterOperations.Keys)
		{
			if (!base.FilterOperations.ContainsKey(key3))
			{
				FilterOperation value2 = base.SavedFilterOperations[key3];
				base.FilterOperations.Add(key3, value2);
			}
		}
		base.ParameterValues.Collection.Remove("RootFolder");
		base.ParameterValues.Collection.Remove("FolderCTID");
		if (base.ParameterValues.Collection.ContainsKey("dvt_sortquerystring"))
		{
			base.ParameterValues.Collection.Remove("dvt_sortquerystring");
			base.ParameterValues.Collection.Remove("dvt_sortdir");
			base.ParameterValues.Collection.Remove("dvt_sortfield");
		}
		base.ParameterValues.Collection.Remove("PageView");
		base.ParameterValues.Collection.Remove("ShowWebPart");
		base.ParameterValues.Collection.Remove("ShowInGrid");
		base.ParameterValues.Collection.Remove("MembershipGroupId");
	}

	internal void SetEffectiveList(SPContext context)
	{
		if (m_effectiveListChecked)
		{
			return;
		}
		m_effectiveListChecked = true;
		SPContext sPContext = ((SPContext.Current != null) ? SPContext.Current.GetRemoteContext() : null);
		if (sPContext != null && SPContext.Current.HasRemoteContext)
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("BaseXSLTListWebPartRenderMountedFolder", TaggingUtilities.ReserveTag(6046360u), TaggingUtilities.ReserveTag(6046361u), TaggingUtilities.ReserveTag(6046362u)))
			{
				try
				{
					if (this is XsltListViewWebPart)
					{
						if (sPContext.List != null)
						{
							SPList = sPContext.List;
							string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
							m_realWeb = base.Web;
							base.Web = sPContext.Web;
							view = SPList.DefaultView;
							m_hasEffectiveList = true;
							realViewID = view.ID;
							if (string.IsNullOrEmpty(value))
							{
								value = SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form);
								if (string.IsNullOrEmpty(value))
								{
									SPListItem listItem = sPContext.ListItem;
									if (listItem != null && listItem.Folder != null)
									{
										m_rootFolderOverride = SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath);
									}
								}
							}
							if (SPList.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
							{
								XmlNode xmlNode = ListViewXmlDom.SelectSingleNode("ViewFields");
								if (xmlNode != null)
								{
									XmlNode xmlNode2 = xmlNode.SelectSingleNode("FieldRef[@Name='SharedWith']");
									if (xmlNode2 != null)
									{
										XmlNode listViewXmlDom = ListViewXmlDom;
										xmlNode.RemoveChild(xmlNode2);
										StringBuilder stringBuilder = new StringBuilder();
										using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder);
										ListViewXmlDom.WriteTo(xmlWriter);
										xmlWriter.Flush();
										XmlDefinition = stringBuilder.ToString();
										_viewXml = listViewXmlDom;
									}
								}
							}
							sPReliabilityMonitor.Success();
						}
						else
						{
							string message = string.Format(CultureInfo.InvariantCulture, "BaseXSLTListWebPartRenderMountedFolder: missing remote folder querystring parameter. QueryString:({0}). InplRootFolder:({1})", new object[2]
							{
								(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
								SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form)
							});
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046363u), message);
						}
					}
					else
					{
						string message2 = string.Format(CultureInfo.InvariantCulture, "BaseXSLTListWebPartRenderMountedFolder: WebPart not an XsltListViewWebPart. QueryString:({0}). InplRootFolder:({1})", new object[2]
						{
							(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
							SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form)
						});
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6046364u), message2);
					}
					return;
				}
				catch (Exception ex)
				{
					string message3 = string.Format(CultureInfo.InvariantCulture, "BaseXSLTListWebPartRenderMountedFolder: Exception thrown. QueryString:({0}). InplRootFolder:({1}), e:({2})", new object[3]
					{
						(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
						SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form),
						ex
					});
					sPReliabilityMonitor.UnexpectedFailure(message3);
					return;
				}
			}
		}
		if (SPList is SPDocumentLibrary)
		{
			SPUserEngagement.WriteLog("RenderDocumentLibraryAttempt");
			Microsoft.SharePoint.Utilities.SPUtility.ForwardToMountedFolderLocationIfNecessary();
		}
	}

	internal override void ResolveQueryStringsToParameterValues()
	{
		if (_queryStringResolved)
		{
			return;
		}
		_queryStringResolved = true;
		if (base.DesignMode || Context == null || Context.Request == null)
		{
			return;
		}
		NameValueCollection queryString = Context.Request.QueryString;
		if ((queryString == null || !queryString.HasKeys()) && RenderListDataOverrideParameters == null)
		{
			CleanupOperations();
			if (AutoFire)
			{
				base.ParameterValues.Set("SelectedID", "-1");
			}
			return;
		}
		SetEffectiveList(SPContext.Current);
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<int, FilterOperation> dictionary2 = new Dictionary<int, FilterOperation>();
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		string text = string.Empty;
		string text2 = string.Empty;
		string value = string.Empty;
		string text3 = string.Empty;
		string[] values = queryString.GetValues("View");
		if (values != null)
		{
			string strViewGuid = values[0];
			if (!IsForCurrentView(strViewGuid) && !m_hasEffectiveList)
			{
				return;
			}
			values = queryString.GetValues("selectedid");
			if (values != null)
			{
				base.ParameterValues.Set("SelectedID", values[0]);
			}
		}
		if (AutoFire && base.ParameterValues.GetAt("SelectedID") == null)
		{
			base.ParameterValues.Set("SelectedID", "-1");
		}
		string[] allKeys = queryString.AllKeys;
		foreach (string text4 in allKeys)
		{
			if (string.IsNullOrEmpty(text4))
			{
				continue;
			}
			if (text4.StartsWith(FILTERFIELDS))
			{
				int key = int.Parse(text4.Substring(FILTERFIELDSLENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key))
				{
					FilterOperation filterOperation = new FilterOperation();
					filterOperation.IsFromQueryString = true;
					filterOperation.OperationType = "In";
					filterOperation.IsMultipleFilter = true;
					dictionary2[key] = filterOperation;
				}
				string text5 = queryString.GetValues(text4)[0];
				if (text5 != base.NoFilterField)
				{
					dictionary[key] = text5;
				}
			}
			else if (text4.StartsWith(FILTERFIELD))
			{
				int key2 = int.Parse(text4.Substring(FILTERFIELDLENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key2))
				{
					FilterOperation filterOperation2 = new FilterOperation();
					filterOperation2.IsFromQueryString = true;
					dictionary2[key2] = filterOperation2;
				}
				string text6 = queryString.GetValues(text4)[0];
				if (text6 != base.NoFilterField)
				{
					dictionary[key2] = text6;
				}
			}
			else if (text4.StartsWith(FILTERVALUES))
			{
				int key3 = int.Parse(text4.Substring(FILTERVALUESLENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key3))
				{
					FilterOperation filterOperation3 = new FilterOperation();
					filterOperation3.IsFromQueryString = true;
					filterOperation3.OperationType = "In";
					filterOperation3.IsMultipleFilter = true;
					dictionary2[key3] = filterOperation3;
				}
				dictionary2[key3].FilterValue = queryString.GetValues(text4)[0];
			}
			else if (text4.StartsWith(FILTERVALUE))
			{
				int key4 = int.Parse(text4.Substring(FILTERVALUELENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key4))
				{
					FilterOperation filterOperation4 = new FilterOperation();
					filterOperation4.IsFromQueryString = true;
					dictionary2[key4] = filterOperation4;
				}
				dictionary2[key4].FilterValue = queryString.GetValues(text4)[0];
			}
			else if (text4.StartsWith(FILTERLOOKUPID))
			{
				int key5 = int.Parse(text4.Substring(FILTERLOOKUPIDLENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key5))
				{
					FilterOperation filterOperation5 = new FilterOperation();
					filterOperation5.IsFromQueryString = true;
					dictionary2[key5] = filterOperation5;
				}
				dictionary2[key5].IsFieldLookupId = queryString.GetValues(text4)[0] == "1";
			}
			else if (text4.StartsWith(FILTEROP))
			{
				int key6 = int.Parse(text4.Substring(FILTEROPLENGTH), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key6))
				{
					FilterOperation filterOperation6 = new FilterOperation();
					filterOperation6.IsFromQueryString = true;
					dictionary2[key6] = filterOperation6;
				}
				dictionary2[key6].OperationType = queryString.GetValues(text4)[0];
			}
			else if (text4.StartsWith("FilterData"))
			{
				int key7 = int.Parse(text4.Substring(10), CultureInfo.InvariantCulture);
				if (!dictionary2.ContainsKey(key7))
				{
					FilterOperation filterOperation7 = new FilterOperation();
					filterOperation7.IsFromQueryString = true;
					dictionary2[key7] = filterOperation7;
				}
				dictionary2[key7].FilterData = queryString.GetValues(text4)[0];
			}
			else if (text4.StartsWith("p_"))
			{
				values = queryString.GetValues(text4);
				dictionary3[text4] = values[0];
			}
			else if (text4.StartsWith("PageFirstRow"))
			{
				values = queryString.GetValues(text4);
				dictionary3[text4] = values[0];
			}
		}
		if (_queryStringParamers != null && base.Web != null && _dataSource is SPDataSource)
		{
			Dictionary<string, string> selectParametersDictionary = (_dataSource as SPDataSource).GetView().SelectParametersDictionary;
			string originalString = SPAlternateUrl.ContextUri.OriginalString;
			foreach (QueryStringParameter queryStringParamer in _queryStringParamers)
			{
				base.Web.Request.SetVar(originalString, queryStringParamer.Name, selectParametersDictionary[queryStringParamer.Name]);
			}
		}
		values = queryString.GetValues("ViewCount");
		if (values != null)
		{
			_viewCount = Convert.ToInt32(values[0], CultureInfo.InvariantCulture);
		}
		string text7 = string.Empty;
		values = queryString.GetValues("PageUrl");
		if (values != null)
		{
			text7 = values[0];
		}
		else
		{
			values = queryString.GetValues("ListViewPageUrl");
			if (values != null)
			{
				text7 = SPEncode.UrlDecodeAsUrl(values[0]);
			}
		}
		if (!string.IsNullOrEmpty(text7) && !SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, text7))
		{
			text7 = string.Empty;
		}
		if (!string.IsNullOrEmpty(text7))
		{
			_pagePath = Utility.CanonicalizeFullOrRelativeUrl(text7, includeQueryString: false);
		}
		if (base.Web != null)
		{
			string originalString2 = SPAlternateUrl.ContextUri.OriginalString;
			if (queryString.GetValues("PagedPrev") != null)
			{
				base.Web.Request.SetVar(originalString2, "PagedPrev", "TRUE");
				if (SPList != null && SPList.HasExternalDataSource)
				{
					dictionary3["PagedPrev"] = "TRUE";
				}
			}
			if (queryString.GetValues("Paged") != null)
			{
				string[] values2 = queryString.GetValues("Paged");
				if (values2.Length > 0 && (values2[0] == "Prev" || values2[0] == "Next"))
				{
					base.Web.Request.SetVar(originalString2, "Paged", values2[0]);
				}
				else
				{
					base.Web.Request.SetVar(originalString2, "Paged", "TRUE");
				}
			}
			string text8 = "FilterName";
			if (queryString.GetValues(text8) != null)
			{
				values = queryString.GetValues(text8);
				base.Web.Request.SetVar(originalString2, text8, values[0]);
			}
			text8 = "FilterMultiValue";
			if (queryString.GetValues(text8) != null)
			{
				values = queryString.GetValues(text8);
				base.Web.Request.SetVar(originalString2, text8, values[0]);
			}
		}
		values = queryString.GetValues("Paged");
		if (values != null)
		{
			value = values[0];
		}
		values = queryString.GetValues("PageFirstRow");
		if (values != null)
		{
			text3 = values[0];
		}
		CleanupOperations();
		foreach (int key8 in dictionary.Keys)
		{
			string text9 = dictionary[key8];
			if (!base.ParameterValues.Collection.Contains(text9 + DataFormWebPart.EXCLUDESUFFIX))
			{
				base.FilterOperations[text9] = dictionary2[key8];
			}
		}
		values = queryString.GetValues("SortField");
		if (values != null)
		{
			text = values[0];
		}
		values = queryString.GetValues("SortDir");
		if (values != null)
		{
			text2 = values[0];
		}
		if (!string.IsNullOrEmpty(text))
		{
			base.ParameterValues.Set("dvt_sortfield", text);
			string bstrValue;
			if (string.IsNullOrEmpty(text2) || string.Compare(text2, "Asc", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text2 = "ascending";
				bstrValue = ASC;
			}
			else
			{
				text2 = "descending";
				bstrValue = DESC;
			}
			base.ParameterValues.Set("dvt_sortdir", text2);
			base.ParameterValues.Set("dvt_sortquerystring", "");
			string originalString3 = SPAlternateUrl.ContextUri.OriginalString;
			base.Web.Request.SetVar(originalString3, "SortDir", bstrValue);
			base.Web.Request.SetVar(originalString3, "SortField", text);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			_firstRow = text3;
		}
		if (!string.IsNullOrEmpty(value) && dictionary3.Count > 0 && pageParam != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Paged");
			stringBuilder.Append("=");
			stringBuilder.Append(value);
			foreach (string key9 in dictionary3.Keys)
			{
				stringBuilder.Append("&");
				stringBuilder.Append(HttpUtility.UrlEncode(key9));
				stringBuilder.Append("=");
				stringBuilder.Append(HttpUtility.UrlEncode(dictionary3[key9]));
			}
			pageParam.DefaultValue = stringBuilder.ToString();
			if (SPList != null && SPList.HasExternalDataSource && string.IsNullOrWhiteSpace(base.ParameterValues.GetAt(DataFormWebPart.DVT_STARTPOSITION)))
			{
				base.ParameterValues.Set(DataFormWebPart.DVT_STARTPOSITION, pageParam.DefaultValue);
				if (string.IsNullOrWhiteSpace(base.ParameterValues.GetAt(DataFormWebPart.DVT_STARTPOSITION)))
				{
					values = queryString.GetValues("PageFirstRow");
					if (values != null)
					{
						base.ParameterValues.Set(DataFormWebPart.DVT_FIRSTROW, values[0]);
					}
				}
			}
		}
		string text10 = null;
		if (m_hasEffectiveList)
		{
			text10 = m_rootFolderOverride;
		}
		if (string.IsNullOrEmpty(text10))
		{
			text10 = queryString["RootFolder"];
		}
		if (string.IsNullOrEmpty(text10))
		{
			text10 = SPRequestParameterUtility.GetValue<string>(Context.Request, "InplRootFolder", SPRequestParameterSource.Form);
		}
		if (string.IsNullOrEmpty(text10) && RenderListDataOverrideParameters != null && RenderListDataOverrideParameters.RootFolder != null)
		{
			text10 = RenderListDataOverrideParameters.RootFolder;
		}
		if (!string.IsNullOrEmpty(text10))
		{
			base.RootFolder = text10;
			DeltaPage deltaPage = null;
			if (HttpContext.Current != null && HttpContext.Current.Handler != null && HttpContext.Current.Handler is DeltaPage)
			{
				deltaPage = HttpContext.Current.Handler as DeltaPage;
			}
			if (SPContext.Current != null && deltaPage != null && deltaPage.IsClientRender)
			{
				SPContext.Current.QueryStringRootFolderUrl = text10;
				if (base.Web != null)
				{
					base.Web.SetCtoFolderUrl(text10);
				}
			}
			base.ParameterValues.Set("RootFolder", base.RootFolder);
			if (!_rootFolderSetByMeetingInfo && _dataSource is SPDataSource sPDataSource && sPDataSource.SelectParameters["RootFolder"] != null)
			{
				sPDataSource.SelectParameters["RootFolder"].DefaultValue = base.RootFolder;
			}
		}
		if (!string.IsNullOrEmpty(queryString["FolderCTID"]))
		{
			base.ParameterValues.Set("FolderCTID", queryString["FolderCTID"]);
		}
		if (!string.IsNullOrEmpty(queryString["PageView"]))
		{
			base.ParameterValues.Set("PageView", queryString["PageView"]);
		}
		if (!string.IsNullOrEmpty(queryString["ShowWebPart"]))
		{
			base.ParameterValues.Set("ShowWebPart", queryString["ShowWebPart"]);
		}
		if (!string.IsNullOrEmpty(queryString["ShowInGrid"]))
		{
			base.ParameterValues.Set("ShowInGrid", queryString["ShowInGrid"]);
		}
		if (!string.IsNullOrEmpty(queryString["MembershipGroupId"]))
		{
			base.ParameterValues.Set("MembershipGroupId", queryString["MembershipGroupId"]);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (CanHaveServerControls)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                    function DoPagingCallback");
			stringBuilder.Append(UniqueID);
			stringBuilder.Append("(pagingInputs) {");
			stringBuilder.Append(Page.ClientScript.GetCallbackEventReference(this, "pagingInputs", "UpdatePaging", "0", "CallBackError", useAsync: true));
			stringBuilder.Append(" } ");
			SPPageContentManager.RegisterStartupScript(Page, typeof(XsltListViewWebPart), "XsltListWebPartClientCallBackScript", stringBuilder.ToString());
		}
		if (Page != null && !Page.IsCallback)
		{
			InitGroupByStatePreservation();
		}
		if (base.Web.UIVersion == 4)
		{
			ImageLink.AddImageToPage("/" + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/images/imnhdr.gif");
		}
		else
		{
			ImageLink.AddImageToPage("/" + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/images/spcommon.png");
		}
		base.OnLoad(e);
	}

	protected bool IsForCurrentView(string strViewGuid)
	{
		if (!SPKillSwitch.IsActivated(queryStringRootFolderUrlKillSwitch, "10/24/2017", "set context queryStringRootFolder KillSwitch") && RenderListDataParameters != null)
		{
			return true;
		}
		Guid guid = ((view != null) ? view.ID : ViewID);
		if (guid != Guid.Empty && Microsoft.SharePoint.Utilities.SPUtility.TryParseGuid(strViewGuid, out var guid2) && guid != guid2)
		{
			return false;
		}
		return true;
	}

	private void InitGroupByStatePreservation()
	{
		AddScriptToBodyOnLoad("ExpDataViewGroupOnPageLoad");
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up)
		{
			string key = "expGroupSeparateQueues";
			if (!Page.ClientScript.IsClientScriptBlockRegistered(typeof(ListViewWebPart), key))
			{
				string script = "\r\ng_ExpGroupSeparateQueuesGlobal = true;\r\n";
				Page.ClientScript.RegisterClientScriptBlock(typeof(ListViewWebPart), key, script, addScriptTags: true);
			}
		}
	}

	private void AddScriptToBodyOnLoad(string functionName)
	{
		string key = "onLoadCall" + functionName;
		if (!base.DesignMode && Page != null && !SPPageContentManager.IsStartupScriptRegistered(Page, typeof(XsltListViewWebPart), key))
		{
			string script = "\r\nif (typeof(_spBodyOnLoadFunctionNames) != \"undefined\") {\r\nif (_spBodyOnLoadFunctionNames != null) {\r\n_spBodyOnLoadFunctionNames.push(" + '"' + functionName + '"' + ");\r\n}\r\n}";
			SPPageContentManager.RegisterStartupScript(Page, typeof(XsltListViewWebPart), key, script);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetCallbackResult()
	{
		if (string.Compare(eventArgument, 0, "__paging", 0, 8, StringComparison.Ordinal) == 0)
		{
			string text = eventArgument.Substring(9);
			int num = text.IndexOf(';');
			if (num > 0)
			{
				string value = text.Substring(0, num);
				string value2 = text.Substring(num + 1);
				base.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW] = value;
				base.ParameterValues.Collection[DataFormWebPart.DVT_STARTPOSITION] = value2;
				PrepareAndPerformTransform();
				return _partContent;
			}
		}
		return base.GetCallbackResult();
	}

	protected override void AddDataSourceControls()
	{
		if (!(GetDataSource() is Control control))
		{
			return;
		}
		Controls.Add(control);
		if (control is SPDataSource sPDataSource)
		{
			SPDataSourceView sPDataSourceView = sPDataSource.GetView();
			if (sPDataSourceView != null)
			{
				sPDataSourceView.dfwp = this;
			}
		}
	}

	internal void EnsureView()
	{
		if (view != null || string.IsNullOrEmpty(ViewGuid))
		{
			return;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				EnsureList();
				if (_splist != null)
				{
					view = _splist.GetView(ViewGuid);
					if ((base.StorageKey == Guid.Empty && view != null) || (view != null && Page != null && Page.IsPostBack && base.StorageKey != view.ID))
					{
						base.StorageKeyInternal = view.ID;
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	protected internal override void EnsureList()
	{
		base.EnsureList();
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		if (_asyncDelayed || GetDataSource() == null)
		{
			return base.EmptyXPathNavigator;
		}
		return SingleDataSource.GetXPathNavigator();
	}

	internal override void EnsureChildControlForPostBack()
	{
	}

	private string VersionedGlobalXslKey(int compatLevel)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}${1}", new object[2] { "Global$Xsl", compatLevel });
	}

	private string GhostedViewHashKey()
	{
		int compatLevel = ((SPList != null) ? SPList.ParentWeb.Site.CompatibilityLevel : Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel);
		if (view == null || string.IsNullOrEmpty(view.XslLink) || !view.CanHaveServerControl)
		{
			if (view != null && !string.IsNullOrEmpty(view.Xsl) && SPList != null)
			{
				return VersionedGlobalXslKey(compatLevel) + SPList.TemplateFeatureId.ToString() + view.BaseViewID;
			}
			if (view != null && !string.IsNullOrEmpty(view.XslLink))
			{
				return VersionedGlobalXslKey(compatLevel) + view.XslLink;
			}
			return VersionedGlobalXslKey(compatLevel) + defaultXSLName;
		}
		CanHaveServerControls = true;
		return VersionedGlobalXslKey(compatLevel) + view.XslLink;
	}

	private string VersionedXslFileName(string xslFileName, int compatLevel)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2] { xslFileName, compatLevel });
	}

	private bool IsMainGhostedHashKey(string hashKey)
	{
		return hashKey.Equals(VersionedGlobalXslKey(Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel) + "main.xslDfwpXslFilesHashCache", StringComparison.Ordinal);
	}

	protected override object DfwpCacheRead(Storage storage, string key, bool forceSharedAppCache)
	{
		if (IsGhosted && storage == Storage.Shared && view != null)
		{
			string text = GhostedViewHashKey() + key;
			if (IsMainGhostedHashKey(text))
			{
				return c_globalXsltCompiledObject;
			}
			return HttpContext.Current.Cache.Get(text);
		}
		return base.DfwpCacheRead(storage, key, forceSharedAppCache);
	}

	protected override void DfwpCacheWrite(Storage storage, string key, bool forceSharedAppCache, object value, int timeoutSecs)
	{
		if (IsGhosted && storage == Storage.Shared && view != null)
		{
			TimeSpan delay = TimeSpan.FromSeconds(timeoutSecs);
			DateTime cacheExpirationDateTime = GetCacheExpirationDateTime(delay);
			string text = GhostedViewHashKey() + key;
			if (IsMainGhostedHashKey(text))
			{
				c_globalXsltCompiledObject = value;
			}
			else
			{
				HttpContext.Current.Cache.Insert(text, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
			}
		}
		else
		{
			base.DfwpCacheWrite(storage, key, forceSharedAppCache, value, timeoutSecs);
		}
	}

	internal override string GetXSLLinkKey(string xslLink)
	{
		if (SingleDataSource == null || (IsGhosted && view != null))
		{
			return base.GetXSLLinkKey(xslLink);
		}
		return ComputeBaseXslHashKey(base.GetXSLLinkKey(xslLink));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void BeginLoad()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void BeginSave()
	{
		if (SPList != null)
		{
			if (Title == SPList.Title)
			{
				Title = string.Empty;
			}
			if (Description == SPList.Description)
			{
				Description = string.Empty;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(TitleUrl, SPList.DefaultViewUrl))
			{
				TitleUrl = string.Empty;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void EndLoad()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void EndSave()
	{
		if (SPList != null)
		{
			if (string.IsNullOrEmpty(Title))
			{
				Title = SPList.Title;
			}
			if (string.IsNullOrEmpty(Description))
			{
				Description = SPList.Description;
			}
			if (string.IsNullOrEmpty(TitleUrl))
			{
				TitleUrl = SPList.DefaultViewUrl;
			}
		}
	}
}

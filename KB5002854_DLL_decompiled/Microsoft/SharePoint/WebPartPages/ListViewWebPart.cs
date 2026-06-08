using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ListView")]
public sealed class ListViewWebPart : WebPart, IDesignTimeHtmlProvider, ICallbackEventHandler, IListWebPart, IWebPartPageComponentProvider
{
	internal const string ContentTypeConverterEnableNamespaceUri = "http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers";

	internal const string TransformerDisabledNodeName = "ExcludedTransformers";

	internal const string TransformerGuidNodeName = "Transformer";

	internal const string TransformerGuidAttributeName = "Guid";

	private const char CtNameSeparator = '|';

	public const string ViewFieldsOnlyParameter = "HtmlViewFieldsOnly";

	private const int ListDoesNotExistExceptionErrorCode = -2130575322;

	public const string DatasheetViewParameter = "ShowInGrid";

	public const string RootFolderParameter = "RootFolder";

	public const string FolderCTIDParameter = "FolderCTID";

	public const string TopicsViewParameter = "TopicsView";

	public const string PagedParameter = "Paged";

	public const string PagedIDParameter = "p_ID";

	public const string ListViewPageUrlParameter = "ListViewPageUrl";

	private string message;

	private SPChunkedStringBuffer htmlView;

	private bool viewTypeDetermined;

	private bool needData = true;

	private bool fetchedDataTable;

	private bool? _amOnListViewPage;

	private bool? _amOnFormPage;

	private bool amStaticWebPart;

	private bool renderingForDesign;

	private int interfacesRegistered;

	private int totalConnections;

	private int serverConnections;

	private int clientConnections;

	private ArrayList interfaces = new ArrayList();

	private ListViewRowProviderInterface rowProvider;

	private ListViewListProviderInterface listProvider;

	private ListViewFilterConsumerInterface filterConsumer;

	private string listDataXML;

	private string listSchemaXML;

	private string htmlSchemaXML;

	private string viewSchemaXML;

	private string rootFolder;

	private string folderCtId;

	private string paged;

	private string pagedPrev;

	private StringBuilder pagingTokens;

	private string listWeb;

	private SPList list;

	private SPView view;

	private SPWeb web;

	private string messageObjectFailure;

	private string messageInEditMode;

	private DataTable dataTable;

	private string selectedID;

	private ChartViewWebPart chartviewwebpart;

	private Gantt ganttControl;

	private SPCalendarView calendarControl;

	private bool bFullBlownView;

	private bool bNeedToRenderECBItems;

	internal static readonly string layoutBottom = "</dIV>";

	internal static readonly string layoutTop = "<dIV width=\"100%\">";

	internal static readonly string toolbarMethods = "\nfunction _WPQ_ShowHideTaskPane() \n{ \n  CoreInvoke('GCShowHideTaskPane', document.|1 );\n} \n\nfunction _WPQ_ShowHideTotalsRow() \n{ \n  CoreInvoke('GCShowHideTotalsRow', document.|1 );\n} \n\nfunction _WPQ_Refresh() \n{ \n  CoreInvoke('GCRefresh', document.|1 );\n} \n\nfunction _WPQ_GridNewRow() \n{ \n  CoreInvoke('GCGridNewRow', document.|1 );\n  CoreInvoke('GCActivateAndFocus',document.|1);\n} \n\nfunction _WPQ_AddColumn() \n{ \n  CoreInvoke('GCAddNewColumn', document.|1 , \"|2\" );\n} \n\nfunction _WPQ_ChangeColumn() \n{ \n  CoreInvoke('GCEditDeleteColumn', document.|1 , \"|2\" );\n} \nfunction _WPQ_GridNewFolder() \n{ \n  CoreInvoke('GCNewFolder', document.|1 );\n} \n\n";

	internal static readonly string resizeMethods = "if (document.|1) \nAttachEvent('resize', function(){\nCoreInvoke('GCOnResizeGridControl',document.|1);\n}, document.|1);\nAttachEvent('resize', function() {\nCoreInvoke('GCWindowResize',document.|1);\n}, window);\n\n function _spBodyOnLoad()\n {\n     CoreInvoke('GCWindowResize',document.|1);\n     CoreInvoke('GCActivateAndFocus',document.|1);\n }\n\nAttachEvent('readystatechange', function() {\n if (document.readyState == \"complete\") \n {\n     if (TestGCObject(document.|1)) \n     { \n         CoreInvoke('GCActivateAndFocus',document.|1);\n     } \n     else \n      { \n         CoreInvoke('GCNavigateToNonGridPage'); \n     } \n }\n}, document);\n";

	internal static readonly string gridSentinelKey = "GridViewSentinel";

	internal static readonly string gridSentinelScript = "\n var bGridViewPresent = true;\n";

	internal static string strDocConvScriptBlockName = "DocConvScriptBlock";

	private string groupString;

	private Exception m_listMissingException;

	private Guid webId = Guid.Empty;

	private string listControlName;

	private string viewguid;

	private string connectionFilter;

	private string filterstring;

	private string listName;

	private Guid listId = Guid.Empty;

	private int baseViewId;

	private PAGETYPE pageType = PAGETYPE.PAGE_NORMALVIEW;

	private ViewType originalviewType = ViewType.Html;

	private ViewType viewtype = ViewType.Html;

	private SPViewFlags viewFlags = SPViewFlags.Html;

	private ViewToolBar m_toolbar;

	private bool useSchemaXmlToolbar;

	private bool useSchemaXmlToolbarInitialized;

	private string _eventArgument;

	internal SPList List
	{
		get
		{
			EnsureList();
			return list;
		}
		set
		{
			list = value;
		}
	}

	internal SPView View
	{
		get
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
			return view;
		}
	}

	private bool AmOnListViewPage
	{
		get
		{
			if (!_amOnListViewPage.HasValue)
			{
				_amOnListViewPage = base.WebPartZone != null && base.WebPartZone.ID == "Main";
			}
			return _amOnListViewPage.Value;
		}
	}

	private bool AmOnFormPage
	{
		get
		{
			if (!_amOnFormPage.HasValue)
			{
				SPContext current = SPContext.Current;
				if (current.FormContext != null && current.FormContext.FormMode != SPControlMode.Invalid)
				{
					_amOnFormPage = true;
				}
				else
				{
					_amOnFormPage = false;
				}
			}
			return _amOnFormPage.Value;
		}
	}

	internal SPWeb ViewListWeb
	{
		get
		{
			if (list != null && list.ParentWeb != null)
			{
				return list.ParentWeb;
			}
			return base.Web;
		}
	}

	[Browsable(false)]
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

	[Browsable(false)]
	[DefaultValue("")]
	[RequiresDesignerPermission]
	[WebPartStorage(Storage.Shared)]
	public string ListViewXml
	{
		get
		{
			return SchemaXml;
		}
		set
		{
			SchemaXml = value;
		}
	}

	protected override bool OverflowAuto
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.None)]
	public string ListControlName => Utility.GetMemberString(listControlName);

	[DefaultValue("")]
	[RequiresDesignerPermission]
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

	[DefaultValue("")]
	internal string ConnectionFilterString
	{
		get
		{
			return Utility.GetMemberString(connectionFilter);
		}
		set
		{
			Utility.SetMemberString(ref connectionFilter, value);
		}
	}

	[DefaultValue("")]
	[RequiresDesignerPermission]
	[WebPartStorage(Storage.None)]
	public string FilterString
	{
		get
		{
			return Utility.GetMemberString(filterstring);
		}
		set
		{
			string text = Convert.ToString(ViewState["oldfilterstring"]);
			if (text == null || (text.Length == 0 && value != null && value.Length > 0) || value != text)
			{
				ViewState["selectedid"] = "";
			}
			Utility.SetMemberString(ref filterstring, value);
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string ListName
	{
		get
		{
			return Utility.GetMemberString(listName);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				listName = string.Empty;
				listId = Guid.Empty;
				return;
			}
			Guid guid = Guid.Empty;
			if (!SPUtility.TryParseGuid(value, out guid))
			{
				throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat"));
			}
			listId = guid;
			listName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	public Guid ListId
	{
		get
		{
			return listId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				listId = Guid.Empty;
				listName = string.Empty;
			}
			else
			{
				listId = value;
				listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(0)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	public int ViewId
	{
		get
		{
			return baseViewId;
		}
		set
		{
			baseViewId = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(PAGETYPE.PAGE_NORMALVIEW)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public PAGETYPE PageType
	{
		get
		{
			return pageType;
		}
		set
		{
			pageType = value;
		}
	}

	[DefaultValue(ViewType.Html)]
	[WebPartStorage(Storage.None)]
	public ViewType ViewType
	{
		get
		{
			return viewtype;
		}
		set
		{
			viewtype = value;
		}
	}

	[Obsolete("Use IListWebPart.ViewFlags instead")]
	[RequiresDesignerPermission]
	[WebPartStorage(Storage.None)]
	public uint Flags
	{
		get
		{
			return (uint)((IListWebPart)this).ViewFlags;
		}
		set
		{
			((IListWebPart)this).ViewFlags = (SPViewFlags)value;
		}
	}

	[Browsable(false)]
	[Obsolete("Use IListWebPart.ViewFlags instead")]
	[RequiresDesignerPermission]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ViewFlag")]
	public uint ViewFlag
	{
		get
		{
			return (uint)((IListWebPart)this).ViewFlags;
		}
		set
		{
		}
	}

	[Browsable(false)]
	[DefaultValue(SPViewFlags.Html)]
	[RequiresDesignerPermission]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public SPViewFlags ViewFlags
	{
		get
		{
			return viewFlags;
		}
		set
		{
			viewFlags = value;
			ViewType = ViewFlagsToViewType(viewFlags);
		}
	}

	public override string CssStyleSheet
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureListAndView(requireFullBlownViewSchema: false);
			if (view == null)
			{
				return string.Empty;
			}
			return view.CssStyleSheet;
		}
	}

	internal SPContentTypeId ContentTypeId
	{
		get
		{
			try
			{
				EnsureListAndView(requireFullBlownViewSchema: false);
			}
			catch
			{
			}
			if (view != null)
			{
				return view.ContentTypeId;
			}
			return SPBuiltInContentTypeId.System;
		}
		set
		{
			try
			{
				EnsureListAndView(requireFullBlownViewSchema: false);
				if (view != null)
				{
					view.ContentTypeId = value;
				}
			}
			catch
			{
			}
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("ViewContentTypeId")]
	public string ViewContentTypeId
	{
		get
		{
			return ContentTypeId.ToString();
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ContentTypeId = SPBuiltInContentTypeId.System;
			}
			else
			{
				ContentTypeId = new SPContentTypeId(value);
			}
		}
	}

	private string ViewSchemaXml
	{
		get
		{
			if (viewSchemaXML == null)
			{
				if (view != null)
				{
					EnsureListAndView(requireFullBlownViewSchema: true);
					viewSchemaXML = view.SchemaXml;
				}
				else if (HtmlSchemaXmlNoFetch != null)
				{
					EnsureListAndView(requireFullBlownViewSchema: true);
					if (view != null)
					{
						viewSchemaXML = view.SchemaXml;
					}
				}
			}
			return viewSchemaXML;
		}
		set
		{
			viewSchemaXML = value;
		}
	}

	private string HtmlSchemaXmlNoFetch => htmlSchemaXML;

	private string HtmlSchemaXml
	{
		get
		{
			if (htmlSchemaXML == null)
			{
				try
				{
					EnsureListAndView(requireFullBlownViewSchema: true);
				}
				catch
				{
					return null;
				}
				if (view == null)
				{
					return null;
				}
				htmlSchemaXML = view.HtmlSchemaXml;
			}
			return htmlSchemaXML;
		}
		set
		{
			htmlSchemaXML = SPHttpUtility.HtmlDecode(value);
			if (htmlSchemaXML == null)
			{
				return;
			}
			StringReader input = new StringReader(htmlSchemaXML);
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.Element || !xmlTextReader.IsStartElement() || !(xmlTextReader.Name == "View"))
				{
					continue;
				}
				if (!xmlTextReader.HasAttributes)
				{
					break;
				}
				while (xmlTextReader.MoveToNextAttribute())
				{
					if (xmlTextReader.Name == "Type")
					{
						((IListWebPart)this).ViewFlags = ViewTypeFlagsFromViewType(xmlTextReader.Value) | SPViewFlags.Hidden;
						break;
					}
				}
				break;
			}
		}
	}

	internal string SchemaXml
	{
		get
		{
			return HtmlSchemaXml;
		}
		set
		{
			HtmlSchemaXml = value;
		}
	}

	internal int AppropriateBaseViewId
	{
		get
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
			if (view != null && view.IsListView && list != null)
			{
				return Convert.ToInt32(view.BaseViewID);
			}
			if (list != null)
			{
				SPListTemplateType baseTemplate = list.BaseTemplate;
				SPView defaultView = list.DefaultView;
				if (defaultView != null && (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid || SPViewCollection.StringToSPViewType(defaultView.Type) == SPViewCollection.SPViewType.Calendar))
				{
					return Convert.ToInt32(defaultView.BaseViewID);
				}
			}
			return 0;
		}
	}

	internal string AppropriateBaseViewGuid
	{
		get
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
			if (view != null && view.IsListView && list != null)
			{
				return view.InternalName;
			}
			if (list != null)
			{
				SPListTemplateType baseTemplate = list.BaseTemplate;
				if (baseTemplate == SPListTemplateType.GenericList || baseTemplate == SPListTemplateType.CustomGrid)
				{
					SPView defaultView = list.DefaultView;
					if (defaultView != null)
					{
						return defaultView.InternalName;
					}
				}
			}
			return null;
		}
	}

	internal string ToolbarType
	{
		get
		{
			EnsureListAndView(requireFullBlownViewSchema: false);
			if (view != null)
			{
				return view.ToolbarType;
			}
			return null;
		}
	}

	internal ViewToolBar ToolbarControl
	{
		get
		{
			try
			{
				if (m_toolbar == null && !UseSchemaXmlToolbar())
				{
					EnsureListAndView(requireFullBlownViewSchema: false);
					if (list != null && view != null)
					{
						m_toolbar = CreateViewToolBar(ViewListWeb, list, view, base.PageComponent, ViewType, base.Qualifier);
					}
				}
			}
			catch (ArgumentException)
			{
			}
			return m_toolbar;
		}
	}

	WebPartContextualInfo IWebPartPageComponentProvider.WebPartContextualInfo
	{
		get
		{
			bool needFetchPageComponent = ToolbarControl == null;
			return GetListViewWebPartContextualInfo(this, List, View, needFetchPageComponent);
		}
	}

	[DefaultValue(null)]
	[RequiresDesignerPermission]
	[WebPartStorage(Storage.None)]
	public string SelectedID
	{
		get
		{
			return selectedID;
		}
		set
		{
			if (value != null)
			{
				selectedID = value;
				EnsureWeb();
				web.Request.SetVar(web.Url, "SelectedID", selectedID);
			}
		}
	}

	private void EnsureListControlName()
	{
		listControlName = "STSListControl" + base.Qualifier;
	}

	private void EnsureWeb()
	{
		if (web == null)
		{
			web = base.Web;
			if (web == null)
			{
				web = SPControl.GetContextWeb(Context);
			}
			if (web != null)
			{
				listWeb = web.Url;
			}
		}
	}

	private void EnsureList()
	{
		EnsureWeb();
		if (list != null || web == null || string.IsNullOrEmpty(ListName) || m_listMissingException != null)
		{
			return;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				list = web.Lists.ItemByInternalName(WebId, ListName);
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (ArgumentException)
			{
				try
				{
					SPListCollection sPListCollection = new SPListCollection(web);
					list = sPListCollection.ItemByInternalName(ListName);
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			catch (SPException ex4)
			{
				if (ex4.ErrorCode == -2130575322)
				{
					m_listMissingException = ex4;
					return;
				}
				throw;
			}
		}
	}

	internal void InvalidateView()
	{
		m_toolbar = null;
		ViewGuid = string.Empty;
	}

	private void EnsureListAndView(bool requireFullBlownViewSchema)
	{
		if ((view != null && !view.IsListView) || (view != null && (bFullBlownView || !requireFullBlownViewSchema)))
		{
			return;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				EnsureList();
				if (string.IsNullOrEmpty(ViewGuid))
				{
					if (HtmlSchemaXmlNoFetch != null)
					{
						SetViewFromSchemaXml(HtmlSchemaXmlNoFetch);
					}
				}
				else if (list != null)
				{
					list.FullBlownView = requireFullBlownViewSchema;
					view = list.LightweightViews[new Guid(ViewGuid)];
					if (view == null)
					{
						view = list.GetView(ViewGuid);
					}
					bFullBlownView = requireFullBlownViewSchema;
				}
			}
			catch (UnauthorizedAccessException)
			{
				ViewType = ViewType.Html;
			}
		}
	}

	private static void PrepareContentTypeFilter(SPList list, Hashtable[] excludedTransformers)
	{
		int num = 0;
		try
		{
			foreach (SPContentType contentType in list.ContentTypes)
			{
				SPContentType parent = contentType.Parent;
				string text = null;
				text = parent.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers"];
				if (!string.IsNullOrEmpty(text))
				{
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader.Read() && string.Compare(xmlTextReader.LocalName, "ExcludedTransformers", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						while (xmlTextReader.Read())
						{
							if (string.Compare(xmlTextReader.LocalName, "Transformer", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
							{
								continue;
							}
							string attribute = xmlTextReader.GetAttribute("Guid");
							if (!string.IsNullOrEmpty(attribute))
							{
								try
								{
									Guid guid = new Guid(attribute);
									excludedTransformers[num].Add(guid, contentType.Id.ToString());
								}
								catch (FormatException)
								{
								}
							}
						}
					}
				}
				num++;
			}
		}
		catch (XmlException)
		{
		}
	}

	private static string GetExcludedContentTypes(Guid tid, Hashtable[] excludedTransformers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (excludedTransformers != null)
		{
			foreach (Hashtable hashtable in excludedTransformers)
			{
				if (hashtable != null && hashtable.ContainsKey(tid))
				{
					stringBuilder.Append('|');
					stringBuilder.Append(hashtable[tid]);
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append('|');
			}
		}
		return stringBuilder.ToString();
	}

	internal static string GenerateDocConvScriptBlock(SPWeb web, SPList list)
	{
		if (web == null || list == null || !web.Site.WebApplication.DocumentConversionsEnabled)
		{
			return string.Empty;
		}
		ArrayList arrayList = web.Site.WebApplication.DocumentConverters.SortedList(fForUI: true);
		int count = arrayList.Count;
		if (count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("function DocTransInfo() {");
			stringBuilder.Append("this.Name = null;");
			stringBuilder.Append("this.Id = null;");
			stringBuilder.Append("this.ConvertFrom = null;");
			stringBuilder.Append("this.TransformUIPage = null;");
			stringBuilder.Append("this.ExcludedContentTypes = null;");
			stringBuilder.Append("}");
			stringBuilder.Append("var rgDocTransformers = new Array(" + SPHttpUtility.NoEncode(count) + ");");
			Hashtable[] excludedTransformers = new Hashtable[list.ContentTypes.Count];
			PrepareContentTypeFilter(list, excludedTransformers);
			for (int i = 0; i < count; i++)
			{
				SPDocumentConverter sPDocumentConverter = arrayList[i] as SPDocumentConverter;
				sPDocumentConverter.LanguageCulture = web.LanguageCulture;
				stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "] = new DocTransInfo();");
				stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "].Name = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(sPDocumentConverter.DisplayName) + "\";");
				stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "].Id = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(sPDocumentConverter.ConverterId.ToString()) + "\";");
				stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "].ConvertFrom = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(sPDocumentConverter.ConvertFrom) + "\";");
				stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "].TransformUIPage = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(sPDocumentConverter.ConverterUIPage) + "\";");
				stringBuilder.Append("rgDocTransformers[" + SPHttpUtility.NoEncode(i) + "].ExcludedContentTypes = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(GetExcludedContentTypes(sPDocumentConverter.ConverterId, excludedTransformers)) + "\";");
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private bool FRegisterScriptBlock()
	{
		EnsureList();
		EnsureWeb();
		if (list != null && web != null && list.BaseType == SPBaseType.DocumentLibrary)
		{
			return web.Site.WebApplication.DocumentConversionsEnabled;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPContext sPContext = null;
		if (!string.IsNullOrEmpty(ViewGuid) && !string.IsNullOrEmpty(ListName))
		{
			try
			{
				sPContext = SPContext.GetContext(Context, new Guid(ViewGuid), new Guid(ListName), ViewListWeb);
			}
			catch (Exception)
			{
			}
		}
		if (sPContext == null)
		{
			sPContext = SPContext.Current;
		}
		sPContext.ViewContext.ViewState = ViewState;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Page != null && !Page.IsCallback)
		{
			string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "globalArg_" + ID, "ExpGroupReceiveData", "globalContext_" + ID, "ExpGroupOnError", useAsync: true);
			string script = "\r\nvar globalArg_" + ID + ";\r\nvar globalContext_" + ID + ";\r\nfunction ExpGroupCallServer" + ID + "(arg, context)\r\n{\r\n    globalArg_" + ID + " = \"GroupString=\" + arg + \"&ConnectionFilterString=" + SPHttpUtility.UrlKeyValueEncode(ConnectionFilterString) + "\";\r\n    globalContext_" + ID + " = context;\r\n    setTimeout(\"" + callbackEventReference + "\", 0);\r\n}";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ListViewWebPart), "ExpGroupCallServer" + ID, script);
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ListViewWebPart), "ExpGroupOnError", GetScriptForOnError());
			InitGroupByStatePreservation();
		}
		if (NeedBackwardsCompatJscriptForView())
		{
			ScriptLink.Register(this, Page, "bform.js", SPUtility.IsCompatibilityLevel15Up);
		}
		if (!viewTypeDetermined)
		{
			DetermineViewType();
		}
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null && ViewType != ViewType.Gantt)
		{
			current.TrimById("Ribbon.List.GanttView");
		}
		if (current != null && ViewType == ViewType.Gantt)
		{
			current.TrimById("Ribbon.List.Datasheet");
		}
		switch (ViewType)
		{
		case ViewType.Calendar:
			if (calendarControl != null)
			{
				calendarControl.ChromeWidth = base.Width;
				calendarControl.ChromeHeight = base.Height;
			}
			break;
		case ViewType.Html:
			if (List != null && List.BaseTemplate == SPListTemplateType.SolutionCatalog && current != null)
			{
				current.MakeTabAvailable("Ribbon.Library");
				current.MakeTabAvailable("Ribbon.Solution");
				if (string.IsNullOrEmpty(current.ActiveTabId))
				{
					current.Minimized = false;
					current.InitialTabId = "Ribbon.Solution";
				}
				if (base.Web.UIVersion > 4)
				{
					current.TrimById("Ribbon.Library.Settings.LibraryPermissions");
				}
			}
			ScriptLink.RegisterOnDemand(Page, "SP.js", localizable: false);
			ScriptLink.RegisterOnDemand(this, Page, "inplview", "inplview.js", localizable: false);
			break;
		case ViewType.Gantt:
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterOnDemand(Page, "clientforms.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "clienttemplates.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "clientpeoplepicker.js", localizable: false);
				ScriptLink.RegisterOnDemand(Page, "autofill.js", localizable: false);
			}
			break;
		}
		if (FRegisterScriptBlock() && !SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ListViewWebPart), strDocConvScriptBlockName))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ListViewWebPart), strDocConvScriptBlockName, GenerateDocConvScriptBlock(web, list));
		}
		if (needData)
		{
			EnsureData(0);
		}
		if (base.PageComponent != null)
		{
			current?.MakeListViewTabsAvailable(List);
		}
	}

	private bool NeedBackwardsCompatJscriptForView()
	{
		EnsureList();
		if (list == null)
		{
			return false;
		}
		if (list.BaseType == SPBaseType.DiscussionBoard)
		{
			return true;
		}
		return false;
	}

	internal void SetViewFromSchemaXml(string htmlSchema)
	{
		if (list != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(htmlSchema)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			view = new SPView(list.Views, xmlDocument);
			viewguid = view.InternalName;
			ViewSchemaXml = null;
			view.IsListView = false;
		}
	}

	private void EnsureConnectionInterfaces()
	{
		if (interfacesRegistered != 0)
		{
			return;
		}
		ConnectionRunAt runAtOptions = ConnectionRunAt.Server;
		switch (ViewType)
		{
		case ViewType.Grid:
			runAtOptions = ConnectionRunAt.Client;
			break;
		case ViewType.Chart:
			runAtOptions = ConnectionRunAt.None;
			return;
		}
		try
		{
			EnsureListControlName();
			EnsureListAndView(requireFullBlownViewSchema: true);
		}
		catch (ArgumentException)
		{
		}
		if (list == null || RestrictedTemplateType(list) || ViewType == ViewType.Calendar || ViewType == ViewType.Gantt || view == null || string.Compare(view.Type, "calendar", ignoreCase: true) == 0 || string.Compare(view.Type, "gantt", ignoreCase: true) == 0 || view.RecurrenceRowset)
		{
			return;
		}
		string interfaceClientReference = "document." + ListControlName + ".object";
		if (view == null)
		{
			return;
		}
		try
		{
			rowProvider = new ListViewRowProviderInterface(this);
			interfaces.Add(rowProvider);
			RegisterInterface(rowProvider.InterfaceName, rowProvider.InterfaceType, rowProvider.MaxConnections, runAtOptions, rowProvider, interfaceClientReference, rowProvider.MenuName, rowProvider.Description, allowCrossPageConnection: true);
			rowProvider.ViewFields = view.ViewFields;
			rowProvider.List = list;
			interfacesRegistered++;
			listProvider = new ListViewListProviderInterface(this);
			interfaces.Add(listProvider);
			RegisterInterface(listProvider.InterfaceName, listProvider.InterfaceType, listProvider.MaxConnections, runAtOptions, listProvider, interfaceClientReference, listProvider.MenuName, listProvider.Description);
			listProvider.ViewFields = view.ViewFields;
			listProvider.List = list;
			interfacesRegistered++;
			filterConsumer = new ListViewFilterConsumerInterface(this);
			interfaces.Add(filterConsumer);
			RegisterInterface(filterConsumer.InterfaceName, filterConsumer.InterfaceType, filterConsumer.MaxConnections, runAtOptions, filterConsumer, interfaceClientReference, filterConsumer.MenuName, filterConsumer.Description, allowCrossPageConnection: true);
			filterConsumer.ViewFields = view.ViewFields;
			filterConsumer.List = list;
			interfacesRegistered++;
		}
		catch (SecurityException)
		{
		}
	}

	private void DetermineViewType()
	{
		if (viewTypeDetermined || !base.IsIncluded)
		{
			return;
		}
		originalviewType = ViewType;
		if (AmOnListViewPage && !AmOnFormPage)
		{
			ChromeType = PartChromeType.None;
		}
		amStaticWebPart = base.WebPartZone == null;
		if (amStaticWebPart && originalviewType == ViewType.Grid && !renderingForDesign)
		{
			ViewType = ViewType.Html;
			originalviewType = ViewType;
			if (!SPWebPartManager.GetCurrent().ForWebPartRender)
			{
				message = WebPartPageResource.GetString("NoDatasheetOutsideZone");
			}
			else
			{
				message = WebPartPageResource.GetString("DatasheetOnWikiPage");
			}
		}
		if (Page != null && Page.Request != null)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(Context.Request, "View", SPRequestParameterSource.QueryStringValues);
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "ShowInGrid", SPRequestParameterSource.QueryStringValues);
			int num;
			switch (value)
			{
			default:
				num = ((value == "FALSE") ? 1 : 0);
				goto IL_0123;
			case "False":
			case "false":
				num = 1;
				goto IL_0123;
			case null:
				break;
				IL_0123:
				flag2 = (byte)num != 0;
				flag4 = value == "Error" || value == "error" || value == "ERROR";
				flag3 = ViewType != ViewType.Gantt && (value == "Html" || value == "html" || value == "HTML");
				if (text == ViewGuid && AmOnListViewPage && !amStaticWebPart)
				{
					flag = value == "True" || value == "true" || value == "TRUE";
				}
				break;
			}
			SPSecurableObject viewListWeb = ViewListWeb;
			if (flag || ViewType == ViewType.Grid)
			{
				ViewType = ViewType.Grid;
				EnsureListAndView(requireFullBlownViewSchema: true);
				if (list != null)
				{
					if (RestrictedTemplateType(list))
					{
						ViewType = ViewType.Html;
					}
					else
					{
						viewListWeb = list;
					}
				}
			}
			if (flag2 || flag3)
			{
				if (flag2)
				{
					message = WebPartPageResource.GetString("ErrorMsgBelowObjectTag");
				}
				ViewType = ViewType.Html;
			}
			if (ViewType == ViewType.Grid)
			{
				if (!viewListWeb.DoesUserHavePermissions(SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs))
				{
					message = WebPartPageResource.GetString("NoDatasheetWithoutClientIntegration");
					ViewType = ViewType.Html;
				}
				else
				{
					if (flag4)
					{
						ViewType = ViewType.Html;
						throw new WebPartPageUserException(WebPartPageResource.GetString("GridErrorMsg"));
					}
					if (!Page.Request.Browser.ActiveXControls)
					{
						message = WebPartPageResource.GetString("NoActiveX");
						ViewType = ViewType.Html;
					}
				}
			}
		}
		viewTypeDetermined = true;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public ListViewWebPart()
	{
		base.UseDefaultStyles = false;
		ChromeType = PartChromeType.Default;
		ExportMode = WebPartExportMode.None;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override bool RequiresWebPartClientScript()
	{
		if (ViewType == ViewType.Grid)
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldSerializeTitle()
	{
		try
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
		}
		catch
		{
			return false;
		}
		if (!base.SerializeAll)
		{
			if (list != null)
			{
				return Title != list.Title;
			}
			return false;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldSerializeDescription()
	{
		try
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
		}
		catch
		{
			return false;
		}
		if (!base.SerializeAll)
		{
			if (list != null)
			{
				return Description != list.Description;
			}
			return false;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldSerializeDetailLink()
	{
		if (base.SerializeAll)
		{
			return true;
		}
		try
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
		}
		catch
		{
			return false;
		}
		if (list != null)
		{
			return !SPUtility.StsCompareStrings(TitleUrl, list.DefaultViewUrl);
		}
		return false;
	}

	public bool ShouldSerializeListName()
	{
		return base.SerializeAll;
	}

	public bool ShouldSerializeWebId()
	{
		if (!base.SerializeAll)
		{
			return WebId != Guid.Empty;
		}
		return true;
	}

	public bool ShouldSerializeListViewXml()
	{
		return base.SerializeAll;
	}

	public bool ShouldSerializeViewGuid()
	{
		return false;
	}

	public bool ShouldSerializeViewType()
	{
		return false;
	}

	public bool ShouldSerializeFilterString()
	{
		return false;
	}

	private ViewType ViewFlagsToViewType(SPViewFlags flags)
	{
		ViewType result = ViewType.Html;
		if ((flags & SPViewFlags.Grid) != 0)
		{
			result = ViewType.Grid;
		}
		else if ((flags & SPViewFlags.Chart) != 0)
		{
			result = ViewType.Chart;
		}
		else if ((flags & SPViewFlags.Calendar) != 0)
		{
			result = ViewType.Calendar;
		}
		else if ((flags & SPViewFlags.Gantt) != 0)
		{
			result = ViewType.Gantt;
		}
		return result;
	}

	public bool ShouldSerializeFlags()
	{
		return false;
	}

	public bool ShouldSerializeViewFlag()
	{
		return base.SerializeAll;
	}

	public bool ShouldSerializeViewContentTypeId()
	{
		return base.SerializeAll;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ConnectionRunAt CanRunAt()
	{
		DetermineViewType();
		if (ViewType != originalviewType)
		{
			return ConnectionRunAt.None;
		}
		if (ViewType == ViewType.Grid)
		{
			return ConnectionRunAt.Client;
		}
		if (ViewType == ViewType.Html)
		{
			return ConnectionRunAt.Server;
		}
		return ConnectionRunAt.None;
	}

	internal static ViewToolBar CreateViewToolBar(SPWeb web, SPList list, SPView view, SPWebPartPageComponent pageComponent, ViewType viewType, string qualifier)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current, view.ID, list.ID, web);
		context.ViewContext.View = view;
		context.ViewContext.ViewType = viewType;
		context.ViewContext.Qualifier = qualifier;
		ViewToolBar viewToolBar = new ViewToolBar();
		if (pageComponent != null)
		{
			context.CurrentPageComponent = pageComponent;
		}
		viewToolBar.RenderContext = context;
		if (!string.IsNullOrEmpty(view.ToolbarTemplateName))
		{
			viewToolBar.TemplateName = view.ToolbarTemplateName;
		}
		return viewToolBar;
	}

	internal static WebPartContextualInfo GetListViewWebPartContextualInfo(System.Web.UI.WebControls.WebParts.WebPart webpart, SPList list, SPView view, bool needFetchPageComponent)
	{
		if (list == null || view == null)
		{
			return null;
		}
		if ((list.BaseTemplate == SPListTemplateType.PictureLibrary && list.ParentWeb.UIVersion < 15) || list.BaseTemplate == SPListTemplateType.Survey || list.BaseTemplate == SPListTemplateType.Meetings)
		{
			return null;
		}
		WebPartContextualInfo webPartContextualInfo = new WebPartContextualInfo();
		ListViewRibbonTabInfo listViewRibbonTabs = SPRibbon.GetListViewRibbonTabs(list, view);
		for (int i = 0; i < listViewRibbonTabs.ContextualGroupIds.Count; i++)
		{
			webPartContextualInfo.ContextualGroups.Add(new WebPartRibbonContextualGroup
			{
				Id = listViewRibbonTabs.ContextualGroupIds[i],
				VisibilityContext = "WSSListAndLibrary",
				Command = listViewRibbonTabs.ContextualGroupCommands[i]
			});
		}
		for (int j = 0; j < listViewRibbonTabs.TabIds.Count; j++)
		{
			webPartContextualInfo.Tabs.Add(new WebPartRibbonTab
			{
				Id = listViewRibbonTabs.TabIds[j],
				VisibilityContext = "WSSListAndLibrary"
			});
		}
		if (needFetchPageComponent)
		{
			string format = "SP.Ribbon.WebPartComponent.fetchListViewWebPartPageComponent('{0}', '{1}', '{2}', '{3}');";
			webPartContextualInfo.InitPageComponentScript = string.Format(CultureInfo.InvariantCulture, format, webpart.ID, SPRibbon.GetWebPartPageComponentId(webpart), list.ID.ToString(), view.ID.ToString());
		}
		webPartContextualInfo.PageComponentId = SPRibbon.GetWebPartPageComponentId(webpart);
		webPartContextualInfo.StorageId = view.ID.ToString("D");
		return webPartContextualInfo;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void EnsureInterfaces()
	{
		EnsureConnectionInterfaces();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			if (!(@interface.InterfaceName == interfaceName))
			{
				continue;
			}
			if (runAt == CanRunAt())
			{
				@interface.ConnectionCount++;
				@interface.RunAt = runAt;
				@interface.EnsureNecessaryFields();
				totalConnections++;
				switch (runAt)
				{
				case ConnectionRunAt.Server:
					serverConnections++;
					break;
				case ConnectionRunAt.Client:
					clientConnections++;
					break;
				}
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCannotRunAt"));
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", WebPart.GetEffectiveTitleUnencoded(this), interfaceName));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationInit()
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			@interface.FireInitIfAppropriate();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void PartCommunicationMain()
	{
		if (needData)
		{
			return;
		}
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			@interface.FireMainIfAppropriate();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override InitEventArgs GetInitEventArgs(string interfaceName)
	{
		foreach (ListPartInterfaceBase @interface in interfaces)
		{
			if (@interface.InterfaceName == interfaceName)
			{
				return @interface.GetInitEventArgs();
			}
		}
		return null;
	}

	private void EnsureConnectionData(bool fForceSetTables)
	{
		if (fForceSetTables || serverConnections > 0)
		{
			bool flag = true;
			EnsureListAndView(requireFullBlownViewSchema: true);
			if (filterConsumer != null && filterConsumer.ConnectionCount > 0 && filterConsumer.RunAt == ConnectionRunAt.Server && !filterConsumer.GotFilter)
			{
				flag = false;
			}
			if (!fetchedDataTable)
			{
				dataTable = GetDataTableFromListView();
				fetchedDataTable = flag;
			}
			if (listProvider != null && (fForceSetTables || (listProvider.ConnectionCount > 0 && listProvider.RunAt == ConnectionRunAt.Server)))
			{
				listProvider.SetDataTable(dataTable);
			}
			if (rowProvider != null && (fForceSetTables || (rowProvider.ConnectionCount > 0 && rowProvider.RunAt == ConnectionRunAt.Server)))
			{
				rowProvider.SetDataTable(dataTable);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool GetRequiresData()
	{
		return needData;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetData()
	{
		if (base.WebPartManager != null && (filterConsumer == null || filterConsumer.ConnectionCount <= 0 || filterConsumer.RunAt != ConnectionRunAt.Server || filterConsumer.GotFilter) && !(ListName == string.Empty) && ((ViewGuid != null && ViewGuid.Length != 0) || HtmlSchemaXmlNoFetch != null))
		{
			base.WebPartManager.SharePointDataProvider.RegisterForListData(this, ListName, ViewGuid, ConnectionFilterString, "");
		}
	}

	private DataTable GetDataTableFromListView()
	{
		if (list == null)
		{
			return null;
		}
		SPListItemCollection sPListItemCollection = null;
		SPQuery sPQuery = new SPQuery();
		sPQuery.IncludeMandatoryColumns = false;
		if (Context != null && Context.Request != null)
		{
			string originalString = SPAlternateUrl.ContextUri.OriginalString;
			NameValueCollection queryString = Context.Request.QueryString;
			if (queryString != null)
			{
				string[] allKeys = queryString.AllKeys;
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (!string.IsNullOrEmpty(allKeys[i]))
					{
						string[] values = queryString.GetValues(allKeys[i]);
						if (values != null && (allKeys[i].StartsWith("Filter") || allKeys[i].StartsWith("Sort")))
						{
							web.Request.SetVar(originalString, allKeys[i], values[0]);
						}
					}
				}
			}
			bool flag = false;
			if (paged != null && paged.Length != 0)
			{
				web.Request.SetVar(originalString, "Paged", paged);
				flag = true;
			}
			if (pagedPrev != null && pagedPrev.Length != 0)
			{
				web.Request.SetVar(originalString, "PagedPrev", pagedPrev);
				flag = true;
			}
			if (flag && pagingTokens != null)
			{
				SetServerVariables(originalString, pagingTokens.ToString());
			}
			string connectionFilterString = ConnectionFilterString;
			if (connectionFilterString != null && connectionFilterString.Length != 0)
			{
				SetServerVariables(originalString, connectionFilterString);
			}
		}
		if (rootFolder != null)
		{
			string originalString2 = SPAlternateUrl.ContextUri.OriginalString;
			web.Request.SetVar(originalString2, "RootFolder", rootFolder);
		}
		if (amStaticWebPart)
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
			sPQuery.ViewXml = view.SchemaXml;
			sPListItemCollection = list.GetItems(sPQuery, null);
		}
		else
		{
			sPListItemCollection = list.GetItems(sPQuery, ViewGuid);
		}
		return sPListItemCollection.GetDataTable();
	}

	private string GetListItemsAsXml()
	{
		if (list == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		StringReader input = new StringReader(ViewSchemaXml);
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
		EnsureListAndView(requireFullBlownViewSchema: true);
		sPQuery.Query = view.Query;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement() && xmlTextReader.Name == "View" && xmlTextReader.HasAttributes)
			{
				while (xmlTextReader.MoveToNextAttribute())
				{
					xmlTextWriter.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
				}
			}
		}
		sPQuery.IncludeMandatoryColumns = true;
		SPViewFieldCollection viewFields = view.ViewFields;
		if (!viewFields.Exists("ContentTypeId"))
		{
			viewFields.Add("ContentTypeId");
		}
		sPQuery.ViewFields = view.ViewFields.SchemaXml;
		sPQuery.ViewAttributes = stringBuilder.ToString();
		if (list != null)
		{
			SPFolder sPFolder = null;
			if (rootFolder != null && rootFolder.Length != 0)
			{
				sPFolder = (SPKillSwitch.IsActivated(XsltListViewWebPart.DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url") ? web.GetFolder(rootFolder) : web.GetFolder(SPResourcePath.FromDecodedUrlUnsafe(rootFolder)));
				if (sPFolder != null && !list.SubsumedByListRootFolder(rootFolder))
				{
					sPFolder = null;
					rootFolder = null;
				}
			}
			sPQuery.Folder = sPFolder;
		}
		if (view == null || view.Paged)
		{
			sPQuery.RowLimit = 100u;
		}
		else
		{
			sPQuery.RowLimit = view.RowLimit;
		}
		xmlTextReader?.Close();
		return list.GetItems(sPQuery).Xml;
	}

	internal bool IsValidInternalColumnName(string strInternalColumnName)
	{
		bool result = false;
		if (strInternalColumnName == null)
		{
			return result;
		}
		try
		{
			if (list.Fields.GetFieldByInternalName(strInternalColumnName) != null)
			{
				result = true;
			}
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	internal void EnsureData(int token)
	{
		if (Page == null || !Page.IsCallback)
		{
			if (ListName == string.Empty)
			{
				htmlView = new SPChunkedStringBuffer(CoreResource.GetString(ResourceGroup.SharePoint, "ListGone"));
				return;
			}
			if (ViewGuid == string.Empty && ViewSchemaXml == null)
			{
				string str = CoreResource.GetString(ResourceGroup.SharePoint, (List == null) ? "RequestAccessMessage1" : "ViewGone");
				htmlView = new SPChunkedStringBuffer(str);
				return;
			}
			EnsureListControlName();
			DetermineViewType();
			if (_inDesign && list != null && List.BaseType == SPBaseType.DocumentLibrary && View != null && View.BaseViewID == "3")
			{
				htmlView = null;
			}
			else
			{
				try
				{
					htmlView = RenderView();
				}
				catch (SPException ex)
				{
					string str2 = ex.Message;
					htmlView = new SPChunkedStringBuffer(str2);
					needData = false;
					return;
				}
			}
			if (ViewType == ViewType.Grid)
			{
				EnsureListAndView(requireFullBlownViewSchema: true);
				if (list != null)
				{
					listDataXML = GetListItemsAsXml();
					listSchemaXML = list.SchemaXmlInCurrentUICulture;
				}
			}
			EnsureConnectionData(fForceSetTables: false);
		}
		needData = false;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		calendarControl = null;
		ganttControl = null;
		if (!viewTypeDetermined)
		{
			DetermineViewType();
		}
		if (ToolbarControl != null)
		{
			Controls.Add(ToolbarControl);
		}
		if (list != null && list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
		{
			ScriptLink.RegisterOnDemand(Page, "SP.UI.Timeline.js", localizable: false);
			ScriptLink.RegisterOnDemand(Page, "hierarchytaskslist.js", localizable: false);
		}
		switch (ViewType)
		{
		case ViewType.Calendar:
		{
			HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
			SPCalendarDataSource sPCalendarDataSource = new SPCalendarDataSource();
			EnsureListAndView(requireFullBlownViewSchema: true);
			if (list == null || view == null)
			{
				break;
			}
			sPCalendarDataSource.List = list;
			sPCalendarDataSource.View = view;
			SPCalendarViewStyleCollection sPCalendarViewStyleCollection = new SPCalendarViewStyleCollection(base.Web, view, list.EnablePeopleSelector || list.EnableResourceSelector);
			calendarControl = new SPCalendarView();
			calendarControl.EnableV4Rendering = base.Web.UIVersion >= 4;
			if (!calendarControl.EnableV4Rendering && (list.EnablePeopleSelector || list.EnableResourceSelector))
			{
				if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
				{
					CssRegistration.Register(this, "calendar.css");
				}
				calendarControl.EnableV4Rendering = true;
			}
			string text = SPUtility.GetViewType(Context.Request);
			if (string.IsNullOrEmpty(text) && sPCalendarViewStyleCollection.DefaultViewStyle != null)
			{
				text = sPCalendarViewStyleCollection.DefaultViewStyle.Type;
			}
			HttpContext.Current.Items["CalendarViewStyleType"] = text;
			string selectedDate = SPUtility.GetSelectedDate(Context.Request, base.Web);
			if (list.Forms[PAGETYPE.PAGE_NEWFORM] != null)
			{
				calendarControl.NewItemFormUrl = list.Forms[PAGETYPE.PAGE_NEWFORM].ServerRelativeUrl;
			}
			if (list.Forms[PAGETYPE.PAGE_EDITFORM] != null)
			{
				calendarControl.EditItemFormUrl = list.Forms[PAGETYPE.PAGE_EDITFORM].ServerRelativeUrl;
			}
			if (list.Forms[PAGETYPE.PAGE_DISPLAYFORM] != null)
			{
				calendarControl.DisplayItemFormUrl = list.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl;
			}
			calendarControl.ViewType = text;
			calendarControl.SelectedDate = selectedDate;
			if (view.IsListView)
			{
				calendarControl.ViewGuid = ViewGuid;
			}
			calendarControl.ListName = ListName;
			sPCalendarDataSource.ViewType = text;
			sPCalendarDataSource.SelectedDate = selectedDate;
			if (!_inDesign)
			{
				calendarControl.DownLevelRendering = Utility.GetBrowserType(Context) == BrowserType.Type3;
			}
			calendarControl.DataSource = sPCalendarDataSource;
			Controls.Add(calendarControl);
			break;
		}
		case ViewType.Gantt:
			EnsureListAndView(requireFullBlownViewSchema: true);
			if (list != null && view != null && !_inDesign)
			{
				GanttIntrinsicFields intrinsicFieldsFromView = GanttIntrinsicFields.GetIntrinsicFieldsFromView(view);
				if (!string.IsNullOrEmpty(intrinsicFieldsFromView.Title) && !string.IsNullOrEmpty(intrinsicFieldsFromView.StartDate) && !string.IsNullOrEmpty(intrinsicFieldsFromView.EndDate))
				{
					ganttControl = new Gantt("hello", list, view, intrinsicFieldsFromView);
					Controls.Add(ganttControl);
				}
			}
			break;
		}
	}

	private void RegisterStartupScriptForUpdatePanel()
	{
		if (!_inDesign && Page.IsPostBack)
		{
			ScriptManager.GetCurrent(Page);
		}
	}

	internal override SPWebPartPageComponent CreateWebPartPageComponent()
	{
		return new SPListViewWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
	}

	private void RegisterV4Flag()
	{
		string script = "var _fV4UI = true;";
		if (web.UIVersion > 3 && Page != null)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(ListViewWebPart), "v4flag", script);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (m_listMissingException != null)
		{
			output.Write("<span class=\"ms-descriptiontext\">");
			output.Write(SPHttpUtility.HtmlEncode(m_listMissingException.Message));
			output.Write("</span>");
			m_listMissingException = null;
			return;
		}
		if (!viewTypeDetermined)
		{
			DetermineViewType();
		}
		if (ToolbarControl != null)
		{
			if (_inDesign)
			{
				output.Write(SPHttpUtility.NoEncode(ToolbarControl.GetDesignTimeHtml()));
			}
			else
			{
				RenderChildren(output);
			}
		}
		switch (ViewType)
		{
		case ViewType.Html:
			if (htmlView != null)
			{
				htmlView.WriteTo(output);
				RegisterStartupScriptForUpdatePanel();
				if (bNeedToRenderECBItems)
				{
					string value2 = SPCustomActionElement.RenderECBItemsAsHtml(web, list);
					output.Write(value2);
				}
			}
			break;
		case ViewType.Grid:
		{
			messageObjectFailure = "<p class=\"ms-descriptiontext\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTag")), new object[1] { "<a onclick=\"javascript:CoreInvoke('GCNavigateToNonGridPage'); javascript:return false;\" href=\"?ShowInGrid=False\" target=\"_self\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTagLink")) + "</a>" }) + "</p>";
			messageInEditMode = "<p class=\"ms-descriptiontext\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgErrCantDisplayWebPart")), new object[1] { "<a onclick=\"javascript:CoreInvoke('GCNavigateToNonGridPage'); javascript:return false;\" href=\"?ShowInGrid=False\" target=\"_self\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTagLink")) + "</a>" }) + "</p>";
			if (htmlView != null)
			{
				htmlView.WriteTo(output);
				if (bNeedToRenderECBItems)
				{
					string value3 = SPCustomActionElement.RenderECBItemsAsHtml(web, list);
					output.Write(value3);
				}
			}
			if (list == null)
			{
				break;
			}
			output.Write(SPHttpUtility.NoEncode(layoutTop));
			StringBuilder stringBuilder = new StringBuilder();
			if (WikiEditPage.IsWikiEditMode(Page))
			{
				stringBuilder.Append(SPHttpUtility.NoEncode(messageInEditMode));
				SPHttpUtility.NoEncode(stringBuilder.ToString(), output);
			}
			else
			{
				stringBuilder.Append("<object id=\"");
				stringBuilder.Append(SPHttpUtility.NoEncode(ListControlName));
				stringBuilder.Append("\" name=\"");
				stringBuilder.Append(SPHttpUtility.NoEncode(ListControlName));
				stringBuilder.Append("\" classid=\"CLSID:");
				stringBuilder.Append(SPHttpUtility.NoEncode(Utility.ConfigSettings.DatasheetControlGuid));
				stringBuilder.Append("\"");
				stringBuilder.Append(" class=\"ms-dlgDisable\"");
				if (base.Height.Length != 0)
				{
					stringBuilder.Append(" style=\"HEIGHT: " + SPHttpUtility.HtmlEncode(base.Height) + "\"");
				}
				stringBuilder.Append(" width=\"99%\" tabindex=\"1\">");
				stringBuilder.Append("<param name=\"ListName\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(ListName));
				stringBuilder.Append("\">");
				if (rootFolder != null && rootFolder.Length != 0)
				{
					stringBuilder.Append("<param name=\"RootFolder\" value=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(rootFolder));
					stringBuilder.Append("\">");
				}
				stringBuilder.Append("<param name=\"ViewGuid\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(ViewGuid));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ListWeb\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(listWeb));
				stringBuilder.Append("/_vti_bin");
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ListData\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(listDataXML));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ViewSchema\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(ViewSchemaXml));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ListSchema\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(listSchemaXML));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ControlName\" value=\"");
				stringBuilder.Append(SPHttpUtility.NoEncode(ListControlName));
				stringBuilder.Append("\">");
				if (clientConnections > 0)
				{
					foreach (ListPartInterfaceBase @interface in interfaces)
					{
						if (@interface.ConnectionCount > 0 && @interface.RunAt == ConnectionRunAt.Client)
						{
							StringBuilder stringBuilder2 = new StringBuilder(@interface.InterfaceName);
							stringBuilder2.Replace("_WPQ_", base.Qualifier);
							stringBuilder.Append("<param name=\"");
							stringBuilder.Append(SPHttpUtility.HtmlEncode(@interface.InterfaceParameter));
							stringBuilder.Append("\" value=\"");
							stringBuilder.Append(SPHttpUtility.NoEncode(stringBuilder2));
							stringBuilder.Append("\">");
						}
					}
				}
				if (!renderingForDesign)
				{
					stringBuilder.Append(SPHttpUtility.NoEncode(messageObjectFailure));
				}
				stringBuilder.Append("</object>");
				if (!renderingForDesign)
				{
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						SPHttpUtility.WriteNoEncode("<object id=\"" + SPHttpUtility.NoEncode(ListControlName) + "PlaceHolder\"></object>", Page);
						SPPageContentManager.RegisterStartupScript(Page, typeof(ListViewWebPart), "RenderActiveX", "\nRenderActiveX2(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()) + "\",\"" + SPHttpUtility.NoEncode(ListControlName) + "PlaceHolder\");\n");
					}
					else
					{
						output.Write("<script type=\"text/javascript\">\nRenderActiveX(\"");
						SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString(), output);
						output.Write("\");\n</script>\n");
					}
				}
				else
				{
					SPHttpUtility.WriteNoEncode(stringBuilder.ToString(), Page);
				}
			}
			output.Write(SPHttpUtility.NoEncode(layoutBottom));
			StringBuilder stringBuilder3 = new StringBuilder(toolbarMethods);
			if (AmOnListViewPage)
			{
				stringBuilder3.Append(resizeMethods);
			}
			stringBuilder3.Replace("|1", ListControlName);
			stringBuilder3.Replace("|2", listWeb);
			stringBuilder3.Replace("_WPQ_", base.Qualifier);
			SPPageContentManager.RegisterStartupScript(Page, typeof(ListViewWebPart), "toolbarHtml", stringBuilder3.ToString());
			if (Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ListViewWebPart), gridSentinelKey))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ListViewWebPart), gridSentinelKey, gridSentinelScript);
			}
			break;
		}
		case ViewType.Chart:
			if (ToolbarControl == null)
			{
				htmlView.WriteTo(output);
				if (bNeedToRenderECBItems)
				{
					string value4 = SPCustomActionElement.RenderECBItemsAsHtml(web, list);
					output.Write(value4);
				}
			}
			if (chartviewwebpart == null)
			{
				chartviewwebpart = new ChartViewWebPart();
			}
			if (list != null)
			{
				chartviewwebpart.List = list;
			}
			else
			{
				chartviewwebpart.ListID = ListName;
			}
			chartviewwebpart.ViewGuid = ViewGuid;
			output.Write("<table cellpadding=\"6\"><tr><td>");
			output.Write(SPHttpUtility.NoEncode(chartviewwebpart.RenderViewAsHtml()));
			output.Write("</td></tr></table>");
			break;
		case ViewType.Gantt:
			if (_inDesign)
			{
				message = WebPartPageResource.GetString("DesignTimeRenderingNotSupported");
			}
			else
			{
				if (ToolbarControl == null)
				{
					RenderChildren(output);
				}
				htmlView.WriteTo(output);
				if (bNeedToRenderECBItems)
				{
					string value5 = SPCustomActionElement.RenderECBItemsAsHtml(web, list);
					output.Write(value5);
				}
			}
			ViewType = ViewType.Html;
			break;
		case ViewType.Calendar:
			if (ToolbarControl == null)
			{
				htmlView.WriteTo(output);
				if (bNeedToRenderECBItems)
				{
					string value = SPCustomActionElement.RenderECBItemsAsHtml(web, list);
					output.Write(value);
				}
				RenderChildren(output);
			}
			else
			{
				if (!_inDesign)
				{
					break;
				}
				HttpContext.Current.Items["CalendarViewPresentOnPage"] = 1;
				if (calendarControl == null)
				{
					calendarControl = new SPCalendarView();
				}
				if (list != null)
				{
					SPCalendarDataSource sPCalendarDataSource = new SPCalendarDataSource();
					if (list == null || view == null)
					{
						break;
					}
					sPCalendarDataSource.List = list;
					sPCalendarDataSource.View = view;
					calendarControl.ListName = list.InternalName;
					calendarControl.ViewGuid = view.InternalName;
					SPCalendarViewStyleCollection sPCalendarViewStyleCollection = new SPCalendarViewStyleCollection(base.Web, view, list.EnablePeopleSelector || list.EnableResourceSelector);
					if (sPCalendarViewStyleCollection.DefaultViewStyle != null)
					{
						HttpContext.Current.Items["CalendarViewStyleType"] = sPCalendarViewStyleCollection.DefaultViewStyle.Type;
						calendarControl.ViewType = sPCalendarViewStyleCollection.DefaultViewStyle.Type;
						sPCalendarDataSource.ViewType = sPCalendarViewStyleCollection.DefaultViewStyle.Type;
					}
					calendarControl.DownLevelRendering = false;
					calendarControl.DataSource = sPCalendarDataSource;
				}
				output.Write(SPHttpUtility.NoEncode(calendarControl.GetDesignTimeHtml()));
			}
			break;
		default:
			throw new WebPartPageUserException(WebPartPageResource.GetString("PoorlyFormedListViewPart"));
		}
		if (!string.IsNullOrEmpty(message))
		{
			output.Write("<p class=\"ms-descriptiontext\" style='padding: 3px;");
			if (list != null && list.Direction == "rtl")
			{
				output.Write("text-align:right;' dir='rtl");
			}
			output.Write("'>" + SPHttpUtility.HtmlEncode(message) + "</p>");
		}
		if (htmlView != null)
		{
			htmlView.Dispose();
			htmlView = null;
		}
	}

	public bool ShouldSerializeSelectedID()
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		renderingForDesign = true;
		if (needData)
		{
			EnsureData(0);
		}
		return RenderWebPartForDesign();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		webPartToolPart.Hide(WebPartToolPart.Properties.ExportControlledProperties);
		SPWebPartManager sPWebPartManager = null;
		if (base.WebPartManager != null)
		{
			sPWebPartManager = base.WebPartManager;
		}
		ToolPart[] result;
		if (sPWebPartManager == null || sPWebPartManager.toolPane == null || (!sPWebPartManager.toolPane.InCustomToolPane && (sPWebPartManager == null || !sPWebPartManager.PersonalizationMode || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && base.Web.Lists.ItemByInternalName(WebId, ListName).BaseTemplate != SPListTemplateType.TextBox))
		{
			result = ((sPWebPartManager == null || (sPWebPartManager != null && sPWebPartManager.IsAllowedToScript(this))) ? new ToolPart[2]
			{
				new ListViewToolPart(),
				webPartToolPart
			} : new ToolPart[1] { webPartToolPart });
		}
		else
		{
			result = (sPWebPartManager.toolPane.InCustomToolPane ? new ToolPart[1] { webPartToolPart } : new ToolPart[2]
			{
				new MessageToolPart(WebPartPageResource.GetString("ListViewToolPartTitle"), WebPartPageResource.GetString("NoPersonalListViewToolPart")),
				webPartToolPart
			});
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		}
		return result;
	}

	private bool IsAllitemsViewofModeratedList()
	{
		bool flag = false;
		string text = null;
		EnsureListAndView(requireFullBlownViewSchema: true);
		if (list != null && view != null)
		{
			flag = list.EnableModeration;
			text = view.ModerationType;
			if (flag)
			{
				if (text != null)
				{
					return text.Length == 0;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private string RenderUsageBar(string usageLabel, int percentage)
	{
		percentage = ((percentage >= 0) ? ((percentage > 100) ? 100 : percentage) : 0);
		return "<td width='40%' valign='center' align='right'>" + usageLabel + "&nbsp;&nbsp;</td><td valign='center'><table width='100%' cellspacing='0' cellpadding='0' style='border: 1px solid black;'><tr><td width='" + percentage + "%' height='4px' bgcolor='#FFD000'></td><td width='" + (100 - percentage) + "%'></td></tr><tr><td width='" + percentage + "%' height='4px' bgcolor='#E86060'></td><td width='" + (100 - percentage) + "%'></td></tr></table></td>";
	}

	private string RenderSolutionResourceStatus()
	{
		double maximumAllowedResourceUsage = web.Site.MaximumAllowedResourceUsage;
		double currentResourceUsage = web.Site.CurrentResourceUsage;
		double averageResourceUsage = web.Site.AverageResourceUsage;
		int percentage = (int)(currentResourceUsage * 100.0 / maximumAllowedResourceUsage + 0.5);
		int percentage2 = (int)(averageResourceUsage * 100.0 / maximumAllowedResourceUsage + 0.5);
		string usageLabel = WebPartPageResource.GetString("CurrentResourceUsage");
		string usageLabel2 = WebPartPageResource.GetString("AverageResourceUsage", SPUserCodeService.Local.ResourceUsageRetentionDays);
		return "<table width='100%' style='border: 1px solid black; margin-top: 2px;'><tr><td><div>" + WebPartPageResource.GetString("MaximumSolutionResourceUsage", ((int)(maximumAllowedResourceUsage + 0.5)).ToString()) + "</div><br/><table width='80%'><tr>" + RenderUsageBar(usageLabel, percentage) + "</tr><tr>" + RenderUsageBar(usageLabel2, percentage2) + "</tr></table><br/></td></tr></table>";
	}

	private SPChunkedStringBuffer RenderView()
	{
		SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
		string text = null;
		bool flag = ViewType == ViewType.Grid;
		string text2 = null;
		EnsureWeb();
		EnsureList();
		if (List != null && List.BaseTemplate == SPListTemplateType.SolutionCatalog)
		{
			if (List.ParentWeb != null && List.ParentWeb.CurrentUser != null && SPUserSolution.CurrentUserCanActivateSolution(list.ParentWeb.Site, solutionHasAssemblies: false))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(ListViewWebPart), "SPUserCanManageSolutions", "\n window.SPUserCanManageSolutions=true; \n");
			}
			sPChunkedStringBuffer.Append(RenderSolutionResourceStatus());
		}
		Utility.SetAcceptHeaderVars(web, Context, EnsureWeb);
		text = SPAlternateUrl.ContextUri.OriginalString;
		if (Page != null && Page.IsPostBack && !SPTreeView.TreeNodeWasClicked)
		{
			if (FilterString == null || (FilterString.Length == 0 && ViewState["filterstring"] != null))
			{
				FilterString = (string)ViewState["filterstring"];
			}
			if (ViewState["selectedid"] != null)
			{
				SelectedID = (string)ViewState["selectedid"];
			}
			if (ViewState["InstanceID"] != null)
			{
				text2 = (string)ViewState["InstanceID"];
				web.Request.SetVar(text, "InstanceID", text2);
			}
			if (ViewState["RootFolder"] != null)
			{
				rootFolder = (string)ViewState["RootFolder"];
			}
			if (ViewState["FolderCTID"] != null)
			{
				folderCtId = (string)ViewState["FolderCTID"];
			}
		}
		if (flag)
		{
			EnsureListAndView(requireFullBlownViewSchema: true);
		}
		if (!AmOnListViewPage && !renderingForDesign)
		{
			web.Request.SetVar(text, "GridSwitch", "Unavailable");
		}
		if (view != null && view.TabularView && view.ViewStyleSupportsCbx && web.UIVersion > 3)
		{
			web.Request.SetVar(text, "TabularView", "1");
		}
		else
		{
			web.Request.SetVar(text, "TabularView", "0");
		}
		web.Request.SetVar(text, "MasterVersion", web.UIVersion.ToString(CultureInfo.InvariantCulture));
		if (groupString != null)
		{
			web.Request.SetVar(text, "GroupString", groupString);
			web.Request.SetVar(text, "ClientCallback", "1");
		}
		web.Request.SetVar(text, "WebPartID", ID);
		string instanceID = text2;
		string text3 = SelectedID;
		string filterString = FilterString;
		string text4 = paged;
		string text5 = pagedPrev;
		string text6 = rootFolder;
		string text7 = folderCtId;
		StringBuilder stringBuilder = null;
		int lastFilterIndex = 0;
		if (list != null)
		{
			list.SetViewRenderQueryParameters(Context, text, web, ListName, ViewGuid, view, flag, ref instanceID, ref text3, ref filterString, ref text6, ref text7, ref text4, ref text5, ref stringBuilder, ref lastFilterIndex);
		}
		if (groupString != null && Context != null && SPRequestParameterUtility.IsNotNull(Context.Request) && SPRequestParameterUtility.QueryStringEquals(Context.Request, "Filter", "1", StringComparison.Ordinal))
		{
			web.Request.SetVar(text, "Filter", null);
		}
		SPContext sPContext = null;
		if (!string.IsNullOrEmpty(text6))
		{
			EnsureListAndView(requireFullBlownViewSchema: false);
			if (list != null && view != null)
			{
				sPContext = SPContext.GetContext(Context, view.ID, list.ID, base.Web);
				sPContext.ViewContext.RootFolder = text6;
			}
		}
		if (list != null && list.ContentTypesEnabled && !string.IsNullOrEmpty(text7))
		{
			EnsureListAndView(requireFullBlownViewSchema: false);
			SPContentTypeId contentTypeId = view.ContentTypeId;
			SPContentTypeId sPContentTypeId = new SPContentTypeId(text7);
			if (sPContext != null)
			{
				sPContext.ViewContext.FolderContentTypeId = sPContentTypeId;
			}
			if (contentTypeId != SPBuiltInContentTypeId.System && contentTypeId != sPContentTypeId)
			{
				SPView defaultViewForContentType = list.GetDefaultViewForContentType(sPContentTypeId);
				if (view.ID != defaultViewForContentType.ID)
				{
					if (base.RenderMode == RenderMode.Design || base.RenderMode == RenderMode.Preview)
					{
						return new SPChunkedStringBuffer(string.Empty);
					}
					string queryString = null;
					if (!string.IsNullOrEmpty(text6))
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append("RootFolder=");
						stringBuilder2.Append(SPEncode.UrlEncode(text6));
						stringBuilder2.Append("&FolderCTID=");
						stringBuilder2.Append(SPEncode.UrlEncode(text7));
						queryString = stringBuilder2.ToString();
					}
					string url = defaultViewForContentType.ParentList.Lists.Web.Url + "/" + defaultViewForContentType.Url;
					SPUtility.Redirect(url, SPRedirectFlags.Default, Context, queryString);
				}
			}
		}
		if (instanceID != null)
		{
			ViewState["InstanceID"] = instanceID;
		}
		if (text3 != null)
		{
			selectedID = text3;
			ViewState["selectedid"] = selectedID;
		}
		if (text4 != null)
		{
			paged = text4;
		}
		if (text5 != null)
		{
			pagedPrev = text5;
		}
		if (text6 != null)
		{
			rootFolder = text6;
			ViewState["RootFolder"] = rootFolder;
		}
		if (text7 != null)
		{
			folderCtId = text7;
			ViewState["FolderCTID"] = folderCtId;
		}
		if (stringBuilder != null)
		{
			if (pagingTokens == null)
			{
				pagingTokens = new StringBuilder();
			}
			pagingTokens.Append(stringBuilder.ToString());
		}
		if (filterString.Length > 0)
		{
			FilterString = filterString;
		}
		if (!string.IsNullOrEmpty(ConnectionFilterString))
		{
			SPList.SetServerVariables(web, text, ConnectionFilterString, lastFilterIndex);
		}
		SPSecurity.SetListInHttpContext(HttpContext.Current, ListName);
		bool pbSharedList = false;
		bool pbThrottled = false;
		if (ViewType == ViewType.Gantt)
		{
			try
			{
				EnsureChildControls();
				if (ganttControl != null && ganttControl.RequiresData)
				{
					EnsureListAndView(requireFullBlownViewSchema: true);
					bool flag2 = SPContext.GetContext(Context).Web.UIVersion >= 4;
					SPQuery sPQuery = new SPQuery();
					sPQuery.DatesInUtc = flag2;
					if (!string.IsNullOrEmpty(rootFolder))
					{
						if (!SPKillSwitch.IsActivated(XsltListViewWebPart.DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
						{
							sPQuery.Folder = new SPFolder(web, SPResourcePath.FromDecodedUrlUnsafe(rootFolder), bServerRel: true, Guid.Empty);
						}
						else
						{
							sPQuery.Folder = new SPFolder(web, rootFolder, bServerRel: true);
						}
					}
					bool flag3 = !string.IsNullOrEmpty(HtmlSchemaXmlNoFetch);
					if (flag3)
					{
						sPQuery.ViewXml = HtmlSchemaXmlNoFetch;
						flag3 = true;
					}
					HttpContext current = HttpContext.Current;
					if (current != null && SPRequestParameterUtility.IsNotNull(current.Request))
					{
						string value = SPRequestParameterUtility.GetValue<string>(current.Request, "InstanceID", SPRequestParameterSource.QueryStringValues);
						string text8 = SPRequestParameterUtility.TryGetValueCheckType<Guid>(current.Request, "View", SPRequestParameterSource.QueryStringValues);
						if (value != null && text8 == ViewGuid && value.Length == 1 && !string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, "ALL"))
						{
							sPQuery.MeetingInstanceId = -1;
						}
					}
					string strViewName = (flag3 ? null : ViewGuid);
					SPListItemCollection sPListItemCollection = ((!flag2) ? new SPListItemCollection(list, sPQuery, strViewName, base.Qualifier) : new SPListItemCollection(list, sPQuery, strViewName));
					dataTable = sPListItemCollection.GetDataTableCore(flag2 ? DataTableFetchOptions.ForGridSerializer : DataTableFetchOptions.None);
					fetchedDataTable = true;
					sPChunkedStringBuffer = (flag2 ? new SPChunkedStringBuffer(string.Empty) : sPListItemCollection.GetRenderedView());
					ganttControl.DataSourceItemCollection = sPListItemCollection;
					ganttControl.DataSource = dataTable;
				}
				bNeedToRenderECBItems = true;
			}
			catch (SPQueryThrottledException e)
			{
				string str = SPUtility.ThrottleErrorMessage(web, list, e);
				return new SPChunkedStringBuffer(str);
			}
			catch (NullReferenceException)
			{
				if (list == null)
				{
					return new SPChunkedStringBuffer(SPResource.GetString("RequestAccessMessage1"));
				}
			}
		}
		else
		{
			web.Request.SetVar(text, "HtmlViewFieldsOnly", "1");
			SPChunkedStringCallback pDataCallback = new SPChunkedStringCallback(sPChunkedStringBuffer);
			web.Request.RenderViewAsHtml(text, ListName, ViewGuid, HtmlSchemaXmlNoFetch, base.Qualifier, (ISPDataCallback)(object)pDataCallback, out pbSharedList, out pbThrottled);
			bNeedToRenderECBItems = true;
		}
		if (pbSharedList)
		{
			base.Caption = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SharedListCaption"));
		}
		ViewState["filterstring"] = FilterString;
		ViewState["oldfilterstring"] = FilterString;
		return sPChunkedStringBuffer;
	}

	private void SetServerVariables(string url, string QueryString)
	{
		SPList.SetServerVariables(web, url, QueryString);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public static bool RestrictedTemplateType(SPListTemplateType template)
	{
		if (template != SPListTemplateType.Survey && template != SPListTemplateType.PictureLibrary && template != SPListTemplateType.ListTemplateCatalog && template != SPListTemplateType.SolutionCatalog && template != SPListTemplateType.WebTemplateCatalog && template != SPListTemplateType.WebPartCatalog && template != SPListTemplateType.DataSources && template != SPListTemplateType.MeetingUser && template != SPListTemplateType.TextBox && template != SPListTemplateType.Meetings)
		{
			return template == SPListTemplateType.UserInformation;
		}
		return true;
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public static bool RestrictedTemplateType(SPList list)
	{
		if (list == null)
		{
			return false;
		}
		if (!list.RestrictedTemplateList)
		{
			return RestrictedTemplateType(list.BaseTemplate);
		}
		return true;
	}

	internal static SPViewFlags ViewTypeFlagsFromViewType(string viewType)
	{
		SPViewFlags sPViewFlags = SPViewFlags.Html;
		if (viewType != null && viewType.Length > 0)
		{
			if (string.Compare(viewType, "GRID", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				sPViewFlags |= SPViewFlags.Grid;
			}
			else if (string.Compare(viewType, "CHART", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				sPViewFlags |= SPViewFlags.Chart;
			}
			else if (string.Compare(viewType, "CALENDAR", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				sPViewFlags |= SPViewFlags.Calendar;
			}
			else if (string.Compare(viewType, "GANTT", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				sPViewFlags |= SPViewFlags.Gantt;
			}
			else if (string.Compare(viewType, "RECURRENCE", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				sPViewFlags |= SPViewFlags.Html;
			}
		}
		return sPViewFlags;
	}

	internal void ShowSelectFieldInView()
	{
		EnsureListAndView(requireFullBlownViewSchema: true);
		if (view != null)
		{
			try
			{
				view.ViewFields.Add("SelectTitle", fPrepend: true);
				SchemaXml = view.HtmlSchemaXml;
			}
			catch (Exception)
			{
			}
		}
	}

	private bool UseSchemaXmlToolbar()
	{
		if (useSchemaXmlToolbarInitialized)
		{
			return useSchemaXmlToolbar;
		}
		EnsureListAndView(requireFullBlownViewSchema: false);
		if (list != null && view != null && (view.UseSchemaXmlToolbar || (view.ToolbarType != "Standard" && view.ToolbarType != "ShowToolbar")))
		{
			useSchemaXmlToolbar = true;
		}
		useSchemaXmlToolbarInitialized = true;
		return useSchemaXmlToolbar;
	}

	private string GetScriptForOnError()
	{
		return "\r\nfunction ExpGroupOnError(message, context) {\r\nalert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPageResource.GetString("ExpGroupCallbackError")) + "');\r\n}";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		_eventArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(_eventArgument);
	}

	private string InvokeCallbackEvent(string eventArgument)
	{
		string text = "";
		if (!string.IsNullOrEmpty(eventArgument))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(eventArgument);
			if (nameValueCollection != null)
			{
				string text2 = nameValueCollection["GroupString"];
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = SPHttpUtility.UrlKeyValueEncode(text2);
					string[] array = text3.Split('|');
					groupString = array[0];
					if (array.Length > 1)
					{
						FilterString = array[1];
					}
				}
				ConnectionFilterString = nameValueCollection["ConnectionFilterString"];
			}
		}
		return RenderView().ToString();
	}

	private void InitGroupByStatePreservation()
	{
		AddScriptToBodyOnLoad("ExpGroupOnPageLoad");
		if (!SPUtility.IsCompatibilityLevel15Up)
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
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ListViewWebPart), key))
		{
			string script = "\r\nif (typeof(_spBodyOnLoadFunctionNames) != \"undefined\") {\r\nif (_spBodyOnLoadFunctionNames != null) {\r\n_spBodyOnLoadFunctionNames.push(" + '"' + functionName + '"' + ");\r\n}\r\n}";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ListViewWebPart), key, script);
		}
	}

	internal void SetupViewSchema(bool useSummary)
	{
		string pbstrXml = null;
		string text = null;
		SPView sPView = null;
		SPList sPList = base.WebPartManager.Web.Lists.ItemByInternalName(ListName);
		if (AppropriateBaseViewId == 0)
		{
			SPView sPView2 = null;
			if (useSummary)
			{
				sPView2 = sPList.GetUncustomizedViewByBaseViewId(0);
				pbstrXml = sPView2.HtmlSchemaXml;
				text = sPView2.Url;
			}
			else
			{
				for (int i = 0; i < sPList.Views.Count; i++)
				{
					sPView2 = sPList.Views[i];
					if (!sPView2.Hidden && sPView2.BaseViewID == "0")
					{
						pbstrXml = sPView2.HtmlSchemaXml;
						text = sPView2.Url;
						break;
					}
				}
			}
		}
		if (pbstrXml == null)
		{
			SPView defaultView = sPList.DefaultView;
			if (defaultView != null)
			{
				defaultView.DefaultView = false;
			}
			if (defaultView == null || defaultView.EditorModified)
			{
				base.WebPartManager.Web.Request.GetUncustomizedDefaultView(base.WebPartManager.Web.Url, sPList.InternalName, out pbstrXml);
			}
			else
			{
				pbstrXml = defaultView.HtmlSchemaXml;
				text = defaultView.Url;
			}
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(pbstrXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		sPView = new SPView(sPList.Views, xmlDocument);
		sPView.InternalName = Guid.NewGuid().ToString();
		sPView.Hidden = true;
		sPView.Title = "";
		sPView.DefaultView = false;
		SchemaXml = sPView.HtmlSchemaXml;
		if (text != null && text.Length > 0)
		{
			TitleUrl = base.WebPartManager.Web.GetFullUrlFromUrl(text, includeQueryString: false, canonicalizeUrl: false).ToString();
		}
	}
}

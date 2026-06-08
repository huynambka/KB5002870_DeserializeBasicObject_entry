using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.Design;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(ToolPaneWebZoneDesigner))]
public sealed class ToolPane : EditorZoneBase, INamingContainer
{
	public enum ToolPaneView
	{
		ExtensibleView = -1,
		Closed,
		Properties,
		GalleryBrowse,
		GallerySearch,
		Navigation,
		Import,
		WebPart,
		Error
	}

	private enum ToolPaneArea
	{
		None = -1,
		Caption,
		Error,
		ToolParts,
		Notify,
		Commands,
		FixedArea
	}

	private enum ToolPaneButtonsEx
	{
		OK = 1,
		Cancel = 2,
		Apply = 4,
		Done = 8
	}

	internal class ConversionHashTable
	{
		private Hashtable DisplayModeToToolPaneView = new Hashtable();

		private Hashtable ToolPaneViewToDisplayMode = new Hashtable();

		public ConversionHashTable()
		{
			ConstructHashTablesForConversion();
		}

		private void AddToHashtable(WebPartDisplayMode displayMode, int toolPaneView)
		{
			DisplayModeToToolPaneView.Add(displayMode, toolPaneView);
			ToolPaneViewToDisplayMode.Add(toolPaneView, displayMode);
		}

		private void ConstructHashTablesForConversion()
		{
			AddToHashtable(SPWebPartManager.ExtensibleViewDisplayMode, -1);
			AddToHashtable(WebPartManager.BrowseDisplayMode, 0);
			AddToHashtable(WebPartManager.EditDisplayMode, 1);
			AddToHashtable(WebPartManager.CatalogDisplayMode, 2);
			AddToHashtable(SPWebPartManager.GallerySearchDisplayMode, 3);
			AddToHashtable(SPWebPartManager.NavigationDisplayMode, 4);
			AddToHashtable(SPWebPartManager.ImportDisplayMode, 5);
			AddToHashtable(SPWebPartManager.DownLevelWebPartMenuDisplayMode, 6);
			AddToHashtable(SPWebPartManager.ToolPaneErrorDisplayMode, 7);
		}

		public WebPartDisplayMode GetDisplayMode(ToolPaneView view)
		{
			return (WebPartDisplayMode)ToolPaneViewToDisplayMode[(int)view];
		}

		public ToolPaneView GetToolPaneView(WebPartDisplayMode displayMode)
		{
			object obj = DisplayModeToToolPaneView[displayMode];
			ToolPaneView result = ToolPaneView.Closed;
			if (obj != null)
			{
				result = (ToolPaneView)obj;
			}
			return result;
		}
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public delegate void ErrorOccurredEventHandler(object sender, ErrorEventArgs e);

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public delegate void ViewChangeEventHandler(object sender, ViewChangeEventArgs e);

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ErrorEventArgs : EventArgs
	{
		protected string _description;

		public string Description => _description;

		public ErrorEventArgs(string description)
		{
			_description = description;
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ViewChangeEventArgs : EventArgs
	{
		protected ToolPaneView _view;

		public ToolPaneView View => _view;

		public ViewChangeEventArgs(ToolPaneView view)
		{
			_view = view;
		}
	}

	internal const string ToolPaneQualifier = "MSOTlPn_";

	private const int _toolPaneWidth = 225;

	internal const string _viewFieldName = "MSOTlPn_View";

	private const string _selectedWpIdFieldName = "MSOTlPn_SelectedWpId";

	private const string _setSelectedPartInView = "MSOTlPn_SetSelectedPartInView";

	private const string _setToolPaneInView = "MSOTlPn_SetToolPaneInView";

	private const string _frontPageDWPFieldName = "MSOTlPn_DWP";

	private const string _frontPageLCIDFieldName = "MSOTlPn_LCID";

	private const string _frontPageUriFieldName = "MSOTlPn_Uri";

	private const string _showSettingsFieldName = "MSOTlPn_ShowSettings";

	private const string _maximizeToolPaneFunctionTemplate = "MSOTlPn_onToolPaneMaxClick()";

	private const string _minMaxToolPaneImageID = "MSOTlPn_minMaxIcon";

	private const string _closeToolPaneFunctionTemplate = "MSOTlPn_onToolPaneCloseClick();return false;";

	internal const string ShowToolPaneFunctionName = "MSOTlPn_ShowToolPane2";

	internal const string ShowToolPaneWrapperFunctionName = "MSOTlPn_ShowToolPane2Wrapper";

	internal const string ShowToolPaneWrapperSodFunctionName = "ShowToolPane2Wrapper";

	private const string _downLevelHeight = "460px";

	internal const string WindowResizeFunctionName = "MSOTlPn_WindowResize";

	internal const string CustomWindowResizeFunctionName = "MSOTlPn_CustomWindowResize";

	internal const string CheckUrlFunctionName = "MSOTlPn_CheckUrl";

	internal const string ToolPaneTdName = "MSOTlPn_MainTD";

	internal const string WebPartPageDivName = "MSOTlPn_WebPartPageDiv";

	internal const string ToolPartDivName = "MSOTlPn_ToolPartDiv";

	internal const string ErrorCellName = "MSOTlPn_ErrorTextCell";

	internal const string NotifyCellName = "MSOTlPn_NotifyTextCell";

	internal const string CaptionName = "MSOTlPn_ToolPaneCaption";

	internal const string CaptionSpanName = "MSOTlPn_TlPnCaptionSpan";

	internal const string ButtonSpanName = "MSOTlPn_ToolPaneButtons";

	internal const string ToolPaneTableID = "MSOTlPn_Tbl";

	private const string _innerTableID = "MSOTlPn_InnerTbl";

	internal const string ResizeFunctionName = "MSOTlPn_Resize";

	internal const string RestoreSettingsFieldName = "MSO_RestoreSettings";

	internal const string EulaDisplayFunctionName = "MSOTlPn_EulaDisplay";

	internal const string TPButtonClicked = "MSOTlPn_Button";

	private const string ToolPaneWebPartParam = "WPID";

	private SPWeb _web;

	private bool _toolPaneMaximized;

	internal static string PostbackSourceFieldName = "MSOWebPartPage_PostbackSource";

	private ArrayList _toolPartList = new ArrayList();

	private ArrayList _buttonList = new ArrayList();

	private string _errorText = string.Empty;

	private bool _encodeErrorText = true;

	private System.Web.UI.WebControls.WebParts.WebPart _selectedWebPart;

	private bool _selectedWebPartSet;

	private string _captionText;

	private bool _inCustomToolPane;

	private ToolPaneView _view;

	private bool _needLayoutCanvas;

	internal DropDownList ZoneChooser;

	private System.Web.UI.WebControls.WebParts.WebPart frontPageWebPart;

	private WebPartImporter frontPageWebPartImporter;

	private Uri frontPageUri;

	internal System.Web.UI.WebControls.WebParts.WebPart FrontPageGalleryPart;

	private List<RegisterDirectiveData> frontPageRegisterDirectiveList;

	private IServerDocumentDesigner frontPageServerDocumentDesigner;

	private Unit _width;

	internal ToolBar _toolBar;

	internal string ZoneChooserID;

	internal string AddButtonID;

	private ArrayList _areas = new ArrayList();

	private bool _renderCloseButton = true;

	private int _buttonsToCreate;

	private static int dummyZoneInc;

	private string frontPageMarkupStorageKey;

	private string frontPageZoneId;

	private Button _ok;

	private Button _cancel;

	private Button _apply;

	internal Button _add;

	private bool _registerClickEvent;

	internal string _addButtonPostBack;

	private PlaceHolder _commandUI;

	private PlaceHolder _notifyUI;

	private ArrayList _fixedAreas;

	internal bool _safeToAddRemoveToolParts;

	internal static ConversionHashTable conversionTable = new ConversionHashTable();

	internal bool _viewLocked;

	private bool _widthOrHeightSpecified;

	private SPWebPartManager SPWebPartManager => WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;

	private SPWeb Web => _web;

	private bool DownLevelRender
	{
		get
		{
			if (SPWebPartManager == null)
			{
				return SPWebPartManager.IsDownLevelRender(Context);
			}
			return SPWebPartManager.DownLevelRender;
		}
	}

	private bool IE50UpRender
	{
		get
		{
			if (SPWebPartManager == null)
			{
				return SPWebPartManager.IsIE50UpRender(Context);
			}
			return SPWebPartManager.IE50UpRender;
		}
	}

	private string ToolPaneHeight
	{
		get
		{
			if (!DownLevelRender || InCustomToolPane)
			{
				return "auto";
			}
			return "460px";
		}
	}

	internal bool ToolPaneMaximized => _toolPaneMaximized;

	public bool NeedLayoutCanvas
	{
		get
		{
			if (!InCustomToolPane)
			{
				if (!_needLayoutCanvas)
				{
					return CheckForLayoutCanvasView();
				}
				return true;
			}
			return false;
		}
		set
		{
			_needLayoutCanvas = value;
		}
	}

	public bool InCustomToolPane => _inCustomToolPane;

	public Button OK => _ok;

	public Button Cancel => _cancel;

	public Button Apply => _apply;

	internal Button Add => _add;

	public PlaceHolder CommandUI
	{
		get
		{
			if (_commandUI != null)
			{
				return _commandUI;
			}
			return _commandUI = new PlaceHolder();
		}
	}

	public PlaceHolder NotifyUI
	{
		get
		{
			if (_notifyUI != null)
			{
				return _notifyUI;
			}
			return _notifyUI = new PlaceHolder();
		}
	}

	public ArrayList FixedAreas
	{
		get
		{
			if (_fixedAreas != null)
			{
				return _fixedAreas;
			}
			return _fixedAreas = new ArrayList();
		}
	}

	public ArrayList ToolParts => (ArrayList)_toolPartList.Clone();

	internal ArrayList ButtonList => _buttonList;

	public ToolPaneView View
	{
		get
		{
			return _view;
		}
		set
		{
			SPWebPartManager.DisplayMode = conversionTable.GetDisplayMode(value);
		}
	}

	internal HtmlForm ParentForm
	{
		get
		{
			Control parent = Parent;
			while (parent != null && !(parent is HtmlForm))
			{
				parent = parent.Parent;
			}
			return parent as HtmlForm;
		}
	}

	public override string ErrorText
	{
		get
		{
			return _errorText;
		}
		set
		{
			_errorText = value;
			if (SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				ErrorEventArgs e = new ErrorEventArgs(value);
				OnErrorOccurred(e);
			}
			_encodeErrorText = true;
		}
	}

	public bool EncodeErrorText
	{
		get
		{
			return _encodeErrorText;
		}
		set
		{
			_encodeErrorText = value;
		}
	}

	public WebPart SelectedWebPart => SelectedAspWebPart as WebPart;

	internal System.Web.UI.WebControls.WebParts.WebPart SelectedAspWebPart
	{
		get
		{
			if (!_selectedWebPartSet)
			{
				_selectedWebPartSet = true;
				if (InCustomToolPane && SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
				{
					if (frontPageWebPart == null)
					{
						try
						{
							string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOTlPn_Uri", SPRequestParameterSource.Form);
							if (value != null && value.Length > 0)
							{
								frontPageUri = new Uri(value);
							}
						}
						catch (Exception)
						{
							_errorText = WebPartPageResource.GetString("CantLoadWebPartIntranet");
							_selectedWebPart = null;
							return _selectedWebPart;
						}
						MarkupProperties partPreviewAndPropertiesFromMarkup = GetPartPreviewAndPropertiesFromMarkup(frontPageUri, SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOTlPn_DWP", SPRequestParameterSource.Form), clearConnections: false, SPWebPartManager, SPWebPartManager.Web, MarkupOption.None, bConvertWebPartFormatBehavior: false, prependRegisterDirectivesToMarkup: false, ref frontPageWebPart, ref frontPageMarkupStorageKey, ref frontPageZoneId, ref frontPageWebPartImporter, ref frontPageRegisterDirectiveList, ref frontPageServerDocumentDesigner);
						_errorText = partPreviewAndPropertiesFromMarkup.Error;
						if (frontPageWebPart != null)
						{
							ProcessFrontPagePart(frontPageWebPart);
						}
					}
					_selectedWebPart = frontPageWebPart;
				}
				else if (!InCustomToolPane)
				{
					if (SPWebPartManager.ForWebPartRender)
					{
						if (SPWebPartManager.WebParts.Count > 0)
						{
							_selectedWebPart = SPWebPartManager.WebParts[0];
						}
						else
						{
							_selectedWebPartSet = false;
						}
					}
					else
					{
						_selectedWebPart = SPWebPartManager.FindWebPartByEitherID(GetSelectedWebPartId(Page));
					}
				}
			}
			return _selectedWebPart;
		}
	}

	protected override bool Display
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public WebPartZone SelectedZone => GetSelectedZone(ZoneChooser, SPWebPartManager);

	public override Unit Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	private bool IsCaptionPresent
	{
		get
		{
			foreach (ToolPaneArea area in _areas)
			{
				if (area == ToolPaneArea.Caption)
				{
					return true;
				}
			}
			return false;
		}
	}

	public event ErrorOccurredEventHandler ErrorOccurred;

	public event ViewChangeEventHandler ViewChanging;

	public event ViewChangeEventHandler ViewChanged;

	private bool InDesignMode()
	{
		return base.DesignMode;
	}

	internal void OnDisplayModeChanging(object sender, WebPartDisplayModeCancelEventArgs e)
	{
		if (_viewLocked)
		{
			throw new InvalidOperationException();
		}
		ViewChangeEventArgs e2 = new ViewChangeEventArgs(_view);
		OnViewChanging(e2);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnSelectedWebPartChanged(object sender, WebPartEventArgs e)
	{
		if (SPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode && SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode)
		{
			return;
		}
		InvalidateEditorParts();
		if (e.WebPart == null)
		{
			return;
		}
		EnsureChildControls();
		for (int i = 0; i < base.EditorParts.Count; i++)
		{
			EditorPart editorPart = base.EditorParts[i];
			if (!(editorPart is ToolPart))
			{
				editorPart.SyncChanges();
			}
		}
	}

	internal void SetErrorIfSelectedPartNull(System.Web.UI.WebControls.WebParts.WebPart aspPart)
	{
		if (SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
		{
			ErrorText = WebPartPageResource.GetString("ToolPaneCustomViewError");
		}
		else if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
		{
			if (!InCustomToolPane)
			{
				SetErrorTextNoEncode(WebPartPageResource.GetString("ToolPaneMustSelectWebPart", SPHttpUtility.HtmlUrlAttributeEncode(SPAlternateUrl.ContextUri.OriginalString)));
			}
			else if (string.IsNullOrEmpty(ErrorText))
			{
				ErrorText = WebPartPageResource.GetString("CannotDeserialize");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnDisplayModeChanged(object sender, WebPartDisplayModeEventArgs e)
	{
		base.OnDisplayModeChanged(sender, e);
		_view = conversionTable.GetToolPaneView(SPWebPartManager.DisplayMode);
		ViewChangeEventArgs e2 = new ViewChangeEventArgs(_view);
		OnViewChanged(e2);
	}

	private void SetErrorTextNoEncode(string errorMessage)
	{
		ErrorText = errorMessage;
		_encodeErrorText = false;
	}

	private static string AddDummyZoneToMWD(string zoneID, IServerDocumentDesigner documentDesigner, out IServerElementDesigner elementDesigner)
	{
		if (string.IsNullOrEmpty(zoneID))
		{
			zoneID = "wpz" + dummyZoneInc++;
		}
		WebPartZone webPartZone = new WebPartZone();
		webPartZone.ID = zoneID;
		elementDesigner = documentDesigner.AddControlToZone((Control)webPartZone, string.Empty, false);
		return zoneID;
	}

	internal static MarkupProperties GetPartPreviewAndPropertiesFromMarkup(Uri pageUri, string webPartMarkup, bool clearConnections, SPWebPartManager manager, SPWeb web, MarkupOption markupOption, bool bConvertWebPartFormatBehavior, bool prependRegisterDirectivesToMarkup, ref System.Web.UI.WebControls.WebParts.WebPart frontPagePart, ref string markupStorageKey, ref string frontPageZoneId, ref WebPartImporter webPartImporter, ref List<RegisterDirectiveData> registerDirectiveDataList, ref IServerDocumentDesigner documentDesigner, bool blockPropertyTraversal = false)
	{
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		MarkupProperties markupProperties = new MarkupProperties();
		frontPagePart = null;
		markupStorageKey = null;
		bool flag = false;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = null;
		Exception ex = null;
		Exception ex2 = null;
		documentDesigner = null;
		try
		{
			StringReader input = new StringReader(HttpUtility.HtmlDecode(webPartMarkup));
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			XmlReader reader = XmlReader.Create(input, xmlReaderSettings);
			webPartImporter = WebPartImporter.Import(manager, reader, clearConnections, pageUri, web);
			webPart = (frontPagePart = webPartImporter.ImportedWebPart);
			flag = true;
			if (webPart != null)
			{
				if (bConvertWebPartFormatBehavior)
				{
					if (webPartImporter.Extension == ImportExtension.WebPart)
					{
						if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Store) == EffectiveWebPartType.SharePoint)
						{
							ex = new WebPartPageUserException(WebPartPageResource.GetString("WebPartFormatInvalidForType"));
						}
						else if (markupOption != MarkupOption.None)
						{
							markupProperties = GetPropertiesUsingMWD(pageUri, manager, markupOption, prependRegisterDirectivesToMarkup, webPart, ref markupStorageKey, ref frontPageZoneId, ref documentDesigner);
						}
					}
					else if (markupOption != MarkupOption.None)
					{
						markupProperties = ((SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) != EffectiveWebPartType.SharePoint) ? GetPropertiesUsingMWD(pageUri, manager, markupOption, prependRegisterDirectivesToMarkup, webPart, ref markupStorageKey, ref frontPageZoneId, ref documentDesigner) : GetPropertiesUsingImporter(markupOption, webPart, webPartImporter));
					}
				}
				else if (webPartImporter.Extension == ImportExtension.WebPart)
				{
					ex = new WebPartPageUserException(WebPartPageResource.GetString("WebPartFormatInvalidForType"));
				}
				else
				{
					markupProperties = GetPropertiesUsingImporter(markupOption, webPart, webPartImporter);
				}
			}
			else
			{
				webPartImporter = null;
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
			webPart = null;
			frontPagePart = null;
			webPartImporter = null;
		}
		bool flag2 = true;
		if (frontPagePart != null && ex == null)
		{
			return markupProperties;
		}
		try
		{
			string text = webPartMarkup.Trim();
			if (!text.StartsWith("<%"))
			{
				flag2 = false;
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartMarkupNotDeserialized"));
			}
			ServerElementMarkupSource serverElementMarkupSource = new ServerElementMarkupSource(text);
			ParseRegisterDirectives(serverElementMarkupSource.RegisterDirectiveBlob, pageUri, ref registerDirectiveDataList);
			if (!serverElementMarkupSource.TagParser.ParseAttributes())
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartMarkupNotDeserialized"));
			}
			if (serverElementMarkupSource.TagParser.Attributes.Contains("__MarkupType") && string.Compare((string)serverElementMarkupSource.TagParser.Attributes["__MarkupType"], "xmlmarkup", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				webPartImporter = null;
				frontPagePart = null;
				throw new WebPartPageUserException(WebPartPageResource.GetString("IncorrectMarkupTypeSpecified"));
			}
			if (serverElementMarkupSource.TagParser.Attributes.Contains("__WebPartId"))
			{
				markupStorageKey = (string)serverElementMarkupSource.TagParser.Attributes["__WebPartId"];
			}
			if (serverElementMarkupSource.TagParser.Attributes.Contains("__designer:Values"))
			{
				StringBuilder stringBuilder = new StringBuilder();
				string value = serverElementMarkupSource.WebPartMarkup.Substring(serverElementMarkupSource.TagParser.EndPos + 1, serverElementMarkupSource.WebPartMarkup.Length - serverElementMarkupSource.TagParser.EndPos - 1);
				serverElementMarkupSource.TagParser.RemoveAttribute("__designer:Values");
				if (serverElementMarkupSource.TagParser.IsEmpty)
				{
					stringBuilder.Append(serverElementMarkupSource.TagParser.BeginTagText);
				}
				else
				{
					stringBuilder.Append(serverElementMarkupSource.TagParser.TagText);
				}
				if (serverElementMarkupSource.TagParser.IsEmpty)
				{
					stringBuilder.Append(serverElementMarkupSource.TagParser.EndTagText);
				}
				stringBuilder.Append(value);
				serverElementMarkupSource.WebPartMarkup = stringBuilder.ToString();
			}
			ServerWebApplication webApplication = new ServerWebApplication(manager.Web, manager.LimitedWebPartManager, pageUri);
			documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, manager.Web, pageUri.AbsolutePath, registerDirectiveDataList, markupOption, (IServerWebApplication)(object)webApplication);
			IServerElementDesigner val = null;
			IServerElementDesigner elementDesigner = null;
			string text2 = AddDummyZoneToMWD(null, documentDesigner, out elementDesigner);
			val = ((IServerNestableDocumentDesigner)documentDesigner).CreateNestedElementDesigner((IServerElementMarkup)(object)serverElementMarkupSource, elementDesigner, 0, true, blockPropertyTraversal);
			documentDesigner.OnLoadComplete(false);
			webPart2 = val.Control as System.Web.UI.WebControls.WebParts.WebPart;
			markupProperties = GetMarkupProperties(val, serverElementMarkupSource, markupStorageKey, markupOption);
			if (prependRegisterDirectivesToMarkup)
			{
				markupProperties.Properties = PrependRegisterDirectivesToMarkup(documentDesigner, manager.Web, markupProperties.Properties);
			}
			frontPageZoneId = text2;
			if (webPart2 is WebPart)
			{
				((WebPart)webPart2).PromoteStateIntoAspWebPart(manager, null);
			}
		}
		catch (Exception ex4)
		{
			ex2 = ex4;
		}
		if (webPart2 == null)
		{
			Exception ex5 = null;
			ex5 = ((flag && ex != null) ? ex : ((flag2 && ex2 != null) ? ex2 : ((ex == null) ? ex2 : ex)));
			markupProperties.Error = SPUtility.GetErrorMessageFromException(ex5, renderForEdit: true, WebPartPageResource.GetString("GenericErrorText"), out var _);
			frontPagePart = null;
			webPartImporter = null;
		}
		else
		{
			frontPagePart = webPart2;
			webPartImporter = null;
		}
		return markupProperties;
	}

	private static MarkupProperties GetPropertiesUsingImporter(MarkupOption markupOption, System.Web.UI.WebControls.WebParts.WebPart frontPagePart, WebPartImporter webPartImporter)
	{
		MarkupProperties markupProperties = new MarkupProperties();
		if (markupOption.ShouldGetProperties())
		{
			markupProperties.Properties = webPartImporter.CreateDwp();
		}
		if (markupOption.ShouldGetPreview())
		{
			markupProperties.Preview = ((WebPart)frontPagePart).GetFullDesignTimeHtml();
		}
		return markupProperties;
	}

	private static MarkupProperties GetPropertiesUsingMWD(Uri pageUri, SPWebPartManager manager, MarkupOption markupOption, bool prependRegisterDirectivesToMarkup, System.Web.UI.WebControls.WebParts.WebPart frontPagePart, ref string markupStorageKey, ref string frontPageZoneId, ref IServerDocumentDesigner documentDesigner)
	{
		MarkupProperties markupProperties = new MarkupProperties();
		ServerWebApplication webApplication = new ServerWebApplication(manager.Web, manager.LimitedWebPartManager, pageUri);
		documentDesigner = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, manager.Web, pageUri.AbsolutePath, null, markupOption, (IServerWebApplication)(object)webApplication);
		IServerElementDesigner val = null;
		IServerElementDesigner elementDesigner = null;
		if (frontPagePart is WebPart)
		{
			((WebPart)frontPagePart)._serializeAll = true;
			TypeDescriptor.AddAttributes(frontPagePart, new ParseChildrenAttribute(childrenAsProperties: true));
		}
		string text = AddDummyZoneToMWD(null, documentDesigner, out elementDesigner);
		markupStorageKey = Guid.NewGuid().ToString("B");
		val = documentDesigner.AddControlToZone((Control)frontPagePart, text, true);
		documentDesigner.OnLoadComplete(false);
		markupProperties = GetMarkupProperties(val, null, markupStorageKey, markupOption);
		if (prependRegisterDirectivesToMarkup)
		{
			markupProperties.Properties = PrependRegisterDirectivesToMarkup(documentDesigner, manager.Web, markupProperties.Properties);
		}
		frontPageZoneId = text;
		return markupProperties;
	}

	internal static MarkupProperties GetMarkupPropertiesFromPart(Uri pageUri, System.Web.UI.WebControls.WebParts.WebPart webPart, string frontPageMarkupStorageKey, string frontPageZoneId, WebPartImporter webPartImporter, List<RegisterDirectiveData> registerDirectiveDataList, bool prependRegisterDirectivesToMarkup, SPWebPartManager manager, SPWeb web)
	{
		MarkupProperties markupProperties = new MarkupProperties();
		if (SPWebPartManager.GetEffectiveWebPartType(webPart.GetType(), SerializationTarget.Designer) != EffectiveWebPartType.AspNet && webPartImporter != null)
		{
			markupProperties.Properties = webPartImporter.CreateDwp();
			markupProperties.Preview = ((WebPart)webPart).GetFullDesignTimeHtml();
			markupProperties.Error = string.Empty;
		}
		else
		{
			IServerElementDesigner val = null;
			IServerElementDesigner elementDesigner = null;
			IServerDocumentDesigner val2 = null;
			try
			{
				ServerWebApplication webApplication = new ServerWebApplication(manager.Web, manager.LimitedWebPartManager, pageUri);
				val2 = PageParser.CreateAndInitializeDocumentDesigner(pageUri.AbsolutePath, manager.Web, pageUri.AbsolutePath, registerDirectiveDataList, MarkupOption.PreviewAndProperties, (IServerWebApplication)(object)webApplication);
				if (webPart is WebPart)
				{
					((WebPart)webPart)._serializeAll = true;
					TypeDescriptor.AddAttributes(webPart, new ParseChildrenAttribute(childrenAsProperties: true));
				}
				manager.RemoveWebPartFromControlCollection(webPart);
				string text = AddDummyZoneToMWD(frontPageZoneId, val2, out elementDesigner);
				val = val2.AddControlToZone((Control)webPart, text, true);
				val2.OnLoadComplete(false);
				markupProperties = GetMarkupProperties(val, null, frontPageMarkupStorageKey, MarkupOption.PreviewAndProperties);
				frontPageZoneId = text;
				if (prependRegisterDirectivesToMarkup)
				{
					markupProperties.Properties = PrependRegisterDirectivesToMarkup(val2, manager.Web, markupProperties.Properties);
				}
			}
			catch (Exception e)
			{
				markupProperties.Error = SPUtility.GetErrorMessageFromException(e, renderForEdit: true, WebPartPageResource.GetString("GenericErrorText"), out var _);
			}
			finally
			{
				if (val2 != null)
				{
					val2.Destroy();
				}
			}
		}
		return markupProperties;
	}

	private static MarkupProperties GetMarkupProperties(IServerElementDesigner elementDesigner, ServerElementMarkupSource serverElementMarkupSource, string markupStorageKey, MarkupOption markupOption)
	{
		MarkupProperties markupProperties = new MarkupProperties();
		TagParser tagParser = null;
		string text = null;
		if (serverElementMarkupSource != null)
		{
			tagParser = serverElementMarkupSource.TagParser;
			text = serverElementMarkupSource.MarkupAfterTag;
		}
		else
		{
			string outerHtml = elementDesigner.Markup.OuterHtml;
			tagParser = new TagParser(outerHtml, 0);
			text = EditingPageParser.GetMarkupAfterTag(outerHtml, tagParser);
		}
		if (tagParser.ParseName() && tagParser.ParseAttributes())
		{
			if (markupOption.ShouldGetPreview())
			{
				markupProperties.Preview = HttpUtility.HtmlDecode((string)tagParser.Attributes["__designer:Preview"]);
				if (markupProperties.Preview == null)
				{
					markupProperties.Preview = string.Empty;
				}
			}
			markupProperties.Error = HttpUtility.HtmlDecode((string)tagParser.Attributes["__designer:Error"]);
			if (markupProperties.Error == null)
			{
				markupProperties.Error = string.Empty;
			}
		}
		if (!markupOption.ShouldGetProperties())
		{
			return markupProperties;
		}
		EditingPageParser.AddAttributesToMarkup(tagParser, elementDesigner.Control, !string.IsNullOrEmpty(markupStorageKey), markupStorageKey, null);
		markupProperties.Properties = tagParser.TagText + text;
		return markupProperties;
	}

	private static string PrependRegisterDirectivesToMarkup(IServerDocumentDesigner serverDocumentDesigner, SPWeb web, string properties)
	{
		StringWriter stringWriter = null;
		if (!string.IsNullOrEmpty(properties))
		{
			try
			{
				stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				RegisterDirectiveManager registerDirectiveManager = serverDocumentDesigner.GetRegisterDirectiveManager();
				if (registerDirectiveManager != null)
				{
					registerDirectiveManager.AllDirectives.GetHtml((TextWriter)stringWriter, false, false);
					string text = stringWriter.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						EditingPageParser.VerifyControlOnSafeList(text, null, web, blockServerSideIncludes: true);
						properties = properties.Insert(0, text);
					}
				}
			}
			finally
			{
				stringWriter?.Dispose();
			}
		}
		return properties;
	}

	private static void ParseRegisterDirectives(string registerDirectivesBlob, Uri pageUri, ref List<RegisterDirectiveData> registerDirectiveDataList)
	{
		List<string> list = new List<string>();
		registerDirectiveDataList = new List<RegisterDirectiveData>();
		int length = registerDirectivesBlob.Length;
		int i = 0;
		do
		{
			int num = i;
			if (i + 1 >= length || registerDirectivesBlob[i] != '<' || registerDirectivesBlob[i + 1] != '%')
			{
				break;
			}
			for (i += 2; i + 1 < length && (registerDirectivesBlob[i] != '%' || registerDirectivesBlob[i + 1] != '>'); i++)
			{
			}
			if (i + 1 >= length)
			{
				break;
			}
			list.Add(registerDirectivesBlob.Substring(num, i + 2 - num));
			for (i += 2; i < length && char.IsWhiteSpace(registerDirectivesBlob[i]); i++)
			{
			}
		}
		while (i < length);
		foreach (string item in list)
		{
			TagParser tagParser = new TagParser(item, 0);
			RegisterDirectiveSuffix registerDirectiveSuffix = null;
			string tagPrefix = null;
			if (tagParser.IsDirective && tagParser.ParseName() && tagParser.CompareName("register") == 0 && tagParser.ParseAttributes())
			{
				registerDirectiveSuffix = PageParser.GetRegisterDirectiveSuffix(tagParser.Attributes, pageUri, ref tagPrefix);
			}
			if (registerDirectiveSuffix == null || tagPrefix == null)
			{
				throw new WebPartPageUserException("CannotParseRegisterDirective");
			}
			registerDirectiveDataList.Add(new RegisterDirectiveData(tagPrefix, registerDirectiveSuffix));
		}
	}

	private void ProcessFrontPagePart(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (string.IsNullOrEmpty(webPart.ID))
		{
			webPart.ID = Utility.StorageKeyToID(Guid.NewGuid());
		}
		WSSProps.SetIgnoreLayoutLocked(webPart, value: true, SPWebPartManager.AttachedProperties);
		WebPartZone webPartZone = SPWebPartManager.FindZoneByID("ImportedPartZone");
		SPWebPartManager.AddWebPartToControlCollection(webPart);
		if (webPart is WebPart && !string.IsNullOrEmpty(((WebPart)webPart).ZoneID))
		{
			webPartZone.ID = ((WebPart)webPart).ZoneID;
		}
		SPWebPartManager.SetZoneID(webPart, webPartZone.ID, validate: false);
		webPartZone.Visible = false;
	}

	internal static bool AllowDisplayModeForPage(Page page, WebPartDisplayMode displayMode)
	{
		bool result = false;
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
		if (displayMode == WebPartManager.BrowseDisplayMode)
		{
			return true;
		}
		if (sPWebPartManager.BrowserType != BrowserType.Type3 && (!sPWebPartManager.ViewMode || displayMode == SPWebPartManager.NavigationDisplayMode || displayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode))
		{
			if (displayMode == WebPartManager.DesignDisplayMode)
			{
				result = true;
			}
			else if ((page is WebPartPage && sPWebPartManager.Zones != null && sPWebPartManager.Zones.Count > 0) || (!(page is WebPartPage) && sPWebPartManager.toolPane != null))
			{
				if (displayMode == WebPartManager.EditDisplayMode)
				{
					result = true;
				}
				else if (displayMode == WebPartManager.CatalogDisplayMode || displayMode == SPWebPartManager.GallerySearchDisplayMode || displayMode == SPWebPartManager.ImportDisplayMode)
				{
					result = Utility.CheckForCustomToolpane(page) || sPWebPartManager.CustomizationMode || sPWebPartManager.CanAddDeleteWebParts;
				}
				else if (displayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
				{
					result = sPWebPartManager.DownLevelRender;
				}
				else if (displayMode == SPWebPartManager.NavigationDisplayMode)
				{
					result = sPWebPartManager.ValidZonesForSettings && sPWebPartManager.DownLevelRender;
				}
				else if (displayMode == SPWebPartManager.ExtensibleViewDisplayMode || displayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
				{
					result = true;
				}
			}
		}
		return result;
	}

	internal bool IsSelectedWebPart(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		bool flag = false;
		if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
		{
			return part == SelectedAspWebPart;
		}
		return false;
	}

	private void OnErrorOccurred(ErrorEventArgs e)
	{
		if (this.ErrorOccurred != null)
		{
			this.ErrorOccurred(this, e);
		}
	}

	private void OnViewChanging(ViewChangeEventArgs e)
	{
		if (this.ViewChanging != null)
		{
			this.ViewChanging(this, e);
		}
	}

	private void OnViewChanged(ViewChangeEventArgs e)
	{
		if (this.ViewChanged != null)
		{
			this.ViewChanged(this, e);
		}
	}

	internal static WebPartZone GetSelectedZone(DropDownList zoneChooser, SPWebPartManager spWebPartManager)
	{
		WebPartZone result = null;
		if (zoneChooser != null && zoneChooser.SelectedItem != null && spWebPartManager.WebPartZones != null && spWebPartManager.WebPartZones.Count > 0)
		{
			string text = SPHttpUtility.HtmlDecode(zoneChooser.SelectedItem.Value);
			foreach (WebPartZone webPartZone in spWebPartManager.WebPartZones)
			{
				if (webPartZone.ID == text)
				{
					result = webPartZone;
					break;
				}
			}
		}
		return result;
	}

	public void InsertToolPart(int index, ToolPart tp)
	{
		if (index < 0 || tp == null)
		{
			throw new ArgumentException();
		}
		if (!_safeToAddRemoveToolParts || (SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode && SPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode))
		{
			throw new InvalidOperationException();
		}
		if (index < _toolPartList.Count)
		{
			_toolPartList.Insert(index, tp);
		}
		else
		{
			_toolPartList.Add(tp);
		}
		if (base.ChildControlsCreated)
		{
			Controls.Add(tp);
		}
	}

	public void RemoveToolPart(ToolPart tp)
	{
		if (!_safeToAddRemoveToolParts)
		{
			throw new InvalidOperationException();
		}
		_toolPartList.Remove(tp);
		if (base.ChildControlsCreated)
		{
			Controls.Remove(tp);
		}
	}

	public ToolPane()
	{
		_web = SPControl.GetContextWeb(HttpContext.Current);
		ID = "MSOTlPn_EditorZone";
		base.Unload += UnRegisterToolPane;
	}

	internal void SetErrorDisplayModeIfRequired()
	{
		if (SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode && !string.IsNullOrEmpty(ErrorText) && _toolPartList.Count < 1)
		{
			string errorText = ErrorText;
			bool encodeErrorText = _encodeErrorText;
			SPWebPartManager.DisplayMode = SPWebPartManager.ToolPaneErrorDisplayMode;
			CreateChildControlsInternal();
			ErrorText = errorText;
			_encodeErrorText = encodeErrorText;
		}
	}

	internal void CreateChildControlsInternal()
	{
		base.ChildControlsCreated = false;
		EnsureChildControls();
	}

	protected override void CreateChildControls()
	{
		if (InDesignMode())
		{
			return;
		}
		ResetToolPaneControls();
		if (SPWebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode && SPWebPartManager.DisplayMode != WebPartManager.DesignDisplayMode)
		{
			if (SPWebPartManager.DisplayMode != SPWebPartManager.OldDisplayMode || ((SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode) && SPWebPartManager.HasSelectedPartChanged()) || SPWebPartManager.RestorePageDefaults || SPWebPartManager.RestorePartDefaults)
			{
				EnableViewState = false;
			}
			InvalidateEditorParts();
			base.CreateChildControls();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override EditorPartChrome CreateEditorPartChrome()
	{
		return new SPEditorPartChrome(this, SPWebPartManager, Web);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override EditorPartCollection CreateEditorParts()
	{
		CreateToolPaneControls();
		if (SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode && SelectedAspWebPart is ICustomizeToolPane customizeToolPane)
		{
			customizeToolPane.CreateToolPaneControls(this);
		}
		return new EditorPartCollection(_toolPartList);
	}

	private void CreateToolPaneControls()
	{
		if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode && ViewState["oldError"] != null)
		{
			ErrorText = (string)ViewState["oldError"];
			_encodeErrorText = false;
		}
		_viewLocked = true;
		try
		{
			if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode || SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				ParseTemplate();
				CreateCommandUI();
				FillToolPartList();
			}
			_safeToAddRemoveToolParts = true;
		}
		catch (Exception ex)
		{
			if (ex is WebPartPageUserException || ex is SPException)
			{
				ErrorText = ex.Message;
			}
			else
			{
				ErrorText = WebPartPageResource.GetString("GenericErrorText");
			}
		}
		_viewLocked = false;
	}

	internal static ArrayList CreateToolbarButtons(WebPartManager webPartManager, WebPartDisplayMode displayMode, bool downLevel, bool customOnly)
	{
		ArrayList arrayList = new ArrayList();
		if (!customOnly)
		{
			arrayList.Add(new ToolBarButton("MSOTlPn_BrowseMenu", WebPartPageResource.GetString("Browse"), GetShowToolPaneEventInternal(null, WebPartManager.CatalogDisplayMode, PostbackSource.Unknown), displayMode == WebPartManager.CatalogDisplayMode));
			arrayList.Add(new ToolBarButton("MSOTlPn_SearchMenu", WebPartPageResource.GetString("Search"), GetShowToolPaneEventInternal(null, SPWebPartManager.GallerySearchDisplayMode, PostbackSource.Unknown), displayMode == SPWebPartManager.GallerySearchDisplayMode));
			arrayList.Add(new ToolBarButton("MSOTlPn_ImportMenu", WebPartPageResource.GetString("Import"), GetShowToolPaneEventInternal(null, SPWebPartManager.ImportDisplayMode, PostbackSource.Unknown), displayMode == SPWebPartManager.ImportDisplayMode));
		}
		if (!downLevel)
		{
			ArrayList arrayList2 = new ArrayList();
			foreach (Control sPWebPart in ((SPWebPartManager)webPartManager).SPWebParts)
			{
				if (!(sPWebPart is IAddtoGallery))
				{
					continue;
				}
				string galleryOptions = ((IAddtoGallery)sPWebPart).GalleryOptions;
				if (galleryOptions == null || galleryOptions.Length == 0)
				{
					continue;
				}
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(galleryOptions)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Option");
					foreach (XmlNode item in elementsByTagName)
					{
						try
						{
							Guid guid = new Guid(item.Attributes["ID"].Value);
							string text = null;
							string text2 = null;
							if (arrayList2.Contains(guid))
							{
								continue;
							}
							arrayList2.Add(guid);
							XmlNodeList childNodes = item.ChildNodes;
							foreach (XmlNode item2 in childNodes)
							{
								if (item2.NodeType == XmlNodeType.Element)
								{
									switch (item2.Name)
									{
									case "OptionName":
										text = item2.InnerText;
										break;
									case "LinkValue":
										text2 = item2.InnerText;
										break;
									}
								}
							}
							if (text != null && text.Length > 0 && text2 != null && text2.Length > 0)
							{
								arrayList.Add(new ToolBarButton("", text, text2, selected: false));
								arrayList2.Add(guid);
							}
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
		}
		else
		{
			foreach (Control webPart in webPartManager.WebParts)
			{
				if (webPart is IAddtoGallery)
				{
					arrayList.Add(new ToolBarButton("MSOTlPn_OtherMenu", WebPartPageResource.GetString("Other"), GetShowToolPaneEventInternal(null, SPWebPartManager.NavigationDisplayMode, PostbackSource.Unknown), selected: false));
					break;
				}
			}
		}
		return arrayList;
	}

	private void CreateToolBar()
	{
		ArrayList arrayList = CreateToolbarButtons(SPWebPartManager, SPWebPartManager.DisplayMode, DownLevelRender, customOnly: false);
		if (arrayList != null)
		{
			_toolBar = new ToolBar((ToolBarButton[])arrayList.ToArray(typeof(ToolBarButton)));
		}
		Controls.Add(_toolBar);
	}

	private void ParseTemplate()
	{
		try
		{
			string text = ((!(SelectedAspWebPart is ICustomizeToolPane customizeToolPane)) ? null : customizeToolPane.ToolPaneTemplate);
			if (SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode || text == null || text.Length == 0)
			{
				LoadDefaultTemplate();
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (!xmlDocument.HasChildNodes || xmlDocument.ChildNodes.Count != 2)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("BadToolPaneTemplate"));
			}
			XmlNode xmlNode = xmlDocument.ChildNodes[1];
			if (!xmlNode.HasChildNodes)
			{
				return;
			}
			try
			{
				foreach (XmlNode childNode in xmlNode.ChildNodes)
				{
					ToolPaneArea toolPaneArea = ToolPaneArea.None;
					if (childNode.NodeType != XmlNodeType.Element)
					{
						continue;
					}
					switch (childNode.Name)
					{
					case "Caption":
						if (!_areas.Contains(ToolPaneArea.Caption))
						{
							ParseCaptionNode(childNode);
							toolPaneArea = ToolPaneArea.Caption;
						}
						break;
					case "ErrorUI":
						if (!_areas.Contains(ToolPaneArea.Error))
						{
							toolPaneArea = ToolPaneArea.Error;
						}
						break;
					case "NotifyUI":
						if (!_areas.Contains(ToolPaneArea.Notify))
						{
							toolPaneArea = ToolPaneArea.Notify;
							Controls.Add(NotifyUI);
						}
						break;
					case "ToolParts":
						if (!_areas.Contains(ToolPaneArea.ToolParts))
						{
							ParseToolPartsNode(childNode);
							toolPaneArea = ToolPaneArea.ToolParts;
						}
						break;
					case "Commands":
						if (!_areas.Contains(ToolPaneArea.Commands))
						{
							ParseCommandsNode(childNode);
							toolPaneArea = ToolPaneArea.Commands;
						}
						break;
					case "FixedArea":
						ParseFixedAreaNode(childNode);
						toolPaneArea = ToolPaneArea.FixedArea;
						break;
					}
					if (toolPaneArea != ToolPaneArea.None)
					{
						_areas.Add(toolPaneArea);
					}
				}
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("BadToolPaneTemplate"));
			}
		}
		catch (WebPartPageUserException)
		{
			throw;
		}
		catch (Exception)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("BadToolPaneTemplate"));
		}
	}

	private void LoadDefaultTemplate()
	{
		bool flag = InCustomToolPane && SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode;
		if (!flag)
		{
			_areas.Add(ToolPaneArea.Caption);
		}
		_areas.Add(ToolPaneArea.Error);
		_areas.Add(ToolPaneArea.ToolParts);
		if (!flag && SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode)
		{
			_areas.Add(ToolPaneArea.Notify);
		}
		_areas.Add(ToolPaneArea.Commands);
		if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
		{
			_buttonsToCreate = 7;
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
		{
			_buttonsToCreate = 1;
		}
		else
		{
			_buttonsToCreate = 0;
		}
	}

	private void ParseCaptionNode(XmlNode node)
	{
		XmlAttribute xmlAttribute = node.Attributes["title"];
		_captionText = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
		xmlAttribute = node.Attributes["closeButton"];
		_renderCloseButton = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
	}

	private void ParseToolPartsNode(XmlNode node)
	{
		if (!node.HasChildNodes)
		{
			return;
		}
		foreach (XmlNode childNode in node.ChildNodes)
		{
			if (childNode.NodeType == XmlNodeType.Element && !(childNode.Name != "ToolPart"))
			{
				XmlAttribute xmlAttribute = childNode.Attributes["type"];
				Type type = Type.GetType(xmlAttribute.Value);
				CreateToolPartFromType(type);
			}
		}
	}

	private void ParseCommandsNode(XmlNode node)
	{
		XmlAttribute xmlAttribute = node.Attributes["ok"];
		bool flag = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		_buttonsToCreate |= (flag ? 1 : 0);
		xmlAttribute = node.Attributes["apply"];
		flag = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		_buttonsToCreate |= (flag ? 4 : 0);
		xmlAttribute = node.Attributes["cancel"];
		flag = xmlAttribute == null || bool.Parse(xmlAttribute.Value);
		_buttonsToCreate |= (flag ? 2 : 0);
	}

	private void ParseFixedAreaNode(XmlNode node)
	{
		PlaceHolder placeHolder = new PlaceHolder();
		FixedAreas.Add(placeHolder);
		Controls.Add(placeHolder);
		XmlAttribute xmlAttribute = node.Attributes["id"];
		placeHolder.ID = ((xmlAttribute != null) ? xmlAttribute.Value : string.Empty);
	}

	[MethodImpl(MethodImplOptions.NoOptimization)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Init += OnPageInit;
		if (!InDesignMode())
		{
			SPWebPartManager.DisplayModeChanging += OnDisplayModeChanging;
			_inCustomToolPane = Utility.CheckForCustomToolpane(Page);
			if (_inCustomToolPane && SPContext.Current != null)
			{
				SPContext.Current.SetDesignTimeContext(_web, null);
			}
			SPWebPartManager.RegisterToolPane(this);
		}
	}

	private void OnPageInit(object sender, EventArgs e)
	{
		if (Page is WebPartPage || Page.Form == null)
		{
			return;
		}
		DeltaPage deltaPage = Page as DeltaPage;
		Control control = Page.Form;
		if (deltaPage != null && !string.IsNullOrEmpty(deltaPage.MainContentID))
		{
			Control control2 = Page.Form.FindControl(deltaPage.MainContentID);
			if (control2 != null)
			{
				control = control2;
			}
		}
		control.Controls.Add(new PlaceHolderCatalogZone());
	}

	private void ResetToolPaneControls()
	{
		_toolPartList.Clear();
		_buttonList.Clear();
		_areas.Clear();
		_ok = null;
		_cancel = null;
		_apply = null;
		_commandUI = null;
		_notifyUI = null;
		_fixedAreas = null;
		ControlCollection controls = Controls;
		controls.Clear();
		ZoneChooser = null;
		_toolBar = null;
		ErrorText = string.Empty;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		_toolPaneMaximized = Utility.IsToolPaneMaximized(Page);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		EnableViewState = true;
		base.OnPreRender(e);
		if (InDesignMode())
		{
			return;
		}
		if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || InCustomToolPane)
		{
			SPWebPartManager.RegisterBrowserScriptFile();
		}
		RegisterScriptAndFormFields(this, ParentForm);
		if (SPWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode || SPWebPartManager.DisplayMode == WebPartManager.DesignDisplayMode)
		{
			return;
		}
		CreateScript();
		_safeToAddRemoveToolParts = false;
		if (Width == Unit.Empty)
		{
			Width = Unit.Pixel(ToolPaneMaximized ? (225 + Utility.ChangeInToolPaneWidthWhenMaximized) : 225);
			if (!IE50UpRender)
			{
				Width = Unit.Pixel((int)(Width.Value + 25.0));
			}
		}
		else
		{
			_widthOrHeightSpecified = true;
		}
		if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
		{
			CreateToolBar();
		}
		if (SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode && !DownLevelRender)
		{
			ZoneChooser.Enabled = false;
		}
		else if ((SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode) && !DownLevelRender)
		{
			ZoneChooser.Enabled = false;
		}
		Guid guid = Guid.Empty;
		if (SelectedAspWebPart != null)
		{
			guid = WSSProps.GetStorageKey(SelectedAspWebPart, SPWebPartManager.AttachedProperties);
		}
		SPPageContentManager.RegisterHiddenField(Page, "MSOSPWebPartManager_OldSelectedStorageKeyName", SPHttpUtility.NoEncode(guid.ToString("B", CultureInfo.InvariantCulture)));
		if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
		{
			ViewState["oldError"] = (_encodeErrorText ? SPHttpUtility.HtmlEncode(ErrorText) : ErrorText);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (InDesignMode() || SPWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode || SPWebPartManager.DisplayMode == WebPartManager.DesignDisplayMode || _areas.Count == 0 || (!SPUtilityInternal.IsUserAuthenticated && SPWebPartManager.DisplayMode != SPWebPartManager.DownLevelWebPartMenuDisplayMode && SPWebPartManager.DisplayMode != SPWebPartManager.NavigationDisplayMode && SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode))
		{
			return;
		}
		if (InCustomToolPane)
		{
			RenderXMLIsland(output);
		}
		output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneOuter", fEncode: false);
		if (!InCustomToolPane)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString(CultureInfo.CurrentUICulture));
		}
		string value = ToolPaneHeight;
		if (Height != Unit.Empty)
		{
			_widthOrHeightSpecified = true;
			value = Height.ToString(CultureInfo.CurrentUICulture);
		}
		output.AddStyleAttribute(HtmlTextWriterStyle.Height, value);
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_Tbl", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		CreateCaption();
		IEnumerator enumerator = FixedAreas.GetEnumerator();
		foreach (ToolPaneArea area in _areas)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			switch (area)
			{
			case ToolPaneArea.Caption:
				RenderCaption(output);
				break;
			case ToolPaneArea.Error:
				RenderErrorUI(output);
				break;
			case ToolPaneArea.ToolParts:
				RenderParts(output);
				break;
			case ToolPaneArea.Commands:
				RenderCommandUI(output);
				break;
			case ToolPaneArea.Notify:
				RenderNotifyUI(output);
				break;
			case ToolPaneArea.FixedArea:
				if (enumerator.MoveNext())
				{
					RenderFixedArea(output, (PlaceHolder)enumerator.Current);
				}
				break;
			}
			output.RenderEndTag();
		}
		output.RenderEndTag();
	}

	private void RenderCaption(HtmlTextWriter output)
	{
		string valueToEncode = WebPartPageResource.GetString("Close");
		output.AddAttribute(HtmlTextWriterAttribute.Valign, "top", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolPaneCaption", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		if (!InCustomToolPane || (SPWebPartManager.DisplayMode != WebPartManager.CatalogDisplayMode && SPWebPartManager.DisplayMode != SPWebPartManager.GallerySearchDisplayMode && SPWebPartManager.DisplayMode != SPWebPartManager.ImportDisplayMode))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneTitle", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.RenderBeginTag(HtmlTextWriterTag.Nobr);
			if (Utility.GetBrowserTier(Context) == 1 && !InCustomToolPane && !_widthOrHeightSpecified)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, "MSOTlPn_onToolPaneMaxClick();window.event.returnValue = false;", fEncode: false);
				output.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event)", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.A);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_minMaxIcon", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", fEncode: false);
				output.AddAttribute("onmouseout", "javascript:this.className = 'ms-HoverCellInActive'", fEndode: false);
				output.AddAttribute("onmouseover", "javascript:this.className = 'ms-HoverCellActiveDark'", fEndode: false);
				if (!ToolPaneMaximized)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(Web.Language) ? "images/tpmin.gif" : "images/tpmax.gif")), fEncode: false);
				}
				else
				{
					output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(Web.Language) ? "images/tpmax.gif" : "images/tpmin.gif")), fEncode: false);
				}
				output.AddAttribute(HtmlTextWriterAttribute.Name, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(ToolPaneMaximized ? "NarrowToolPane" : "WiderToolPane")), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Img);
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_TlPnCaptionSpan", fEncode: false);
			if (IE50UpRender && !InCustomToolPane)
			{
				output.AddStyleAttribute(Utility.IsBidiLocale(Web.Language) ? HtmlTextWriterStyle.PaddingRight : HtmlTextWriterStyle.PaddingLeft, "5");
			}
			int num = (InCustomToolPane ? 160 : 200);
			if (ToolPaneMaximized)
			{
				num += Utility.ChangeInToolPaneWidthWhenMaximized;
			}
			output.AddStyleAttribute(HtmlTextWriterStyle.Width, num.ToString(CultureInfo.CurrentUICulture) + "px");
			output.AddStyleAttribute(HtmlTextWriterStyle.TextOverflow, "ellipsis");
			output.AddStyleAttribute(HtmlTextWriterStyle.Overflow, "hidden");
			output.AddAttribute(Utility.ToolpaneWidenAttribute, "true", fEndode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			if (!DownLevelRender)
			{
				output.Write(SPHttpUtility.HtmlEncode(_captionText));
			}
			else
			{
				output.Write(SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(_captionText, 25)));
			}
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			if (_renderCloseButton && !InCustomToolPane)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneClose", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, "javascript:MSOTlPn_onToolPaneCloseClick();return false;", fEncode: false);
				output.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event)", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_Close", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.A);
				output.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", fEncode: false);
				output.AddAttribute("onmouseout", "javascript:this.className = 'ms-HoverCellInActive'", fEndode: false);
				output.AddAttribute("onmouseover", "javascript:this.className = 'ms-HoverCellActiveDark'", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/ptclose.gif")), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Name, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Img);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderEndTag();
			output.RenderEndTag();
		}
		if (_toolBar != null && _toolBar.Buttons != null && _toolBar.Buttons.Length > 0)
		{
			if (!DownLevelRender)
			{
				int selectedButtonIndex = _toolBar.SelectedButtonIndex;
				string valueToEncode2 = ((selectedButtonIndex == -1) ? string.Empty : _toolBar.Buttons[selectedButtonIndex].Caption);
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolStrip", fEncode: false);
				output.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(document.getElementById('MSOTlPn_ToolBarLink'), 13, 40, event)", fEndode: false);
				output.AddAttribute("onmouseout", "this.className='ms-ToolStrip'", fEndode: false);
				output.AddAttribute("onmouseover", "this.className='ms-ToolStripSelected'", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, "OpenWebPartMenu('MSOTlPn_ToolBar', this);", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolBarTable", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.AddStyleAttribute(HtmlTextWriterStyle.Cursor, "pointer");
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "8px");
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode2), fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write(SPHttpUtility.HtmlEncode(valueToEncode2));
				output.RenderEndTag();
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Style, "width:10px;padding-right:2px", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				_toolBar.RenderControl(output);
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
			else
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserToolBar", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				_toolBar.RenderControl(output);
				output.RenderEndTag();
			}
		}
		output.Write("<div class='UserCaptionShadow' width='100%'><img src='/" + SPUtility.GetImageUrlWithRevision(SPUtility.ContextLayoutsFolder + "/images/blank.gif") + " alt='' /></div>");
		output.RenderEndTag();
	}

	private void RenderErrorUI(HtmlTextWriter output)
	{
		if (!string.IsNullOrEmpty(ErrorText))
		{
			if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorDescription")), fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-ToolPaneError ms-ToolPaneBorder", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ErrorTextCell", fEncode: false);
			if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "middle");
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
				output.AddStyleAttribute(HtmlTextWriterStyle.BorderWidth, "0px");
			}
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			if (_encodeErrorText)
			{
				output.Write(SPHttpUtility.HtmlEncode(ErrorText));
			}
			else
			{
				output.Write(SPHttpUtility.NoEncode(ErrorText));
			}
			output.RenderEndTag();
		}
	}

	private void RenderNotifyUI(HtmlTextWriter output)
	{
		if (NotifyUI.Controls.Count >= 1)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-toolpanefooter", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_NotifyTextCell", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			NotifyUI.RenderControl(output);
			output.RenderEndTag();
		}
	}

	private void RenderFixedArea(HtmlTextWriter output, PlaceHolder fixedArea)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		fixedArea.RenderControl(output);
		output.RenderEndTag();
	}

	private void RenderParts(HtmlTextWriter output)
	{
		EditorPartChrome editorPartChrome = base.EditorPartChrome;
		PartChromeType chromeType = PartChromeType.TitleAndBorder;
		if (base.EditorParts.Count == 0)
		{
			return;
		}
		if (base.EditorParts.Count == 1 && SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode)
		{
			chromeType = base.EditorParts[0].ChromeType;
			base.EditorParts[0].ChromeType = PartChromeType.None;
		}
		output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		output.AddStyleAttribute(HtmlTextWriterStyle.Height, ToolPaneHeight);
		output.AddAttribute(HtmlTextWriterAttribute.Valign, "top", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_Parts");
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.Write("<div class='ms-ToolPaneBorder ms-ToolPaneBody' style='height:100%;");
		if (SPWebPartManager.IE50UpRender)
		{
			output.Write("width:100%;");
		}
		if (!InCustomToolPane)
		{
			output.Write("overflow:visible;");
		}
		output.Write("'>");
		SPEditorPartChrome sPEditorPartChrome = editorPartChrome as SPEditorPartChrome;
		SPEditorChromeEditorPartSettings sPEditorChromeEditorPartSettings = null;
		bool flag = true;
		foreach (EditorPart editorPart in base.EditorParts)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				RenderEditorPartSpacing(output);
			}
			if (!editorPart.Display || !editorPart.Visible)
			{
				continue;
			}
			if (editorPart is SPUserCodeWebPartEditorPart sPUserCodeWebPartEditorPart)
			{
				sPEditorChromeEditorPartSettings = sPUserCodeWebPartEditorPart.GetUserCodeCustomPropertyGrid();
				if (sPEditorPartChrome == null)
				{
					continue;
				}
				SPEditorChromeEditorPartSettings[] userCodeEditorPartsSettings = sPUserCodeWebPartEditorPart.GetUserCodeEditorPartsSettings();
				if (userCodeEditorPartsSettings != null)
				{
					SPEditorChromeEditorPartSettings[] array = userCodeEditorPartsSettings;
					foreach (SPEditorChromeEditorPartSettings editorChromSettings in array)
					{
						sPEditorPartChrome.RenderPartContents(output, editorChromSettings);
					}
				}
			}
			else
			{
				editorPartChrome.RenderEditorPart(output, editorPart);
			}
		}
		if (sPEditorChromeEditorPartSettings != null)
		{
			sPEditorPartChrome.RenderPartContents(output, sPEditorChromeEditorPartSettings);
			RenderEditorPartSpacing(output);
		}
		output.Write("</div>");
		output.RenderEndTag();
		if (base.EditorParts.Count == 1 && SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode)
		{
			base.EditorParts[0].ChromeType = chromeType;
		}
	}

	private static void RenderEditorPartSpacing(HtmlTextWriter output)
	{
		output.Write("<div class='ms-ToolPartSpacing'></div>");
	}

	private void RenderCommandUI(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Valign, "bottom", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_CommandUI");
		output.AddAttribute("nowrap", "nowrap", fEndode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		}
		if (!InCustomToolPane)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-toolpanefooter", fEncode: false);
		}
		else if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
		}
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOTlPn_ToolPaneButtons", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		if (_registerClickEvent)
		{
			if (_addButtonPostBack == null)
			{
				_addButtonPostBack = "javascript:this.disabled='true';document.getElementById('" + ZoneChooser.ClientID + "').disabled=false;" + Page.ClientScript.GetPostBackEventReference(_add, "Click", registerForEventValidation: true) + ";";
			}
			_add.Attributes["onclick"] = _addButtonPostBack;
		}
		CommandUI.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private void CreateScript()
	{
		if (InCustomToolPane)
		{
			string text = (string.IsNullOrEmpty(ErrorText) ? "true" : "false");
			if (IE50UpRender)
			{
				ScriptManager.RegisterClientScriptBlock(Page, typeof(ToolPane), "TPPageReadyScript", SPHttpUtility.XhtmlScriptBlock("<script for=\"window\" event=\"onload\" type=\"text/javascript\">", "try { window.external.PageReady(" + text + ") } catch(e) {};", "</script>"), addScriptTags: false);
				SPPageContentManager.RegisterStartupScript(Page, typeof(ToolPane), "TPResize", "window.attachEvent(\"onresize\",MSOTlPn_CustomWindowResize);MSOTlPn_CustomWindowResize();");
			}
			else
			{
				ScriptManager.RegisterClientScriptBlock(Page, typeof(ToolPane), "TPPageReadyScript", SPHttpUtility.XhtmlScriptBlock("<script for=\"window\" event=\"onload\" type=\"text/javascript\">", "try { window.external.PageReady(" + text + ") } catch(e) {};", "</script>"), addScriptTags: false);
				SPPageContentManager.RegisterStartupScript(Page, typeof(ToolPane), "TPResize", "window.addEventListener(\"resize\",MSOTlPn_CustomWindowResize, true);MSOTlPn_CustomWindowResize();");
			}
		}
	}

	internal static string GetSelectedWebPartId(Page page)
	{
		string text = "";
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
		if (sPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode && sPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode && sPWebPartManager.DisplayMode != SPWebPartManager.DownLevelWebPartMenuDisplayMode)
		{
			return null;
		}
		WebPartDisplayMode displayMode = WebPartManager.BrowseDisplayMode;
		bool flag = true;
		try
		{
			flag = (SPWebPartManager.HasValidUrlParamView(page, ref displayMode) || SPWebPartManager.HasValidUrlDisplayModeParam(page, ref displayMode)) && (displayMode == SPWebPartManager.ExtensibleViewDisplayMode || displayMode == WebPartManager.EditDisplayMode);
		}
		catch (Exception ex)
		{
			flag = true;
			ULS.SendTraceTag(960000633u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "{0}", "Unexpected error while trying to retrieve displayMode from URL Parameters. " + ex.Message + ex.StackTrace);
		}
		if (flag)
		{
			string value = SPRequestParameterUtility.GetValue<string>(page.Request, "WPID");
			if (value != null)
			{
				return value;
			}
		}
		return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_SelectedWpId", SPRequestParameterSource.Form) ?? "";
	}

	private static bool ShouldReturnToNavigationPart(Page page)
	{
		bool result = false;
		if (SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_ShowSettings", SPRequestParameterSource.Form) != null)
		{
			try
			{
				result = SPRequestParameterUtility.GetValue<bool>(page.Request, "MSOTlPn_ShowSettings", SPRequestParameterSource.Form);
			}
			catch (Exception ex)
			{
				ULS.ShipAssertTag(943286645u, ULSCat.msoulscat_WSS_WebParts, false, ex.Message);
			}
		}
		return result;
	}

	internal static void RegisterScriptAndFormFields(Control control, HtmlForm parentForm)
	{
		if (parentForm == null)
		{
			string message = WebPartPageResource.GetString("AddToNullPageFormError");
			throw new ArgumentException(message);
		}
		bool flag = false;
		Page page = parentForm.Page;
		if (page == null)
		{
			return;
		}
		ToolPane toolPane = null;
		if (!(WebPartManager.GetCurrentWebPartManager(page) is SPWebPartManager { toolPane: var toolPane2 } sPWebPartManager))
		{
			return;
		}
		bool flag2 = Utility.BrowserIsIE50OrAbove(page.Request.Browser);
		if (sPWebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode && sPWebPartManager.DisplayMode != WebPartManager.DesignDisplayMode)
		{
			if (toolPane2 != null && toolPane2.IsCaptionPresent && sPWebPartManager.DisplayMode != SPWebPartManager.GallerySearchDisplayMode && sPWebPartManager.DisplayMode != SPWebPartManager.ImportDisplayMode)
			{
				if (flag2)
				{
					string script = SPHttpUtility.XhtmlScriptBlock("<script type=\"text/jscript\">", "window.attachEvent('onload',new Function(\"if (document.body.all['MSOTlPn_TlPnCaptionSpan']!= null) document.body.all['MSOTlPn_TlPnCaptionSpan'].focus();\"));", "</script>");
					ScriptManager.RegisterStartupScript(page, typeof(ToolPane), "MSOTlPn_startup_script", script, addScriptTags: false);
				}
				else
				{
					string script2 = SPHttpUtility.XhtmlScriptBlock("<script type=\"text/jscript\">", "window.addEventListener('load',new Function(\"if (document.getElementById('MSOTlPn_TlPnCaptionSpan')!= null) document.getElementById('MSOTlPn_TlPnCaptionSpan').focus();\"), true);", "</script>");
					ScriptManager.RegisterStartupScript(page, typeof(ToolPane), "MSOTlPn_startup_script", script2, addScriptTags: false);
				}
			}
			if (sPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode || ShouldReturnToNavigationPart(page))
			{
				flag = true;
			}
		}
		else
		{
			flag = false;
		}
		string valueToEncode = "";
		if (sPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || sPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || sPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
		{
			if (toolPane2 != null)
			{
				if (toolPane2.SelectedAspWebPart != null)
				{
					valueToEncode = ((toolPane2.SelectedAspWebPart.ID != null) ? toolPane2.SelectedAspWebPart.ID : toolPane2.SelectedAspWebPart.ClientID);
				}
				else if (sPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
				{
					toolPane2.ErrorText = WebPartPageResource.GetString("ToolPaneCustomViewError");
				}
				else
				{
					valueToEncode = GetSelectedWebPartId(page);
				}
			}
			else
			{
				valueToEncode = GetSelectedWebPartId(page);
			}
		}
		SPPageContentManager.RegisterHiddenField(page, PostbackSourceFieldName, "");
		ToolPaneView toolPaneView = conversionTable.GetToolPaneView(sPWebPartManager.DisplayMode);
		SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_SelectedWpId", SPHttpUtility.NoEncode(valueToEncode));
		SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_View", SPHttpUtility.NoEncode((int)toolPaneView));
		SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_ShowSettings", SPHttpUtility.NoEncode(flag.ToString()));
		SPPageContentManager.RegisterHiddenField(page, "MSOGallery_SelectedLibrary", "");
		SPPageContentManager.RegisterHiddenField(page, "MSOGallery_FilterString", "");
		if (toolPane2 != null)
		{
			SPPageContentManager.RegisterHiddenField(page, Utility.ToolPaneMaximizedHiddenField, SPHttpUtility.NoEncode(toolPane2.ToolPaneMaximized.ToString()));
		}
		if (Utility.CheckForCustomToolpane(page))
		{
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_DWP", SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_DWP", SPRequestParameterSource.Form)));
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_LCID", SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_LCID", SPRequestParameterSource.Form)));
			SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_Uri", SPHttpUtility.NoEncode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOTlPn_Uri", SPRequestParameterSource.Form)));
		}
		SPPageContentManager.RegisterHiddenField(page, "MSOTlPn_Button", "none");
		if (sPWebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.UIVersion >= 4)
			{
				CssRegistration.Register(control, "WPEditModev4.css");
			}
			else
			{
				CssRegistration.Register(control, "WPEditmode.css");
			}
		}
	}

	private void FillToolPartList()
	{
		if (SPWebPartManager == null)
		{
			throw new Exception(WebPartPageResource.GetString("AddingToolPartsToAPageWithoutWebPartManagerError"));
		}
		if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
		{
			WebPart webPart = SelectedAspWebPart as WebPart;
			if (SelectedAspWebPart != null)
			{
				if (SPWebPartManager.GetPermissions(SelectedAspWebPart) != Permissions.None || frontPageWebPart != null)
				{
					if (!SPWebPartManager.CanEditWebPartProperties(SelectedAspWebPart) && !InCustomToolPane)
					{
						ErrorText = WebPartPageResource.GetString("ToolPaneCannotEditEmbedded");
					}
					else
					{
						ToolPart[] array = null;
						array = ((webPart == null) ? WebPart.GetBaseToolParts() : webPart.GetToolParts());
						CreateToolPartList(array);
					}
				}
				else if (SelectedAspWebPart.Zone == null)
				{
					ErrorText = WebPartPageResource.GetString("ToolPaneCannotSetStaticPartProperties");
				}
				else if (SelectedAspWebPart.Zone is WebPartZone webPartZone && ((!webPartZone.AllowCustomization && SPWebPartManager.CustomizationMode) || (!webPartZone.AllowPersonalization && SPWebPartManager.PersonalizationMode)))
				{
					ErrorText = WebPartPageResource.GetString("ToolPaneZoneProhibitsSetProperties");
				}
				else
				{
					ErrorText = WebPartPageResource.GetString("ToolPaneCannotSetProperties");
				}
			}
			else
			{
				SetErrorIfSelectedPartNull(SelectedAspWebPart);
			}
		}
		else if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
		{
			if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode)
			{
				SearchToolPart[] array2 = GalleryPart.CreateSearchToolParts(SPWebPartManager, Page, SPWebPartManager.OldDisplayMode != SPWebPartManager.DisplayMode, InCustomToolPane);
				_toolPartList.Add(new GalleryPart(array2));
				if (array2 != null)
				{
					_toolPartList.AddRange(array2);
				}
			}
			if (SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
			{
				_toolPartList.Add(new ImportToolPart(SPWebPartManager.Web));
			}
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode)
		{
			bool addSeparator = false;
			if (SPWebPartManager.ValidZonesAvailableAdd)
			{
				_toolPartList.Add(new NavigationToolPart(SPMenuCollection.MenuName.AddWebPart));
				addSeparator = true;
			}
			if (SPWebPartManager.ValidZonesAvailableEdit)
			{
				_toolPartList.Add(new NavigationToolPart(SPWebPartManager.CustomizationMode ? SPMenuCollection.MenuName.EditPropertiesShared : SPMenuCollection.MenuName.EditPropertiesPersonal, addSeparator));
				addSeparator = true;
			}
			if (SPWebPartManager.ValidSwitchModes)
			{
				_toolPartList.Add(new NavigationToolPart(SPMenuCollection.MenuName.AdministrativeSettings, addSeparator));
				addSeparator = true;
			}
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
		{
			if (SelectedAspWebPart != null)
			{
				RegisterWebPartMenuVariables();
				NavigationToolPart value = new NavigationToolPart(SPMenuCollection.MenuName.WebPart, SelectedAspWebPart);
				_toolPartList.Add(value);
			}
			else
			{
				SetErrorIfSelectedPartNull(SelectedAspWebPart);
			}
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
		{
			if (SelectedAspWebPart is ICustomizeToolPane customizeToolPane && !(customizeToolPane is ToolPart))
			{
				NeedLayoutCanvas = customizeToolPane.ShowZoneIdentification();
			}
		}
		else
		{
			_ = SPWebPartManager.DisplayMode;
			_ = SPWebPartManager.ToolPaneErrorDisplayMode;
		}
		int count = _toolPartList.Count;
		for (int i = 0; i < count; i++)
		{
			try
			{
				Control control = (Control)_toolPartList[i];
				control.ID = control.ID + SPWebPartManager.DisplayMode.Name + i;
				if (SelectedAspWebPart != null)
				{
					control.ID += ((SelectedAspWebPart.ID != null) ? SelectedAspWebPart.ID.ToString() : SelectedAspWebPart.ClientID);
				}
			}
			catch (Exception)
			{
				ErrorText = WebPartPageResource.GetString("FailToCreateErrorIntranet");
			}
		}
	}

	private void RegisterWebPartMenuVariables()
	{
		if (SPWebPartManager != null && SPWebPartManager.DownLevelRender)
		{
			SPPageContentManager.RegisterStartupScript(SPWebPartManager.Page, typeof(ToolPane), "WebPartMenuVariables", string.Concat("var MenuWebPartID=\"", WSSProps.GetStorageKey(SelectedAspWebPart, SPWebPartManager.AttachedProperties), "\"; var MenuWebPart=document.getElementById(\"", SPWebPartManager.GetDomObjectID(SelectedAspWebPart), "\"); "));
		}
	}

	private void UnRegisterToolPane(object sender, EventArgs e)
	{
		if (SPWebPartManager != null)
		{
			SPWebPartManager.toolPane = null;
		}
	}

	private void CreateToolPartList(ToolPart[] toolParts)
	{
		if (toolParts == null)
		{
			return;
		}
		foreach (ToolPart toolPart in toolParts)
		{
			if (toolPart != null)
			{
				_toolPartList.Add(toolPart);
			}
		}
	}

	private void CreateToolPartFromType(Type toolPartType)
	{
		try
		{
			_toolPartList.Add((ToolPart)Activator.CreateInstance(toolPartType, BindingFlags.Default, null, null, CultureInfo.CurrentUICulture));
		}
		catch (Exception)
		{
			ErrorText = WebPartPageResource.GetString("FailToCreateErrorIntranet");
		}
	}

	private void CreateStandardButtons()
	{
		if ((_buttonsToCreate & 1) > 0)
		{
			_ok = CreateToolPaneButton(WebPartPageResource.GetString("OK"), "MSOTlPn_OKBtn", OnSaveButtonClick, "javascript:document.forms[MSOWebPartPageFormName].MSOTlPn_Button.value='save';", string.Empty, WebPartPageResource.GetString("ToolPaneOKAccelerator"), addToCommandUI: true);
		}
		if ((_buttonsToCreate & 2) > 0)
		{
			_cancel = CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_CnclBtn", OnCancelButtonClick, null, WebPartPageResource.GetString("CancelToolTip"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), addToCommandUI: true);
		}
		if ((_buttonsToCreate & 4) > 0)
		{
			_apply = CreateToolPaneButton(WebPartPageResource.GetString("Apply"), "MSOTlPn_AppBtn", OnApplyButtonClick, "javascript:document.forms[MSOWebPartPageFormName].MSOTlPn_Button.value='apply';", WebPartPageResource.GetString("ApplyToolTip"), WebPartPageResource.GetString("ToolPaneApplyAccelerator"), addToCommandUI: true);
		}
		if ((_buttonsToCreate & 8) > 0)
		{
			_cancel = CreateToolPaneButton(WebPartPageResource.GetString("Cancel"), "MSOTlPn_ClsBtn", OnCancelButtonClick, null, WebPartPageResource.GetString("Close"), WebPartPageResource.GetString("ToolPaneCancelAccelerator"), addToCommandUI: true);
		}
	}

	private void CreateCommandUI()
	{
		Controls.Add(CommandUI);
		CreateStandardButtons();
		if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
		{
			if (!InCustomToolPane && !SPWebPartManager.ValidZonesAvailableAdd)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantAddWebParts"));
			}
			if (Utility.GetBrowserTier(Context) == 1)
			{
				string empty = string.Empty;
				empty = ((SPWebPartManager.DisplayMode != SPWebPartManager.ImportDisplayMode) ? WebPartPageResource.GetString("Add") : WebPartPageResource.GetString("Import"));
				_add = CreateToolPaneButton(empty, "MSOTlPn_AddBtn", OnApplyButtonClick, null, WebPartPageResource.GetString("AddToolTip"), WebPartPageResource.GetString("ToolPaneAddAccelerator"), addToCommandUI: false);
				CommandUI.Controls.AddAt(0, new LiteralControl("&#160"));
				CommandUI.Controls.AddAt(0, _add);
				AddButtonID = _add.ClientID;
				CreateZoneDropdown();
				_registerClickEvent = true;
				_add.Enabled = false;
			}
		}
	}

	private void CreateCaption()
	{
		if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
		{
			if (SelectedAspWebPart != null)
			{
				_captionText = WebPart.GetEffectiveTitleUnencoded(SelectedAspWebPart);
				if (_captionText == null)
				{
					_captionText = string.Empty;
				}
			}
			else
			{
				_captionText = WebPartPageResource.GetString("Properties");
			}
		}
		else if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode)
		{
			_captionText = WebPartPageResource.GetString("AddWebParts");
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode)
		{
			if (SPWebPartManager != null && SPWebPartManager.PersonalizationMode)
			{
				_captionText = WebPartPageResource.GetString("ModifyMyPage");
			}
			else
			{
				_captionText = WebPartPageResource.GetString("ModifySharedPage");
			}
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode)
		{
			System.Web.UI.WebControls.WebParts.WebPart selectedAspWebPart = SelectedAspWebPart;
			if (selectedAspWebPart != null && !string.IsNullOrEmpty(selectedAspWebPart.Title))
			{
				_captionText = WebPartPageResource.GetString("OptionsOf", WebPart.GetEffectiveTitleUnencoded(selectedAspWebPart));
			}
			else
			{
				_captionText = WebPartPageResource.GetString("Options");
			}
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
		{
			if (_captionText == null)
			{
				_captionText = SPHttpUtility.HtmlEncode(_captionText);
			}
		}
		else if (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode)
		{
			_captionText = WebPartPageResource.GetString("ErrorWebPartTitle");
		}
		else
		{
			ULS.ShipAssertTag(943286650u, ULSCat.msoulscat_WSS_WebParts, false, "Invalid tool pane view");
		}
		if (_captionText == null)
		{
			_captionText = string.Empty;
		}
	}

	internal Button CreateToolPaneButton(string buttonString, string buttonID, EventHandler eventFunction, string script, string toolTip, string accessKey, bool addToCommandUI)
	{
		if (buttonString == null || buttonID == null || eventFunction == null)
		{
			throw new ArgumentNullException();
		}
		Button button = new Button();
		if (InCustomToolPane)
		{
			button.Style["display"] = "none";
		}
		if (script != null)
		{
			button.Attributes["onclick"] = script;
		}
		int num = int.Parse(WebPartPageResource.GetString("ToolPaneButtonMaxCharsForSize"), CultureInfo.InvariantCulture);
		if (buttonString.Length <= num)
		{
			button.Width = new Unit(WebPartPageResource.GetString("ToolPaneButtonSize"), CultureInfo.CurrentUICulture);
		}
		button.Text = buttonString;
		button.ID = buttonID;
		button.EnableViewState = false;
		button.Click += eventFunction;
		button.ToolTip = toolTip;
		button.CssClass = "UserButton";
		button.AccessKey = accessKey;
		_buttonList.Add(button);
		if (addToCommandUI)
		{
			if (CommandUI.Controls.Count > 0)
			{
				CommandUI.Controls.Add(new LiteralControl("&#160"));
			}
			CommandUI.Controls.Add(button);
		}
		return button;
	}

	internal void OnSaveButtonClick(object sender, EventArgs e)
	{
		bool flag = false;
		ULS.SendTraceTag(943286833u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "{0}", "Usage: Toolpane: Save button clicked for view:" + View);
		flag = ApplyChanges();
		if (((ErrorText == null || ErrorText.Length == 0) && flag && !InCustomToolPane) || (SPWebPartManager.DisplayMode == SPWebPartManager.ToolPaneErrorDisplayMode && SPWebPartManager.OldDisplayMode == SPWebPartManager.DisplayMode && ViewState["oldError"] != null && ErrorText == (string)ViewState["oldError"]))
		{
			CloseToolPane();
		}
	}

	internal void OnCancelButtonClick(object sender, EventArgs e)
	{
		ULS.SendTraceTag(943286834u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "{0}", "Usage: Toolpane: Cancel button clicked for view:" + View);
		if (CancelChanges() && !InCustomToolPane)
		{
			CloseToolPane();
		}
	}

	internal void OnApplyButtonClick(object sender, EventArgs e)
	{
		ULS.SendTraceTag(943286835u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Usage: Toolpane: Apply button clicked for view: {0}", View.ToString());
		ApplyChanges();
	}

	internal void CloseToolPane()
	{
		NeedLayoutCanvas = false;
		foreach (Control toolPart in _toolPartList)
		{
			Controls.Remove(toolPart);
			if (SPWebPartManager != null && SPWebPartManager.SPWebParts != null)
			{
				SPWebPartManager.SPWebParts.AsArrayList.Remove(toolPart);
			}
		}
		if (SPWebPartManager.DisplayMode != SPWebPartManager.NavigationDisplayMode && ShouldReturnToNavigationPart(Page))
		{
			SPWebPartManager.DisplayMode = SPWebPartManager.NavigationDisplayMode;
			SPWebPartManager.IgnoreHiddenFieldDisplayModeValue = true;
			return;
		}
		if (Page is WebPartPage)
		{
			((WebPartPage)Page).CleanToolPanePlaceHolders();
		}
		WebPartDisplayMode browseDisplayMode = WebPartManager.BrowseDisplayMode;
		browseDisplayMode = SPWebPartManager.GetChangedDisplayModeIfDesignViewFieldSet(Page, browseDisplayMode);
		SPWebPartManager.toolPane = null;
		SPWebPartManager.DisplayMode = browseDisplayMode;
		SPWebPartManager.IgnoreHiddenFieldDisplayModeValue = true;
	}

	private bool ApplyChanges()
	{
		bool flag = false;
		if (!InCustomToolPane)
		{
			bool flag2 = false;
			try
			{
				flag2 = SPUtility.ValidateFormDigest();
			}
			catch (Exception ex)
			{
				_ = ((SPException)ex).ErrorCode;
			}
			if (!flag2)
			{
				SPUtility.TransferToErrorPage(WebPartPageResource.GetString("SecurityValidationTimedOut") + "\n\n{0}", SPResource.GetString("RefreshPage"), SPAlternateUrl.GetOriginalUriFromRequest(Page.Request).ToString());
			}
		}
		bool flag3 = SPWebPartManager != null && SPWebPartManager.RestorePartDefaults && SPWebPartManager.PersonalizationMode;
		if (!flag3)
		{
			SPWebPartManager.ClearPendingChanges();
			try
			{
				SPUserCodeWebPartEditorPart sPUserCodeWebPartEditorPart = null;
				for (int num = base.EditorParts.Count - 1; num >= 0; num--)
				{
					EditorPart editorPart = base.EditorParts[num];
					if (editorPart.Display && editorPart.Visible)
					{
						if (editorPart is SPUserCodeWebPartEditorPart)
						{
							if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
							{
								sPUserCodeWebPartEditorPart = editorPart as SPUserCodeWebPartEditorPart;
							}
						}
						else if (editorPart is ToolPart)
						{
							((ToolPart)editorPart).ApplyChanges();
						}
						else if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && !editorPart.ApplyChanges())
						{
							ErrorText = GetErrorText(null);
							flag = true;
						}
					}
				}
				if (sPUserCodeWebPartEditorPart != null && !sPUserCodeWebPartEditorPart.ApplyChanges())
				{
					ErrorText = GetErrorText(null);
					flag = true;
				}
			}
			catch (Exception ex2)
			{
				if (ex2 is SecurityException || ex2 is PolicyException)
				{
					throw;
				}
				if (SPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode || SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
				{
					ErrorText = GetErrorText(ex2, SPWebPartManager.DisplayMode);
				}
				flag = true;
			}
		}
		else
		{
			ULS.SendTraceTag(943286836u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Usage: Customization and Personalization - Restore defaults");
		}
		if (flag)
		{
			if (SPWebPartManager.DisplayMode != SPWebPartManager.ExtensibleViewDisplayMode && SPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode)
			{
				ErrorText = WebPartPageResource.GetString("GenericToolpaneError");
			}
			return false;
		}
		if (SelectedAspWebPart != null && SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && !flag3)
		{
			foreach (EditorPart editorPart2 in base.EditorParts)
			{
				try
				{
					editorPart2.SyncChanges();
				}
				catch
				{
				}
			}
			if (!InCustomToolPane)
			{
				try
				{
					SPLayoutProperties layoutProperties = new SPLayoutProperties(SPWebPartManager, SelectedAspWebPart);
					SPWebPartManager.WPSavePropertiesInternal(layoutProperties);
					SPWebPartManager.SavePendingChanges();
				}
				catch (Exception e)
				{
					ErrorText = GetErrorText(e);
					return false;
				}
			}
		}
		else if (SelectedAspWebPart == null && SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && !flag3)
		{
			SPWebPartManager.DisplayMode = SPWebPartManager.ToolPaneErrorDisplayMode;
			SetErrorTextNoEncode(WebPartPageResource.GetString("ToolPaneMustSelectWebPart", SPHttpUtility.HtmlUrlAttributeEncode(SPAlternateUrl.ContextUri.OriginalString)));
			return false;
		}
		return true;
	}

	internal static string GetErrorText(Exception e)
	{
		return GetErrorText(e, SPWebPartManager.ExtensibleViewDisplayMode);
	}

	internal static string GetErrorText(Exception e, WebPartDisplayMode displayMode)
	{
		string text = null;
		text = ((displayMode != WebPartManager.EditDisplayMode) ? WebPartPageResource.GetString("GenericErrorText") : WebPartPageResource.GetString("GenericToolpaneError"));
		return WebPartPageResource.GetString("SaveChangesError", (e is WebPartPageUserException) ? e.Message : text);
	}

	private bool CancelChanges()
	{
		bool flag = false;
		for (int num = _toolPartList.Count - 1; num >= 0; num--)
		{
			try
			{
				if (_toolPartList[num] is ToolPart toolPart)
				{
					toolPart.CancelChanges();
				}
			}
			catch (Exception)
			{
				flag = true;
			}
		}
		if (flag)
		{
			ErrorText = WebPartPageResource.GetString("GenericToolpaneError");
			return false;
		}
		return true;
	}

	internal static string GetShowToolPaneEventInternal(Control part, WebPartDisplayMode displayMode, PostbackSource source)
	{
		string script;
		if (part == null)
		{
			script = "MSOTlPn_ShowToolPane2('" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayMode.Name) + "');";
		}
		else
		{
			string text = part.ID;
			if (text == null || text.Length == 0)
			{
				text = part.ClientID;
			}
			script = "MSOTlPn_ShowToolPane2('" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayMode.Name) + "','" + text + "');";
		}
		return "javascript:" + Utility.BuildSODEnsureScriptFuncCommand("browserScript", "MSOTlPn_ShowToolPane2", script);
	}

	public static string GetShowExtensibleToolPaneEvent(string uniqueID)
	{
		return "MSOTlPn_ShowToolPane2('" + SPWebPartManager.ExtensibleViewDisplayMode.Name + "'," + uniqueID + ");";
	}

	[Obsolete("This function is deprecated. Use GetShowToolPaneEvent(WebPart webPart, WebPartDisplayMode displayMode) instead.", false)]
	public static string GetShowToolPaneEvent(WebPart webPart, ToolPaneView view)
	{
		return GetShowToolPaneEvent(webPart, conversionTable.GetDisplayMode(view));
	}

	public static string GetShowToolPaneEvent(WebPart webPart, WebPartDisplayMode displayMode)
	{
		return GetShowToolPaneEventInternal(webPart, displayMode, PostbackSource.Unknown);
	}

	internal void CreateZoneDropdown()
	{
		ZoneChooser = CreateZoneDropdown(SPWebPartManager);
		ZoneChooser.ID = "MSOTlPn_ZoneDD";
		ZoneChooser.Enabled = false;
		PlaceHolder placeHolder = new PlaceHolder();
		placeHolder.Controls.Add(ZoneChooser);
		CommandUI.Controls.AddAt(0, new LiteralControl("&#160;&#160"));
		CommandUI.Controls.AddAt(0, placeHolder);
		LabelTagControl child = new LabelTagControl(ZoneChooser, WebPartPageResource.GetString("AddTo"));
		CommandUI.Controls.AddAt(0, child);
		ZoneChooserID = ZoneChooser.ClientID;
	}

	[Obsolete("This function is deprecated. Use CreateZoneDropdown(SPWebPartManager webPartManager) instead.", false)]
	public static DropDownList CreateZoneDropdown(WebPartPage webPartPage)
	{
		SPWebPartManager webPartManager = WebPartManager.GetCurrentWebPartManager(webPartPage) as SPWebPartManager;
		return CreateZoneDropdown(webPartManager);
	}

	public static DropDownList CreateZoneDropdown(SPWebPartManager webPartManager)
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.CssClass = "UserSelect";
		if (webPartManager == null || webPartManager.Zones == null || webPartManager.Zones.Count < 1)
		{
			return dropDownList;
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPartZone zone in webPartManager.Zones)
		{
			if (!(zone is WebPartZone))
			{
				continue;
			}
			WebPartZone webPartZone2 = zone as WebPartZone;
			bool flag = zone.AllowLayoutChange && ((webPartZone2.AllowCustomization && webPartManager.CustomizationMode) || (webPartZone2.AllowPersonalization && webPartManager.PersonalizationMode));
			if (!string.IsNullOrEmpty(zone.ID) && flag)
			{
				ListItem listItem = new ListItem();
				listItem.Value = SPHttpUtility.HtmlEncode(zone.ID);
				if (string.IsNullOrEmpty(zone.DisplayTitle))
				{
					listItem.Text = zone.ID;
				}
				else
				{
					string text = Utility.FakeHTMLEllipsis(zone.DisplayTitle, 20);
					listItem.Text = text;
				}
				dropDownList.Items.Add(listItem);
			}
		}
		return dropDownList;
	}

	internal bool CheckForLayoutCanvasView()
	{
		EnsureChildControls();
		if (SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode || SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.NavigationDisplayMode)
		{
			return true;
		}
		return false;
	}

	private void RenderXMLIsland(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOWebPart", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Xml);
		output.RenderBeginTag("RESULT");
		if (frontPageWebPart != null || ((SPWebPartManager.DisplayMode == WebPartManager.CatalogDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.GallerySearchDisplayMode || SPWebPartManager.DisplayMode == SPWebPartManager.ImportDisplayMode) && FrontPageGalleryPart != null))
		{
			output.RenderBeginTag("WEBPART");
			output.RenderBeginTag("DWP");
			MarkupProperties markupProperties = new MarkupProperties();
			try
			{
				if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode && string.IsNullOrEmpty(ErrorText))
				{
					markupProperties = GetMarkupPropertiesFromPart(frontPageUri, frontPageWebPart, frontPageMarkupStorageKey, frontPageZoneId, frontPageWebPartImporter, frontPageRegisterDirectiveList, prependRegisterDirectivesToMarkup: true, SPWebPartManager, SPWebPartManager.Web);
					_errorText = markupProperties.Error;
					output.Write(SPHttpUtility.HtmlEncode(markupProperties.Properties));
				}
				else if (SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode && string.IsNullOrEmpty(ErrorText))
				{
					Guid storageKey = Guid.NewGuid();
					if (string.IsNullOrEmpty(FrontPageGalleryPart.ID))
					{
						FrontPageGalleryPart.ID = Utility.StorageKeyToID(storageKey);
					}
					if (SPWebPartManager.GetEffectiveWebPartType(FrontPageGalleryPart.GetType(), SerializationTarget.Designer) == EffectiveWebPartType.AspNet)
					{
						string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MSOTlPn_Uri", SPRequestParameterSource.Form);
						if (value != null && value.Length > 0)
						{
							frontPageUri = new Uri(value);
						}
						markupProperties = GetMarkupPropertiesFromPart(frontPageUri, FrontPageGalleryPart, storageKey.ToString("B"), null, null, null, prependRegisterDirectivesToMarkup: true, SPWebPartManager, SPWebPartManager.Web);
						_errorText = markupProperties.Error;
						output.Write(SPHttpUtility.HtmlEncode(markupProperties.Properties));
					}
					else
					{
						string text = ((WebPart)FrontPageGalleryPart).WriteXml();
						Type type = FrontPageGalleryPart.GetType();
						string value2 = string.Format("<{0}>{1}</{2}><{3}>{4}</{5}>", "Assembly", type.Assembly.FullName, "Assembly", "TypeName", type.FullName, "TypeName");
						output.Write(SPHttpUtility.HtmlEncode(text.Insert(text.IndexOf("</WebPart>"), value2)));
					}
				}
			}
			catch (Exception ex)
			{
				_errorText = ex.Message;
			}
			output.RenderEndTag();
			output.RenderBeginTag("DESIGNTIMEHTML");
			output.Write("<![CDATA[");
			try
			{
				string valueToEncode = null;
				if (SPWebPartManager.DisplayMode == WebPartManager.EditDisplayMode)
				{
					valueToEncode = markupProperties.Preview;
				}
				else if (SPWebPartManager.DisplayMode != SPWebPartManager.ToolPaneErrorDisplayMode)
				{
					valueToEncode = ((SPWebPartManager.GetEffectiveWebPartType(FrontPageGalleryPart.GetType(), SerializationTarget.Designer) != EffectiveWebPartType.AspNet) ? ((WebPart)FrontPageGalleryPart).GetFullDesignTimeHtml() : markupProperties.Preview);
				}
				output.Write(SPHttpUtility.HtmlEncode(valueToEncode));
			}
			catch (Exception ex2)
			{
				_errorText = ex2.Message;
			}
			output.Write("]]>");
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderBeginTag("ERROR");
		output.Write(SPHttpUtility.HtmlEncode(ErrorText));
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}

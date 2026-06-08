using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Visio.Server.WebControls;

public sealed class VwaControl : Panel, IVwaControl, IScriptControl, INamingContainer
{
	internal const string ScriptWebResourceName = "Microsoft.Office.Visio.Server.WebControls.VisioWebAccess.js";

	internal const string DebugScriptWebResourceName = "Microsoft.Office.Visio.Server.WebControls.VisioWebAccess.debug.js";

	internal const string StylesheetWebResourceName = "Microsoft.Office.Visio.Server.WebControls.VisioWebAccess.css";

	internal const string AllImages = "Microsoft.Office.Visio.Server.WebControls.Images.AllImages.png";

	private const string VwaScriptStringsResourceName = "Microsoft.Office.Visio.Server.VwaScriptStrings.js";

	private const string ScriptControlType = "VisioWebAccess.WebPart";

	private const int DefaultBackgroundColor = 13422805;

	private static readonly Guid JavaScriptKillSwitchKillSwitch = new Guid("f73c5025-e4e6-4d59-ac43-69da14d7b419");

	private string diagramPath = string.Empty;

	private string fileGuid = string.Empty;

	private string listPath = string.Empty;

	private Uri safeDiagramPath;

	private int autoRefreshInterval;

	private bool fitViewToShapes;

	private int defaultPageShown = 1;

	private ChromeType chromeType;

	private bool chromeOnly;

	private bool showRefresh = true;

	private bool showOpenInVisio = true;

	private bool showPageNavigation = true;

	private bool showZoomControl = true;

	private bool showShapeInfoButton = true;

	private bool showBackground = true;

	private bool alwaysRaster;

	private bool showInfoOnly;

	private bool disableZoom;

	private bool disablePan;

	private bool disableHyperlink;

	private bool disableSelection;

	private bool overrideViewSettings = true;

	private int requestedPageIndex;

	private string requestedPageName;

	private string[] shapesToHighlight;

	private string highlightColor = "#FF0000";

	private List<string> filteredIdsForHighlight;

	private string shapeToPan;

	private int zoom = int.MinValue;

	private Point pan;

	private string shapeToSelect;

	private string selectedShapeDataFieldId;

	private string[] shapeDataNames;

	private string diagramStateFieldId;

	private string shapeInfoPaneState;

	private string hyperlinkPanePosition;

	private string viewSettings;

	private ScriptManager scriptManager;

	private SQM.DpTimer requestStartTime;

	private PerfmonDuration requestProcessingDuration;

	private Toolbar toolbar;

	private HtmlGenericControl contentPane;

	private ReportPane reportPane;

	private MessageBox messageBox;

	private ProgressControl progressControl;

	private NotificationBar notificationBar;

	private RenderingArea renderingArea;

	private ShapeInfoPane shapeInfoPane;

	private HighContrastSettings highContrastSettings;

	public string DiagramPath
	{
		get
		{
			return diagramPath;
		}
		set
		{
			diagramPath = value;
		}
	}

	public string FileGuid
	{
		get
		{
			return fileGuid;
		}
		set
		{
			fileGuid = value;
		}
	}

	public string ListPath
	{
		get
		{
			return listPath;
		}
		set
		{
			listPath = value;
		}
	}

	public int AutoRefreshInterval
	{
		get
		{
			return autoRefreshInterval;
		}
		set
		{
			autoRefreshInterval = value;
		}
	}

	public bool FitViewToShapes
	{
		get
		{
			return fitViewToShapes;
		}
		set
		{
			fitViewToShapes = value;
		}
	}

	public int DefaultPageShown
	{
		get
		{
			return defaultPageShown;
		}
		set
		{
			defaultPageShown = value;
		}
	}

	public ChromeType ChromeType
	{
		get
		{
			return chromeType;
		}
		set
		{
			chromeType = value;
		}
	}

	public bool ChromeOnly
	{
		get
		{
			return chromeOnly;
		}
		set
		{
			chromeOnly = value;
		}
	}

	public bool ShowRefresh
	{
		get
		{
			return showRefresh;
		}
		set
		{
			showRefresh = value;
		}
	}

	public bool ShowOpenInVisio
	{
		get
		{
			return showOpenInVisio;
		}
		set
		{
			showOpenInVisio = value;
		}
	}

	public bool ShowPageNavigation
	{
		get
		{
			return showPageNavigation;
		}
		set
		{
			showPageNavigation = value;
		}
	}

	public bool ShowZoomControl
	{
		get
		{
			return showZoomControl;
		}
		set
		{
			showZoomControl = value;
		}
	}

	public bool ShowShapeInfoButton
	{
		get
		{
			return showShapeInfoButton;
		}
		set
		{
			showShapeInfoButton = value;
		}
	}

	public bool ShowToolBar
	{
		get
		{
			if (!ShowRefresh && !ShowOpenInVisio && !ShowPageNavigation && !ShowZoomControl)
			{
				return ShowShapeInfoButton;
			}
			return true;
		}
	}

	public bool ShowBackground
	{
		get
		{
			return showBackground;
		}
		set
		{
			showBackground = value;
		}
	}

	public bool AlwaysRaster
	{
		get
		{
			return alwaysRaster;
		}
		set
		{
			alwaysRaster = value;
		}
	}

	public bool ShowInfoOnly
	{
		get
		{
			return showInfoOnly;
		}
		set
		{
			showInfoOnly = value;
		}
	}

	public bool DisableZoom
	{
		get
		{
			return disableZoom;
		}
		set
		{
			disableZoom = value;
		}
	}

	public bool DisablePan
	{
		get
		{
			return disablePan;
		}
		set
		{
			disablePan = value;
		}
	}

	public bool DisableHyperlink
	{
		get
		{
			return disableHyperlink;
		}
		set
		{
			disableHyperlink = value;
		}
	}

	public bool DisableSelection
	{
		get
		{
			return disableSelection;
		}
		set
		{
			disableSelection = value;
		}
	}

	public bool OverrideViewSettings
	{
		get
		{
			return overrideViewSettings;
		}
		set
		{
			overrideViewSettings = value;
		}
	}

	public int RequestedPageIndex
	{
		get
		{
			return requestedPageIndex;
		}
		set
		{
			requestedPageIndex = value;
		}
	}

	public string RequestedPageName
	{
		get
		{
			return requestedPageName;
		}
		set
		{
			requestedPageName = value;
		}
	}

	public string[] ShapesToHighlight
	{
		get
		{
			return shapesToHighlight;
		}
		set
		{
			shapesToHighlight = value;
		}
	}

	public string HighlightColor
	{
		get
		{
			return highlightColor;
		}
		set
		{
			highlightColor = value;
		}
	}

	public List<string> FilteredIdsForHighlight
	{
		get
		{
			return filteredIdsForHighlight;
		}
		set
		{
			filteredIdsForHighlight = value;
		}
	}

	public string ShapeToPan
	{
		get
		{
			return shapeToPan;
		}
		set
		{
			shapeToPan = value;
		}
	}

	public int Zoom
	{
		get
		{
			return zoom;
		}
		set
		{
			zoom = value;
		}
	}

	public Point Pan
	{
		get
		{
			return pan;
		}
		set
		{
			pan = value;
		}
	}

	public string ShapeToSelect
	{
		get
		{
			return shapeToSelect;
		}
		set
		{
			shapeToSelect = value;
		}
	}

	public string SelectedShapeDataFieldId
	{
		get
		{
			return selectedShapeDataFieldId;
		}
		set
		{
			selectedShapeDataFieldId = value;
		}
	}

	public string[] ShapeDataNames
	{
		get
		{
			return shapeDataNames;
		}
		set
		{
			shapeDataNames = value;
		}
	}

	public string DiagramStateFieldId
	{
		get
		{
			return diagramStateFieldId;
		}
		set
		{
			diagramStateFieldId = value;
		}
	}

	public string ShapeInfoPaneState
	{
		get
		{
			return shapeInfoPaneState;
		}
		set
		{
			shapeInfoPaneState = value;
		}
	}

	public HighContrastSettings HighContrastSettings
	{
		get
		{
			return highContrastSettings;
		}
		set
		{
			highContrastSettings = value;
		}
	}

	public string HyperlinkPanePosition
	{
		get
		{
			return hyperlinkPanePosition;
		}
		set
		{
			hyperlinkPanePosition = value;
		}
	}

	public string ViewSettings
	{
		get
		{
			return viewSettings;
		}
		set
		{
			viewSettings = value;
		}
	}

	public bool DoesUserHaveLicense
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public bool ServiceEnabled
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public VwaControl()
	{
		ID = Guid.NewGuid().ToString("N");
		CssClass = "VisioWebAccess";
		EnableViewState = false;
	}

	IEnumerable<ScriptReference> IScriptControl.GetScriptReferences()
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.Office.Visio.Server.Intl";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		ScriptReference scriptReference = new ScriptReference("Microsoft.Office.Visio.Server.WebControls.VisioWebAccess.js", name.FullName);
		ScriptReference scriptReference2 = new ScriptReference("Microsoft.Office.Visio.Server.VwaScriptStrings.js", assemblyName.FullName);
		return new ScriptReference[2] { scriptReference, scriptReference2 };
	}

	IEnumerable<ScriptDescriptor> IScriptControl.GetScriptDescriptors()
	{
		EnsureID();
		ScriptControlDescriptor scriptControlDescriptor = new ScriptControlDescriptor("VisioWebAccess.WebPart", ClientID);
		scriptControlDescriptor.AddProperty("chromeOnly", ChromeOnly);
		scriptControlDescriptor.AddProperty("diagramRequestUrl", VwaUtility.CreateVisioHttpHandlerBaseUrl());
		scriptControlDescriptor.AddProperty("diagramPath", (safeDiagramPath != null) ? safeDiagramPath.AbsoluteUri : string.Empty);
		scriptControlDescriptor.AddProperty("userID", VwaUtility.CurrentUserID);
		scriptControlDescriptor.AddProperty("listPath", listPath);
		scriptControlDescriptor.AddProperty("autoRefreshInterval", AutoRefreshInterval);
		scriptControlDescriptor.AddProperty("fitViewToShapes", FitViewToShapes);
		scriptControlDescriptor.AddProperty("showToolbar", ShowToolBar);
		scriptControlDescriptor.AddProperty("showRefresh", ShowRefresh);
		scriptControlDescriptor.AddProperty("showOpenInVisio", ShowOpenInVisio);
		scriptControlDescriptor.AddProperty("showPageNavigation", ShowPageNavigation);
		scriptControlDescriptor.AddProperty("showShapeInfoButton", ShowShapeInfoButton);
		scriptControlDescriptor.AddProperty("showZoomControl", ShowZoomControl);
		scriptControlDescriptor.AddProperty("alwaysRaster", AlwaysRaster);
		scriptControlDescriptor.AddProperty("showInfoOnly", ShowInfoOnly);
		scriptControlDescriptor.AddProperty("disableZoom", DisableZoom);
		scriptControlDescriptor.AddProperty("disablePan", DisablePan);
		scriptControlDescriptor.AddProperty("disableHyperlink", DisableHyperlink);
		scriptControlDescriptor.AddProperty("disableSelection", DisableSelection);
		scriptControlDescriptor.AddProperty("direction", (Direction == ContentDirection.RightToLeft) ? "rtl" : "ltr");
		scriptControlDescriptor.AddProperty("requestedPageIndex", RequestedPageIndex);
		scriptControlDescriptor.AddProperty("defaultPageShown", DefaultPageShown);
		scriptControlDescriptor.AddProperty("requestedPageName", RequestedPageName);
		scriptControlDescriptor.AddProperty("shapesToHighlight", ShapesToHighlight);
		scriptControlDescriptor.AddProperty("highlightColor", HighlightColor);
		scriptControlDescriptor.AddProperty("filteredIdsForHighlight", FilteredIdsForHighlight);
		scriptControlDescriptor.AddProperty("shapeToPan", ShapeToPan);
		if (Zoom != int.MinValue)
		{
			scriptControlDescriptor.AddProperty("zoom", Zoom);
		}
		scriptControlDescriptor.AddProperty("pan", Pan);
		scriptControlDescriptor.AddProperty("shapeToSelect", ShapeToSelect);
		scriptControlDescriptor.AddProperty("selectedShapeDataFieldId", SelectedShapeDataFieldId);
		scriptControlDescriptor.AddProperty("shapeDataNames", ShapeDataNames);
		scriptControlDescriptor.AddProperty("diagramStateFieldId", DiagramStateFieldId);
		scriptControlDescriptor.AddProperty("shapeInfoPaneState", ShapeInfoPaneState);
		scriptControlDescriptor.AddProperty("cultureName", CultureInfo.CurrentUICulture.Name);
		return new ScriptDescriptor[1] { scriptControlDescriptor };
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		toolbar = new Toolbar();
		Controls.Add(toolbar);
		toolbar.ID = "Toolbar";
		contentPane = new HtmlGenericControl("div");
		Controls.Add(contentPane);
		contentPane.ID = "ContentPane";
		contentPane.Attributes.Add("class", "VwaContentPane");
		notificationBar = new NotificationBar();
		contentPane.Controls.Add(notificationBar);
		notificationBar.ID = "NotificationBar";
		messageBox = new MessageBox();
		Controls.Add(messageBox);
		messageBox.ID = "MessageBox";
		reportPane = new ReportPane();
		Controls.Add(reportPane);
		reportPane.ID = "ReportPane";
		progressControl = new ProgressControl();
		Controls.Add(progressControl);
		progressControl.ID = "ProgressControl";
		renderingArea = new RenderingArea();
		contentPane.Controls.Add(renderingArea);
		renderingArea.ID = "RenderingArea";
		shapeInfoPane = new ShapeInfoPane();
		contentPane.Controls.Add(shapeInfoPane);
		shapeInfoPane.ID = "ShapeInfoPane";
	}

	protected override void OnPreRender(EventArgs e)
	{
		requestStartTime = default(SQM.DpTimer);
		SQM.StartTimer(ref requestStartTime);
		requestProcessingDuration = new PerfmonDuration();
		requestProcessingDuration.Start(PCID.VsrvVWARequestProcessingTime, PCID.VsrvVWARequestProcessingTimeBase);
		base.OnPreRender(e);
		if (!base.DesignMode)
		{
			PrepareForRendering();
			ConfigureChildControls();
			scriptManager = ScriptManager.GetCurrent(Page);
			if (scriptManager == null)
			{
				throw new HttpException(StringResourceManager.GetString("ErrorScriptManagerMustExist"));
			}
			scriptManager.RegisterScriptControl(this);
			string webResourceUrl = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls.VisioWebAccess.css");
			string text = string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" text=\"text/css\" href=\"{0}\" />", new object[1] { webResourceUrl });
			Page.Header.Controls.Add(new LiteralControl(text));
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		SQM.SqmAddTimeToAvg(SQMDP.DATAID_VISIOSERVER_ELAPSEDTTFB, ref requestStartTime);
		requestProcessingDuration.End();
		PerfmonDuration perfmonDuration = new PerfmonDuration();
		perfmonDuration.Start(PCID.VsrvVWAStaticContentInitialSendTime, PCID.VsrvVWAStaticContentInitialSendTimeBase);
		if (!base.DesignMode)
		{
			scriptManager.RegisterScriptDescriptors(this);
		}
		base.Render(output);
		GenerateKillSwitchScriptBlock(output);
		perfmonDuration.End();
	}

	private void PrepareForRendering()
	{
		Exception ex = null;
		try
		{
			ProcessDiagramPath();
			string text = ((safeDiagramPath != null) ? safeDiagramPath.AbsoluteUri : string.Empty);
			if (ChromeType == ChromeType.WebPart)
			{
				ULS.SendTraceTag(38102558u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "[Telemetry] VWA FrontEnd Request in v15 mode. FileId = {0}", text);
			}
			else
			{
				ULS.SendTraceTag(38102559u, ULSCat.msoulscat_VSRV_VisioWebAccess, ULSTraceLevel.Medium, "[Telemetry] VWA FrontEnd Request in v15 mode. FileId = {0}", text);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		if (ex != null)
		{
			safeDiagramPath = null;
			ShowInfoOnly = false;
			messageBox.Icon = MessageBoxIcon.Error;
			messageBox.Message = ex.Message;
		}
	}

	private void ProcessDiagramPath()
	{
		safeDiagramPath = null;
		ShowInfoOnly = false;
		reportPane.Direction = Direction;
		if (SPContext.Current != null && SPContext.Current.Site.Features[new Guid("9FEC40EA-A949-407d-BE09-6CBA26470A0C")] == null)
		{
			messageBox.Icon = MessageBoxIcon.Error;
			messageBox.Message = StringResourceManager.GetString("Feature_VisioWebAccess_DisabledErrorMessage");
			return;
		}
		if (string.IsNullOrEmpty(DiagramPath))
		{
			if (Parent is VisioWebAccess visioWebAccess)
			{
				ShowInfoOnly = true;
				reportPane.RenderInfoReport(ReportPane.ReportDetails.SelectDiagram, ((Control)(object)visioWebAccess).ID);
			}
			return;
		}
		string text = DiagramPath;
		if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = SPContext.Current.Site.MakeFullUrl(text);
		}
		Uri result = null;
		if (!Uri.TryCreate(text, UriKind.Absolute, out result) || result == null)
		{
			messageBox.Icon = MessageBoxIcon.Error;
			messageBox.Message = StringResourceManager.GetString("FaultInvalidFileUrl");
		}
		else if (!ServiceWrapper.CheckUserAccess(result.AbsoluteUri))
		{
			messageBox.Icon = MessageBoxIcon.Error;
			messageBox.Message = StringResourceManager.GetString("FaultAccessDenied");
		}
		else
		{
			safeDiagramPath = result;
		}
	}

	private void ConfigureChildControls()
	{
		if (ShowBackground)
		{
			BackColor = Color.FromArgb(13422805);
		}
		if (Direction == ContentDirection.NotSet)
		{
			bool flag = ((SPContext.Current != null) ? SPContext.Current.RegionalSettings.IsUIRightToLeft : CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft);
			Direction = ((!flag) ? ContentDirection.LeftToRight : ContentDirection.RightToLeft);
		}
		toolbar.Visible = !ShowInfoOnly && ShowToolBar;
		toolbar.Direction = Direction;
		toolbar.DiagramPath = ((safeDiagramPath != null) ? safeDiagramPath.OriginalString : string.Empty);
		toolbar.ShowTitleBar = ChromeType == ChromeType.Full;
		toolbar.ShowOfficeButton = false;
		toolbar.ShowRefresh = ShowRefresh;
		toolbar.ShowOpenInVisio = ShowOpenInVisio;
		toolbar.ShowPageNavigation = ShowPageNavigation;
		toolbar.ShowZoomControl = ShowZoomControl;
		toolbar.ShowShapeInfoButton = ShowShapeInfoButton;
		contentPane.Visible = true;
		notificationBar.Visible = !ShowInfoOnly;
		notificationBar.Direction = Direction;
		messageBox.Visible = !ShowInfoOnly;
		messageBox.Direction = Direction;
		reportPane.Visible = true;
		reportPane.Direction = Direction;
		progressControl.Visible = !ShowInfoOnly;
		progressControl.Direction = Direction;
		renderingArea.Visible = !ShowInfoOnly;
		renderingArea.Direction = Direction;
		shapeInfoPane.Visible = !ShowInfoOnly;
		shapeInfoPane.Direction = Direction;
	}

	private static string GetJsonKillSwitchesObject()
	{
		IReadOnlyCollection<Guid> activatedKillSwitches = SPKillSwitch.GetActivatedKillSwitches();
		StringBuilder stringBuilder = new StringBuilder(checked(41 * activatedKillSwitches.Count + 2));
		stringBuilder.Append("{");
		bool flag = true;
		foreach (Guid item in activatedKillSwitches)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(item.ToString("D", CultureInfo.InvariantCulture).ToUpperInvariant());
			stringBuilder.Append("\":1");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static void GenerateKillSwitchScriptBlock(HtmlTextWriter writer)
	{
		if (!SPKillSwitch.IsActivated(JavaScriptKillSwitchKillSwitch, "5/5/2018", "VisioService_JavaScriptKillSwitchKillSwitch"))
		{
			string value = "var g_SPOffSwitches=" + GetJsonKillSwitchesObject() + ";";
			writer.Write("<script type=\"text/javascript\">");
			writer.WriteLine("// <![CDATA[ \n");
			writer.WriteLine(value);
			writer.WriteLine("// ]]>");
			writer.WriteLine("</script>");
		}
	}
}

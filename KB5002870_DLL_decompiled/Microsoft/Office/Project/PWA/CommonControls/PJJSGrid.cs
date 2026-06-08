using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PJJSGrid : JSGrid
{
	private string _defaultWidth = "100%";

	private string _defaultHeight = "500px";

	private PJContext _pjContext;

	private bool _maximizeGrid = true;

	private PropertyManager PropertyManager { get; set; }

	private bool PropertyManagerInitialized { get; set; }

	public JSGridPropertyGroup PropertyGroup { get; set; }

	public string RibbonComponentFullyQualifiedClassName { get; set; }

	public RibbonContextualGroup RibbonContextualGroup { get; set; }

	public string RibbonComponentInstanceName { get; set; }

	public string RibbonComponentCustomConstructorArgs { get; set; }

	public string WebpartComponentId { get; set; }

	public string ControlId { get; set; }

	public string PsiUrl { get; set; }

	public string SatelliteImplementation { get; set; }

	public HashSet<string> SatelliteDependencies { get; private set; }

	public IDictionary<string, object> InitializationParams { get; private set; }

	public bool ShouldRegisterSPRibbonScript { get; set; }

	public bool RegisterStartUpScriptOnInit { get; set; }

	protected PJContext PjContext
	{
		get
		{
			bool found = false;
			if (_pjContext == null || _pjContext.IsDisposed)
			{
				PJContext pJContextForWebControl = WebControlPJContextHelper.GetPJContextForWebControl((Control)(object)this, out found);
				if (!found)
				{
					return pJContextForWebControl;
				}
				_pjContext = pJContextForWebControl;
			}
			return _pjContext;
		}
	}

	public virtual string SPRibbonScript
	{
		get
		{
			string ribbonComponentFullyQualifiedClassName = RibbonComponentFullyQualifiedClassName;
			string ribbonComponentInstanceName = RibbonComponentInstanceName;
			if (ribbonComponentFullyQualifiedClassName != null)
			{
				string input = string.Format(CultureInfo.InvariantCulture, "\r\n                        ExecuteOrDelayUntilScriptLoaded(function() {{\r\n                            var {0} = new {1}({3});\r\n                            window['{0}'] = {0};\r\n                            ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addPageComponent({0});\r\n                            {2}\r\n                        }}, '{4}');\r\n", ribbonComponentInstanceName, ribbonComponentFullyQualifiedClassName, (RibbonContextualGroup != null && !RibbonContextualGroup.NormalizeGroup) ? string.Format(CultureInfo.InvariantCulture, "ProjectServer.Ribbon.ProjectServerPageManager.get_instance().addContextualGroup('{0}');", new object[1] { RibbonContextualGroup.GetId() }) : string.Empty, string.IsNullOrEmpty(RibbonComponentCustomConstructorArgs) ? string.Format(CultureInfo.InvariantCulture, "null, {0}unescape('{1}')", new object[2]
				{
					string.IsNullOrEmpty(WebpartComponentId) ? string.Empty : ("'" + WebpartComponentId + "', "),
					PJUtility.PJEscape(PsiUrl)
				}) : RibbonComponentCustomConstructorArgs, SatelliteImplementation);
				return PJUtility.StripLeadingLineWhitespace(input);
			}
			return null;
		}
	}

	public bool ServerInReadOnlyMode { get; set; }

	public override Unit Height
	{
		get
		{
			return ((WebControl)this).Height;
		}
		set
		{
			if (value.Type != UnitType.Pixel)
			{
				throw new InvalidGridInputValue(value.Type.ToString(), "Height input unit type should only be in pixels in PJJSGrid");
			}
			((WebControl)this).Height = value;
		}
	}

	public bool MaximizeGrid
	{
		get
		{
			return _maximizeGrid;
		}
		set
		{
			_maximizeGrid = value;
		}
	}

	private string StartupScript
	{
		get
		{
			string text = (MaximizeGrid ? string.Format(CultureInfo.InvariantCulture, "RegisterJSGridMaximizer('{0}', {1});", new object[2]
			{
				((Control)(object)this).ClientID,
				(((WebControl)(object)this).Height.Type == UnitType.Pixel) ? ((int)((WebControl)(object)this).Height.Value) : 0
			}) : string.Empty);
			string input = string.Format(CultureInfo.InvariantCulture, "\r\n                    var {1};\r\n                    EnsureScriptFunc('{7}', '{2}', \r\n                        function() \r\n                        {{\r\n                            {1} = new {2}();\r\n                            {1}.Init(new SP.JsGrid.JsGridControl($get('{0}'), {5}), {3}, {4});\r\n                            {6}\r\n                            NotifyEventAndExecuteWaitingJobs('{0}');\r\n                        }});\r\n", ((Control)(object)this).ClientID, ((JSGrid)this).JSControllerInstanceName, ((JSGrid)this).JSControllerClassName, (((JSGrid)this).GridDataSerializer != null) ? ("SP.JsGrid.Deserializer.DeserializeFromJson(\"" + JsonUtility.JsonEncode(Serializer.Shared.SerializeToJson((object)((JSGrid)this).GridDataSerializer)) + "\")") : "null", (((JSGrid)this).JsInitObject != null) ? Serializer.Shared.SerializeToJson(((JSGrid)this).JsInitObject) : "null", ((JSGrid)this).ShowLoadingIndicator.ToString().ToLowerInvariant(), text, SatelliteImplementation);
			return PJUtility.StripLeadingLineWhitespace(input);
		}
	}

	public PJJSGrid()
	{
		InitializationParams = new Dictionary<string, object>();
		RibbonComponentInstanceName = "ribbonComponent";
		PropertyManagerInitialized = false;
		ShouldRegisterSPRibbonScript = false;
		SatelliteDependencies = new HashSet<string>();
		RegisterStartUpScriptOnInit = false;
	}

	protected virtual void PropertyGroupPostInitialize()
	{
	}

	protected override void OnInit(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PjContext.RibbonScriptManager.ClientIDs.Add(((Control)(object)this).ClientID);
		}
		((Control)this).OnInit(e);
		if (RegisterStartUpScriptOnInit)
		{
			InitializePropertyGroup();
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), ((Control)(object)this).ClientID + "_JsGridStartUpScript", StartupScript);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (ShouldRegisterSPRibbonScript)
			{
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), ((Control)(object)this).ClientID + "_SPRibbonScript", SPRibbonScript, addScriptTags: true);
			}
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, SatelliteImplementation, false);
			SatelliteDependencies.Apply(delegate(string scriptFile)
			{
				ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, scriptFile, false);
			});
		}
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!((Control)(object)this).Page.IsPostBack && !RegisterStartUpScriptOnInit)
		{
			InitializePropertyGroup();
		}
	}

	private void InitializePropertyGroup()
	{
		PropertyManager = new PropertyManager();
		if (PropertyGroup == null)
		{
			PropertyGroup = new JSGridPropertyGroup();
		}
		if (ControlId == null)
		{
			ControlId = ((JSGrid)this).JSControllerClassName;
		}
		if (ControlId != null)
		{
			PropertyManager.Init(null, PropertyGroup, PjContext.PSI.PWAWebService.AdminGetUserWebpartProperties(ControlId), ControlId);
			PropertyManagerInitialized = true;
		}
		PropertyGroupPostInitialize();
		PropertyGroup.PWASitePath = PsiUrl;
		PropertyGroup.WebControlId = ((Control)(object)this).ID;
		PropertyGroup.ServerInReadOnlyMode = ServerInReadOnlyMode;
		PropertyGroup.SiteId = PjContext.Site.ID.ToString("", CultureInfo.InvariantCulture);
		InitializationParams["RibbonComponentInstanceName"] = RibbonComponentInstanceName;
		if (PropertyManager != null && PropertyManagerInitialized)
		{
			InitializationParams["PropertyManager"] = PropertyManager;
		}
		((JSGrid)this).JsInitObject = InitializationParams;
		((JSGrid)this).RegisterGridScripts();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!RegisterStartUpScriptOnInit)
			{
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), ((Control)(object)this).ClientID + "_JsGridStartUpScript", StartupScript);
			}
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<div id='{0}' style='width:{1}; height:{2}'></div>", new object[3]
			{
				((Control)(object)this).ClientID,
				((WebControl)(object)this).Width.IsEmpty ? _defaultWidth : ((WebControl)(object)this).Width.ToString(),
				((WebControl)(object)this).Height.IsEmpty ? _defaultHeight : ((WebControl)(object)this).Height.ToString()
			}));
		}
	}

	public void PostRenderInitialData(HtmlTextWriter writer, string gridJson, string leftTableID = "", string rightTableID = "")
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			ULS.SendTraceTag(8242185u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, "We should not be incurring the expense of reading grid data from the DB and rendering it if we are in a postback.  The control calling PostRenderInitialData should contain a check for !Page.IsPostBack.");
		}
		string script = string.Format(CultureInfo.InvariantCulture, "{0}.InjectFullLoadData(SP.JsGrid.Deserializer.DeserializeFromJson(\"{1}\"));", new object[2]
		{
			((JSGrid)this).JSControllerInstanceName,
			JsonUtility.JsonEncode(gridJson)
		});
		if (leftTableID == "" && rightTableID == "")
		{
			PostRenderJavaScript(writer, script);
		}
		else
		{
			PostRenderJavaScript(writer, script, leftTableID, rightTableID);
		}
	}

	public void PostRenderJavaScript(HtmlTextWriter writer, string script)
	{
		writer.WriteLine("<script type='text/javascript'>");
		writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilEventNotified(function() {{ {0} }}, '{1}');", new object[2]
		{
			script,
			((Control)(object)this).ClientID
		}));
		writer.WriteLine("</script>");
	}

	public void PostRenderJavaScript(HtmlTextWriter writer, string script, string leftTableID, string rightTableID)
	{
		writer.WriteLine("<script type='text/javascript'>");
		writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "ExecuteOrDelayUntilEventNotified(function() {{ {0} }}, '{1}');", new object[2]
		{
			script,
			((Control)(object)this).ClientID
		}));
		writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "var leftCaptionElem = document.createElement('caption');\r\n                  leftCaptionElem.style.display = 'none';\r\n                  leftCaptionElem.innerHTML = '{4}';\r\n                  $get('{1}' + '{2}').appendChild(leftCaptionElem);\r\n                  var rightCaptionElem = document.createElement('caption');\r\n                  rightCaptionElem.style.display = 'none';\r\n                  rightCaptionElem.innerHTML = '{5}';\r\n                  $get('{1}' + '{3}').appendChild(rightCaptionElem);", script, ((Control)(object)this).ClientID, leftTableID, rightTableID, PJUtility.GetLocalizedString("WEBPART_TIMESHEET_LEFT_TABLE_CAPTION"), PJUtility.GetLocalizedString("WEBPART_TIMESHEET_RIGHT_TABLE_CAPTION")));
		writer.WriteLine("</script>");
	}
}

using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class JSGrid : WebControl
{
	private string _jsFileToDelayFor;

	private string _jsControllerInstanceName;

	private string _defaultWidth = "100%";

	private string _defaultHeight = "500px";

	public object JsInitObject { get; set; }

	public string JSControllerClassName { get; set; }

	public string JSControllerInstanceName
	{
		get
		{
			if (!string.IsNullOrEmpty(_jsControllerInstanceName))
			{
				return _jsControllerInstanceName;
			}
			return ClientID + "_JSGridController";
		}
		set
		{
			_jsControllerInstanceName = value;
		}
	}

	public GridSerializer GridDataSerializer { get; set; }

	public bool IncludeGanttJavaScript { get; set; }

	internal string JSFileToDelayFor
	{
		get
		{
			return _jsFileToDelayFor;
		}
		set
		{
			_ = SPUtility.ContextCompatibilityLevel;
			_ = 15;
			_jsFileToDelayFor = value;
		}
	}

	private bool ShouldDelayForJSFile => !string.IsNullOrEmpty(JSFileToDelayFor);

	public bool ShowLoadingIndicator { get; set; }

	public static string CssRef
	{
		get
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				return "Themable/jsgrid.css";
			}
			return "jsgrid.css";
		}
	}

	private string StartupScript => string.Format(CultureInfo.InvariantCulture, "\r\n                    var {1};\r\n                    (function(){{\r\n                       {6}\r\n                       function TryCreateGrid()\r\n                       {{\r\n                           if ({1} == null)\r\n                           {{\r\n                               {1} = new {2}();\r\n                           }}\r\n                       }}\r\n                       function InitGrid()\r\n                       {{\r\n                          {7}\r\n                          if ({2} == null)\r\n                          {{\r\n                              window.setTimeout(InitGrid, 100);\r\n                              return;\r\n                          }}\r\n                          TryCreateGrid();\r\n                          {1}.Init(new SP.JsGrid.JsGridControl($get('{0}'), {5}), {3}, {4});\r\n\r\n                       }}\r\n                       {8}\r\n                    }})();\r\n", ClientID, JSControllerInstanceName, JSControllerClassName, (GridDataSerializer != null) ? ("SP.JsGrid.Deserializer.DeserializeFromJson(\"" + JsonUtility.JsonEncode(Serializer.Shared.SerializeToJson(GridDataSerializer)) + "\")") : "null", (JsInitObject != null) ? Serializer.Shared.SerializeToJson(JsInitObject) : "null", ShowLoadingIndicator.ToString().ToLowerInvariant(), ShouldDelayForJSFile ? "ExecuteOrDelayUntilScriptLoaded(function(){" : string.Empty, ShouldDelayForJSFile ? string.Empty : "SP.UI.Workspace.remove_resized(InitGrid);", ShouldDelayForJSFile ? ("InitGrid(); }, \"" + JSFileToDelayFor + "\");") : "Sys.Application.add_init(TryCreateGrid);SP.UI.Workspace.add_resized(InitGrid);");

	public JSGrid()
	{
		ShowLoadingIndicator = true;
	}

	protected void RegisterGridScripts()
	{
		ScriptLink.EnableScriptGlobalization = true;
		RegisterScript("JSGrid.js", localizable: false);
		RegisterScript("datepicker.js", localizable: false);
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(this, Page, "SP.UI.ComboBox.js", localizable: false);
		}
		else
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.UI.ComboBox.js", localizable: false);
		}
		CssRegistration.Register(this, CssRef, SPUtility.IsCompatibilityLevel15Up, null);
		if (IncludeGanttJavaScript || (GridDataSerializer != null && GridDataSerializer.IsGanttJavaScriptRequired))
		{
			RegisterScript("JSGrid.Gantt.js", localizable: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		RegisterGridScripts();
		if (SPUtility.ContextCompatibilityLevel >= 15 && !ShouldDelayForJSFile)
		{
			SPPageContentManager.RegisterStartupScript(this, typeof(JSGrid), "jsgridResizedEvent", "setTimeout(CallWorkspaceResizedEventHandlers, 0);");
		}
		base.OnPreRender(e);
	}

	private void RegisterScript(string fileName, bool localizable)
	{
		if (ShouldDelayForJSFile && SPUtility.ContextCompatibilityLevel >= 15)
		{
			ScriptLink.RegisterOnDemand(this, Page, fileName, localizable);
		}
		else
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, fileName, localizable);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		SPPageContentManager.RegisterStartupScript(Page, Page.GetType(), ClientID + "_JsGridStartUpScript", StartupScript);
		writer.Write(string.Format(CultureInfo.InvariantCulture, "<div id='{0}' style='width:{1}; height:{2}'></div>", new object[3]
		{
			ClientID,
			Width.IsEmpty ? _defaultWidth : Width.ToString(),
			Height.IsEmpty ? _defaultHeight : Height.ToString()
		}));
	}
}

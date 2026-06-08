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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D2 RID: 9170
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class JSGrid : WebControl
	{
		// Token: 0x17006BFD RID: 27645
		// (get) Token: 0x0601687E RID: 92286 RVA: 0x0089F0B3 File Offset: 0x0089D2B3
		// (set) Token: 0x0601687F RID: 92287 RVA: 0x0089F0BB File Offset: 0x0089D2BB
		public object JsInitObject { get; set; }

		// Token: 0x17006BFE RID: 27646
		// (get) Token: 0x06016880 RID: 92288 RVA: 0x0089F0C4 File Offset: 0x0089D2C4
		// (set) Token: 0x06016881 RID: 92289 RVA: 0x0089F0CC File Offset: 0x0089D2CC
		public string JSControllerClassName { get; set; }

		// Token: 0x17006BFF RID: 27647
		// (get) Token: 0x06016882 RID: 92290 RVA: 0x0089F0D5 File Offset: 0x0089D2D5
		// (set) Token: 0x06016883 RID: 92291 RVA: 0x0089F0FB File Offset: 0x0089D2FB
		public string JSControllerInstanceName
		{
			get
			{
				if (!string.IsNullOrEmpty(this._jsControllerInstanceName))
				{
					return this._jsControllerInstanceName;
				}
				return this.ClientID + "_JSGridController";
			}
			set
			{
				this._jsControllerInstanceName = value;
			}
		}

		// Token: 0x17006C00 RID: 27648
		// (get) Token: 0x06016884 RID: 92292 RVA: 0x0089F104 File Offset: 0x0089D304
		// (set) Token: 0x06016885 RID: 92293 RVA: 0x0089F10C File Offset: 0x0089D30C
		public GridSerializer GridDataSerializer { get; set; }

		// Token: 0x17006C01 RID: 27649
		// (get) Token: 0x06016886 RID: 92294 RVA: 0x0089F115 File Offset: 0x0089D315
		// (set) Token: 0x06016887 RID: 92295 RVA: 0x0089F11D File Offset: 0x0089D31D
		public bool IncludeGanttJavaScript { get; set; }

		// Token: 0x17006C02 RID: 27650
		// (get) Token: 0x06016888 RID: 92296 RVA: 0x0089F126 File Offset: 0x0089D326
		// (set) Token: 0x06016889 RID: 92297 RVA: 0x0089F12E File Offset: 0x0089D32E
		internal string JSFileToDelayFor
		{
			get
			{
				return this._jsFileToDelayFor;
			}
			set
			{
				int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
				this._jsFileToDelayFor = value;
			}
		}

		// Token: 0x17006C03 RID: 27651
		// (get) Token: 0x0601688A RID: 92298 RVA: 0x0089F140 File Offset: 0x0089D340
		private bool ShouldDelayForJSFile
		{
			get
			{
				return !string.IsNullOrEmpty(this.JSFileToDelayFor);
			}
		}

		// Token: 0x17006C04 RID: 27652
		// (get) Token: 0x0601688B RID: 92299 RVA: 0x0089F150 File Offset: 0x0089D350
		// (set) Token: 0x0601688C RID: 92300 RVA: 0x0089F158 File Offset: 0x0089D358
		public bool ShowLoadingIndicator { get; set; }

		// Token: 0x17006C05 RID: 27653
		// (get) Token: 0x0601688D RID: 92301 RVA: 0x0089F161 File Offset: 0x0089D361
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

		// Token: 0x0601688E RID: 92302 RVA: 0x0089F177 File Offset: 0x0089D377
		public JSGrid()
		{
			this.ShowLoadingIndicator = true;
		}

		// Token: 0x17006C06 RID: 27654
		// (get) Token: 0x0601688F RID: 92303 RVA: 0x0089F19C File Offset: 0x0089D39C
		private string StartupScript
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "\r\n                    var {1};\r\n                    (function(){{\r\n                       {6}\r\n                       function TryCreateGrid()\r\n                       {{\r\n                           if ({1} == null)\r\n                           {{\r\n                               {1} = new {2}();\r\n                           }}\r\n                       }}\r\n                       function InitGrid()\r\n                       {{\r\n                          {7}\r\n                          if ({2} == null)\r\n                          {{\r\n                              window.setTimeout(InitGrid, 100);\r\n                              return;\r\n                          }}\r\n                          TryCreateGrid();\r\n                          {1}.Init(new SP.JsGrid.JsGridControl($get('{0}'), {5}), {3}, {4});\r\n\r\n                       }}\r\n                       {8}\r\n                    }})();\r\n", new object[]
				{
					this.ClientID,
					this.JSControllerInstanceName,
					this.JSControllerClassName,
					(this.GridDataSerializer != null) ? ("SP.JsGrid.Deserializer.DeserializeFromJson(\"" + JsonUtility.JsonEncode(Serializer.Shared.SerializeToJson(this.GridDataSerializer)) + "\")") : "null",
					(this.JsInitObject != null) ? Serializer.Shared.SerializeToJson(this.JsInitObject) : "null",
					this.ShowLoadingIndicator.ToString().ToLowerInvariant(),
					this.ShouldDelayForJSFile ? "ExecuteOrDelayUntilScriptLoaded(function(){" : string.Empty,
					this.ShouldDelayForJSFile ? string.Empty : "SP.UI.Workspace.remove_resized(InitGrid);",
					this.ShouldDelayForJSFile ? ("InitGrid(); }, \"" + this.JSFileToDelayFor + "\");") : "Sys.Application.add_init(TryCreateGrid);SP.UI.Workspace.add_resized(InitGrid);"
				});
			}
		}

		// Token: 0x06016890 RID: 92304 RVA: 0x0089F2A0 File Offset: 0x0089D4A0
		protected void RegisterGridScripts()
		{
			ScriptLink.EnableScriptGlobalization = true;
			this.RegisterScript("JSGrid.js", false);
			this.RegisterScript("datepicker.js", false);
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(this, this.Page, "SP.UI.ComboBox.js", false);
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "SP.UI.ComboBox.js", false);
			}
			CssRegistration.Register(this, JSGrid.CssRef, SPUtility.IsCompatibilityLevel15Up, null);
			if (this.IncludeGanttJavaScript || (this.GridDataSerializer != null && this.GridDataSerializer.IsGanttJavaScriptRequired))
			{
				this.RegisterScript("JSGrid.Gantt.js", false);
			}
		}

		// Token: 0x06016891 RID: 92305 RVA: 0x0089F334 File Offset: 0x0089D534
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.RegisterGridScripts();
			if (SPUtility.ContextCompatibilityLevel >= 15 && !this.ShouldDelayForJSFile)
			{
				SPPageContentManager.RegisterStartupScript(this, typeof(JSGrid), "jsgridResizedEvent", "setTimeout(CallWorkspaceResizedEventHandlers, 0);");
			}
			base.OnPreRender(e);
		}

		// Token: 0x06016892 RID: 92306 RVA: 0x0089F36E File Offset: 0x0089D56E
		private void RegisterScript(string fileName, bool localizable)
		{
			if (this.ShouldDelayForJSFile && SPUtility.ContextCompatibilityLevel >= 15)
			{
				ScriptLink.RegisterOnDemand(this, this.Page, fileName, localizable);
				return;
			}
			ScriptLink.RegisterScriptAfterUI(this, this.Page, fileName, localizable);
		}

		// Token: 0x06016893 RID: 92307 RVA: 0x0089F3A0 File Offset: 0x0089D5A0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), this.ClientID + "_JsGridStartUpScript", this.StartupScript);
			writer.Write(string.Format(CultureInfo.InvariantCulture, "<div id='{0}' style='width:{1}; height:{2}'></div>", new object[]
			{
				this.ClientID,
				this.Width.IsEmpty ? this._defaultWidth : this.Width.ToString(),
				this.Height.IsEmpty ? this._defaultHeight : this.Height.ToString()
			}));
		}

		// Token: 0x0400E68D RID: 59021
		private string _jsFileToDelayFor;

		// Token: 0x0400E68E RID: 59022
		private string _jsControllerInstanceName;

		// Token: 0x0400E68F RID: 59023
		private string _defaultWidth = "100%";

		// Token: 0x0400E690 RID: 59024
		private string _defaultHeight = "500px";
	}
}

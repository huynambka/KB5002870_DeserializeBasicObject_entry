using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class Toolbar
{
	internal enum ToolbarPosition
	{
		Top,
		Bottom
	}

	private sealed class RibbonRenderer
	{
		private RibbonRenderer()
		{
		}

		internal static bool CanRenderForBrowser(Browser browser, int browserMajorVersion)
		{
			if (browser.Type != BrowserType.None)
			{
				if (browser.RenderType == RenderType.Strict)
				{
					if (browser.RootBrowserType == BrowserType.IE)
					{
						return browserMajorVersion > 6;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		internal static bool ContextualTabsEnabled(SPRibbon ribbon)
		{
			if (((Control)(object)ribbon).Visible && ((Ribbon)(object)ribbon).CommandUIVisible)
			{
				return ((WebControl)(object)ribbon).Enabled;
			}
			return false;
		}

		internal static bool IsFullPageForm(Document document, Page page)
		{
			if (page is FormServerPage)
			{
				return true;
			}
			return document?.HostInformation.IsFullPageForm ?? false;
		}

		internal static List<ToolbarButton> Initialize(SPRibbon ribbon, bool enabled, Document document, XmlFormView xmlFormView)
		{
			List<ToolbarButton> result = null;
			if (ribbon != null)
			{
				Page page = xmlFormView.Page;
				bool flag = IsFullPageForm(document, page);
				if (enabled)
				{
					result = EnableRibbonCommands(ribbon, document, xmlFormView, flag);
					if (document.CurrentView.RequiresRichTextScript)
					{
						((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.EditingTools.CPEditTab", "WSSRTE");
						((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.EditingTools.CPInsert", "WSSRTE");
						((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Image.Image", "WSSRTE");
						((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Link.Link", "WSSRTE");
						((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Table.Layout", "WSSRTE");
						((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Table.Design", "WSSRTE");
						((Ribbon)(object)ribbon).EnableVisibilityContext("WSSRTE");
						if (flag)
						{
							((Ribbon)(object)ribbon).TrimById("Ribbon.EditingTools.CPEditTab.Editing");
							((Ribbon)(object)ribbon).TrimById("Ribbon.EditingTools.CPInsert.WebParts");
						}
						ScriptLink.RegisterOnDemand(page, "SP.UI.Rte.js", false);
					}
					ScriptLink.Register(page, "core.js", SPUtility.ContextCompatibilityLevel < 15, false, (string)null, "4");
				}
				else if (flag)
				{
					((Ribbon)(object)ribbon).CommandUIVisible = false;
					((Ribbon)(object)ribbon).Minimized = true;
					((WebControl)(object)ribbon).Enabled = false;
					if (xmlFormView.IsDialogMode)
					{
						((Control)(object)ribbon).Visible = false;
					}
				}
				if (page is FormServerPage)
				{
					UpdateFormServerPageControlTree(ribbon, xmlFormView, enabled);
				}
			}
			return result;
		}

		private static List<ToolbarButton> EnableRibbonCommands(SPRibbon ribbon, Document document, XmlFormView xmlFormView, bool fullPageForm)
		{
			string text = ((!document.Solution.Information.IsListItemForm) ? (fullPageForm ? RibbonDefinition.MainFormTab : RibbonDefinition.MainFormContextualTab) : ((!ToolbarButton.IsListItemDisplayModeWebPart(document)) ? (fullPageForm ? RibbonDefinition.ListFormTab : RibbonDefinition.ListFormContextualTab) : (fullPageForm ? RibbonDefinition.ListDisplayTab : RibbonDefinition.ListDisplayContextualTab)));
			((Ribbon)(object)ribbon).MakeTabAvailable(text);
			if (fullPageForm)
			{
				((Ribbon)(object)ribbon).InitialTabId = text;
				((Ribbon)(object)ribbon).TrimById("Ribbon.Read");
				((WebControl)(object)ribbon).Enabled = true;
				((Ribbon)(object)ribbon).CommandUIVisible = true;
				((Control)(object)ribbon).Visible = true;
				((Ribbon)(object)ribbon).Minimized = false;
			}
			List<ToolbarButton> list = new List<ToolbarButton>();
			Dictionary<string, ToolbarButton.IRibbonEnabled> dictionary = new Dictionary<string, ToolbarButton.IRibbonEnabled>(StringComparer.Ordinal);
			foreach (ToolbarButton button in document.Solution.Toolbar.Buttons)
			{
				if (!(button is ToolbarButton.IRibbonEnabled ribbonEnabled) || !button.CanRender(document, xmlFormView))
				{
					continue;
				}
				list.Add(button);
				if (fullPageForm)
				{
					if (!dictionary.ContainsKey(ribbonEnabled.RibbonGroupId))
					{
						dictionary.Add(ribbonEnabled.RibbonGroupId, ribbonEnabled);
					}
					dictionary.Add(ribbonEnabled.RibbonControlId, ribbonEnabled);
				}
			}
			if (dictionary.TryGetValue(RibbonDefinition.ViewsControlId, out var value))
			{
				dictionary.Add(RibbonDefinition.CurrentViewLabelId, value);
				if (dictionary.ContainsKey(RibbonDefinition.PrintViewLargeControlId))
				{
					dictionary.Add(RibbonDefinition.PrintViewSmallControlId, value);
					dictionary.Remove(RibbonDefinition.PrintViewLargeControlId);
				}
			}
			if (fullPageForm)
			{
				((Ribbon)(object)ribbon).DisableVisibilityContext("WSSPageStateVisibilityContext");
				((Ribbon)(object)ribbon).DisableVisibilityContext("WSSWebPartPage");
				Control control = ((Control)(object)ribbon).FindControl("SPNavigation");
				if (control != null)
				{
					control.Visible = false;
				}
				string[] array = (document.HostInformation.IsListItemPage ? RibbonDefinition.ListModeTrimmableControls : RibbonDefinition.FormModeTrimmableControls);
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (!dictionary.ContainsKey(text2))
					{
						((Ribbon)(object)ribbon).TrimById(text2);
					}
				}
			}
			else
			{
				((Ribbon)(object)ribbon).TrimById(RibbonDefinition.PrintViewLargeControlId);
			}
			return list;
		}

		internal static void RenderScriptData(TextWriter writer, List<ToolbarButton> enabledButtons, Document document, XmlFormView xmlFormView)
		{
			writer.Write("var g_objIPFSRibbon_");
			writer.Write(xmlFormView.FormID);
			writer.Write(" = ");
			using (ScriptWriter scriptWriter = new ScriptWriter(writer))
			{
				bool flag = false;
				scriptWriter.WriteStartArray();
				scriptWriter.WriteStartArray();
				foreach (ToolbarButton enabledButton in enabledButtons)
				{
					ToolbarButton.IRibbonEnabled ribbonEnabled = enabledButton as ToolbarButton.IRibbonEnabled;
					scriptWriter.WriteValue((int)ribbonEnabled.RibbonCommand);
					if (enabledButton is ToolbarViewsButton)
					{
						flag = true;
					}
				}
				scriptWriter.WriteEndArray();
				if (flag)
				{
					RenderViewsList(scriptWriter, document);
				}
				scriptWriter.WriteEndArray();
			}
			writer.Write(";");
		}

		private static void RenderViewsList(ScriptWriter scriptWriter, Document document)
		{
			IEnumerator<Microsoft.Office.InfoPath.Server.SolutionLifetime.View> displayableViewsEnumerator = document.Solution.Views.GetDisplayableViewsEnumerator(alwaysIncludeDefaultView: false);
			scriptWriter.WriteStartArray();
			while (displayableViewsEnumerator.MoveNext())
			{
				Microsoft.Office.InfoPath.Server.SolutionLifetime.View current = displayableViewsEnumerator.Current;
				scriptWriter.WriteStartArray();
				scriptWriter.WriteValue(current.Name);
				scriptWriter.WriteValue(current.Caption);
				scriptWriter.WriteEndArray();
			}
			scriptWriter.WriteEndArray();
		}

		private static void UpdateFormServerPageControlTree(SPRibbon ribbon, XmlFormView xmlFormView, bool ribbonEnabled)
		{
			if (ribbonEnabled)
			{
				HtmlControl htmlControl = xmlFormView.Page.FindControl("PageBody") as HtmlControl;
				if (htmlControl != null)
				{
					htmlControl.Attributes.Add("scroll", "no");
					htmlControl.Attributes.Add("class", "v4master");
				}
				HtmlControl htmlControl2 = xmlFormView.Parent as HtmlControl;
				HtmlControl htmlControl3 = null;
				HtmlControl htmlControl4 = null;
				if (htmlControl2 != null)
				{
					htmlControl2.ID = "s4-mainarea";
					htmlControl2.Attributes.Add("class", "s4-pr s4-widecontentarea");
					htmlControl3 = htmlControl2.Parent as HtmlControl;
				}
				if (htmlControl3 != null)
				{
					htmlControl3.ID = "s4-bodyContainer";
					htmlControl3.Style.Add(HtmlTextWriterStyle.Height, "100%");
					htmlControl4 = htmlControl3.Parent as HtmlControl;
				}
				if (htmlControl4 != null)
				{
					htmlControl4.ID = "s4-workspace";
					htmlControl4.Attributes.Add("unselectable", "on");
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose) && (htmlControl == null || htmlControl4 == null || htmlControl4.Parent.ID != "FormControl"))
				{
					ULS.SendTraceTag(1831875945u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage class was used in a modified page. This is not supported and rendering problems may occur.");
				}
			}
			else
			{
				Control parent = ((Control)(object)ribbon).Parent;
				parent.Visible = false;
			}
		}
	}

	private sealed class ToolbarRenderer
	{
		private ToolbarRenderer()
		{
		}

		internal static List<ToolbarButton> GetEnabledButtons(Document document, XmlFormView xmlFormView)
		{
			List<ToolbarButton> list = new List<ToolbarButton>();
			Microsoft.Office.InfoPath.Server.SolutionLifetime.Toolbar toolbar = document.Solution.Toolbar;
			if (toolbar.Defined)
			{
				foreach (ToolbarButton button in toolbar.Buttons)
				{
					if (button.CanRender(document, xmlFormView))
					{
						list.Add(button);
					}
				}
			}
			return list;
		}

		internal static void RenderHtml(HtmlTextWriter writer, List<ToolbarButton> enabledButtons, Document document, XmlFormView xmlFormView, ToolbarPosition position)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "background-color:#94a7c2;padding:1px;");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			RenderToolbarLayout(writer, enabledButtons, document, (position == ToolbarPosition.Top) ? "top" : "bottom", xmlFormView);
			writer.RenderEndTag();
		}

		private static void RenderToolbarLayout(HtmlTextWriter writer, List<ToolbarButton> enabledButtons, Document document, string position, XmlFormView xmlFormView)
		{
			Microsoft.Office.InfoPath.Server.SolutionLifetime.Toolbar toolbar = document.Solution.Toolbar;
			if ((!(position == "top") || toolbar.EnabledTop) && (!(position == "bottom") || toolbar.EnabledBottom))
			{
				bool flag = document.CurrentView.ViewControl.Direction == Direction.RTL;
				string text = (flag ? "rtl" : "ltr");
				string text2 = ((!flag) ? "left" : "right");
				string text3 = "padding-top:3px;padding-bottom:3px;";
				string text4 = (flag ? "padding-left:1px;padding-right:9px;" : "padding-left:9px;padding-right:1px;");
				string format = "<div id='{0}__toolbar_{1}' style=\"background-color:#d1dce9;direction:{2};text-align:{3};{4}{5}\">";
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, format, xmlFormView.FormID, position, text, text2, text3, text4));
				if (toolbar.Defined)
				{
					RenderToolbarContents(enabledButtons, writer, document, position, xmlFormView);
				}
				writer.WriteLine("</div>");
			}
		}

		private static void RenderToolbarContents(List<ToolbarButton> enabledButtons, HtmlTextWriter writer, Document document, string position, XmlFormView xmlFormView)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			string tabIndexAttribute = ((position == "top") ? "tabindex='0'" : string.Empty);
			string value = string.Format(CultureInfo.InvariantCulture, "<span class=\"ToolbarSeparator\"><span style=\"position:relative;horizontal-align:middle;\"><img style=\"width:{2};height:{3}\" src=\"{0}\"/><span style=\"left:-{1}; top:-{5}; clip: rect({5} {6} {7} {1}); POSITION: absolute\"><img src=\"{0}\" /></span></span></span>", UrlManager.GetFilePath(ServerFile.BarImage), UrlManager.GetImageXOffset(ServerFile.BarImage), UrlManager.GetImageWidth(ServerFile.BarImage), UrlManager.GetImageHeight(ServerFile.BarImage), UrlManager.GetFilePath(ServerFile.BlankImage), UrlManager.GetImageYOffset(ServerFile.BarImage), UrlManager.GetImageRightXOffset(ServerFile.BarImage), UrlManager.GetImageBottomYOffset(ServerFile.BarImage));
			foreach (ToolbarButton enabledButton in enabledButtons)
			{
				string text = enabledButton.Render(accessKeyAttribute: (enabledButton.AccessKey != null) ? ("accesskey=\"" + enabledButton.AccessKey + "\"") : string.Empty, document: document, formID: xmlFormView.FormID, verticalPosition: position, order: num, tabIndexAttribute: tabIndexAttribute);
				if (text.Length > 0)
				{
					if (num != 0)
					{
						stringBuilder.Append(value);
					}
					stringBuilder.Append(text);
					num++;
				}
			}
			writer.Write(stringBuilder.ToString());
		}
	}

	private XmlFormView _xmlFormView;

	private Document _document;

	private SPRibbon _ribbon;

	private List<ToolbarButton> _enabledButtons;

	private bool? _ribbonEnabled;

	private SPRibbon Ribbon
	{
		get
		{
			if (_ribbon == null)
			{
				_ribbon = SPRibbon.GetCurrent(_xmlFormView.Page);
			}
			return _ribbon;
		}
	}

	internal bool RibbonEnabled
	{
		get
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Expected O, but got Unknown
			if (!_ribbonEnabled.HasValue)
			{
				if (Ribbon != null && !_xmlFormView.PrintWindow && (RibbonRenderer.IsFullPageForm(_document, _xmlFormView.Page) || RibbonRenderer.ContextualTabsEnabled(Ribbon)) && FormServer.IsPremium)
				{
					DataBaseMonitoredScope dataBaseMonitoredScope = new DataBaseMonitoredScope("IPFSRibbon.EnsureSiteFeature", 1000u, (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0));
					try
					{
						SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
						if (val != null && val.Features[FormTemplateFields.SupportFeatureForContentSiteId] != null)
						{
							bool value = true;
							if (_document != null)
							{
								value = RibbonRenderer.CanRenderForBrowser(_document.Browser, _document.BrowserRmj) && (EnabledAtPosition(ToolbarPosition.Top) || EnabledAtPosition(ToolbarPosition.Bottom));
							}
							_ribbonEnabled = value;
						}
					}
					finally
					{
						((IDisposable)dataBaseMonitoredScope)?.Dispose();
					}
				}
				if (!_ribbonEnabled.HasValue)
				{
					_ribbonEnabled = false;
				}
			}
			return _ribbonEnabled.Value;
		}
	}

	private Toolbar()
	{
	}

	internal Toolbar(XmlFormView xmlFormView)
	{
		_xmlFormView = xmlFormView;
	}

	internal WebPartContextualInfo CreateWebPartContextualInfo()
	{
		if (_document == null || !RibbonEnabled || RibbonRenderer.IsFullPageForm(_document, _xmlFormView.Page))
		{
			return null;
		}
		return CreateWebPartContextualInfo(_document, _xmlFormView.RibbonID);
	}

	internal static WebPartContextualInfo CreateWebPartContextualInfo(Document document, string ribbonID)
	{
		return CreateWebPartContextualInfo(document.Solution.Information.IsListItemForm, ToolbarButton.IsListItemDisplayModeWebPart(document), ribbonID);
	}

	internal static WebPartContextualInfo CreateWebPartContextualInfo(bool listMode, bool displayMode, string ribbonID)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		WebPartContextualInfo val = new WebPartContextualInfo();
		IList<WebPartRibbonContextualGroup> contextualGroups = val.ContextualGroups;
		WebPartRibbonContextualGroup val2 = new WebPartRibbonContextualGroup();
		val2.Id = ((!listMode) ? RibbonDefinition.MainFormContextualGroupId : (displayMode ? RibbonDefinition.ListDisplayContextualGroupId : RibbonDefinition.ListFormContextualGroupId));
		val2.Command = ((!listMode) ? RibbonDefinition.MainFormContextualGroupCommand : (displayMode ? RibbonDefinition.ListDisplayContextualGroupCommand : RibbonDefinition.ListFormContextualGroupCommand));
		contextualGroups.Add(val2);
		IList<WebPartRibbonTab> tabs = val.Tabs;
		WebPartRibbonTab val3 = new WebPartRibbonTab();
		val3.Id = ((!listMode) ? RibbonDefinition.MainFormContextualTab : (displayMode ? RibbonDefinition.ListDisplayContextualTab : RibbonDefinition.ListFormContextualTab));
		tabs.Add(val3);
		val.InitPageComponentScript = string.Format(CultureInfo.InvariantCulture, "try{{IPFSRibbon.SetWebPartForForm(\"{0}\");}}catch(e){{;}}", new object[1] { ribbonID });
		val.PageComponentId = ribbonID;
		return val;
	}

	internal void Initialize(Document document)
	{
		_document = document;
		if (RibbonEnabled)
		{
			_enabledButtons = RibbonRenderer.Initialize(Ribbon, enabled: true, _document, _xmlFormView);
			return;
		}
		RibbonRenderer.Initialize(Ribbon, enabled: false, _document, _xmlFormView);
		_enabledButtons = ToolbarRenderer.GetEnabledButtons(_document, _xmlFormView);
	}

	internal void InitializeForError()
	{
		RibbonRenderer.Initialize(Ribbon, enabled: false, null, _xmlFormView);
	}

	internal void RenderScriptData(TextWriter writer)
	{
		if (RibbonEnabled && _enabledButtons != null)
		{
			RibbonRenderer.RenderScriptData(writer, _enabledButtons, _document, _xmlFormView);
		}
	}

	internal bool RenderHtml(HtmlTextWriter writer, ToolbarPosition position)
	{
		bool flag = !RibbonEnabled && _enabledButtons != null && _enabledButtons.Count != 0 && (!_xmlFormView.PrintWindow || ToolbarButton.IsListItemDisplayModeWebPart(_document)) && EnabledAtPosition(position);
		if (flag)
		{
			ToolbarRenderer.RenderHtml(writer, _enabledButtons, _document, _xmlFormView, position);
		}
		return flag;
	}

	private bool EnabledAtPosition(ToolbarPosition position)
	{
		if (position == ToolbarPosition.Top)
		{
			return _xmlFormView.ShowHeader && _document.Solution.Toolbar.EnabledTop;
		}
		return _xmlFormView.ShowFooter && _document.Solution.Toolbar.EnabledBottom;
	}
}

using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SocialTagsControl : WebControl
{
	private int m_pageSize = 12;

	private TaxonomyWebTaggingControl m_TermPicker;

	private Panel MainPanel;

	private Panel RecommendationPanel;

	private static string RecommendationAreaID => "RecommendationAreaID";

	private string RecommendationNoDataAreaID => "RecommendationNoDataAreaID" + ClientID;

	private static string SaveButtonID => "SaveButton";

	private string PrivateChkboxID => "PrivateChkBox" + ClientID;

	private static string ScriptObjectName => "SP.UI.SocialData.SocialTagsControl";

	private static string RootElementName => "_SocialTag";

	private string SuggestedTagsAreaID => ClientID + "SuggestedArea";

	private string InitialData { get; set; }

	internal bool WorkWithTab { get; set; }

	internal bool InitScriptOnStartup { get; set; }

	public Uri Url { get; set; }

	public string Title { get; set; }

	private bool IsSourceBookmarklet
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Src");
			if (!string.IsNullOrEmpty(value))
			{
				return value.Equals("bm", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public SocialTagsControl()
	{
		InitScriptOnStartup = true;
		WorkWithTab = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Url = SocialItemUrlNormalizer.GetPageUri(Context);
		SocialListItemHandler socialListItemHandler = new SocialListItemHandler(Page);
		if (socialListItemHandler.IsItemAvailable)
		{
			Title = socialListItemHandler.ItemName;
		}
		else
		{
			Title = SPRequestParameterUtility.GetValue<string>(Page.Request, "Title");
		}
		Panel panel = new Panel();
		panel.ID = RootElementName;
		panel.Style[HtmlTextWriterStyle.PaddingTop] = "10px";
		panel.CssClass = "ms-socialDataFrameContents";
		MainPanel = panel;
		Table table = new Table();
		table.Width = Unit.Percentage(100.0);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-socialStandardheader";
		tableCell.Style[HtmlTextWriterStyle.PaddingLeft] = "4px";
		tableRow.Cells.Add(tableCell);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		tableCell2.ColumnSpan = 2;
		tableCell2.Width = Unit.Percentage(100.0);
		tableCell2.Style[HtmlTextWriterStyle.PaddingLeft] = "4px";
		tableCell2.Style[HtmlTextWriterStyle.PaddingRight] = "4px";
		tableRow2.Cells.Add(tableCell2);
		TableRow tableRow3 = new TableRow();
		tableRow3.Style[HtmlTextWriterStyle.PaddingTop] = "8px";
		TableCell tableCell3 = new TableCell();
		tableCell3.CssClass = "ms-socialTagPrivateCheckBox";
		TableCell tableCell4 = new TableCell();
		tableCell4.CssClass = "ms-socialTagSaveButton";
		tableRow3.Cells.Add(tableCell3);
		tableRow3.Cells.Add(tableCell4);
		table.Rows.Add(tableRow);
		table.Rows.Add(tableRow2);
		table.Rows.Add(tableRow3);
		LiteralControl child = new LiteralControl("<img style=\"padding:0px 5px 0px 0px;width:16px;height:16px;vertical-align:middle;\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(ResolveClientUrl("/_layouts/images/SocialTag.png"))) + "\" title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7743)) + "\"/>");
		tableCell.Controls.Add(child);
		if (null != SocialDataGlobal.GetThoughtsUrl(Context))
		{
			HyperLink hyperLink = new HyperLink();
			hyperLink.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7742));
			hyperLink.Attributes["title"] = StringResourceManager.GetString((LocStringId)7743);
			hyperLink.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(SocialDataGlobal.GetThoughtsUrl(Context).AbsoluteUri);
			string empty = string.Empty;
			empty = ((!IsSourceBookmarklet && SPContext.Current.Web.UIVersion > 3) ? ("javascript:parent.window.location.href='" + SPHttpUtility.EcmaScriptStringLiteralEncode(SocialDataGlobal.GetThoughtsUrl(Context).AbsoluteUri) + "'; return false;") : "javascript:window.open(this.href); return false;");
			hyperLink.Attributes["onclick"] = empty;
			tableCell.Controls.Add(hyperLink);
		}
		else
		{
			System.Web.UI.WebControls.Label label = new System.Web.UI.WebControls.Label();
			label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7742));
			tableCell.Controls.Add(label);
		}
		m_TermPicker = new TaxonomyWebTaggingControl();
		string sSPList = null;
		try
		{
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			TermStore defaultKeywordsTermStore = proxy.GetTaxonomySession(SPServiceContext.Current).DefaultKeywordsTermStore;
			if (defaultKeywordsTermStore != null && defaultKeywordsTermStore.KeywordsTermSet != null)
			{
				sSPList = defaultKeywordsTermStore.Id.ToString();
			}
		}
		catch (Exception)
		{
		}
		m_TermPicker.SSPList = sSPList;
		m_TermPicker.TermSetId.Add(Guid.Empty);
		m_TermPicker.HeightCss = "ms-socialTagInputBox";
		m_TermPicker.IsAddTerms = true;
		m_TermPicker.IsSpanTermSets = true;
		m_TermPicker.IsSpanTermStores = true;
		m_TermPicker.IsMulti = true;
		m_TermPicker.IsUseCommaAsDelimiter = true;
		tableCell2.Controls.Add(m_TermPicker);
		LiteralControl child2 = new LiteralControl("<input id=\"" + PrivateChkboxID + "\" type=\"checkbox\" name=\"" + PrivateChkboxID + "\" /><label for=\"" + PrivateChkboxID + "\"> " + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7744)) + "</label>");
		tableCell3.Controls.Add(child2);
		tableCell4.Controls.Add(new LiteralControl("<input id=\"" + SaveButtonID + "\" type=\"button\" value=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7751)) + "\" />"));
		TableRow tableRow4 = new TableRow();
		table.Rows.Add(tableRow4);
		TableCell tableCell5 = new TableCell();
		tableCell5.Style[HtmlTextWriterStyle.PaddingLeft] = "4px";
		tableCell5.ColumnSpan = 2;
		tableRow4.Cells.Add(tableCell5);
		tableCell5.Style[HtmlTextWriterStyle.PaddingRight] = "1px";
		RecommendationPanel = new Panel();
		RecommendationPanel.ID = RecommendationAreaID;
		RecommendationPanel.Style["display"] = "none";
		RecommendationPanel.Style[HtmlTextWriterStyle.PaddingTop] = "20px";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<div class=\"ms-socialStandardheader\">");
		stringBuilder.Append("<img style=\"padding:0px 5px 0px 0px;width:16px;height:16px;vertical-align:middle;\"\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(ResolveClientUrl("/_layouts/images/SocialTag.png"))) + "\" title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7746)) + "\"/>");
		stringBuilder.Append("<label title=\"" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7746)) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7745)) + "</label></div>");
		stringBuilder.Append("<div  class=\"ms-socialRecommendedTags\" style=\"display:none;\" id=\"" + SuggestedTagsAreaID + "\">");
		stringBuilder.Append("</div>");
		RecommendationPanel.Controls.Add(new LiteralControl(stringBuilder.ToString()));
		tableCell5.Controls.Add(RecommendationPanel);
		panel.Controls.Add(table);
		string text = null;
		Uri thoughtsUrl = SocialDataGlobal.GetThoughtsUrl(Context);
		text = ((!(null != thoughtsUrl)) ? SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7749)) : ((!IsSourceBookmarklet) ? ("<a target=\"_parent\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(thoughtsUrl.AbsoluteUri) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7749)) + "</a>") : ("<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(thoughtsUrl.AbsoluteUri) + "'onclick='javascript:window.open(this.href); return false;'>" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7749)) + "</a>")));
		stringBuilder = new StringBuilder();
		stringBuilder.Append("<span style=\"display:none;padding-left:6px;\" id=\"" + RecommendationNoDataAreaID + "\">");
		stringBuilder.Append(string.Format(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7748)), text));
		if (!SocialUIHelper.IsExternalSite(Page))
		{
			stringBuilder.Append("<div style=\"padding-top:12px;\">");
			stringBuilder.Append(SocialUIHelper.GetBookmarkletLink());
			stringBuilder.Append("</div>");
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			stringBuilder.Append("<div style=\"padding-top:12px;\">");
			stringBuilder.Append(SocialUIHelper.BuildOnlineHelpLink());
			stringBuilder.Append("</div>");
		}
		stringBuilder.Append("</span>");
		panel.Controls.Add(new LiteralControl(stringBuilder.ToString()));
		Controls.Add(panel);
		base.CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		EnsureChildControls();
		EnsureInitialData();
		if (InitScriptOnStartup && string.IsNullOrEmpty(InitialData))
		{
			string clientID = MainPanel.Parent.Parent.ClientID;
			Controls.Clear();
			RenderScriptForError(clientID);
		}
		else
		{
			RenderScript();
		}
	}

	private void EnsureInitialData()
	{
		if (!InitScriptOnStartup)
		{
			return;
		}
		string targetPage = SocialItemUrlNormalizer.GetPageUri(Context).ToString();
		SocialDataInternalService socialDataInternalService = new SocialDataInternalService();
		SocialDataInternalService.SocialTagEnvelopeInternal graph = null;
		try
		{
			graph = socialDataInternalService.GetSocialTagInternal(targetPage, 12);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1702245754u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.Monitorable, "Failed to retrieve tag data. Exception: {0}", ex.Message);
		}
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SocialDataInternalService.SocialTagEnvelopeInternal));
		Stream stream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(stream, graph);
		stream.Seek(0L, SeekOrigin.Begin);
		using StreamReader streamReader = new StreamReader(stream);
		InitialData = streamReader.ReadToEnd();
	}

	private void RenderScriptForError(string tagFrameId)
	{
		string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7672));
		string format = "<span style='color: red;'>{0}</span>";
		string text2 = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text });
		Controls.Add(new LiteralControl(text2));
		if (WorkWithTab)
		{
			string text3 = BuildTabEventHandler(tagFrameId, "function(){}", "function(){}");
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), ClientID + GetType().Name, text3);
		}
	}

	private void RenderScript()
	{
		ScriptLink.RegisterOnDemand(Page, "ScriptForWebTaggingUI.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.UI.RTE.js", false);
		ScriptLink.RegisterOnDemand(Page, "SP.UI.SocialRibbon.js", false);
		SocialScriptSafeFunctionRunnerRegister.RegisterSafeFunctionRunner(Page);
		string text = string.Empty;
		if (null != SocialDataGlobal.GetTagProfileUrl(SPServiceContext.Current))
		{
			text = SPHttpUtility.EcmaScriptStringLiteralEncode(SocialDataGlobal.GetTagProfileUrl(SPServiceContext.Current).AbsoluteUri);
		}
		string text2 = ((!IsSourceBookmarklet && SPContext.Current.Web.UIVersion > 3) ? "0" : "1");
		DebugStringBuilder debugStringBuilder = new DebugStringBuilder();
		string text3 = "ActivateSocialTagUI_" + ClientID;
		string text4 = "DeactivateSocialTagUI_" + ClientID;
		string text5 = "BuildSocialTagsControl_" + ClientID;
		string text6 = "SocialTagsControl_" + ClientID;
		string text7 = "InitializeSocialTagUI_" + ClientID;
		string text8 = "__initializedSocialTagUI_" + ClientID;
		string text9 = "__socialTagInitialData_" + ClientID;
		string text10 = "social_RecentItems";
		string text11 = "social_RecentItemsSeparator";
		string text12 = "ToggleRecentItems";
		string text13 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(text7, "SP.UI.SocialRibbon.js", "SP.UI.SocialData.SocialTagsControl");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function " + text3 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    if (!" + text8 + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        " + text13);
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    if (" + text6 + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        " + text6 + ".SetFocus();");
		debugStringBuilder.AppendLine("        " + text6 + ".ensureEvent();");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    " + text12 + "(true);");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function " + text4 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    if (" + text6 + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        " + text6 + ".discardEvent();");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    " + text12 + "(false);");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("function " + text12 + "(enable)");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var recentItemsElement = document.getElementById('" + text10 + "');");
		debugStringBuilder.AppendLine("    var separatorElement   = document.getElementById('" + text11 + "');");
		debugStringBuilder.AppendLine("    if (recentItemsElement) { recentItemsElement.style.display = (enable) ? 'block' : 'none'; }");
		debugStringBuilder.AppendLine("    if (separatorElement)   { separatorElement.style.display   = (enable) ? 'block' : 'none'; }");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("var " + text8 + " = false;");
		debugStringBuilder.AppendLine("function " + text7 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var ctrl = " + text5 + "();");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    if (" + text9 + ")");
		debugStringBuilder.AppendLine("    {");
		debugStringBuilder.AppendLine("        eval('ctrl.initialData = ' + " + text9 + ");");
		debugStringBuilder.AppendLine("    }");
		debugStringBuilder.AppendLine("    ctrl.initialize();");
		debugStringBuilder.AppendLine("    ctrl.SetFocus();");
		debugStringBuilder.AppendLine("    " + text12 + "(true);");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    " + text6 + " = ctrl;");
		debugStringBuilder.AppendLine("    " + text6 + ".objectName = '" + text6 + "';");
		debugStringBuilder.AppendLine("    " + text8 + " = true;");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("var " + text6 + " = null;");
		debugStringBuilder.AppendLine("function " + text5 + "()");
		debugStringBuilder.AppendLine("{");
		debugStringBuilder.AppendLine("    var control = new " + ScriptObjectName + "($get('" + MainPanel.ClientID + "'));");
		debugStringBuilder.AppendLine("    control['SuggestedTagsAreaID']        = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SuggestedTagsAreaID) + "';");
		debugStringBuilder.AppendLine("    control['PickerContainerID']          = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_TermPicker.ContainerId) + "';");
		debugStringBuilder.AppendLine("    control['RecommendationAreaID']       = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(RecommendationPanel.ClientID) + "';");
		debugStringBuilder.AppendLine("    control['RecommendationNoDataAreaID'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(RecommendationNoDataAreaID) + "';");
		debugStringBuilder.AppendLine("    control['SaveButtonID']               = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SaveButtonID) + "';");
		debugStringBuilder.AppendLine("    control['PageSize']                   = " + m_pageSize.ToString(CultureInfo.InvariantCulture) + ";");
		debugStringBuilder.AppendLine("    control['Url']                        = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Url.ToString()) + "';");
		debugStringBuilder.AppendLine("    control['Title']                      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(Title) + "';");
		debugStringBuilder.AppendLine("    control['PrivateChkBoxID']            = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PrivateChkboxID) + "';");
		debugStringBuilder.AppendLine("    control['TagResultPageUrl']           = '" + text + "';");
		debugStringBuilder.AppendLine("    control['ResAddTagString']            = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7752)) + "';");
		debugStringBuilder.AppendLine("    control['ResFailureText']             = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7643))) + "';");
		debugStringBuilder.AppendLine("    control['ResAddTagNotifyText']        = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7753))) + "';");
		debugStringBuilder.AppendLine("    control['ResGetTagNotifyText']        = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7755))) + "';");
		debugStringBuilder.AppendLine("    control['ResErrorTagNotifyText']      = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7756))) + "';");
		debugStringBuilder.AppendLine("    control['ResTagProfLink']             = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)7747))) + "';");
		debugStringBuilder.AppendLine("    control['InWindow']                   = '" + text2 + "';");
		debugStringBuilder.AppendLine("");
		debugStringBuilder.AppendLine("    " + text8 + " = true;");
		debugStringBuilder.AppendLine("    return control;");
		debugStringBuilder.AppendLine("}");
		debugStringBuilder.AppendLine("");
		if (WorkWithTab)
		{
			string value = BuildTabEventHandler(MainPanel.Parent.Parent.ClientID, text3, text4);
			debugStringBuilder.AppendLine(value);
		}
		if (InitScriptOnStartup && !string.IsNullOrEmpty(InitialData))
		{
			string text14 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript("function() {" + text13 + "}", "ScriptForWebTaggingUI.js", "Microsoft.SharePoint.Taxonomy.Term");
			text14 = SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript("function() {" + text14 + "}", "SP.UI.RTE.js", "RTE.Canvas");
			debugStringBuilder.AppendLine(text14);
			debugStringBuilder.AppendLine("var " + text9 + " = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(InitialData) + "';");
		}
		else
		{
			debugStringBuilder.AppendLine("var " + text9 + " = null;");
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), ClientID + GetType().Name, debugStringBuilder.ToString());
	}

	private static string BuildTabEventHandler(string contentId, string activateFunctionName, string deactivateFunctionName)
	{
		string function = "function(){SocialTabSwitcher.RegisterEventHandler('" + SocialTabControl.TagTabId + "', '" + contentId + "', " + activateFunctionName + ", " + deactivateFunctionName + ");}";
		string scriptFile = "SocialData.js";
		string type = "SocialTabSwitcher";
		return SocialScriptSafeFunctionRunnerRegister.BuildClientFunctionScript(function, scriptFile, type);
	}
}

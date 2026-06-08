using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WikiEditPage : WebPartPage, IPostBackEventHandler, ICallbackEventHandler
{
	private enum WikiSaveMode
	{
		SaveAndContinue,
		SaveAndStopEditing
	}

	private enum WikiPageCommand
	{
		None,
		Edit,
		SaveAndContinue,
		SaveAndStopEditing,
		StopEditing
	}

	private enum SavePageResult
	{
		None,
		Succeeded,
		Failed
	}

	internal const string WikiPageModeHiddenFieldName = "_wikiPageMode";

	internal const string WikiPageCommandHiddenFieldName = "_wikiPageCommand";

	internal const string WikiPageModeUrlParamKey = "WikiPageMode";

	internal const string WikiPageModeUrlParamValueEdit = "Edit";

	private const string WikiPageMergeTargetUrlParamKey = "WikiMergeTarget";

	internal const string PageStateGroupRevert = "PageStateGroupRevert";

	internal const string PageStateGroupSaveAndStop = "PageStateGroupSaveAndStop";

	private const string s_pageScript = "\r\nfunction _markElemForSaving(elemId)\r\n{\r\n    if (typeof(_spWikiRteElemIds) == 'undefined' || _spWikiRteElemIds == null)\r\n    {\r\n        _spWikiRteElemIds = new Object();\r\n    }\r\n    _spWikiRteElemIds[elemId] = true;\r\n}\r\n\r\nfunction _saveMarkedElems()\r\n{\r\n    if (typeof(_spWikiRteElemIds) != 'undefined' && _spWikiRteElemIds != null)\r\n    {\r\n        for (elemId in _spWikiRteElemIds)\r\n        {\r\n            RTE.RichTextEditor.transferContentsToInputField(elemId, true);\r\n        }\r\n    }\r\n}\r\n";

	private const string WebkitUserAgentScript = "\r\nif(typeof(Sys) != 'undefined' && Sys.Browser.agent == Sys.Browser.Safari && navigator.userAgent.indexOf('AppleWebKit/') > -1)\r\n{\r\n  Sys.Browser.AppleWebKit = {};\r\n  Sys.Browser.version = parseFloat(navigator.userAgent.match(/ AppleWebKit\\/(\\d+(\\.\\d+)?)/)[1]);\r\n  Sys.Browser.agent = Sys.Browser.AppleWebKit;\r\n}\r\n";

	private const string WebpartBoxTemplate = "<div class=\"ms-rtestate-read ms-rte-wpbox\" contentEditable=\"false\"><div class=\"ms-rtestate-read {0}\" id=\"div_{0}\"></div><div style='display:none' id=\"vid_{0}\"/></div>";

	private bool IsSaving;

	protected FormComponent WikiMiniConsole;

	protected UpdatePanel updatePanel;

	protected FormField WikiField;

	protected SPRibbonButton btnWikiSave;

	protected SPRibbonButton btnWikiEdit;

	protected SPRibbonButton btnWikiRevert;

	protected UIVersionedContent PlaceHolderWebDescription;

	protected FormComponent PageFolderName;

	protected Control PlaceHolderPageTitleInTitleArea;

	protected Control wikiPageNameDisplay;

	protected Control wikiPageNameEdit;

	protected TextBox wikiPageNameEditTextBox;

	private bool m_pageNameValidated;

	private bool m_oldPageNameSet;

	private string m_oldPageName;

	private bool m_newPageNameSet;

	private string m_newPageName;

	private bool? m_pageNameChanged;

	private SPControlMode? m_controlMode;

	private bool m_conflict;

	private WikiPageCommand m_pageCommand;

	private string m_callbackEventArgument;

	private static SPWeb Web => SPControl.GetContextWeb(HttpContext.Current);

	private bool IsV4RTE => Web.UIVersion > 3;

	private string V4RTEClientId
	{
		get
		{
			return ViewState["V4RTEClientId"] as string;
		}
		set
		{
			ViewState["V4RTEClientId"] = value;
		}
	}

	private bool IsEditModeDeterminedByFormOrQueryString
	{
		get
		{
			if (base.IsPostBack)
			{
				return SPRequestParameterUtility.GetValue<string>(base.Request, "_wikiPageMode", SPRequestParameterSource.Form) == "Edit";
			}
			return SPRequestParameterUtility.QueryStringEquals(base.Request, "WikiPageMode", "Edit", StringComparison.Ordinal);
		}
	}

	private string OldPageName
	{
		get
		{
			if (!m_oldPageNameSet)
			{
				object obj = ListItem?["BaseName"];
				m_oldPageName = ((obj == null) ? null : ((string)obj));
				m_oldPageNameSet = true;
			}
			return m_oldPageName;
		}
	}

	private string NewPageName
	{
		get
		{
			if (!m_newPageNameSet)
			{
				if (wikiPageNameEditTextBox != null)
				{
					string name = wikiPageNameEditTextBox.ClientID.Replace("_", "$");
					m_newPageName = SPRequestParameterUtility.GetValue<string>(base.Request, name, SPRequestParameterSource.Form);
					if (!string.IsNullOrEmpty(m_newPageName))
					{
						m_newPageName = m_newPageName.Trim();
					}
				}
				else
				{
					m_newPageName = OldPageName;
				}
				m_newPageNameSet = true;
			}
			return m_newPageName;
		}
	}

	private bool PageNameChanged
	{
		get
		{
			if (!m_pageNameChanged.HasValue)
			{
				m_pageNameChanged = !SPUtility.StsCompareStrings(OldPageName, NewPageName);
			}
			return m_pageNameChanged.Value;
		}
	}

	private SPListItem ListItem
	{
		get
		{
			if (WikiField != null)
			{
				return WikiField.ListItem;
			}
			return SPContext.Current.ListItem;
		}
	}

	internal SPControlMode ControlMode
	{
		get
		{
			if (!m_controlMode.HasValue)
			{
				throw new InvalidOperationException();
			}
			return m_controlMode.Value;
		}
	}

	private bool SaveConflict
	{
		get
		{
			bool flag = m_conflict;
			if (!flag && SPPageStateControl.GetCurrent(this) != null && SPPageStateControl.GetCurrent(this).IsPageSaveConflict)
			{
				flag = true;
			}
			return flag;
		}
	}

	internal bool WikiHasOtherProperties
	{
		get
		{
			bool result = false;
			SPFieldCollection sPFieldCollection = ListItem?.Fields;
			if (sPFieldCollection != null)
			{
				result = DoesWikiHaveOtherProperties(sPFieldCollection);
			}
			return result;
		}
	}

	private string MergeConflictTargetPageUrl => SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(ListItem.File.ServerRelativePath), allowHashParameter: false) + "?WikiPageMode=Edit&WikiMergeTarget=true";

	private bool WikiConflictEdit
	{
		get
		{
			object obj = ViewState["WikiConflictEdit"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["WikiConflictEdit"] = value;
		}
	}

	public event EventHandler<WikiPageEventArgs> Saving;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (new SPMonitoredScope("Wiki Edit Render", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			base.Render(writer);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		using (new SPMonitoredScope("Wiki Edit OnInit", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			base.MaintainScrollPositionOnPostBack = true;
			base.OnInit(e);
			if (btnWikiRevert != null)
			{
				btnWikiRevert.Click += BtnRevert_Click;
			}
			if (wikiPageNameEditTextBox != null)
			{
				wikiPageNameEditTextBox.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
			}
		}
	}

	internal static bool IsWikiEditMode(Page page)
	{
		if (!(page is WikiEditPage wikiEditPage))
		{
			return false;
		}
		return wikiEditPage.ControlMode == SPControlMode.Edit;
	}

	internal static bool IsWikiAsyncPostback(Page page)
	{
		if (!(page is WikiEditPage))
		{
			return false;
		}
		return ScriptManager.GetCurrent(page)?.IsInAsyncPostBack ?? false;
	}

	private void DeterminePageCommand()
	{
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "_wikiPageCommand", SPRequestParameterSource.Form);
		if ((btnWikiRevert != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, btnWikiRevert.ClientID.Replace("_", "$"), SPRequestParameterSource.Form))) || value == "PageStateGroupRevert")
		{
			m_pageCommand = WikiPageCommand.StopEditing;
		}
		else if (btnWikiEdit != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, btnWikiEdit.ClientID.Replace("_", "$"), SPRequestParameterSource.Form)))
		{
			m_pageCommand = WikiPageCommand.Edit;
		}
		else if ((btnWikiSave != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, btnWikiSave.ClientID.Replace("_", "$"), SPRequestParameterSource.Form))) || value == "PageStateGroupSaveAndStop")
		{
			m_pageCommand = WikiPageCommand.SaveAndStopEditing;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInitComplete(EventArgs e)
	{
		using (new SPMonitoredScope("Wiki Edit OnInitComplete", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			base.OnInitComplete(e);
			Context.Items["WikiField"] = WikiField;
			if (Page.IsPostBack)
			{
				DeterminePageCommand();
				switch (m_pageCommand)
				{
				case WikiPageCommand.Edit:
				case WikiPageCommand.SaveAndContinue:
					m_controlMode = SPControlMode.Edit;
					break;
				case WikiPageCommand.StopEditing:
					m_controlMode = SPControlMode.Display;
					break;
				case WikiPageCommand.SaveAndStopEditing:
					m_controlMode = SPControlMode.Edit;
					break;
				default:
					m_controlMode = ((!IsEditModeDeterminedByFormOrQueryString) ? SPControlMode.Display : SPControlMode.Edit);
					break;
				}
				m_conflict = false;
				if (m_pageCommand != WikiPageCommand.StopEditing && m_pageCommand != WikiPageCommand.Edit)
				{
					if (ListItem != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form)))
					{
						object obj = ListItem["owshiddenversion"];
						if (((!(obj is int)) ? Convert.ToInt32(obj, CultureInfo.InvariantCulture) : ((int)obj)).ToString(CultureInfo.InvariantCulture) != SPRequestParameterUtility.GetValue<string>(base.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form))
						{
							m_conflict = true;
							SPPageStateControl current = SPPageStateControl.GetCurrent(this);
							if (current != null)
							{
								current.IsPageSaveConflict = true;
							}
							m_controlMode = SPControlMode.Edit;
						}
					}
					if (IsV4RTE && PageNameChanged)
					{
						string text = NewPageName + ".aspx";
						string text2 = null;
						SPListItem listItem = ListItem;
						if (listItem != null)
						{
							SPFile file = listItem.File;
							if (file != null)
							{
								text2 = SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath);
								text2 = "/" + SPUtility.GetUrlDirectory(text2);
								text2 = text2 + "/" + text;
							}
						}
						string errorMessage;
						if (text2 == null)
						{
							errorMessage = SPResource.GetString("UnknownError");
							m_pageNameValidated = false;
						}
						else
						{
							m_pageNameValidated = SPUtility.ValidateWikiPageName(text2, NewPageName, listItem.Web, out errorMessage);
						}
						if (!m_pageNameValidated)
						{
							m_controlMode = SPControlMode.Edit;
							SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiPageNameEditor_FailedValidation", "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage) + "');");
						}
					}
				}
				if (WikiField == null)
				{
					m_controlMode = SPControlMode.Display;
				}
				else
				{
					WikiField.ControlMode = m_controlMode.Value;
				}
			}
			else
			{
				m_controlMode = SPControlMode.Display;
				EmbeddedFormField embeddedFormField = WikiField as EmbeddedFormField;
				if (WikiField != null && IsEditModeDeterminedByFormOrQueryString && (embeddedFormField == null || string.IsNullOrEmpty(embeddedFormField.Content) || SPRequestParameterUtility.QueryStringEquals(base.Request, "WikiMergeTarget", "true", StringComparison.Ordinal)))
				{
					m_pageCommand = WikiPageCommand.Edit;
					m_controlMode = SPControlMode.Edit;
					WikiField.ControlMode = SPControlMode.Edit;
					EditPage();
				}
			}
			SPPageContentManager.RegisterHiddenField(DeltaPage.FilterControl(this), "_wikiPageMode", (m_controlMode.Value == SPControlMode.Edit) ? "Edit" : "");
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiIsEditMode", "ExecuteOrDelayUntilScriptLoaded(\r\n    function()\r\n    {\r\n        SP.Ribbon.PageState.PageStateHandler.EnableSaveBeforeNavigate(" + ((SPControlMode.Edit == m_controlMode.Value) ? "true" : "false") + ");\r\n    },\r\n\"sp.ribbon.js\");");
		}
	}

	private void SetupRibbonTabs(SPRibbon ribbon)
	{
		SPWebPartManager sPWebPartManager = WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager;
		bool flag = ControlMode == SPControlMode.Edit;
		bool flag2 = sPWebPartManager?.InDesignMode ?? false;
		if (flag)
		{
			if (flag2)
			{
				ribbon.MakeWikiTabsAvailable();
			}
			else
			{
				ribbon.MakeWikiTabsAvailable();
			}
			ribbon.TrimById("Ribbon.WebPartPage", "WSSWebPartPage");
			ribbon.TrimById("Ribbon.WebPartInsert.Tab", "WSSWebPartPage");
			TrimLibraryPermissionsIfV15OrLater(ribbon);
			ribbon.SetInitialTabId("Ribbon.EditingTools.CPEditTab", "WSSWikiPage");
			ribbon.MakeContextualGroupInitiallyVisible("Ribbon.EditingTools", "WSSWikiPage");
			ribbon.IgnoreActiveTabOnPostBack = true;
			ribbon.Minimized = false;
		}
		else if (flag2)
		{
			ribbon.TrimById("Ribbon.WikiPageTab", "WSSWikiPage");
		}
		else
		{
			ribbon.MakeWikiTabsAvailable();
			ribbon.TrimById("Ribbon.WebPartPage", "WSSWebPartPage");
			TrimLibraryPermissionsIfV15OrLater(ribbon);
		}
		ribbon.MakeTabAvailable("Ribbon.WebPartOption", "WSSWikiPage");
		ribbon.DisableVisibilityContext("WSSPageStateVisibilityContext");
		if (!SPPageManager.BrowserAlertsEnabled())
		{
			ribbon.TrimById("Ribbon.WikiPageTab.Share.AlertMe");
		}
	}

	private void TrimLibraryPermissionsIfV15OrLater(SPRibbon ribbon)
	{
		if (Web.UIVersion > 4)
		{
			ribbon.TrimById("Ribbon.WikiPageTab.LibrarySettings.LibraryPermissions", "WSSWikiPage");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		using (new SPMonitoredScope("Wiki Edit OnPreRender", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (PageFolderName != null && SPResourcePath.GetDecodedUrlOrDefault(ListItem.ParentList.RootFolder.Path) == "SitePages")
			{
				PageFolderName.Visible = false;
			}
			ScriptManager current = ScriptManager.GetCurrent(Page);
			if (WikiField != null && ControlMode == SPControlMode.Edit)
			{
				WikiField.Focus();
			}
			SPPageContentManager.RegisterClientScriptBlock(DeltaPage.FilterControl(this), typeof(WikiEditPage), "pageScript", "\r\nfunction _markElemForSaving(elemId)\r\n{\r\n    if (typeof(_spWikiRteElemIds) == 'undefined' || _spWikiRteElemIds == null)\r\n    {\r\n        _spWikiRteElemIds = new Object();\r\n    }\r\n    _spWikiRteElemIds[elemId] = true;\r\n}\r\n\r\nfunction _saveMarkedElems()\r\n{\r\n    if (typeof(_spWikiRteElemIds) != 'undefined' && _spWikiRteElemIds != null)\r\n    {\r\n        for (elemId in _spWikiRteElemIds)\r\n        {\r\n            RTE.RichTextEditor.transferContentsToInputField(elemId, true);\r\n        }\r\n    }\r\n}\r\n");
			SPRibbon current2 = SPRibbon.GetCurrent(Page);
			if (current2 != null)
			{
				SetupRibbonTabs(current2);
			}
			if (current == null || !current.IsInAsyncPostBack)
			{
				if (PlaceHolderWebDescription != null)
				{
					PlaceHolderWebDescription.Visible = SPContext.Current.IsWebWelcomePage;
				}
				SPListItem listItem = ListItem;
				if (current2 != null)
				{
					string format = "\r\nExecuteOrDelayUntilScriptLoaded(\r\nfunction()\r\n{{\r\nvar initInfo = \r\n{{\r\nitemPermMasks: {{High: {0}, Low: {1} }},\r\nlistPermMasks: {{High: {2}, Low: {3} }},\r\nlistId: \"{4}\",\r\nitemId: {5},\r\neditable: {6},\r\neditMode: {7},\r\npostbackScript: \"{8}\",\r\nmissingRequiredFields: {9},\r\nconflictMergeTargetStatusHtml: {10}\r\n}};\r\nSP.Ribbon.WikiPageComponent.registerWithPageManager(initInfo);\r\n}},\r\n\"sp.ribbon.js\");\r\nfunction _wikiCallback(arg, successCallback, context, errorCallback)\r\n{{\r\n    {11}\r\n    {12};\r\n}}\r\n";
					format = string.Format(CultureInfo.InvariantCulture, format, (ulong)listItem.EffectiveBasePermissionsForUI >> 32, (ulong)(listItem.EffectiveBasePermissionsForUI & (SPBasePermissions)4294967295uL), (ulong)listItem.ParentList.EffectiveBasePermissionsForUI >> 32, (ulong)(listItem.ParentList.EffectiveBasePermissionsForUI & (SPBasePermissions)4294967295uL), listItem.ParentList.ID.ToString("D"), listItem.ID, SiteActions.ShouldShowEditPageMenuItem(Page) ? "true" : "false", (m_controlMode.Value == SPControlMode.Edit) ? "true" : "false", SPHttpUtility.EcmaScriptStringLiteralEncode(base.ClientScript.GetPostBackEventReference(this, "PageCommand")), listItem.MissingRequiredFields ? "true" : "false", SPRequestParameterUtility.QueryStringEquals(base.Request, "WikiMergeTarget", "true", StringComparison.Ordinal) ? ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("WikiSaveConflictMergeChangesTarget")) + "'") : "null", "__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();", base.ClientScript.GetCallbackEventReference(this, "arg", "successCallback", "context", "errorCallback", useAsync: true));
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiPageComponentInit", format);
				}
			}
			SPPageContentManager.RegisterHiddenField(DeltaPage.FilterControl(this), "_wikiPageCommand", "");
			RegisterRevertContentStreamStatusIfNecessary();
			HandlePageCommandOnPreRender();
			RegisterItemVersion();
			RegisterWebkitUserAgent(this);
			base.OnPreRender(e);
		}
	}

	private static void RegisterWebkitUserAgent(Page page)
	{
		ScriptManager current = ScriptManager.GetCurrent(page);
		if (current == null || !current.IsInAsyncPostBack)
		{
			SPPageContentManager.RegisterStartupScript(page, typeof(WikiEditPage), "WebkitScript", "\r\nif(typeof(Sys) != 'undefined' && Sys.Browser.agent == Sys.Browser.Safari && navigator.userAgent.indexOf('AppleWebKit/') > -1)\r\n{\r\n  Sys.Browser.AppleWebKit = {};\r\n  Sys.Browser.version = parseFloat(navigator.userAgent.match(/ AppleWebKit\\/(\\d+(\\.\\d+)?)/)[1]);\r\n  Sys.Browser.agent = Sys.Browser.AppleWebKit;\r\n}\r\n");
		}
	}

	private void RegisterItemVersion()
	{
		if (ListItem == null)
		{
			return;
		}
		if (SaveConflict)
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form);
			if (!string.IsNullOrEmpty(value))
			{
				SPPageContentManager.RegisterHiddenField(DeltaPage.FilterControl(this), SPPageStateContext.AuthoringItemFormField, value);
			}
		}
		else
		{
			object obj = ListItem["owshiddenversion"];
			int num = ((!(obj is int)) ? Convert.ToInt32(obj, CultureInfo.InvariantCulture) : ((int)obj));
			ScriptManager.RegisterHiddenField(this, SPPageStateContext.AuthoringItemFormField, num.ToString(CultureInfo.InvariantCulture));
		}
	}

	private void HandlePageCommandOnPreRender()
	{
		if (ControlMode == SPControlMode.Edit && WikiField != null && IsV4RTE && WikiField.ChildControl is RichTextField richTextField)
		{
			V4RTEClientId = richTextField.V4RTEClientId;
		}
		switch (m_pageCommand)
		{
		case WikiPageCommand.SaveAndStopEditing:
		case WikiPageCommand.StopEditing:
			if (IsV4RTE && !string.IsNullOrEmpty(V4RTEClientId) && ControlMode == SPControlMode.Display)
			{
				string format = "if (window.RTE && window.RTE.Canvas && window.RTE.Canvas.revertWikiRegion){{\r\n    window.RTE.Canvas.revertWikiRegion('{0}');\r\n    }}\r\nif (typeof(_spWikiRteElemIds) != 'undefined')\r\n    _spWikiRteElemIds = null;\r\n    ";
				format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(V4RTEClientId) });
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "revertToReadScript", format);
			}
			if (ControlMode == SPControlMode.Display)
			{
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "revertToReadScriptWikiComponent", "\r\nif (window.SP && window.SP.Ribbon && window.SP.Ribbon.WikiPageComponent && window.SP.Ribbon.WikiPageComponent.get_instance())\r\n    window.SP.Ribbon.WikiPageComponent.get_instance().revertToRead();\r\n");
			}
			break;
		}
	}

	private void RegisterRevertContentStreamStatusIfNecessary()
	{
		if (ControlMode != SPControlMode.Display)
		{
			return;
		}
		SPContext current = SPContext.Current;
		if (current.ContextPageInfo == null || current.ContextPageInfo.GhostedPage || ListItem == null || ListItem.File == null || ListItem.File.CustomizedPageStatus != SPCustomizedPageStatus.Customized)
		{
			return;
		}
		string urlEncodedUrl = base.ClientScript.GetPostBackClientHyperlink(this, "RevertContentStream");
		if (WikiField != null)
		{
			SPListItem listItem = ListItem;
			if (!listItem.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) || (listItem.File != null && listItem.File.Properties["HidePageUnghostMessageV4"] != null && string.Compare(listItem.File.Properties["HidePageUnghostMessageV4"].ToString(), "true", StringComparison.OrdinalIgnoreCase) == 0))
			{
				urlEncodedUrl = null;
			}
		}
		string script = BuildRevertContentStreamStatusScript(urlEncodedUrl);
		SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "unghostWarning", script);
	}

	internal static string BuildRevertContentStreamStatusScript(string urlEncodedUrl)
	{
		string text = SPHttpUtility.HtmlEncode(SPResource.GetString("WikiPageCustomized"));
		if (!string.IsNullOrEmpty(urlEncodedUrl))
		{
			text = text + " <a onclick=\"return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("RevertPageToTemplateWarning")) + SPHttpUtility.EcmaScriptStringLiteralEncode("\n\n") + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("RevertPageToTemplateConfirm")) + "');\" href='" + SPHttpUtility.HtmlEncode(urlEncodedUrl) + "'>" + SPHttpUtility.HtmlEncode(SPResource.GetString("RevertPageToTemplate")) + "</a>";
		}
		return "ExecuteOrDelayUntilScriptLoaded(function(){var statusId = addStatus('','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');setStatusPriColor(statusId, 'yellow');}, 'core.js');";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRenderComplete(EventArgs e)
	{
		using (new SPMonitoredScope("Wiki Edit OnPreRenderComplete", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (m_controlMode == SPControlMode.Edit)
			{
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiEditPage", "if (typeof(_spRteScriptLoaded) != 'undefined' && _spRteScriptLoaded) \r\n                              RTE.Canvas.setInitialFocus();\r\n                          if (typeof(SelectRibbonTab) != 'undefined') \r\n                              SelectRibbonTab('Ribbon.EditingTools.CPEditTab', true);");
			}
			base.OnPreRenderComplete(e);
		}
	}

	internal static bool DoesWikiHaveOtherProperties(SPFieldCollection allFields)
	{
		bool result = false;
		int count = allFields.Count;
		for (int i = 0; i < count; i++)
		{
			SPField field = allFields[i];
			if (!IsFieldExcluded(field))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static bool IsFieldExcluded(SPField field)
	{
		if ("FileLeafRef" == field.InternalName || "WikiField" == field.InternalName)
		{
			return true;
		}
		if (field.Hidden || field.Type == SPFieldType.Attachments || (field.ReadOnlyField && field.Type != SPFieldType.Calculated))
		{
			if (field.Type == SPFieldType.Lookup)
			{
				SPFieldLookup sPFieldLookup = field as SPFieldLookup;
				if (sPFieldLookup.CountRelated)
				{
					return false;
				}
				if (sPFieldLookup.IsDependentLookup)
				{
					return false;
				}
			}
			return true;
		}
		if (field.Type == SPFieldType.PageSeparator)
		{
			return true;
		}
		if (field.InternalName == "ContentType")
		{
			return true;
		}
		return false;
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		SavePageResult savePageResult = SavePageResult.None;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WikiSave", TaggingUtilities.ReserveTag(4784605u), TaggingUtilities.ReserveTag(4784606u), TaggingUtilities.ReserveTag(4784608u)))
		{
			try
			{
				savePageResult = SavePage(WikiSaveMode.SaveAndStopEditing);
				if (savePageResult == SavePageResult.Succeeded)
				{
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4784607u), savePageResult.ToString());
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw ex;
			}
		}
		ScriptManager current = ScriptManager.GetCurrent(this);
		if (savePageResult == SavePageResult.Succeeded && current != null && ListItem != null && ListItem.File != null)
		{
			if (current.IsInAsyncPostBack)
			{
				string script = "window.location='" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(SPResourcePath.GetDecodedUrlOrDefault(ListItem.File.ServerRelativePath), allowHashParameter: false)) + "';";
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "RedirectPage", script);
				return;
			}
			SPRedirectFlags sPRedirectFlags = SPRedirectFlags.Default;
			HttpBrowserCapabilities browser = Context.Request.Browser;
			string userAgent = Context.Request.UserAgent;
			if (browser.Browser == "IE" && (browser.MajorVersion == 8 || userAgent.Contains("Trident/4.0")))
			{
				sPRedirectFlags |= SPRedirectFlags.ForceNonMDSRedirect;
			}
			SPUtility.Redirect(ListItem.File.ServerRelativePath, sPRedirectFlags, Context);
		}
		else
		{
			RegisterPageStateUpdateScript();
		}
	}

	internal void SaveBeforeNavigate()
	{
		if (SaveConflict)
		{
			throw new SPException(SPResource.GetString("PageStateSaveConflict"));
		}
		SavePage(WikiSaveMode.SaveAndStopEditing);
	}

	internal void SavePageContent(bool overwriteVersion)
	{
		if (m_conflict)
		{
			throw new SPException(SPResource.GetString("PageStateSaveConflict"));
		}
		if (WikiField != null && WikiField.ChildControl is RichTextField richTextField)
		{
			richTextField.SaveWebPartsAndUpdateRichTextField(overwriteVersion);
		}
	}

	private SavePageResult SavePage(WikiSaveMode saveMode)
	{
		return SavePage(saveMode, null);
	}

	private SavePageResult SavePage(WikiSaveMode saveMode, StringBuilder sbStartupScript)
	{
		if (IsSaving)
		{
			return SavePageResult.None;
		}
		IsSaving = true;
		if (!m_conflict && this.Saving != null)
		{
			this.Saving(this, new WikiPageEventArgs());
		}
		if (PageNameChanged && !m_pageNameValidated)
		{
			SetPageToEditMode();
			IsSaving = false;
			return SavePageResult.None;
		}
		SPListItem listItem = ListItem;
		bool flag = false;
		if (!m_conflict)
		{
			if (WikiField.ChildControl is RichTextField richTextField)
			{
				if (PageNameChanged && listItem != null)
				{
					listItem["FileLeafRef"] = NewPageName + ".aspx";
				}
				bool overwriteVersion = false;
				string scriptLiteralToEncode = null;
				try
				{
					richTextField.SaveWebPartsAndUpdateRichTextField(overwriteVersion);
					flag = true;
					ULS.SendTraceTag(3539659u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "FeatureUsageEvent: The wiki page is saved");
				}
				catch (Exception e)
				{
					scriptLiteralToEncode = SPUtility.GetErrorMessageFromException(e, renderForEdit: false, WebPartPageResource.GetString("GenericErrorText"), out var _);
					flag = false;
				}
				if (PageNameChanged)
				{
					SPFile file = listItem.File;
					if (file == null)
					{
						throw new FileNotFoundException(SPResource.GetString("FileNotFound"));
					}
					SPUtility.Redirect(file.ServerRelativePath, SPRedirectFlags.Default, Context);
					base.Response.End();
					IsSaving = false;
					if (!flag)
					{
						return SavePageResult.Failed;
					}
					return SavePageResult.Succeeded;
				}
				if (!flag)
				{
					SetPageToEditMode();
					string text = "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "');";
					if (sbStartupScript != null)
					{
						sbStartupScript.Append(text);
					}
					else
					{
						SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "savedFailedScript", text);
					}
				}
				else
				{
					if (sbStartupScript != null)
					{
						sbStartupScript.Append("if (window.RTE && window.RTE.DirtyBitManager) window.RTE.DirtyBitManager.cleanRTE();");
					}
					else
					{
						SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "SuccessSavedPage", "if (window.RTE && window.RTE.DirtyBitManager) window.RTE.DirtyBitManager.cleanRTE();\r\n");
					}
					switch (saveMode)
					{
					case WikiSaveMode.SaveAndContinue:
						SetPageToEditMode();
						break;
					case WikiSaveMode.SaveAndStopEditing:
					{
						btnWikiSave.Visible = false;
						btnWikiEdit.Visible = true;
						if (updatePanel != null)
						{
							updatePanel.Update();
						}
						if (SPUtility.ContextCompatibilityLevel < 15)
						{
							panelZone.Update();
						}
						string initWpcmScript = GetInitWpcmScript(WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager, reset: true);
						if (!string.IsNullOrEmpty(initWpcmScript))
						{
							SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "ResetWpcm", "ExecuteOrDelayUntilScriptLoaded(function(){" + initWpcmScript + "},'wpcm.js');");
						}
						break;
					}
					default:
						IsSaving = false;
						throw new InvalidOperationException();
					}
				}
			}
		}
		else
		{
			SetPageToEditMode();
			string text2 = BuildWikiPopupConflictScript((saveMode == WikiSaveMode.SaveAndContinue) ? "PageStateGroupSave" : "PageStateGroupSaveAndStop");
			if (sbStartupScript != null)
			{
				sbStartupScript.Append("ExecuteOrDelayUntilBodyLoaded(function(){" + text2 + "});");
			}
			else
			{
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "rte_popupConflict", "ExecuteOrDelayUntilBodyLoaded(function(){" + text2 + "});");
			}
		}
		IsSaving = false;
		if (!flag)
		{
			return SavePageResult.Failed;
		}
		return SavePageResult.Succeeded;
	}

	internal string BuildWikiPopupConflictScript(string overwriteCommandId)
	{
		try
		{
			SPReliabilityMonitorBase.WriteStartTag(4784610u, "User encountered conflict (another used saved before him) while saving wiki");
			int num = (int)ListItem["owshiddenversion"];
			string overwriteScript = "if (document.getElementById('SPPageStateContext_PreviousAuthoringVersion') != null) document.getElementById('SPPageStateContext_PreviousAuthoringVersion').value = " + num.ToString(CultureInfo.InvariantCulture) + "; CommandUIExecuteCommand('" + SPHttpUtility.EcmaScriptStringLiteralEncode(overwriteCommandId) + "');";
			string discardScript = "CommandUIExecuteCommand('PageStateGroupDontSaveAndStop');";
			string mergeConflictTargetPageUrl = MergeConflictTargetPageUrl;
			string result = SPPageStateControl.BuildSaveConflictDialogScript(ListItem, mergeConflictTargetPageUrl, discardScript, overwriteScript);
			SPReliabilityMonitorBase.WriteSuccessTag(4784611u, "User encountered conflict (another used saved before him) while saving wiki");
			return result;
		}
		catch (Exception ex)
		{
			string text = "Unknown exception during handling wiki save conflict: " + ex.Message;
			SPReliabilityMonitorBase.WriteFailureTag(4784640u, text);
			ULS.SendTraceTag(4784641u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			throw ex;
		}
	}

	protected void BtnEdit_Click(object sender, EventArgs e)
	{
		try
		{
			SPReliabilityMonitorBase.WriteStartTag(4784642u, "Edit wiki page");
			EditPage();
			RegisterPageStateUpdateScript();
			SPReliabilityMonitorBase.WriteSuccessTag(4784643u, "Edit wiki page");
		}
		catch (Exception ex)
		{
			string text = "Unknown exception during editing wiki: " + ex.Message;
			SPReliabilityMonitorBase.WriteFailureTag(4784644u, text);
			ULS.SendTraceTag(4784645u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
			throw ex;
		}
	}

	private void RegisterPageStateUpdateScript()
	{
		SPPageStateControl current = SPPageStateControl.GetCurrent(this);
		if (current != null)
		{
			string stateUpdateScript = current.GetStateUpdateScript();
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "PageStateUpdate", stateUpdateScript);
		}
	}

	private void EditPage()
	{
		SPListItem listItem = ListItem;
		SPList parentList = listItem.ParentList;
		if ((parentList.ForceCheckout || listItem.MissingRequiredFields) && !SPUtility.IsCheckedOut(listItem))
		{
			listItem.File.CheckOut();
			listItem.File.Update();
			listItem.DirtyItem();
		}
		if (this.updatePanel != null)
		{
			this.updatePanel.Update();
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			panelZone.Update();
		}
		WebPartAdder current = WebPartAdder.GetCurrent(this);
		if (current != null)
		{
			Control parent = current.Parent;
			UpdatePanel updatePanel = null;
			while (parent != null && parent != base.Form)
			{
				updatePanel = parent as UpdatePanel;
				if (updatePanel != null)
				{
					break;
				}
				parent = parent.Parent;
			}
			if (updatePanel != null && updatePanel.ID == "WebPartAdderUpdatePanel")
			{
				updatePanel.Update();
			}
		}
		SetPageToEditMode();
	}

	protected void BtnRevert_Click(object sender, EventArgs e)
	{
		ScriptManager current = ScriptManager.GetCurrent(this);
		if (current != null && !current.IsInAsyncPostBack && ListItem != null && ListItem.File != null)
		{
			SPUtility.Redirect(ListItem.File.ServerRelativePath, SPRedirectFlags.Default, Context);
			return;
		}
		btnWikiSave.Visible = false;
		btnWikiEdit.Visible = true;
		if (updatePanel != null)
		{
			updatePanel.Update();
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			panelZone.Update();
		}
		RegisterPageStateUpdateScript();
	}

	private void SetPageToEditMode()
	{
		if (btnWikiSave != null)
		{
			btnWikiSave.Text = WebPartPageResource.GetString("Apply");
			btnWikiSave.Visible = true;
		}
		if (btnWikiEdit != null)
		{
			btnWikiEdit.Visible = false;
		}
		if (SPUtility.ContextCompatibilityLevel > 14)
		{
			SPPageContentManager.RegisterStartupScript(this, typeof(WikiEditPage), "wikiWorkspaceResizedEvent", "setTimeout(CallWorkspaceResizedEventHandlers, 0);");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		using (new SPMonitoredScope("Wiki Edit OnLoad", TraceSeverity.Verbose, new SPSqlQueryCounter(4), new SPRequestUsageCounter(0)))
		{
			base.OnLoad(e);
			SPPageStateControl sPPageStateControl = new SPPageStateControl();
			Page.Controls.Add(sPPageStateControl);
			if (m_conflict)
			{
				sPPageStateControl.IsPageSaveConflict = true;
			}
			if (btnWikiSave != null)
			{
				btnWikiSave.Visible = Web.UIVersion > 3;
			}
			if (btnWikiEdit != null)
			{
				btnWikiEdit.Visible = Web.UIVersion > 3;
			}
			if (WikiMiniConsole != null)
			{
				WikiMiniConsole.Visible = Web.UIVersion < 4;
			}
			if (IsV4RTE)
			{
				if (SPRibbon.GetCurrent(this) != null)
				{
					SPRibbon.GetCurrent(this).CommandUIVisible = true;
				}
				if (WikiField != null && WikiField.ChildControl != null)
				{
					WikiField.ChildControl.DisableInputFieldLabel = true;
				}
				if (!Page.IsPostBack || (SPUtility.IsCompatibilityLevel15Up && m_pageCommand == WikiPageCommand.Edit))
				{
					SetupWikiPageNameEditor();
				}
				ScriptManager current = ScriptManager.GetCurrent(Page);
				if (current == null || !current.IsInAsyncPostBack)
				{
					ScriptManager.RegisterOnSubmitStatement(DeltaPage.FilterControl(this), typeof(WikiEditPage), "saveMarkedElems", "_saveMarkedElems()");
				}
			}
			if (SPUtility.ContextCompatibilityLevel < 15 && wikiPageNameDisplay != null && SPContext.Current.IsWebWelcomePage)
			{
				wikiPageNameDisplay.Controls.Clear();
				wikiPageNameDisplay.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(SPResource.GetString("SitePageWelcomePageDisplayName"))));
			}
			if (btnWikiSave != null && btnWikiSave.Visible)
			{
				btnWikiSave.Click += BtnSave_Click;
			}
			if (btnWikiEdit != null && btnWikiEdit.Visible)
			{
				btnWikiEdit.Click += BtnEdit_Click;
			}
		}
	}

	private void SetupWikiPageNameEditor()
	{
		if (!string.IsNullOrEmpty(OldPageName) && wikiPageNameEditTextBox != null)
		{
			wikiPageNameEditTextBox.Text = OldPageName;
		}
		if (!SPContext.Current.IsWebWelcomePage && wikiPageNameDisplay != null && wikiPageNameEdit != null && wikiPageNameEditTextBox != null)
		{
			string script = "\r\nif (typeof(_spWikiPageNameEditorFlag) == 'undefined' || !_spWikiPageNameEditorFlag)\r\n{\r\n_spWikiPageNameEditorFlag = true;\r\n_spWikiPageNameDisplayElemId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(wikiPageNameDisplay.ClientID) + "';\r\n_spWikiPageNameEditElemId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(wikiPageNameEdit.ClientID) + "';\r\n_spWikiPageNameEditTextBoxId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(wikiPageNameEditTextBox.ClientID) + "';\r\n}\r\n";
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiPageNameInPlaceEditor", script);
		}
	}

	internal static string GetInitWpcmScript(SPWebPartManager webpartManager, bool reset)
	{
		if (webpartManager == null)
		{
			return null;
		}
		WebPartZone webPartZone = webpartManager.FindWikiWebPartZone();
		if (webPartZone == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var _wpcmInitInfo = new Object(); _wpcmInitInfo.webpartGuids = [");
		bool flag = false;
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in webPartZone.WebParts)
		{
			if (flag)
			{
				stringBuilder.Append(",");
			}
			else
			{
				flag = true;
			}
			string text = Utility.IDToStorageKey(webPart.ID).ToString();
			stringBuilder.Append("'" + text + "'");
		}
		stringBuilder.Append("];InitWpcm(_wpcmInitInfo, ");
		stringBuilder.Append(reset ? "true" : "false");
		stringBuilder.Append(");");
		return stringBuilder.ToString();
	}

	private void RevertContentStream()
	{
		SPListItem listItem = ListItem;
		listItem.File.RevertContentStream();
		SPUtility.Redirect(listItem.File.ServerRelativePath, SPRedirectFlags.Default, Context);
	}

	public static void InsertWebPartIntoWikiPage(SPFile wikiFile, System.Web.UI.WebControls.WebParts.WebPart webpart, int position)
	{
		if (wikiFile == null)
		{
			throw new ArgumentNullException("wikiFile");
		}
		if (webpart == null)
		{
			throw new ArgumentNullException("webpart");
		}
		string text = (string)wikiFile.Item["WikiField"];
		if (position < 0)
		{
			throw new ArgumentOutOfRangeException("position");
		}
		if (text != null && position > text.Length)
		{
			throw new ArgumentOutOfRangeException("position");
		}
		SPLimitedWebPartManager limitedWebPartManager = wikiFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
		Guid storageKey = Guid.NewGuid();
		string iD = Utility.StorageKeyToID(storageKey);
		webpart.ID = iD;
		limitedWebPartManager.AddWebPart(webpart, "wpz", 0);
		string text2 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-rtestate-read ms-rte-wpbox\" contentEditable=\"false\"><div class=\"ms-rtestate-read {0}\" id=\"div_{0}\"></div><div style='display:none' id=\"vid_{0}\"/></div>", new object[1] { storageKey.ToString("D") });
		text = ((text != null) ? text.Insert(position, text2) : text2);
		wikiFile.Item["WikiField"] = text;
		wikiFile.Item.Update();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "PageCommand")
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "_wikiPageCommand", SPRequestParameterSource.Form);
			if (value == "PageStateGroupRevert")
			{
				BtnRevert_Click(this, EventArgs.Empty);
			}
			else if (value == "PageStateGroupSaveAndStop")
			{
				BtnSave_Click(this, EventArgs.Empty);
			}
		}
		else if (eventArgument == "RevertContentStream")
		{
			RevertContentStream();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			if (m_callbackEventArgument == "PageStateGroupSave")
			{
				SPReliabilityMonitorBase.WriteStartTag(4784646u, "User has clicked 'Save and Contunie' on a wiki page");
				SavePageResult savePageResult = SavePage(WikiSaveMode.SaveAndContinue, stringBuilder);
				if (!m_conflict && savePageResult == SavePageResult.Succeeded)
				{
					object obj = ListItem["owshiddenversion"];
					int num = ((!(obj is int)) ? Convert.ToInt32(obj, CultureInfo.InvariantCulture) : ((int)obj));
					stringBuilder.Append("document.getElementById('" + SPPageStateContext.AuthoringItemFormField + "').value = '" + num.ToString(CultureInfo.InvariantCulture) + "';");
				}
				stringBuilder.Append(GetInitWpcmScript(WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager, reset: false));
			}
			SPReliabilityMonitorBase.WriteSuccessTag(4784647u, "User has clicked 'Save and Contunie' on a wiki page");
		}
		catch (Exception e)
		{
			Exception exceptionUsedForMessage;
			string errorMessageFromException = SPUtility.GetErrorMessageFromException(e, renderForEdit: false, WebPartPageResource.GetString("GenericErrorText"), out exceptionUsedForMessage);
			SPReliabilityMonitorBase.WriteFailureTag(4784648u, errorMessageFromException);
			ULS.SendTraceTag(4784649u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, errorMessageFromException);
			stringBuilder.Append("alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessageFromException) + "');");
		}
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		m_callbackEventArgument = eventArgument;
	}
}

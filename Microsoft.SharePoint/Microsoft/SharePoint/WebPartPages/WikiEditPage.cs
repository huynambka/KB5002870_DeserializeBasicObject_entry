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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FD8 RID: 12248
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class WikiEditPage : WebPartPage, IPostBackEventHandler, ICallbackEventHandler
	{
		// Token: 0x140000D6 RID: 214
		// (add) Token: 0x0601DA44 RID: 121412 RVA: 0x00A37BC8 File Offset: 0x00A35DC8
		// (remove) Token: 0x0601DA45 RID: 121413 RVA: 0x00A37C00 File Offset: 0x00A35E00
		public event EventHandler<WikiPageEventArgs> Saving;

		// Token: 0x17009865 RID: 39013
		// (get) Token: 0x0601DA46 RID: 121414 RVA: 0x00A37C35 File Offset: 0x00A35E35
		private static SPWeb Web
		{
			get
			{
				return SPControl.GetContextWeb(HttpContext.Current);
			}
		}

		// Token: 0x17009866 RID: 39014
		// (get) Token: 0x0601DA47 RID: 121415 RVA: 0x00A37C41 File Offset: 0x00A35E41
		private bool IsV4RTE
		{
			get
			{
				return WikiEditPage.Web.UIVersion > 3;
			}
		}

		// Token: 0x17009867 RID: 39015
		// (get) Token: 0x0601DA48 RID: 121416 RVA: 0x00A37C50 File Offset: 0x00A35E50
		// (set) Token: 0x0601DA49 RID: 121417 RVA: 0x00A37C67 File Offset: 0x00A35E67
		private string V4RTEClientId
		{
			get
			{
				return this.ViewState["V4RTEClientId"] as string;
			}
			set
			{
				this.ViewState["V4RTEClientId"] = value;
			}
		}

		// Token: 0x17009868 RID: 39016
		// (get) Token: 0x0601DA4A RID: 121418 RVA: 0x00A37C7A File Offset: 0x00A35E7A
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

		// Token: 0x17009869 RID: 39017
		// (get) Token: 0x0601DA4B RID: 121419 RVA: 0x00A37CB8 File Offset: 0x00A35EB8
		private string OldPageName
		{
			get
			{
				if (!this.m_oldPageNameSet)
				{
					SPListItem listItem = this.ListItem;
					object obj = ((listItem == null) ? null : listItem["BaseName"]);
					this.m_oldPageName = ((obj == null) ? null : ((string)obj));
					this.m_oldPageNameSet = true;
				}
				return this.m_oldPageName;
			}
		}

		// Token: 0x1700986A RID: 39018
		// (get) Token: 0x0601DA4C RID: 121420 RVA: 0x00A37D08 File Offset: 0x00A35F08
		private string NewPageName
		{
			get
			{
				if (!this.m_newPageNameSet)
				{
					if (this.wikiPageNameEditTextBox != null)
					{
						string text = this.wikiPageNameEditTextBox.ClientID.Replace("_", "$");
						this.m_newPageName = SPRequestParameterUtility.GetValue<string>(base.Request, text, SPRequestParameterSource.Form);
						if (!string.IsNullOrEmpty(this.m_newPageName))
						{
							this.m_newPageName = this.m_newPageName.Trim();
						}
					}
					else
					{
						this.m_newPageName = this.OldPageName;
					}
					this.m_newPageNameSet = true;
				}
				return this.m_newPageName;
			}
		}

		// Token: 0x1700986B RID: 39019
		// (get) Token: 0x0601DA4D RID: 121421 RVA: 0x00A37D8C File Offset: 0x00A35F8C
		private bool PageNameChanged
		{
			get
			{
				if (this.m_pageNameChanged == null)
				{
					this.m_pageNameChanged = new bool?(!SPUtility.StsCompareStrings(this.OldPageName, this.NewPageName));
				}
				return this.m_pageNameChanged.Value;
			}
		}

		// Token: 0x1700986C RID: 39020
		// (get) Token: 0x0601DA4E RID: 121422 RVA: 0x00A37DC5 File Offset: 0x00A35FC5
		private SPListItem ListItem
		{
			get
			{
				if (this.WikiField != null)
				{
					return this.WikiField.ListItem;
				}
				return SPContext.Current.ListItem;
			}
		}

		// Token: 0x0601DA4F RID: 121423 RVA: 0x00A37DE8 File Offset: 0x00A35FE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (new SPMonitoredScope("Wiki Edit Render", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				base.Render(writer);
			}
		}

		// Token: 0x0601DA50 RID: 121424 RVA: 0x00A37E40 File Offset: 0x00A36040
		protected override void OnInit(EventArgs e)
		{
			using (new SPMonitoredScope("Wiki Edit OnInit", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				base.MaintainScrollPositionOnPostBack = true;
				base.OnInit(e);
				if (this.btnWikiRevert != null)
				{
					this.btnWikiRevert.Click += this.BtnRevert_Click;
				}
				if (this.wikiPageNameEditTextBox != null)
				{
					this.wikiPageNameEditTextBox.MaxLength = SPGlobal.iMaxLengthOfFileNameNoSuffix;
				}
			}
		}

		// Token: 0x1700986D RID: 39021
		// (get) Token: 0x0601DA51 RID: 121425 RVA: 0x00A37ED4 File Offset: 0x00A360D4
		internal SPControlMode ControlMode
		{
			get
			{
				if (this.m_controlMode == null)
				{
					throw new InvalidOperationException();
				}
				return this.m_controlMode.Value;
			}
		}

		// Token: 0x0601DA52 RID: 121426 RVA: 0x00A37EF4 File Offset: 0x00A360F4
		internal static bool IsWikiEditMode(Page page)
		{
			WikiEditPage wikiEditPage = page as WikiEditPage;
			return wikiEditPage != null && wikiEditPage.ControlMode == SPControlMode.Edit;
		}

		// Token: 0x0601DA53 RID: 121427 RVA: 0x00A37F18 File Offset: 0x00A36118
		internal static bool IsWikiAsyncPostback(Page page)
		{
			if (!(page is WikiEditPage))
			{
				return false;
			}
			ScriptManager current = ScriptManager.GetCurrent(page);
			return current != null && current.IsInAsyncPostBack;
		}

		// Token: 0x0601DA54 RID: 121428 RVA: 0x00A37F44 File Offset: 0x00A36144
		private void DeterminePageCommand()
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "_wikiPageCommand", SPRequestParameterSource.Form);
			if ((this.btnWikiRevert != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, this.btnWikiRevert.ClientID.Replace("_", "$"), SPRequestParameterSource.Form))) || value == "PageStateGroupRevert")
			{
				this.m_pageCommand = WikiEditPage.WikiPageCommand.StopEditing;
				return;
			}
			if (this.btnWikiEdit != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, this.btnWikiEdit.ClientID.Replace("_", "$"), SPRequestParameterSource.Form)))
			{
				this.m_pageCommand = WikiEditPage.WikiPageCommand.Edit;
				return;
			}
			if ((this.btnWikiSave != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, this.btnWikiSave.ClientID.Replace("_", "$"), SPRequestParameterSource.Form))) || value == "PageStateGroupSaveAndStop")
			{
				this.m_pageCommand = WikiEditPage.WikiPageCommand.SaveAndStopEditing;
			}
		}

		// Token: 0x0601DA55 RID: 121429 RVA: 0x00A38034 File Offset: 0x00A36234
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInitComplete(EventArgs e)
		{
			using (new SPMonitoredScope("Wiki Edit OnInitComplete", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				base.OnInitComplete(e);
				this.Context.Items["WikiField"] = this.WikiField;
				if (this.Page.IsPostBack)
				{
					this.DeterminePageCommand();
					switch (this.m_pageCommand)
					{
					case WikiEditPage.WikiPageCommand.Edit:
					case WikiEditPage.WikiPageCommand.SaveAndContinue:
						this.m_controlMode = new SPControlMode?(SPControlMode.Edit);
						break;
					case WikiEditPage.WikiPageCommand.SaveAndStopEditing:
						this.m_controlMode = new SPControlMode?(SPControlMode.Edit);
						break;
					case WikiEditPage.WikiPageCommand.StopEditing:
						this.m_controlMode = new SPControlMode?(SPControlMode.Display);
						break;
					default:
						this.m_controlMode = new SPControlMode?(this.IsEditModeDeterminedByFormOrQueryString ? SPControlMode.Edit : SPControlMode.Display);
						break;
					}
					this.m_conflict = false;
					if (this.m_pageCommand != WikiEditPage.WikiPageCommand.StopEditing && this.m_pageCommand != WikiEditPage.WikiPageCommand.Edit)
					{
						if (this.ListItem != null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form)))
						{
							object obj = this.ListItem["owshiddenversion"];
							int num;
							if (obj is int)
							{
								num = (int)obj;
							}
							else
							{
								num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
							}
							if (num.ToString(CultureInfo.InvariantCulture) != SPRequestParameterUtility.GetValue<string>(base.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form))
							{
								this.m_conflict = true;
								SPPageStateControl current = SPPageStateControl.GetCurrent(this);
								if (current != null)
								{
									current.IsPageSaveConflict = true;
								}
								this.m_controlMode = new SPControlMode?(SPControlMode.Edit);
							}
						}
						if (this.IsV4RTE && this.PageNameChanged)
						{
							string text = this.NewPageName + ".aspx";
							string text2 = null;
							SPListItem listItem = this.ListItem;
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
							string @string;
							if (text2 == null)
							{
								@string = SPResource.GetString("UnknownError", new object[0]);
								this.m_pageNameValidated = false;
							}
							else
							{
								this.m_pageNameValidated = SPUtility.ValidateWikiPageName(text2, this.NewPageName, listItem.Web, out @string);
							}
							if (!this.m_pageNameValidated)
							{
								this.m_controlMode = new SPControlMode?(SPControlMode.Edit);
								SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiPageNameEditor_FailedValidation", "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(@string) + "');");
							}
						}
					}
					if (this.WikiField == null)
					{
						this.m_controlMode = new SPControlMode?(SPControlMode.Display);
					}
					else
					{
						this.WikiField.ControlMode = this.m_controlMode.Value;
					}
				}
				else
				{
					this.m_controlMode = new SPControlMode?(SPControlMode.Display);
					EmbeddedFormField embeddedFormField = this.WikiField as EmbeddedFormField;
					if (this.WikiField != null && this.IsEditModeDeterminedByFormOrQueryString && (embeddedFormField == null || string.IsNullOrEmpty(embeddedFormField.Content) || SPRequestParameterUtility.QueryStringEquals(base.Request, "WikiMergeTarget", "true", StringComparison.Ordinal)))
					{
						this.m_pageCommand = WikiEditPage.WikiPageCommand.Edit;
						this.m_controlMode = new SPControlMode?(SPControlMode.Edit);
						this.WikiField.ControlMode = SPControlMode.Edit;
						this.EditPage();
					}
				}
				SPPageContentManager.RegisterHiddenField(DeltaPage.FilterControl(this), "_wikiPageMode", (this.m_controlMode.Value == SPControlMode.Edit) ? "Edit" : "");
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiIsEditMode", "ExecuteOrDelayUntilScriptLoaded(\r\n    function()\r\n    {\r\n        SP.Ribbon.PageState.PageStateHandler.EnableSaveBeforeNavigate(" + ((SPControlMode.Edit == this.m_controlMode.Value) ? "true" : "false") + ");\r\n    },\r\n\"sp.ribbon.js\");");
			}
		}

		// Token: 0x0601DA56 RID: 121430 RVA: 0x00A383F4 File Offset: 0x00A365F4
		private void SetupRibbonTabs(SPRibbon ribbon)
		{
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager;
			bool flag = this.ControlMode == SPControlMode.Edit;
			bool flag2 = spwebPartManager != null && spwebPartManager.InDesignMode;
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
				this.TrimLibraryPermissionsIfV15OrLater(ribbon);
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
				this.TrimLibraryPermissionsIfV15OrLater(ribbon);
			}
			ribbon.MakeTabAvailable("Ribbon.WebPartOption", "WSSWikiPage");
			ribbon.DisableVisibilityContext("WSSPageStateVisibilityContext");
			if (!SPPageManager.BrowserAlertsEnabled())
			{
				ribbon.TrimById("Ribbon.WikiPageTab.Share.AlertMe");
			}
		}

		// Token: 0x0601DA57 RID: 121431 RVA: 0x00A384EE File Offset: 0x00A366EE
		private void TrimLibraryPermissionsIfV15OrLater(SPRibbon ribbon)
		{
			if (WikiEditPage.Web.UIVersion > 4)
			{
				ribbon.TrimById("Ribbon.WikiPageTab.LibrarySettings.LibraryPermissions", "WSSWikiPage");
			}
		}

		// Token: 0x0601DA58 RID: 121432 RVA: 0x00A38510 File Offset: 0x00A36710
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			using (new SPMonitoredScope("Wiki Edit OnPreRender", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				if (this.PageFolderName != null && SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.ParentList.RootFolder.Path) == "SitePages")
				{
					this.PageFolderName.Visible = false;
				}
				ScriptManager current = ScriptManager.GetCurrent(this.Page);
				if (this.WikiField != null && this.ControlMode == SPControlMode.Edit)
				{
					this.WikiField.Focus();
				}
				SPPageContentManager.RegisterClientScriptBlock(DeltaPage.FilterControl(this), typeof(WikiEditPage), "pageScript", "\r\nfunction _markElemForSaving(elemId)\r\n{\r\n    if (typeof(_spWikiRteElemIds) == 'undefined' || _spWikiRteElemIds == null)\r\n    {\r\n        _spWikiRteElemIds = new Object();\r\n    }\r\n    _spWikiRteElemIds[elemId] = true;\r\n}\r\n\r\nfunction _saveMarkedElems()\r\n{\r\n    if (typeof(_spWikiRteElemIds) != 'undefined' && _spWikiRteElemIds != null)\r\n    {\r\n        for (elemId in _spWikiRteElemIds)\r\n        {\r\n            RTE.RichTextEditor.transferContentsToInputField(elemId, true);\r\n        }\r\n    }\r\n}\r\n");
				SPRibbon current2 = SPRibbon.GetCurrent(this.Page);
				if (current2 != null)
				{
					this.SetupRibbonTabs(current2);
				}
				if (current == null || !current.IsInAsyncPostBack)
				{
					if (this.PlaceHolderWebDescription != null)
					{
						this.PlaceHolderWebDescription.Visible = SPContext.Current.IsWebWelcomePage;
					}
					SPListItem listItem = this.ListItem;
					if (current2 != null)
					{
						string text = "\r\nExecuteOrDelayUntilScriptLoaded(\r\nfunction()\r\n{{\r\nvar initInfo = \r\n{{\r\nitemPermMasks: {{High: {0}, Low: {1} }},\r\nlistPermMasks: {{High: {2}, Low: {3} }},\r\nlistId: \"{4}\",\r\nitemId: {5},\r\neditable: {6},\r\neditMode: {7},\r\npostbackScript: \"{8}\",\r\nmissingRequiredFields: {9},\r\nconflictMergeTargetStatusHtml: {10}\r\n}};\r\nSP.Ribbon.WikiPageComponent.registerWithPageManager(initInfo);\r\n}},\r\n\"sp.ribbon.js\");\r\nfunction _wikiCallback(arg, successCallback, context, errorCallback)\r\n{{\r\n    {11}\r\n    {12};\r\n}}\r\n";
						text = string.Format(CultureInfo.InvariantCulture, text, new object[]
						{
							(ulong)(listItem.EffectiveBasePermissionsForUI >> 32),
							(ulong)(listItem.EffectiveBasePermissionsForUI & (SPBasePermissions)(-1)),
							(ulong)(listItem.ParentList.EffectiveBasePermissionsForUI >> 32),
							(ulong)(listItem.ParentList.EffectiveBasePermissionsForUI & (SPBasePermissions)(-1)),
							listItem.ParentList.ID.ToString("D"),
							listItem.ID,
							SiteActions.ShouldShowEditPageMenuItem(this.Page) ? "true" : "false",
							(this.m_controlMode.Value == SPControlMode.Edit) ? "true" : "false",
							SPHttpUtility.EcmaScriptStringLiteralEncode(base.ClientScript.GetPostBackEventReference(this, "PageCommand")),
							listItem.MissingRequiredFields ? "true" : "false",
							SPRequestParameterUtility.QueryStringEquals(base.Request, "WikiMergeTarget", "true", StringComparison.Ordinal) ? ("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("WikiSaveConflictMergeChangesTarget", new object[0])) + "'") : "null",
							"__theFormPostData = \"\";__theFormPostCollection=new Array(); WebForm_OnSubmit();WebForm_InitCallback();_spResetFormOnSubmitCalledFlag();",
							base.ClientScript.GetCallbackEventReference(this, "arg", "successCallback", "context", "errorCallback", true)
						});
						SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiPageComponentInit", text);
					}
				}
				SPPageContentManager.RegisterHiddenField(DeltaPage.FilterControl(this), "_wikiPageCommand", "");
				this.RegisterRevertContentStreamStatusIfNecessary();
				this.HandlePageCommandOnPreRender();
				this.RegisterItemVersion();
				WikiEditPage.RegisterWebkitUserAgent(this);
				base.OnPreRender(e);
			}
		}

		// Token: 0x1700986E RID: 39022
		// (get) Token: 0x0601DA59 RID: 121433 RVA: 0x00A38810 File Offset: 0x00A36A10
		private bool SaveConflict
		{
			get
			{
				bool flag = this.m_conflict;
				if (!flag && SPPageStateControl.GetCurrent(this) != null && SPPageStateControl.GetCurrent(this).IsPageSaveConflict)
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x0601DA5A RID: 121434 RVA: 0x00A38840 File Offset: 0x00A36A40
		private static void RegisterWebkitUserAgent(Page page)
		{
			ScriptManager current = ScriptManager.GetCurrent(page);
			if (current == null || !current.IsInAsyncPostBack)
			{
				SPPageContentManager.RegisterStartupScript(page, typeof(WikiEditPage), "WebkitScript", "\r\nif(typeof(Sys) != 'undefined' && Sys.Browser.agent == Sys.Browser.Safari && navigator.userAgent.indexOf('AppleWebKit/') > -1)\r\n{\r\n  Sys.Browser.AppleWebKit = {};\r\n  Sys.Browser.version = parseFloat(navigator.userAgent.match(/ AppleWebKit\\/(\\d+(\\.\\d+)?)/)[1]);\r\n  Sys.Browser.agent = Sys.Browser.AppleWebKit;\r\n}\r\n");
			}
		}

		// Token: 0x0601DA5B RID: 121435 RVA: 0x00A3887C File Offset: 0x00A36A7C
		private void RegisterItemVersion()
		{
			if (this.ListItem != null)
			{
				if (this.SaveConflict)
				{
					string value = SPRequestParameterUtility.GetValue<string>(base.Request, SPPageStateContext.AuthoringItemFormField, SPRequestParameterSource.Form);
					if (!string.IsNullOrEmpty(value))
					{
						SPPageContentManager.RegisterHiddenField(DeltaPage.FilterControl(this), SPPageStateContext.AuthoringItemFormField, value);
						return;
					}
				}
				else
				{
					object obj = this.ListItem["owshiddenversion"];
					int num;
					if (obj is int)
					{
						num = (int)obj;
					}
					else
					{
						num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
					}
					ScriptManager.RegisterHiddenField(this, SPPageStateContext.AuthoringItemFormField, num.ToString(CultureInfo.InvariantCulture));
				}
			}
		}

		// Token: 0x0601DA5C RID: 121436 RVA: 0x00A3890C File Offset: 0x00A36B0C
		private void HandlePageCommandOnPreRender()
		{
			if (this.ControlMode == SPControlMode.Edit && this.WikiField != null && this.IsV4RTE)
			{
				RichTextField richTextField = this.WikiField.ChildControl as RichTextField;
				if (richTextField != null)
				{
					this.V4RTEClientId = richTextField.V4RTEClientId;
				}
			}
			switch (this.m_pageCommand)
			{
			case WikiEditPage.WikiPageCommand.SaveAndStopEditing:
			case WikiEditPage.WikiPageCommand.StopEditing:
				if (this.IsV4RTE && !string.IsNullOrEmpty(this.V4RTEClientId) && this.ControlMode == SPControlMode.Display)
				{
					string text = "if (window.RTE && window.RTE.Canvas && window.RTE.Canvas.revertWikiRegion){{\r\n    window.RTE.Canvas.revertWikiRegion('{0}');\r\n    }}\r\nif (typeof(_spWikiRteElemIds) != 'undefined')\r\n    _spWikiRteElemIds = null;\r\n    ";
					text = string.Format(CultureInfo.InvariantCulture, text, new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.V4RTEClientId) });
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "revertToReadScript", text);
				}
				if (this.ControlMode == SPControlMode.Display)
				{
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "revertToReadScriptWikiComponent", "\r\nif (window.SP && window.SP.Ribbon && window.SP.Ribbon.WikiPageComponent && window.SP.Ribbon.WikiPageComponent.get_instance())\r\n    window.SP.Ribbon.WikiPageComponent.get_instance().revertToRead();\r\n");
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0601DA5D RID: 121437 RVA: 0x00A389F4 File Offset: 0x00A36BF4
		private void RegisterRevertContentStreamStatusIfNecessary()
		{
			if (this.ControlMode == SPControlMode.Display)
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext.ContextPageInfo != null && !spcontext.ContextPageInfo.GhostedPage && this.ListItem != null && this.ListItem.File != null && this.ListItem.File.CustomizedPageStatus == SPCustomizedPageStatus.Customized)
				{
					string text = base.ClientScript.GetPostBackClientHyperlink(this, "RevertContentStream");
					if (this.WikiField != null)
					{
						SPListItem listItem = this.ListItem;
						if (!listItem.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) || (listItem.File != null && listItem.File.Properties["HidePageUnghostMessageV4"] != null && string.Compare(listItem.File.Properties["HidePageUnghostMessageV4"].ToString(), "true", StringComparison.OrdinalIgnoreCase) == 0))
						{
							text = null;
						}
					}
					string text2 = WikiEditPage.BuildRevertContentStreamStatusScript(text);
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "unghostWarning", text2);
				}
			}
		}

		// Token: 0x0601DA5E RID: 121438 RVA: 0x00A38AF4 File Offset: 0x00A36CF4
		internal static string BuildRevertContentStreamStatusScript(string urlEncodedUrl)
		{
			string text = SPHttpUtility.HtmlEncode(SPResource.GetString("WikiPageCustomized", new object[0]));
			if (!string.IsNullOrEmpty(urlEncodedUrl))
			{
				text = string.Concat(new string[]
				{
					text,
					" <a onclick=\"return confirm('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("RevertPageToTemplateWarning", new object[0])),
					SPHttpUtility.EcmaScriptStringLiteralEncode("\n\n"),
					SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("RevertPageToTemplateConfirm", new object[0])),
					"');\" href='",
					SPHttpUtility.HtmlEncode(urlEncodedUrl),
					"'>",
					SPHttpUtility.HtmlEncode(SPResource.GetString("RevertPageToTemplate", new object[0])),
					"</a>"
				});
			}
			return "ExecuteOrDelayUntilScriptLoaded(function(){var statusId = addStatus('','" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');setStatusPriColor(statusId, 'yellow');}, 'core.js');";
		}

		// Token: 0x0601DA5F RID: 121439 RVA: 0x00A38BCC File Offset: 0x00A36DCC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRenderComplete(EventArgs e)
		{
			using (new SPMonitoredScope("Wiki Edit OnPreRenderComplete", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				if (this.m_controlMode == SPControlMode.Edit)
				{
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiEditPage", "if (typeof(_spRteScriptLoaded) != 'undefined' && _spRteScriptLoaded) \r\n                              RTE.Canvas.setInitialFocus();\r\n                          if (typeof(SelectRibbonTab) != 'undefined') \r\n                              SelectRibbonTab('Ribbon.EditingTools.CPEditTab', true);");
				}
				base.OnPreRenderComplete(e);
			}
		}

		// Token: 0x1700986F RID: 39023
		// (get) Token: 0x0601DA60 RID: 121440 RVA: 0x00A38C60 File Offset: 0x00A36E60
		internal bool WikiHasOtherProperties
		{
			get
			{
				bool flag = false;
				SPListItem listItem = this.ListItem;
				SPFieldCollection spfieldCollection = ((listItem != null) ? listItem.Fields : null);
				if (spfieldCollection != null)
				{
					flag = WikiEditPage.DoesWikiHaveOtherProperties(spfieldCollection);
				}
				return flag;
			}
		}

		// Token: 0x0601DA61 RID: 121441 RVA: 0x00A38C90 File Offset: 0x00A36E90
		internal static bool DoesWikiHaveOtherProperties(SPFieldCollection allFields)
		{
			bool flag = false;
			int count = allFields.Count;
			for (int i = 0; i < count; i++)
			{
				SPField spfield = allFields[i];
				if (!WikiEditPage.IsFieldExcluded(spfield))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0601DA62 RID: 121442 RVA: 0x00A38CC8 File Offset: 0x00A36EC8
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
					SPFieldLookup spfieldLookup = field as SPFieldLookup;
					if (spfieldLookup.CountRelated)
					{
						return false;
					}
					if (spfieldLookup.IsDependentLookup)
					{
						return false;
					}
				}
				return true;
			}
			return field.Type == SPFieldType.PageSeparator || field.InternalName == "ContentType";
		}

		// Token: 0x0601DA63 RID: 121443 RVA: 0x00A38D68 File Offset: 0x00A36F68
		protected void BtnSave_Click(object sender, EventArgs e)
		{
			WikiEditPage.SavePageResult savePageResult = WikiEditPage.SavePageResult.None;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("WikiSave", TaggingUtilities.ReserveTag(4784605U), TaggingUtilities.ReserveTag(4784606U), TaggingUtilities.ReserveTag(4784608U), SPLogType.Engagement, null))
			{
				try
				{
					savePageResult = this.SavePage(WikiEditPage.WikiSaveMode.SaveAndStopEditing);
					if (savePageResult == WikiEditPage.SavePageResult.Succeeded)
					{
						spreliabilityMonitor.Success(null);
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(4784607U), savePageResult.ToString(), null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw ex;
				}
			}
			ScriptManager current = ScriptManager.GetCurrent(this);
			if (savePageResult != WikiEditPage.SavePageResult.Succeeded || current == null || this.ListItem == null || this.ListItem.File == null)
			{
				this.RegisterPageStateUpdateScript();
				return;
			}
			if (current.IsInAsyncPostBack)
			{
				string text = "window.location='" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.File.ServerRelativePath), false)) + "';";
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "RedirectPage", text);
				return;
			}
			SPRedirectFlags spredirectFlags = SPRedirectFlags.Default;
			HttpBrowserCapabilities browser = this.Context.Request.Browser;
			string userAgent = this.Context.Request.UserAgent;
			if (browser.Browser == "IE" && (browser.MajorVersion == 8 || userAgent.Contains("Trident/4.0")))
			{
				spredirectFlags |= SPRedirectFlags.ForceNonMDSRedirect;
			}
			SPUtility.Redirect(this.ListItem.File.ServerRelativePath, spredirectFlags, this.Context);
		}

		// Token: 0x0601DA64 RID: 121444 RVA: 0x00A38F10 File Offset: 0x00A37110
		internal void SaveBeforeNavigate()
		{
			if (this.SaveConflict)
			{
				throw new SPException(SPResource.GetString("PageStateSaveConflict", new object[0]));
			}
			this.SavePage(WikiEditPage.WikiSaveMode.SaveAndStopEditing);
		}

		// Token: 0x0601DA65 RID: 121445 RVA: 0x00A38F38 File Offset: 0x00A37138
		internal void SavePageContent(bool overwriteVersion)
		{
			if (this.m_conflict)
			{
				throw new SPException(SPResource.GetString("PageStateSaveConflict", new object[0]));
			}
			if (this.WikiField != null)
			{
				RichTextField richTextField = this.WikiField.ChildControl as RichTextField;
				if (richTextField != null)
				{
					richTextField.SaveWebPartsAndUpdateRichTextField(overwriteVersion);
				}
			}
		}

		// Token: 0x0601DA66 RID: 121446 RVA: 0x00A38F87 File Offset: 0x00A37187
		private WikiEditPage.SavePageResult SavePage(WikiEditPage.WikiSaveMode saveMode)
		{
			return this.SavePage(saveMode, null);
		}

		// Token: 0x0601DA67 RID: 121447 RVA: 0x00A38F94 File Offset: 0x00A37194
		private WikiEditPage.SavePageResult SavePage(WikiEditPage.WikiSaveMode saveMode, StringBuilder sbStartupScript)
		{
			if (this.IsSaving)
			{
				return WikiEditPage.SavePageResult.None;
			}
			this.IsSaving = true;
			if (!this.m_conflict && this.Saving != null)
			{
				this.Saving(this, new WikiPageEventArgs());
			}
			if (this.PageNameChanged && !this.m_pageNameValidated)
			{
				this.SetPageToEditMode();
				this.IsSaving = false;
				return WikiEditPage.SavePageResult.None;
			}
			SPListItem listItem = this.ListItem;
			bool flag = false;
			if (!this.m_conflict)
			{
				RichTextField richTextField = this.WikiField.ChildControl as RichTextField;
				if (richTextField != null)
				{
					if (this.PageNameChanged && listItem != null)
					{
						listItem["FileLeafRef"] = this.NewPageName + ".aspx";
					}
					bool flag2 = false;
					string text = null;
					try
					{
						richTextField.SaveWebPartsAndUpdateRichTextField(flag2);
						flag = true;
						ULS.SendTraceTag(3539659U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "FeatureUsageEvent: The wiki page is saved");
					}
					catch (Exception ex)
					{
						Exception ex2;
						text = SPUtility.GetErrorMessageFromException(ex, false, WebPartPageResource.GetString("GenericErrorText"), out ex2);
						flag = false;
					}
					if (this.PageNameChanged)
					{
						SPFile file = listItem.File;
						if (file == null)
						{
							throw new FileNotFoundException(SPResource.GetString("FileNotFound", new object[0]));
						}
						SPUtility.Redirect(file.ServerRelativePath, SPRedirectFlags.Default, this.Context);
						base.Response.End();
						this.IsSaving = false;
						if (!flag)
						{
							return WikiEditPage.SavePageResult.Failed;
						}
						return WikiEditPage.SavePageResult.Succeeded;
					}
					else if (!flag)
					{
						this.SetPageToEditMode();
						string text2 = "alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');";
						if (sbStartupScript != null)
						{
							sbStartupScript.Append(text2);
						}
						else
						{
							SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "savedFailedScript", text2);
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
						case WikiEditPage.WikiSaveMode.SaveAndContinue:
							this.SetPageToEditMode();
							break;
						case WikiEditPage.WikiSaveMode.SaveAndStopEditing:
						{
							this.btnWikiSave.Visible = false;
							this.btnWikiEdit.Visible = true;
							if (this.updatePanel != null)
							{
								this.updatePanel.Update();
							}
							if (SPUtility.ContextCompatibilityLevel < 15)
							{
								this.panelZone.Update();
							}
							string initWpcmScript = WikiEditPage.GetInitWpcmScript(WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager, true);
							if (!string.IsNullOrEmpty(initWpcmScript))
							{
								SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "ResetWpcm", "ExecuteOrDelayUntilScriptLoaded(function(){" + initWpcmScript + "},'wpcm.js');");
							}
							break;
						}
						default:
							this.IsSaving = false;
							throw new InvalidOperationException();
						}
					}
				}
			}
			else
			{
				this.SetPageToEditMode();
				string text3 = this.BuildWikiPopupConflictScript((saveMode == WikiEditPage.WikiSaveMode.SaveAndContinue) ? "PageStateGroupSave" : "PageStateGroupSaveAndStop");
				if (sbStartupScript != null)
				{
					sbStartupScript.Append("ExecuteOrDelayUntilBodyLoaded(function(){" + text3 + "});");
				}
				else
				{
					SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "rte_popupConflict", "ExecuteOrDelayUntilBodyLoaded(function(){" + text3 + "});");
				}
			}
			this.IsSaving = false;
			if (!flag)
			{
				return WikiEditPage.SavePageResult.Failed;
			}
			return WikiEditPage.SavePageResult.Succeeded;
		}

		// Token: 0x17009870 RID: 39024
		// (get) Token: 0x0601DA68 RID: 121448 RVA: 0x00A3929C File Offset: 0x00A3749C
		private string MergeConflictTargetPageUrl
		{
			get
			{
				return SPHttpUtility.UrlPathEncodeEx(SPResourcePath.GetDecodedUrlOrDefault(this.ListItem.File.ServerRelativePath), false) + "?WikiPageMode=Edit&WikiMergeTarget=true";
			}
		}

		// Token: 0x0601DA69 RID: 121449 RVA: 0x00A392D0 File Offset: 0x00A374D0
		internal string BuildWikiPopupConflictScript(string overwriteCommandId)
		{
			string text4;
			try
			{
				SPReliabilityMonitorBase.WriteStartTag(4784610U, "User encountered conflict (another used saved before him) while saving wiki", null, default(Guid), SPLogType.Engagement, null, null);
				string text = string.Concat(new string[]
				{
					"if (document.getElementById('SPPageStateContext_PreviousAuthoringVersion') != null) document.getElementById('SPPageStateContext_PreviousAuthoringVersion').value = ",
					((int)this.ListItem["owshiddenversion"]).ToString(CultureInfo.InvariantCulture),
					"; CommandUIExecuteCommand('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(overwriteCommandId),
					"');"
				});
				string text2 = "CommandUIExecuteCommand('PageStateGroupDontSaveAndStop');";
				string mergeConflictTargetPageUrl = this.MergeConflictTargetPageUrl;
				string text3 = SPPageStateControl.BuildSaveConflictDialogScript(this.ListItem, mergeConflictTargetPageUrl, text2, text);
				SPReliabilityMonitorBase.WriteSuccessTag(4784611U, "User encountered conflict (another used saved before him) while saving wiki", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				text4 = text3;
			}
			catch (Exception ex)
			{
				string text5 = "Unknown exception during handling wiki save conflict: " + ex.Message;
				SPReliabilityMonitorBase.WriteFailureTag(4784640U, text5, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				ULS.SendTraceTag(4784641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text5);
				throw ex;
			}
			return text4;
		}

		// Token: 0x0601DA6A RID: 121450 RVA: 0x00A393F4 File Offset: 0x00A375F4
		protected void BtnEdit_Click(object sender, EventArgs e)
		{
			try
			{
				SPReliabilityMonitorBase.WriteStartTag(4784642U, "Edit wiki page", null, default(Guid), SPLogType.Engagement, null, null);
				this.EditPage();
				this.RegisterPageStateUpdateScript();
				SPReliabilityMonitorBase.WriteSuccessTag(4784643U, "Edit wiki page", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			}
			catch (Exception ex)
			{
				string text = "Unknown exception during editing wiki: " + ex.Message;
				SPReliabilityMonitorBase.WriteFailureTag(4784644U, text, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				ULS.SendTraceTag(4784645U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
				throw ex;
			}
		}

		// Token: 0x0601DA6B RID: 121451 RVA: 0x00A3949C File Offset: 0x00A3769C
		private void RegisterPageStateUpdateScript()
		{
			SPPageStateControl current = SPPageStateControl.GetCurrent(this);
			if (current != null)
			{
				string stateUpdateScript = current.GetStateUpdateScript();
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "PageStateUpdate", stateUpdateScript);
			}
		}

		// Token: 0x17009871 RID: 39025
		// (get) Token: 0x0601DA6C RID: 121452 RVA: 0x00A394D8 File Offset: 0x00A376D8
		// (set) Token: 0x0601DA6D RID: 121453 RVA: 0x00A39501 File Offset: 0x00A37701
		private bool WikiConflictEdit
		{
			get
			{
				object obj = this.ViewState["WikiConflictEdit"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["WikiConflictEdit"] = value;
			}
		}

		// Token: 0x0601DA6E RID: 121454 RVA: 0x00A3951C File Offset: 0x00A3771C
		private void EditPage()
		{
			SPListItem listItem = this.ListItem;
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
				this.panelZone.Update();
			}
			WebPartAdder current = WebPartAdder.GetCurrent(this);
			if (current != null)
			{
				Control control = current.Parent;
				UpdatePanel updatePanel = null;
				while (control != null && control != base.Form)
				{
					updatePanel = control as UpdatePanel;
					if (updatePanel != null)
					{
						break;
					}
					control = control.Parent;
				}
				if (updatePanel != null && updatePanel.ID == "WebPartAdderUpdatePanel")
				{
					updatePanel.Update();
				}
			}
			this.SetPageToEditMode();
		}

		// Token: 0x0601DA6F RID: 121455 RVA: 0x00A395EC File Offset: 0x00A377EC
		protected void BtnRevert_Click(object sender, EventArgs e)
		{
			ScriptManager current = ScriptManager.GetCurrent(this);
			if (current != null && !current.IsInAsyncPostBack && this.ListItem != null && this.ListItem.File != null)
			{
				SPUtility.Redirect(this.ListItem.File.ServerRelativePath, SPRedirectFlags.Default, this.Context);
				return;
			}
			this.btnWikiSave.Visible = false;
			this.btnWikiEdit.Visible = true;
			if (this.updatePanel != null)
			{
				this.updatePanel.Update();
			}
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				this.panelZone.Update();
			}
			this.RegisterPageStateUpdateScript();
		}

		// Token: 0x0601DA70 RID: 121456 RVA: 0x00A39684 File Offset: 0x00A37884
		private void SetPageToEditMode()
		{
			if (this.btnWikiSave != null)
			{
				this.btnWikiSave.Text = WebPartPageResource.GetString("Apply");
				this.btnWikiSave.Visible = true;
			}
			if (this.btnWikiEdit != null)
			{
				this.btnWikiEdit.Visible = false;
			}
			if (SPUtility.ContextCompatibilityLevel > 14)
			{
				SPPageContentManager.RegisterStartupScript(this, typeof(WikiEditPage), "wikiWorkspaceResizedEvent", "setTimeout(CallWorkspaceResizedEventHandlers, 0);");
			}
		}

		// Token: 0x0601DA71 RID: 121457 RVA: 0x00A396F4 File Offset: 0x00A378F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			using (new SPMonitoredScope("Wiki Edit OnLoad", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(4),
				new SPRequestUsageCounter(0)
			}))
			{
				base.OnLoad(e);
				SPPageStateControl sppageStateControl = new SPPageStateControl();
				this.Page.Controls.Add(sppageStateControl);
				if (this.m_conflict)
				{
					sppageStateControl.IsPageSaveConflict = true;
				}
				if (this.btnWikiSave != null)
				{
					this.btnWikiSave.Visible = WikiEditPage.Web.UIVersion > 3;
				}
				if (this.btnWikiEdit != null)
				{
					this.btnWikiEdit.Visible = WikiEditPage.Web.UIVersion > 3;
				}
				if (this.WikiMiniConsole != null)
				{
					this.WikiMiniConsole.Visible = WikiEditPage.Web.UIVersion < 4;
				}
				if (this.IsV4RTE)
				{
					if (SPRibbon.GetCurrent(this) != null)
					{
						SPRibbon.GetCurrent(this).CommandUIVisible = true;
					}
					if (this.WikiField != null && this.WikiField.ChildControl != null)
					{
						this.WikiField.ChildControl.DisableInputFieldLabel = true;
					}
					if (!this.Page.IsPostBack || (SPUtility.IsCompatibilityLevel15Up && this.m_pageCommand == WikiEditPage.WikiPageCommand.Edit))
					{
						this.SetupWikiPageNameEditor();
					}
					ScriptManager current = ScriptManager.GetCurrent(this.Page);
					if (current == null || !current.IsInAsyncPostBack)
					{
						ScriptManager.RegisterOnSubmitStatement(DeltaPage.FilterControl(this), typeof(WikiEditPage), "saveMarkedElems", "_saveMarkedElems()");
					}
				}
				if (SPUtility.ContextCompatibilityLevel < 15 && this.wikiPageNameDisplay != null && SPContext.Current.IsWebWelcomePage)
				{
					this.wikiPageNameDisplay.Controls.Clear();
					this.wikiPageNameDisplay.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(SPResource.GetString("SitePageWelcomePageDisplayName", new object[0]))));
				}
				if (this.btnWikiSave != null && this.btnWikiSave.Visible)
				{
					this.btnWikiSave.Click += this.BtnSave_Click;
				}
				if (this.btnWikiEdit != null && this.btnWikiEdit.Visible)
				{
					this.btnWikiEdit.Click += this.BtnEdit_Click;
				}
			}
		}

		// Token: 0x0601DA72 RID: 121458 RVA: 0x00A3992C File Offset: 0x00A37B2C
		private void SetupWikiPageNameEditor()
		{
			if (!string.IsNullOrEmpty(this.OldPageName) && this.wikiPageNameEditTextBox != null)
			{
				this.wikiPageNameEditTextBox.Text = this.OldPageName;
			}
			if (!SPContext.Current.IsWebWelcomePage && this.wikiPageNameDisplay != null && this.wikiPageNameEdit != null && this.wikiPageNameEditTextBox != null)
			{
				string text = string.Concat(new string[]
				{
					"\r\nif (typeof(_spWikiPageNameEditorFlag) == 'undefined' || !_spWikiPageNameEditorFlag)\r\n{\r\n_spWikiPageNameEditorFlag = true;\r\n_spWikiPageNameDisplayElemId = '",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.wikiPageNameDisplay.ClientID),
					"';\r\n_spWikiPageNameEditElemId = '",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.wikiPageNameEdit.ClientID),
					"';\r\n_spWikiPageNameEditTextBoxId = '",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.wikiPageNameEditTextBox.ClientID),
					"';\r\n}\r\n"
				});
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(WikiEditPage), "WikiPageNameInPlaceEditor", text);
			}
		}

		// Token: 0x0601DA73 RID: 121459 RVA: 0x00A39A14 File Offset: 0x00A37C14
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
			foreach (object obj in webPartZone.WebParts)
			{
				WebPart webPart = (WebPart)obj;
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

		// Token: 0x0601DA74 RID: 121460 RVA: 0x00A39B10 File Offset: 0x00A37D10
		private void RevertContentStream()
		{
			SPListItem listItem = this.ListItem;
			listItem.File.RevertContentStream();
			SPUtility.Redirect(listItem.File.ServerRelativePath, SPRedirectFlags.Default, this.Context);
		}

		// Token: 0x0601DA75 RID: 121461 RVA: 0x00A39B48 File Offset: 0x00A37D48
		public static void InsertWebPartIntoWikiPage(SPFile wikiFile, WebPart webpart, int position)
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
			Guid guid = Guid.NewGuid();
			string text2 = Utility.StorageKeyToID(guid);
			webpart.ID = text2;
			limitedWebPartManager.AddWebPart(webpart, "wpz", 0);
			string text3 = string.Format(CultureInfo.InvariantCulture, "<div class=\"ms-rtestate-read ms-rte-wpbox\" contentEditable=\"false\"><div class=\"ms-rtestate-read {0}\" id=\"div_{0}\"></div><div style='display:none' id=\"vid_{0}\"/></div>", new object[] { guid.ToString("D") });
			if (text == null)
			{
				text = text3;
			}
			else
			{
				text = text.Insert(position, text3);
			}
			wikiFile.Item["WikiField"] = text;
			wikiFile.Item.Update();
		}

		// Token: 0x0601DA76 RID: 121462 RVA: 0x00A39C30 File Offset: 0x00A37E30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument == "PageCommand")
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "_wikiPageCommand", SPRequestParameterSource.Form);
				if (value == "PageStateGroupRevert")
				{
					this.BtnRevert_Click(this, EventArgs.Empty);
					return;
				}
				if (value == "PageStateGroupSaveAndStop")
				{
					this.BtnSave_Click(this, EventArgs.Empty);
					return;
				}
			}
			else if (eventArgument == "RevertContentStream")
			{
				this.RevertContentStream();
			}
		}

		// Token: 0x0601DA77 RID: 121463 RVA: 0x00A39CA4 File Offset: 0x00A37EA4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetCallbackResult()
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				if (this.m_callbackEventArgument == "PageStateGroupSave")
				{
					SPReliabilityMonitorBase.WriteStartTag(4784646U, "User has clicked 'Save and Contunie' on a wiki page", null, default(Guid), SPLogType.Engagement, null, null);
					WikiEditPage.SavePageResult savePageResult = this.SavePage(WikiEditPage.WikiSaveMode.SaveAndContinue, stringBuilder);
					if (!this.m_conflict && savePageResult == WikiEditPage.SavePageResult.Succeeded)
					{
						object obj = this.ListItem["owshiddenversion"];
						int num;
						if (obj is int)
						{
							num = (int)obj;
						}
						else
						{
							num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
						}
						stringBuilder.Append(string.Concat(new string[]
						{
							"document.getElementById('",
							SPPageStateContext.AuthoringItemFormField,
							"').value = '",
							num.ToString(CultureInfo.InvariantCulture),
							"';"
						}));
					}
					stringBuilder.Append(WikiEditPage.GetInitWpcmScript(WebPartManager.GetCurrentWebPartManager(this) as SPWebPartManager, false));
				}
				SPReliabilityMonitorBase.WriteSuccessTag(4784647U, "User has clicked 'Save and Contunie' on a wiki page", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			}
			catch (Exception ex)
			{
				Exception ex2;
				string errorMessageFromException = SPUtility.GetErrorMessageFromException(ex, false, WebPartPageResource.GetString("GenericErrorText"), out ex2);
				SPReliabilityMonitorBase.WriteFailureTag(4784648U, errorMessageFromException, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				ULS.SendTraceTag(4784649U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, errorMessageFromException);
				stringBuilder.Append("alert('" + SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessageFromException) + "');");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA78 RID: 121464 RVA: 0x00A39E30 File Offset: 0x00A38030
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaiseCallbackEvent(string eventArgument)
		{
			this.m_callbackEventArgument = eventArgument;
		}

		// Token: 0x04018CA7 RID: 101543
		internal const string WikiPageModeHiddenFieldName = "_wikiPageMode";

		// Token: 0x04018CA8 RID: 101544
		internal const string WikiPageCommandHiddenFieldName = "_wikiPageCommand";

		// Token: 0x04018CA9 RID: 101545
		internal const string WikiPageModeUrlParamKey = "WikiPageMode";

		// Token: 0x04018CAA RID: 101546
		internal const string WikiPageModeUrlParamValueEdit = "Edit";

		// Token: 0x04018CAB RID: 101547
		private const string WikiPageMergeTargetUrlParamKey = "WikiMergeTarget";

		// Token: 0x04018CAC RID: 101548
		internal const string PageStateGroupRevert = "PageStateGroupRevert";

		// Token: 0x04018CAD RID: 101549
		internal const string PageStateGroupSaveAndStop = "PageStateGroupSaveAndStop";

		// Token: 0x04018CAE RID: 101550
		private const string s_pageScript = "\r\nfunction _markElemForSaving(elemId)\r\n{\r\n    if (typeof(_spWikiRteElemIds) == 'undefined' || _spWikiRteElemIds == null)\r\n    {\r\n        _spWikiRteElemIds = new Object();\r\n    }\r\n    _spWikiRteElemIds[elemId] = true;\r\n}\r\n\r\nfunction _saveMarkedElems()\r\n{\r\n    if (typeof(_spWikiRteElemIds) != 'undefined' && _spWikiRteElemIds != null)\r\n    {\r\n        for (elemId in _spWikiRteElemIds)\r\n        {\r\n            RTE.RichTextEditor.transferContentsToInputField(elemId, true);\r\n        }\r\n    }\r\n}\r\n";

		// Token: 0x04018CAF RID: 101551
		private const string WebkitUserAgentScript = "\r\nif(typeof(Sys) != 'undefined' && Sys.Browser.agent == Sys.Browser.Safari && navigator.userAgent.indexOf('AppleWebKit/') > -1)\r\n{\r\n  Sys.Browser.AppleWebKit = {};\r\n  Sys.Browser.version = parseFloat(navigator.userAgent.match(/ AppleWebKit\\/(\\d+(\\.\\d+)?)/)[1]);\r\n  Sys.Browser.agent = Sys.Browser.AppleWebKit;\r\n}\r\n";

		// Token: 0x04018CB0 RID: 101552
		private const string WebpartBoxTemplate = "<div class=\"ms-rtestate-read ms-rte-wpbox\" contentEditable=\"false\"><div class=\"ms-rtestate-read {0}\" id=\"div_{0}\"></div><div style='display:none' id=\"vid_{0}\"/></div>";

		// Token: 0x04018CB1 RID: 101553
		private bool IsSaving;

		// Token: 0x04018CB3 RID: 101555
		protected FormComponent WikiMiniConsole;

		// Token: 0x04018CB4 RID: 101556
		protected UpdatePanel updatePanel;

		// Token: 0x04018CB5 RID: 101557
		protected FormField WikiField;

		// Token: 0x04018CB6 RID: 101558
		protected SPRibbonButton btnWikiSave;

		// Token: 0x04018CB7 RID: 101559
		protected SPRibbonButton btnWikiEdit;

		// Token: 0x04018CB8 RID: 101560
		protected SPRibbonButton btnWikiRevert;

		// Token: 0x04018CB9 RID: 101561
		protected UIVersionedContent PlaceHolderWebDescription;

		// Token: 0x04018CBA RID: 101562
		protected FormComponent PageFolderName;

		// Token: 0x04018CBB RID: 101563
		protected Control PlaceHolderPageTitleInTitleArea;

		// Token: 0x04018CBC RID: 101564
		protected Control wikiPageNameDisplay;

		// Token: 0x04018CBD RID: 101565
		protected Control wikiPageNameEdit;

		// Token: 0x04018CBE RID: 101566
		protected TextBox wikiPageNameEditTextBox;

		// Token: 0x04018CBF RID: 101567
		private bool m_pageNameValidated;

		// Token: 0x04018CC0 RID: 101568
		private bool m_oldPageNameSet;

		// Token: 0x04018CC1 RID: 101569
		private string m_oldPageName;

		// Token: 0x04018CC2 RID: 101570
		private bool m_newPageNameSet;

		// Token: 0x04018CC3 RID: 101571
		private string m_newPageName;

		// Token: 0x04018CC4 RID: 101572
		private bool? m_pageNameChanged;

		// Token: 0x04018CC5 RID: 101573
		private SPControlMode? m_controlMode;

		// Token: 0x04018CC6 RID: 101574
		private bool m_conflict;

		// Token: 0x04018CC7 RID: 101575
		private WikiEditPage.WikiPageCommand m_pageCommand;

		// Token: 0x04018CC8 RID: 101576
		private string m_callbackEventArgument;

		// Token: 0x02002FD9 RID: 12249
		private enum WikiSaveMode
		{
			// Token: 0x04018CCA RID: 101578
			SaveAndContinue,
			// Token: 0x04018CCB RID: 101579
			SaveAndStopEditing
		}

		// Token: 0x02002FDA RID: 12250
		private enum WikiPageCommand
		{
			// Token: 0x04018CCD RID: 101581
			None,
			// Token: 0x04018CCE RID: 101582
			Edit,
			// Token: 0x04018CCF RID: 101583
			SaveAndContinue,
			// Token: 0x04018CD0 RID: 101584
			SaveAndStopEditing,
			// Token: 0x04018CD1 RID: 101585
			StopEditing
		}

		// Token: 0x02002FDB RID: 12251
		private enum SavePageResult
		{
			// Token: 0x04018CD3 RID: 101587
			None,
			// Token: 0x04018CD4 RID: 101588
			Succeeded,
			// Token: 0x04018CD5 RID: 101589
			Failed
		}
	}
}

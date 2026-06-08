using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200241B RID: 9243
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public class SPPageStateControl : SPControl
	{
		// Token: 0x17006CF0 RID: 27888
		// (get) Token: 0x06016B47 RID: 92999 RVA: 0x008AAD0D File Offset: 0x008A8F0D
		public static string InputCommentsClientId
		{
			get
			{
				return "InputComments";
			}
		}

		// Token: 0x17006CF1 RID: 27889
		// (get) Token: 0x06016B48 RID: 93000 RVA: 0x008AAD14 File Offset: 0x008A8F14
		public virtual string CurrentItemVersion
		{
			get
			{
				return SPPageStateContext.CurrentItemVersion;
			}
		}

		// Token: 0x17006CF2 RID: 27890
		// (get) Token: 0x06016B49 RID: 93001 RVA: 0x008AAD1B File Offset: 0x008A8F1B
		public virtual string CurrentItemCheckoutOwner
		{
			get
			{
				return SPPageStateContext.CurrentItemCheckoutOwnerId;
			}
		}

		// Token: 0x06016B4A RID: 93002 RVA: 0x008AAD22 File Offset: 0x008A8F22
		public string GetClientSideCommandAction(SPPageStateControl.TransitionCommandHandler handlerType)
		{
			if (this.commandHandlers[(int)handlerType] == null)
			{
				return string.Empty;
			}
			return this.commandHandlers[(int)handlerType].HandlerCommand;
		}

		// Token: 0x06016B4B RID: 93003 RVA: 0x008AAD41 File Offset: 0x008A8F41
		internal SPRibbonCommandHandler GetCommandHandler(SPPageStateControl.TransitionCommandHandler handlerType)
		{
			return this.commandHandlers[(int)handlerType];
		}

		// Token: 0x06016B4C RID: 93004 RVA: 0x008AAD4B File Offset: 0x008A8F4B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public static SPPageStateControl GetCurrent(Page page)
		{
			if (page == null)
			{
				return null;
			}
			return page.Items[typeof(SPPageStateControl)] as SPPageStateControl;
		}

		// Token: 0x17006CF3 RID: 27891
		// (get) Token: 0x06016B4D RID: 93005 RVA: 0x008AAD6C File Offset: 0x008A8F6C
		public string ContextUri
		{
			get
			{
				if (!string.IsNullOrEmpty(this.pageRenamedContextUri))
				{
					this.contextUri = this.pageRenamedContextUri;
				}
				else if (this.contextUri == null)
				{
					if (SPAlternateUrl.ContextUri == null)
					{
						this.contextUri = string.Empty;
					}
					else
					{
						this.contextUri = SPAlternateUrl.ContextUri.PathAndQuery;
					}
				}
				return this.contextUri;
			}
		}

		// Token: 0x17006CF4 RID: 27892
		// (get) Token: 0x06016B4E RID: 93006 RVA: 0x008AADCC File Offset: 0x008A8FCC
		// (set) Token: 0x06016B4F RID: 93007 RVA: 0x008AADD4 File Offset: 0x008A8FD4
		protected RibbonTrimmer RibbonTrimmer
		{
			get
			{
				return this.ribbonTrimmer;
			}
			set
			{
				this.ribbonTrimmer = value;
			}
		}

		// Token: 0x06016B50 RID: 93008 RVA: 0x008AADE0 File Offset: 0x008A8FE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Items[typeof(SPPageStateControl)] = this;
			if (SPContext.Current.InSavePostBack || !this.Page.GetType().IsSubclassOf(typeof(WebPartPage)))
			{
				this.Visible = false;
			}
			if (SPPageStateContext.ContextualWeb != null && SPPageStateContext.ContextualWeb.UIVersion >= 4)
			{
				this.RibbonTrimmer = new RibbonTrimmer(SPRibbon.GetCurrent(this.Page));
				return;
			}
			this.RibbonTrimmer = null;
		}

		// Token: 0x06016B51 RID: 93009 RVA: 0x008AAE70 File Offset: 0x008A9070
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			using (new SPMonitoredScope("SPPageStateControl:OnLoad", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(500U),
				new SPSqlQueryCounter()
			}))
			{
				base.OnLoad(e);
				if (this.Visible && (!SPUtilityInternal.IsUserAuthenticated || PageStateUtilities.IsFormPage() || !SPContext.Current.ShowRibbon(this.Page)))
				{
					this.Visible = false;
				}
				if (this.Visible)
				{
					PageStateActionButton current = PageStateActionButton.GetCurrent(this.Page);
					if (current != null)
					{
						current.Visible = SiteActions.ShouldShowEditPageMenuItem(this.Page);
					}
					string text = string.Empty;
					string text2 = string.Empty;
					if (this.Page.IsPostBack)
					{
						text = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOAuthoringConsole_FormContext", SPRequestParameterSource.Form);
						text2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MSOAC_EditDuringWorkflow", SPRequestParameterSource.Form);
					}
					if (text == null)
					{
						text = string.Empty;
					}
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					SPPageContentManager.RegisterHiddenField(this.Page, "MSOAuthoringConsole_FormContext", text);
					SPPageContentManager.RegisterHiddenField(this.Page, "MSOAC_EditDuringWorkflow", text2);
					SPPageContentManager.RegisterHiddenField(this.Page, SPPageStateControl.InputCommentsClientId, "");
					this.PopulateCommandHandlers();
					for (int i = 0; i < this.commandHandlers.Length; i++)
					{
						if (this.commandHandlers[i] != null)
						{
							this.Controls.Add(this.commandHandlers[i]);
						}
					}
					if (SPPageStateContext.IsPageCurrentlyInSomeEditMode(this.Page))
					{
						SPContext.Current.FormContext.EnableInputFieldLabels = true;
					}
				}
			}
		}

		// Token: 0x06016B52 RID: 93010 RVA: 0x008AB020 File Offset: 0x008A9220
		protected void EnsurePageCheckedOut()
		{
			SPList contextualList = SPPageStateContext.ContextualList;
			if (contextualList != null && contextualList.ForceCheckout)
			{
				SPFile contextualFile = SPPageStateContext.ContextualFile;
				if (contextualFile != null && WebPartManager.GetCurrentWebPartManager(this.Page).Personalization.Scope == PersonalizationScope.Shared)
				{
					if (contextualFile.CheckOutType == SPFile.SPCheckOutType.None)
					{
						if (!this.Page.IsPostBack && !SPPageStateContext.ContextualWeb.AllowUnsafeUpdates)
						{
							ULS.SendTraceTag(1664120168U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Current page can not be edited because it is a GET request: {0}", new object[] { this.ContextUri });
							this.SetErrorCondition(SPResource.GetString("PageStateCheckOutFailedGetRequest", new object[0]), 1U, new string[] { SPResource.GetString("PageStateOkButton", new object[0]) }, new string[] { this.GetClientSideCommandAction(SPPageStateControl.TransitionCommandHandler.Edit) });
							return;
						}
						contextualFile.CheckOut();
						contextualFile.Update();
						this.OnPageStateChanged();
						return;
					}
					else if (SPPageStateContext.IsCheckedOutByOtherUser(contextualFile))
					{
						string text = SPHttpUtility.EcmaScriptStringLiteralEncode(this.ContextUri);
						ULS.SendTraceTag(1664120169U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Current page can not be edited because it is checked out by another user: {0}", new object[] { text });
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.EnableSaveBeforeNavigate(false);");
						stringBuilder.Append("SP.Utilities.HttpUtility.navigateTo('");
						stringBuilder.Append(text);
						stringBuilder.Append("');");
						this.SetErrorCondition(SPResource.GetString("PageStatePageCheckedOutBySomebodyElse", new object[0]), 1U, new string[] { SPResource.GetString("PageStateOkButton", new object[0]) }, new string[] { stringBuilder.ToString() });
					}
				}
			}
		}

		// Token: 0x06016B53 RID: 93011 RVA: 0x008AB1D4 File Offset: 0x008A93D4
		public bool EnsureItemSavedIfEditMode(string eventArgument)
		{
			bool flag = false;
			if (string.CompareOrdinal(eventArgument, "forceSave") == 0)
			{
				flag = true;
			}
			return this.EnsureItemSavedIfEditMode(flag);
		}

		// Token: 0x06016B54 RID: 93012 RVA: 0x008AB1FC File Offset: 0x008A93FC
		public virtual bool EnsureItemSavedIfEditMode(bool forceSave)
		{
			SaveAndStopEditCommandHandler saveAndStopEditCommandHandler = this.GetCommandHandler(SPPageStateControl.TransitionCommandHandler.SaveAndStopEditing) as SaveAndStopEditCommandHandler;
			string text = string.Empty;
			if (saveAndStopEditCommandHandler != null)
			{
				text = saveAndStopEditCommandHandler.ForceSaveCommand;
			}
			return this.EnsureItemSavedIfEditMode(forceSave, text, this.GetClientSideCommandAction(SPPageStateControl.TransitionCommandHandler.DontSaveAndStopEdit));
		}

		// Token: 0x06016B55 RID: 93013 RVA: 0x008AB238 File Offset: 0x008A9438
		public bool EnsureItemSavedIfEditMode(bool forceSave, string overwriteCommandHandler, string discardChangesCommandHandler)
		{
			bool flag = false;
			if (SPPageStateContext.FormContextMode == SPControlMode.Edit && WebPartManager.GetCurrentWebPartManager(this.Page).Personalization.Scope == PersonalizationScope.Shared)
			{
				this.Page.Validate();
				if (this.Page.IsValid)
				{
					SPContext context = SPContext.GetContext(HttpContext.Current);
					SPListItem splistItem = context.Item as SPListItem;
					if (splistItem != null)
					{
						WikiEditPage wikiEditPage = this.Page as WikiEditPage;
						try
						{
							if (wikiEditPage != null)
							{
								wikiEditPage.SavePageContent(forceSave);
							}
							else
							{
								SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
								WikiPageWebPartSaver.SaveWebPartsInRichText(spwebPartManager);
								if (!forceSave)
								{
									if (this.CurrentItemVersion != SPPageStateContext.AuthoredItemVersion)
									{
										ULS.SendTraceTag(909391978U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Item {0}, version {1} tried to save on top of version {2}: ", new object[]
										{
											this.ContextUri,
											SPPageStateContext.AuthoredItemVersion,
											this.CurrentItemVersion
										});
										flag = false;
										string[] array = new string[]
										{
											SPResource.GetString("PageStatePreviewButton", new object[0]),
											SPResource.GetString("PageStateOverwriteButton", new object[0]),
											SPResource.GetString("PageStateExitNoSaveButton", new object[0])
										};
										string text = PageStateUtilities.PreviewUrl(SPAlternateUrl.ContextUri);
										StringBuilder stringBuilder = new StringBuilder();
										stringBuilder.Append("window.top.open('");
										stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
										stringBuilder.Append("', '_blank');");
										string[] array2 = new string[]
										{
											stringBuilder.ToString(),
											overwriteCommandHandler,
											discardChangesCommandHandler
										};
										this.SetErrorCondition(SPResource.GetString("PageStateSaveConflict", new object[0]), (uint)array.GetLength(0), array, array2);
										if (wikiEditPage != null)
										{
											this.SetErrorDialogScript(wikiEditPage.BuildWikiPopupConflictScript("PageStateGroupSave"));
										}
										else
										{
											this.SetErrorDialogScript(SPPageStateControl.BuildSaveConflictDialogScript(splistItem, text, discardChangesCommandHandler, overwriteCommandHandler));
										}
										this.IsPageSaveConflict = true;
										return flag;
									}
									splistItem.Update();
								}
								else
								{
									splistItem.SystemUpdate();
								}
								this.pageRenamedContextUri = null;
								string text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.ConcatUrls(context.Web.ServerRelativePath, splistItem.Path));
								if (!string.IsNullOrEmpty(text2))
								{
									int num = this.ContextUri.IndexOf('?');
									if (num > 0)
									{
										text2 += this.ContextUri.Substring(num);
									}
									this.pageRenamedContextUri = text2;
								}
							}
							this.OnPageStateChanged();
							ULS.SendTraceTag(909391977U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Item saved: {0}", new object[] { this.ContextUri });
							flag = true;
						}
						catch (SPException ex)
						{
							this.SetGenericBlockingMessage(ex.Message);
							flag = false;
						}
					}
					if (flag)
					{
						this.RefreshAuthoredItemVersion();
					}
				}
				else
				{
					ULS.SendTraceTag(909402416U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed to save item due to page validation");
					this.AddErrorStatus(SPResource.GetString("PageStateValidationFailure", new object[0]));
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06016B56 RID: 93014 RVA: 0x008AB540 File Offset: 0x008A9740
		protected virtual void RefreshAuthoredItemVersion()
		{
			SPPageStateContext.SetAuthoredItemInformation(this.Page, this.CurrentItemVersion, this.CurrentItemCheckoutOwner);
		}

		// Token: 0x06016B57 RID: 93015 RVA: 0x008AB55C File Offset: 0x008A975C
		internal static string BuildSaveConflictDialogScript(SPListItem item, string mergeChangesUrl, string discardScript, string overwriteScript)
		{
			int num = 0;
			object obj = item["Editor"];
			if (obj != null)
			{
				SPFieldUserValue spfieldUserValue = new SPFieldUserValue(SPContext.Current.Web, obj.ToString());
				num = spfieldUserValue.LookupId;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("showSaveConflictDialog(");
			stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(",'");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("WikiSaveConflictContinueEditing", new object[0])), new object[] { "<a href='#' onclick=\"CommandUIExecuteCommand('PageStateGroupSave');return false;\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("WikiSaveConflictSavePage", new object[0])) + "</a>" })));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(mergeChangesUrl));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("WikiSaveConflictMergeChangesSource", new object[0]))));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(discardScript));
			stringBuilder.Append("','");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(overwriteScript));
			stringBuilder.Append("');");
			return stringBuilder.ToString();
		}

		// Token: 0x17006CF5 RID: 27893
		// (get) Token: 0x06016B58 RID: 93016 RVA: 0x008AB6AF File Offset: 0x008A98AF
		// (set) Token: 0x06016B59 RID: 93017 RVA: 0x008AB6B7 File Offset: 0x008A98B7
		internal bool IsPageSaveConflict
		{
			get
			{
				return this.isPageSaveConflict;
			}
			set
			{
				this.isPageSaveConflict = value;
			}
		}

		// Token: 0x17006CF6 RID: 27894
		// (get) Token: 0x06016B5A RID: 93018 RVA: 0x008AB6C0 File Offset: 0x008A98C0
		public string SerializedPageState
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("PageState =");
				PageStateUtilities.JsonizeHashtable(stringBuilder, this.currentState);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06016B5B RID: 93019 RVA: 0x008AB6F4 File Offset: 0x008A98F4
		public void SetGenericBlockingMessage(string msg)
		{
			this.SetErrorCondition(msg, 1U, new string[] { SPResource.GetString("PageStateOkButton", new object[0]) }, new string[] { "SP.Ribbon.PageState.PageStateHandler.dismissErrorDialog();" });
		}

		// Token: 0x06016B5C RID: 93020 RVA: 0x008AB734 File Offset: 0x008A9934
		public void SetErrorCondition(string ErrorMessage, uint RemedialActionCount, string[] RemedialActionButtonText, string[] RemedialActionCommand)
		{
			this.errorTitle = SPResource.GetString("PageStateErrorTitle", new object[0]);
			this.errorMessage = ErrorMessage;
			this.remedialActionCount = RemedialActionCount;
			this.remedialActionButtonText = RemedialActionButtonText;
			this.remedialActionCommand = RemedialActionCommand;
		}

		// Token: 0x06016B5D RID: 93021 RVA: 0x008AB769 File Offset: 0x008A9969
		public void SetErrorDialogScript(string dialogScript)
		{
			this.remedialDialogScript = dialogScript;
		}

		// Token: 0x17006CF7 RID: 27895
		// (get) Token: 0x06016B5E RID: 93022 RVA: 0x008AB772 File Offset: 0x008A9972
		public bool HasError
		{
			get
			{
				return this.remedialActionCount > 0U;
			}
		}

		// Token: 0x17006CF8 RID: 27896
		// (get) Token: 0x06016B5F RID: 93023 RVA: 0x008AB780 File Offset: 0x008A9980
		public string SerializedErrorState
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{ 'Message': '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.errorMessage));
				stringBuilder.Append("', 'Title' : '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.errorTitle));
				stringBuilder.Append("', 'ButtonCount' :");
				stringBuilder.Append(this.remedialActionCount);
				if (this.remedialActionCount > 0U)
				{
					stringBuilder.Append(", 'ButtonText' : [");
					for (uint num = 0U; num < this.remedialActionCount; num += 1U)
					{
						stringBuilder.Append("'");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.remedialActionButtonText[(int)((UIntPtr)num)]));
						stringBuilder.Append("',");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder.Append("], 'ButtonCommand' : [");
					for (uint num2 = 0U; num2 < this.remedialActionCount; num2 += 1U)
					{
						stringBuilder.Append("'");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.remedialActionCommand[(int)((UIntPtr)num2)]));
						stringBuilder.Append("',");
					}
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder.Append("]");
				}
				if (!string.IsNullOrEmpty(this.remedialDialogScript))
				{
					stringBuilder.Append(", 'ShowErrorDialogScript' : '");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.remedialDialogScript));
					stringBuilder.Append("'");
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006CF9 RID: 27897
		// (get) Token: 0x06016B60 RID: 93024 RVA: 0x008AB900 File Offset: 0x008A9B00
		public string SerializedPageStatusMessages
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.StatusTitle = [");
				stringBuilder2.Append("SP.Ribbon.PageState.ImportedNativeData.StatusBody = [");
				for (int i = 0; i < this.statusMessages.Count; i++)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)this.statusMessages[i];
					if (i > 0)
					{
						stringBuilder.Append(",'");
						stringBuilder2.Append(",'");
					}
					else
					{
						stringBuilder.Append("'");
						stringBuilder2.Append("'");
					}
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)dictionaryEntry.Key));
					stringBuilder.Append("'");
					stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)dictionaryEntry.Value));
					stringBuilder2.Append("'");
				}
				stringBuilder.Append("];");
				stringBuilder2.Append("];");
				stringBuilder.Append(stringBuilder2);
				stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.StatusPriority = '");
				stringBuilder.Append(this.ColorNameFromPriority[(int)this.StatusBarColor]);
				stringBuilder.Append("';");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06016B61 RID: 93025 RVA: 0x008ABA30 File Offset: 0x008A9C30
		internal string GetStateUpdateScript()
		{
			this.currentState.Clear();
			this.PopulateStates();
			this.PopulateStatusMessages();
			return string.Concat(new string[] { "ExecuteOrDelayUntilScriptLoaded(function () {\r\nif (window.SP && SP.Ribbon && SP.Ribbon.PageState && SP.Ribbon.PageState.ImportedNativeData) \r\n{\r\n", this.SerializedPageState, "\r\n    SP.Ribbon.PageState.ImportedNativeData.PageState = PageState;\r\n", this.SerializedPageStatusMessages, "\r\n    SP.Ribbon.PageState.PageStateHandler.showPageStatus();\r\n}\r\n}, 'sp.ribbon.js');" });
		}

		// Token: 0x06016B62 RID: 93026 RVA: 0x008ABA8C File Offset: 0x008A9C8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			using (new SPMonitoredScope("SPPageStateControl:OnPreRender", 500U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				base.OnPreRender(e);
				if (SPPageStateContext.IsPageCurrentlyInSomeEditMode(this.Page))
				{
					this.EnsurePageCheckedOut();
				}
				this.currentState.Clear();
				this.PopulateStates();
				PageStateActionButton current = PageStateActionButton.GetCurrent(this.Page);
				SPRibbon current2 = SPRibbon.GetCurrent(this.Page);
				if (!this.Visible || current2 == null || !current2.Visible || !current2.CommandUIVisible)
				{
					if (current != null)
					{
						current.Visible = false;
					}
					if (current2 == null || !this.currentState.ContainsKey("ForceShowStatus"))
					{
						return;
					}
				}
				this.PopulateStatusMessages();
				if (!this.currentState.ContainsKey("UserHasContributorRights"))
				{
					current2.TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout");
					current2.TrimById("Ribbon.WikiPageTab.EditAndCheckout");
				}
				if (!this.currentState.ContainsKey("UserHasApproverRights"))
				{
					current2.TrimById("Ribbon.PublishTab.Publishing.Approve");
					current2.TrimById("Ribbon.PublishTab.Publishing.Reject");
				}
				if (!this.currentState.ContainsKey("UserHasManageWebRights"))
				{
					current2.TrimById("Ribbon.WikiPageTab.PageActions.SetHomePage");
				}
				if (this.RibbonTrimmer != null)
				{
					this.RibbonTrimmer.Trim();
				}
				if (!this.IsPageSaveConflict)
				{
					this.RefreshAuthoredItemVersion();
				}
				if (this.currentState["ViewModeIsEdit"] != null)
				{
					if (string.IsNullOrEmpty(current2.ActiveTabId) && string.IsNullOrEmpty(current2.InitialTabId))
					{
						current2.SetInitialTabId("Ribbon.WikiPageTab", "WSSPageStateVisibilityContext");
						current2.Minimized = false;
						current2.ServerRendered = false;
					}
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(EditCommandHandler), "SaveBeforeNavigate", "ExecuteOrDelayUntilScriptLoaded(\r\n        function()\r\n        {\r\n            SP.Ribbon.PageState.PageStateHandler.EnableSaveBeforeNavigate(true);\r\n        },\r\n    \"sp.ribbon.js\");");
					SPPageContentManager.RegisterOnSubmitStatement(this.Page, typeof(SaveBeforeNavigateHandler), "disableSaveBeforePostback", "SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
				}
				if (current != null && current.Visible)
				{
					current.Action = ((this.currentState["ViewModeIsEdit"] != null) ? PageStateAction.Save : PageStateAction.Edit);
				}
			}
			ScriptManager.RegisterOnSubmitStatement(this.Page, typeof(SPPageStateControl), "pageStateOnSubmit", "if (typeof(SP) != 'undefined' && SP.Ribbon && SP.Ribbon.PageState && SP.Ribbon.PageState.PageStateHandler && SP.Ribbon.PageState.PageStateHandler.pageStateOnSubmit) SP.Ribbon.PageState.PageStateHandler.pageStateOnSubmit();");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var PageState = {};");
			stringBuilder.Append("var PageStateEnabledHandler = {};");
			stringBuilder.Append("var PageStateCommandHandler = {};");
			stringBuilder.Append(this.SerializedPageState);
			stringBuilder.Append("PageStateEnabledHandler = {");
			for (int i = 0; i < this.commandHandlers.Length; i++)
			{
				if (this.commandHandlers[i] != null)
				{
					SPRibbonCommandHandler spribbonCommandHandler = this.commandHandlers[i];
					stringBuilder.Append("'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spribbonCommandHandler.ClientSideCommandId));
					stringBuilder.Append("':'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spribbonCommandHandler.IsEnabledHandler));
					stringBuilder.Append("',");
				}
			}
			if (this.commandHandlers.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("};");
			stringBuilder.Append("PageStateCommandHandler = {");
			for (int j = 0; j < this.commandHandlers.Length; j++)
			{
				if (this.commandHandlers[j] != null)
				{
					SPRibbonCommandHandler spribbonCommandHandler2 = this.commandHandlers[j];
					stringBuilder.Append("'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spribbonCommandHandler2.ClientSideCommandId));
					stringBuilder.Append("':'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(spribbonCommandHandler2.HandlerCommand));
					stringBuilder.Append("',");
				}
			}
			if (this.commandHandlers.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append("};");
			stringBuilder.Append("var Notification = {};var PageErrorState = {};");
			stringBuilder.Append("PageErrorState = ");
			stringBuilder.Append(this.SerializedErrorState);
			stringBuilder.Append(";");
			stringBuilder.Append("\r\nfunction InitPageStateHandler()\r\n{\r\n    SP.Ribbon.PageState.ImportedNativeData = function SP_Ribbon_PageStateHandler_ImportedNativeData()\r\n    {\r\n    }\r\n    SP.Ribbon.PageState.NativeErrorState = function SP_Ribbon_PageStateHandler_NativeErrorState()\r\n    {\r\n    }\r\n    SP.Ribbon.PageState.ImportedNativeData.PageState = PageState;\r\n    SP.Ribbon.PageState.ImportedNativeData.CommandHandlers = PageStateCommandHandler;\r\n    SP.Ribbon.PageState.ImportedNativeData.EnabledHandlers = PageStateEnabledHandler;\r\n    SP.Ribbon.PageState.NativeErrorState = PageErrorState;");
			stringBuilder.Append(this.SerializedPageStatusMessages);
			stringBuilder.Append("\r\n    SP.Ribbon.PageState.CallNativeFunction = function SP_Ribbon_PageState_PageStateHandler_CallNativeFunction(fnName)\r\n    {\r\n        return eval(fnName);\r\n    }\r\n    pm = SP.Ribbon.PageManager.get_instance();\r\n    var psh = new SP.Ribbon.PageState.PageStateHandler();\r\n    pm.addPageComponent(psh);\r\n    SP.Ribbon.PageState.Handlers.registerCommentsHandler();\r\n    pm.get_commandDispatcher().executeCommand(Commands.CommandIds.ApplicationStateChanged, null)\r\n}\r\nfunction DelayUntilRibbonLoaded()\r\n{\r\n    ExecuteOrDelayUntilScriptLoaded(InitPageStateHandler, \"sp.ribbon.js\");\r\n}\r\n_spBodyOnLoadFunctionNames.push(\"DelayUntilRibbonLoaded\")\r\n");
			if (DeltaPage.IsRenderingDelta(this.Page))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPPageStateControl), "RibbonPageState", stringBuilder.ToString());
				return;
			}
			this.Page.ClientScript.RegisterStartupScript(typeof(SPPageStateControl), "RibbonPageState", stringBuilder.ToString(), true);
		}

		// Token: 0x06016B63 RID: 93027 RVA: 0x008ABF00 File Offset: 0x008AA100
		public virtual void OnPageStateChanged()
		{
			SPContext.Current.ResetItem();
		}

		// Token: 0x06016B64 RID: 93028 RVA: 0x008ABF0C File Offset: 0x008AA10C
		protected virtual void PopulateCommandHandlers()
		{
			this.commandHandlers[3] = new EditCommandHandler(this);
			this.commandHandlers[0] = new SaveCommandHandler(this);
			this.commandHandlers[1] = new SaveBeforeNavigateHandler(this);
			this.commandHandlers[4] = new DontSaveAndStopCommandHandler(this);
			this.commandHandlers[2] = new SaveAndStopEditCommandHandler(this);
			this.commandHandlers[17] = new SaveAndPublishCommandHandler(this);
			this.commandHandlers[5] = new CheckinCommandHandler(this);
			this.commandHandlers[6] = new CheckoutCommandHandler(this);
			this.commandHandlers[7] = new OverrideCheckoutCommandHandler(this);
			this.commandHandlers[8] = new DiscardCheckoutCommandHandler(this);
			this.commandHandlers[11] = new PublishCommandHandler(this);
			this.commandHandlers[12] = new UnpublishCommandHandler(this);
			this.commandHandlers[9] = new SubmitForApprovalCommandHandler(this);
			this.commandHandlers[10] = new CancelApprovalCommandHandler(this);
			this.commandHandlers[13] = new ApproveCommandHandler(this);
			this.commandHandlers[14] = new RejectCommandHandler(this);
			this.commandHandlers[15] = new DeleteCommandHandler(this);
			this.commandHandlers[16] = new UpdatePageStateCommandHandler(this);
		}

		// Token: 0x06016B65 RID: 93029 RVA: 0x008AC020 File Offset: 0x008AA220
		public virtual void PopulateStates()
		{
			SPUser contextualUser = SPPageStateContext.ContextualUser;
			SPList contextualList = SPPageStateContext.ContextualList;
			SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
			SPFile contextualFile = SPPageStateContext.ContextualFile;
			CombinedBasePermissions combinedBasePermissions = new CombinedBasePermissions();
			SPControlMode formContextMode = SPPageStateContext.FormContextMode;
			Page page = this.Page;
			SPControlMode contextualControlMode = SPPageStateContext.GetContextualControlMode(page);
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(page);
			if (PageStateUtilities.IsFormPage())
			{
				this.currentState["ItemIsFormsPage"] = "1";
			}
			if (contextualListItem != null && SPUtility.IsCheckedOut(contextualListItem))
			{
				try
				{
					SPFieldUserValue spfieldUserValue = new SPFieldUserValue(SPPageStateContext.ContextualWeb, (string)contextualListItem["CheckoutUser"]);
					if (spfieldUserValue == null || contextualUser == null)
					{
						this.currentState["ItemIsCheckedOutToOtherUser"] = "";
					}
					else if (spfieldUserValue.LookupId == contextualUser.ID)
					{
						this.currentState["ItemIsCheckedOutToCurrentUser"] = "1";
					}
					else
					{
						this.currentState["ItemIsCheckedOutToOtherUser"] = spfieldUserValue.Title;
						if (spfieldUserValue.LookupId == 1073741823)
						{
							this.currentState["ItemIsCheckedOutToSystemUser"] = bool.TrueString;
						}
					}
				}
				catch (SPException)
				{
					this.currentState["ItemIsCheckedOutToOtherUser"] = "";
				}
			}
			if (contextualListItem != null && contextualFile != null && (combinedBasePermissions.ListItemPermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems && (combinedBasePermissions.ListItemPermissions & SPBasePermissions.ViewVersions) == SPBasePermissions.ViewVersions && (!SPUtility.IsCheckedOut(contextualListItem) || (!contextualListItem.ParentList.EnableMinorVersions && contextualFile.MajorVersion > 1) || (contextualListItem.ParentList.EnableMinorVersions && (contextualFile.MajorVersion >= 1 || contextualFile.MinorVersion > 1))))
			{
				this.currentState["ItemHasCheckedInVersion"] = "1";
			}
			if (contextualListItem != null)
			{
				SPModerationStatusType moderationStatus = PageStateUtilities.GetModerationStatus(contextualListItem);
				if (moderationStatus == SPModerationStatusType.Scheduled)
				{
					this.currentState["ItemIsScheduled"] = "1";
				}
				else if (moderationStatus == SPModerationStatusType.Denied)
				{
					this.currentState["ItemIsRejected"] = "1";
				}
				else if (moderationStatus == SPModerationStatusType.Pending)
				{
					this.currentState["ItemIsPendingApproval"] = "1";
				}
			}
			if (formContextMode == SPControlMode.Edit)
			{
				this.currentState["ViewModeIsEdit"] = "1";
			}
			if (contextualControlMode == SPControlMode.Edit)
			{
				this.currentState["ViewModeIsWebPartDesign"] = "1";
			}
			if (contextualListItem != null && contextualFile != null)
			{
				SPFileLevel level = contextualListItem.Level;
				switch (level)
				{
				case SPFileLevel.Published:
					this.currentState["ItemIsMajorVersion"] = "1";
					break;
				case SPFileLevel.Draft:
					this.currentState["ItemIsMinorVersion"] = "1";
					break;
				default:
					if (level == SPFileLevel.Checkout)
					{
						this.currentState["ItemIsCheckedOutToCurrentUser"] = "1";
					}
					break;
				}
			}
			if (PageStateUtilities.IsDocLibListItem(contextualListItem))
			{
				this.currentState["ItemIsInLibrary"] = "1";
			}
			if (currentWebPartManager == null || currentWebPartManager.Personalization.Scope == PersonalizationScope.Shared)
			{
				this.currentState["ItemIsInSharedView"] = "1";
			}
			else
			{
				this.currentState["ItemIsInPersonalView"] = "1";
			}
			if (contextualListItem != null && contextualFile != null && SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.IsWebWelcomePage)
			{
				this.currentState["ItemIsDefaultPage"] = "1";
			}
			bool flag = false;
			bool flag2 = false;
			if (currentWebPartManager != null && currentWebPartManager.Zones != null && currentWebPartManager.Zones.Count > 0)
			{
				foreach (object obj in currentWebPartManager.Zones)
				{
					global::System.Web.UI.WebControls.WebParts.WebPartZone webPartZone = (global::System.Web.UI.WebControls.WebParts.WebPartZone)obj;
					Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone2 = webPartZone as Microsoft.SharePoint.WebPartPages.WebPartZone;
					if (webPartZone2 != null)
					{
						if (webPartZone2.AllowPersonalization)
						{
							flag = true;
						}
						if (webPartZone2.AllowCustomization)
						{
							flag2 = true;
						}
					}
				}
				if (flag)
				{
					this.currentState["ItemHasPersonalizableZones"] = "1";
				}
				if (flag2)
				{
					this.currentState["ItemHasCustomizableZones"] = "1";
				}
			}
			if (contextualList != null && contextualList.EnableMinorVersions)
			{
				this.currentState["DocLibMinorVersionsEnabled"] = "1";
			}
			if (contextualList != null && contextualList.ForceCheckout)
			{
				this.currentState["DocLibCheckoutRequired"] = "1";
			}
			if (contextualList != null && contextualList.EnableModeration)
			{
				this.currentState["DocLibApprovalEnabled"] = "1";
			}
			if (contextualList != null && contextualList.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				this.currentState["ItemIsWikiPage"] = "1";
			}
			SPFormContext formContext = SPContext.Current.FormContext;
			if (formContext != null && formContext.FieldControlCollection != null && formContext.FieldControlCollection.Count != 0)
			{
				this.currentState["ItemHasFieldControls"] = "1";
			}
			if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask)
			{
				this.currentState["UserHasContributorRights"] = "1";
			}
			if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.CancelCheckout) != SPBasePermissions.EmptyMask)
			{
				this.currentState["UserHasOverrideCheckoutRights"] = "1";
			}
			if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.ApproveItems) != SPBasePermissions.EmptyMask)
			{
				this.currentState["UserHasApproverRights"] = "1";
			}
			if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.DeleteListItems) != SPBasePermissions.EmptyMask)
			{
				this.currentState["UserHasDeleteRights"] = "1";
			}
			if ((combinedBasePermissions.SitePermissions & SPBasePermissions.ManageWeb) != SPBasePermissions.EmptyMask)
			{
				this.currentState["UserHasManageWebRights"] = "1";
			}
			if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems && contextualList != null && contextualList.DefaultContentApprovalWorkflowId != Guid.Empty)
			{
				this.currentState["DocLibWorkflowEnabled"] = "1";
			}
		}

		// Token: 0x06016B66 RID: 93030 RVA: 0x008AC5E8 File Offset: 0x008AA7E8
		public void AddErrorStatus(string msg)
		{
			this.SetErrorCondition(msg, 0U, null, null);
			this.statusMessages.Insert(0, new DictionaryEntry(SPResource.GetString("PageStatusErrorHeader", new object[0]), msg));
		}

		// Token: 0x06016B67 RID: 93031 RVA: 0x008AC61C File Offset: 0x008AA81C
		public virtual void PopulateStatusMessages()
		{
			SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
			string text = string.Empty;
			if (contextualListItem == null || this.currentState["ItemIsFormsPage"] != null)
			{
				return;
			}
			if (this.currentState["ItemIsInLibrary"] != null && this.currentState["DocLibMinorVersionsEnabled"] != null)
			{
				this.statusMessages.Add(new DictionaryEntry(SPResource.GetString("PageModeVersion", new object[0]), contextualListItem["_UIVersionString"] as string));
			}
			SPModerationStatusType spmoderationStatusType = ((contextualListItem.ModerationInformation != null) ? contextualListItem.ModerationInformation.Status : SPModerationStatusType.Approved);
			if (this.currentState["ItemIsInPersonalView"] != null)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageInPersonalMode", new object[0]));
			}
			else if (this.currentState["ItemIsCheckedOutToCurrentUser"] != null)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusBeingEditedByCurrentUser", new object[0]));
			}
			else if (this.currentState["ItemIsCheckedOutToSystemUser"] != null)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusCheckedOutToSystem", new object[0]));
			}
			else if (this.currentState["ItemIsCheckedOutToOtherUser"] != null)
			{
				text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("PageStatusBeingEditedByOtherUser", new object[0]), new object[] { this.currentState["ItemIsCheckedOutToOtherUser"] }));
			}
			else if (this.currentState["ItemIsPendingApproval"] != null)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusPending", new object[0]));
			}
			else if (spmoderationStatusType == SPModerationStatusType.Denied)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusDenied", new object[0]));
			}
			else if (this.currentState["ItemIsMinorVersion"] != null)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusUnderReview", new object[0]));
			}
			else if (spmoderationStatusType == SPModerationStatusType.Approved)
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusLive", new object[0]));
			}
			DictionaryEntry dictionaryEntry = new DictionaryEntry(SPResource.GetString("PageStatusHeader", new object[0]), text);
			if (!this.statusMessages.Contains(dictionaryEntry))
			{
				this.statusMessages.Add(dictionaryEntry);
			}
		}

		// Token: 0x17006CFA RID: 27898
		// (get) Token: 0x06016B68 RID: 93032 RVA: 0x008AC860 File Offset: 0x008AAA60
		protected virtual SPPageStateControl.PageStateStatusBarPriority StatusBarColor
		{
			get
			{
				SPPageStateControl.PageStateStatusBarPriority pageStateStatusBarPriority = SPPageStateControl.PageStateStatusBarPriority.Low;
				if (this.currentState["ItemIsMinorVersion"] != null || this.currentState["ItemIsCheckedOutToCurrentUser"] != null || this.currentState["ItemIsCheckedOutToOtherUser"] != null)
				{
					pageStateStatusBarPriority = SPPageStateControl.PageStateStatusBarPriority.High;
				}
				return pageStateStatusBarPriority;
			}
		}

		// Token: 0x06016B69 RID: 93033 RVA: 0x008AC8A8 File Offset: 0x008AAAA8
		public static void RedirectToEditPropertiesPageIfAnyMissingRequiredFields(bool isUpload)
		{
			string editPropertiesURLIfAnyMissingRequiredFields = SPPageStateControl.GetEditPropertiesURLIfAnyMissingRequiredFields(isUpload);
			if (editPropertiesURLIfAnyMissingRequiredFields != null)
			{
				PageStateUtilities.CleanRedirect(editPropertiesURLIfAnyMissingRequiredFields, true, true);
			}
		}

		// Token: 0x06016B6A RID: 93034 RVA: 0x008AC8C8 File Offset: 0x008AAAC8
		public static string GetEditPropertiesURLIfAnyMissingRequiredFields(bool isUpload)
		{
			string text = null;
			SPContext spcontext = SPContext.Current;
			if (spcontext != null)
			{
				SPList list = spcontext.List;
				SPListItem listItem = spcontext.ListItem;
				if (list != null && listItem != null && listItem.MissingRequiredFields)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(list.DefaultEditFormUrl);
					stringBuilder.Append("?");
					if (isUpload)
					{
						stringBuilder.Append("Mode=Upload&");
					}
					stringBuilder.Append("ID=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(listItem.ID.ToString(CultureInfo.InvariantCulture)));
					stringBuilder.Append("&Source=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(PageStateUtilities.RemoveAllQueryStringParameters(SPAlternateUrl.ContextUri.PathAndQuery)));
					text = stringBuilder.ToString();
				}
			}
			return text;
		}

		// Token: 0x0400E811 RID: 59409
		protected const string ItemIsWebPartPageStateName = "ItemIsWebPartPage";

		// Token: 0x0400E812 RID: 59410
		protected const string ItemIsWikiPageStateName = "ItemIsWikiPage";

		// Token: 0x0400E813 RID: 59411
		protected const string ItemIsFormsPageStateName = "ItemIsFormsPage";

		// Token: 0x0400E814 RID: 59412
		protected const string ItemIsInLibraryStateName = "ItemIsInLibrary";

		// Token: 0x0400E815 RID: 59413
		protected const string ItemIsMajorVersionStateName = "ItemIsMajorVersion";

		// Token: 0x0400E816 RID: 59414
		protected const string ItemIsMinorVersionStateName = "ItemIsMinorVersion";

		// Token: 0x0400E817 RID: 59415
		protected const string ItemHasCheckedInVersionStateName = "ItemHasCheckedInVersion";

		// Token: 0x0400E818 RID: 59416
		protected const string ItemIsCheckedOutToCurrentUserStateName = "ItemIsCheckedOutToCurrentUser";

		// Token: 0x0400E819 RID: 59417
		protected const string ItemIsCheckedOutToOtherUserStateName = "ItemIsCheckedOutToOtherUser";

		// Token: 0x0400E81A RID: 59418
		protected const string ItemIsCheckedOutToSystemUserStateName = "ItemIsCheckedOutToSystemUser";

		// Token: 0x0400E81B RID: 59419
		protected const string ItemIsRejectedStateName = "ItemIsRejected";

		// Token: 0x0400E81C RID: 59420
		protected const string ItemHasWorkflowRunningStateName = "ItemHasWorkflowRunning";

		// Token: 0x0400E81D RID: 59421
		protected const string ItemIsPendingApprovalStateName = "ItemIsPendingApproval";

		// Token: 0x0400E81E RID: 59422
		protected const string ItemIsScheduledStateName = "ItemIsScheduled";

		// Token: 0x0400E81F RID: 59423
		protected const string ItemIsInPersonalViewStateName = "ItemIsInPersonalView";

		// Token: 0x0400E820 RID: 59424
		protected const string ItemIsInSharedViewStateName = "ItemIsInSharedView";

		// Token: 0x0400E821 RID: 59425
		protected const string ItemIsDefaultPageStateName = "ItemIsDefaultPage";

		// Token: 0x0400E822 RID: 59426
		protected const string ItemIsMasterPageGalleryFileStateName = "ItemIsMasterPageGalleryFile";

		// Token: 0x0400E823 RID: 59427
		protected const string ItemCancelWorkflowEnabledStateName = "ItemCancelWorkflowEnabled";

		// Token: 0x0400E824 RID: 59428
		protected const string ItemHasFieldControlsStateName = "ItemHasFieldControls";

		// Token: 0x0400E825 RID: 59429
		protected const string ItemHasPersonalizableZonesStateName = "ItemHasPersonalizableZones";

		// Token: 0x0400E826 RID: 59430
		protected const string ItemHasCustomizableZonesStateName = "ItemHasCustomizableZones";

		// Token: 0x0400E827 RID: 59431
		protected const string UserHasContributorRightsStateName = "UserHasContributorRights";

		// Token: 0x0400E828 RID: 59432
		protected const string UserHasOverrideCheckoutRightsStateName = "UserHasOverrideCheckoutRights";

		// Token: 0x0400E829 RID: 59433
		protected const string UserHasApproverRightsStateName = "UserHasApproverRights";

		// Token: 0x0400E82A RID: 59434
		protected const string UserHasDeleteRightsStateName = "UserHasDeleteRights";

		// Token: 0x0400E82B RID: 59435
		protected const string UserHasManageWebRightsStateName = "UserHasManageWebRights";

		// Token: 0x0400E82C RID: 59436
		protected const string DocLibVersioningEnabledStateName = "DocLibVersioningEnabled";

		// Token: 0x0400E82D RID: 59437
		protected const string DocLibCheckoutRequiredStateName = "DocLibCheckoutRequired";

		// Token: 0x0400E82E RID: 59438
		protected const string DocLibMinorVersionsEnabledStateName = "DocLibMinorVersionsEnabled";

		// Token: 0x0400E82F RID: 59439
		protected const string DocLibApprovalEnabledStateName = "DocLibApprovalEnabled";

		// Token: 0x0400E830 RID: 59440
		protected const string DocLibWorkflowEnabledStateName = "DocLibWorkflowEnabled";

		// Token: 0x0400E831 RID: 59441
		protected const string ViewModeIsEditStateName = "ViewModeIsEdit";

		// Token: 0x0400E832 RID: 59442
		protected const string ViewModeHasSaveConflictStateName = "ViewModeHasSaveConflict";

		// Token: 0x0400E833 RID: 59443
		protected const string ViewModeIsWebPartDesignStateName = "ViewModeIsWebPartDesign";

		// Token: 0x0400E834 RID: 59444
		protected const string ForceShowStatus = "ForceShowStatus";

		// Token: 0x0400E835 RID: 59445
		protected const string ForceHideStatus = "ForceHideStatus";

		// Token: 0x0400E836 RID: 59446
		protected const string PageInState = "1";

		// Token: 0x0400E837 RID: 59447
		private const string inputCommentsClientIdString = "InputComments";

		// Token: 0x0400E838 RID: 59448
		internal const string ForceSavePostbackArgument = "forceSave";

		// Token: 0x0400E839 RID: 59449
		protected SPRibbonCommandHandler[] commandHandlers = new SPRibbonCommandHandler[18];

		// Token: 0x0400E83A RID: 59450
		protected Hashtable currentState = new Hashtable();

		// Token: 0x0400E83B RID: 59451
		protected string InitializeClientSideState;

		// Token: 0x0400E83C RID: 59452
		private bool isPageSaveConflict;

		// Token: 0x0400E83D RID: 59453
		private string contextUri;

		// Token: 0x0400E83E RID: 59454
		private string pageRenamedContextUri;

		// Token: 0x0400E83F RID: 59455
		private RibbonTrimmer ribbonTrimmer;

		// Token: 0x0400E840 RID: 59456
		private string errorMessage;

		// Token: 0x0400E841 RID: 59457
		private string errorTitle;

		// Token: 0x0400E842 RID: 59458
		private uint remedialActionCount;

		// Token: 0x0400E843 RID: 59459
		private string[] remedialActionButtonText;

		// Token: 0x0400E844 RID: 59460
		private string[] remedialActionCommand;

		// Token: 0x0400E845 RID: 59461
		private string remedialDialogScript;

		// Token: 0x0400E846 RID: 59462
		protected ArrayList statusMessages = new ArrayList();

		// Token: 0x0400E847 RID: 59463
		protected string[] ColorNameFromPriority = new string[] { "blue", "green", "yellow", "red" };

		// Token: 0x0200241C RID: 9244
		public enum TransitionCommandHandler
		{
			// Token: 0x0400E849 RID: 59465
			Save,
			// Token: 0x0400E84A RID: 59466
			SaveBeforeNavigate,
			// Token: 0x0400E84B RID: 59467
			SaveAndStopEditing,
			// Token: 0x0400E84C RID: 59468
			Edit,
			// Token: 0x0400E84D RID: 59469
			DontSaveAndStopEdit,
			// Token: 0x0400E84E RID: 59470
			Checkin,
			// Token: 0x0400E84F RID: 59471
			Checkout,
			// Token: 0x0400E850 RID: 59472
			OverrideCheckout,
			// Token: 0x0400E851 RID: 59473
			DiscardCheckout,
			// Token: 0x0400E852 RID: 59474
			SubmitForApproval,
			// Token: 0x0400E853 RID: 59475
			CancelApproval,
			// Token: 0x0400E854 RID: 59476
			Publish,
			// Token: 0x0400E855 RID: 59477
			Unpublish,
			// Token: 0x0400E856 RID: 59478
			Approve,
			// Token: 0x0400E857 RID: 59479
			Reject,
			// Token: 0x0400E858 RID: 59480
			Delete,
			// Token: 0x0400E859 RID: 59481
			UpdatePageState,
			// Token: 0x0400E85A RID: 59482
			SaveAndPublish,
			// Token: 0x0400E85B RID: 59483
			NumberOfCommandHandlers
		}

		// Token: 0x0200241D RID: 9245
		protected enum PageStateStatusBarPriority
		{
			// Token: 0x0400E85D RID: 59485
			Low,
			// Token: 0x0400E85E RID: 59486
			Medium,
			// Token: 0x0400E85F RID: 59487
			High,
			// Token: 0x0400E860 RID: 59488
			Error
		}
	}
}

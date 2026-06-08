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

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SPPageStateControl : SPControl
{
	public enum TransitionCommandHandler
	{
		Save,
		SaveBeforeNavigate,
		SaveAndStopEditing,
		Edit,
		DontSaveAndStopEdit,
		Checkin,
		Checkout,
		OverrideCheckout,
		DiscardCheckout,
		SubmitForApproval,
		CancelApproval,
		Publish,
		Unpublish,
		Approve,
		Reject,
		Delete,
		UpdatePageState,
		SaveAndPublish,
		NumberOfCommandHandlers
	}

	protected enum PageStateStatusBarPriority
	{
		Low,
		Medium,
		High,
		Error
	}

	protected const string ItemIsWebPartPageStateName = "ItemIsWebPartPage";

	protected const string ItemIsWikiPageStateName = "ItemIsWikiPage";

	protected const string ItemIsFormsPageStateName = "ItemIsFormsPage";

	protected const string ItemIsInLibraryStateName = "ItemIsInLibrary";

	protected const string ItemIsMajorVersionStateName = "ItemIsMajorVersion";

	protected const string ItemIsMinorVersionStateName = "ItemIsMinorVersion";

	protected const string ItemHasCheckedInVersionStateName = "ItemHasCheckedInVersion";

	protected const string ItemIsCheckedOutToCurrentUserStateName = "ItemIsCheckedOutToCurrentUser";

	protected const string ItemIsCheckedOutToOtherUserStateName = "ItemIsCheckedOutToOtherUser";

	protected const string ItemIsCheckedOutToSystemUserStateName = "ItemIsCheckedOutToSystemUser";

	protected const string ItemIsRejectedStateName = "ItemIsRejected";

	protected const string ItemHasWorkflowRunningStateName = "ItemHasWorkflowRunning";

	protected const string ItemIsPendingApprovalStateName = "ItemIsPendingApproval";

	protected const string ItemIsScheduledStateName = "ItemIsScheduled";

	protected const string ItemIsInPersonalViewStateName = "ItemIsInPersonalView";

	protected const string ItemIsInSharedViewStateName = "ItemIsInSharedView";

	protected const string ItemIsDefaultPageStateName = "ItemIsDefaultPage";

	protected const string ItemIsMasterPageGalleryFileStateName = "ItemIsMasterPageGalleryFile";

	protected const string ItemCancelWorkflowEnabledStateName = "ItemCancelWorkflowEnabled";

	protected const string ItemHasFieldControlsStateName = "ItemHasFieldControls";

	protected const string ItemHasPersonalizableZonesStateName = "ItemHasPersonalizableZones";

	protected const string ItemHasCustomizableZonesStateName = "ItemHasCustomizableZones";

	protected const string UserHasContributorRightsStateName = "UserHasContributorRights";

	protected const string UserHasOverrideCheckoutRightsStateName = "UserHasOverrideCheckoutRights";

	protected const string UserHasApproverRightsStateName = "UserHasApproverRights";

	protected const string UserHasDeleteRightsStateName = "UserHasDeleteRights";

	protected const string UserHasManageWebRightsStateName = "UserHasManageWebRights";

	protected const string DocLibVersioningEnabledStateName = "DocLibVersioningEnabled";

	protected const string DocLibCheckoutRequiredStateName = "DocLibCheckoutRequired";

	protected const string DocLibMinorVersionsEnabledStateName = "DocLibMinorVersionsEnabled";

	protected const string DocLibApprovalEnabledStateName = "DocLibApprovalEnabled";

	protected const string DocLibWorkflowEnabledStateName = "DocLibWorkflowEnabled";

	protected const string ViewModeIsEditStateName = "ViewModeIsEdit";

	protected const string ViewModeHasSaveConflictStateName = "ViewModeHasSaveConflict";

	protected const string ViewModeIsWebPartDesignStateName = "ViewModeIsWebPartDesign";

	protected const string ForceShowStatus = "ForceShowStatus";

	protected const string ForceHideStatus = "ForceHideStatus";

	protected const string PageInState = "1";

	private const string inputCommentsClientIdString = "InputComments";

	internal const string ForceSavePostbackArgument = "forceSave";

	protected SPRibbonCommandHandler[] commandHandlers = new SPRibbonCommandHandler[18];

	protected Hashtable currentState = new Hashtable();

	protected string InitializeClientSideState;

	private bool isPageSaveConflict;

	private string contextUri;

	private string pageRenamedContextUri;

	private RibbonTrimmer ribbonTrimmer;

	private string errorMessage;

	private string errorTitle;

	private uint remedialActionCount;

	private string[] remedialActionButtonText;

	private string[] remedialActionCommand;

	private string remedialDialogScript;

	protected ArrayList statusMessages = new ArrayList();

	protected string[] ColorNameFromPriority = new string[4] { "blue", "green", "yellow", "red" };

	public static string InputCommentsClientId => "InputComments";

	public virtual string CurrentItemVersion => SPPageStateContext.CurrentItemVersion;

	public virtual string CurrentItemCheckoutOwner => SPPageStateContext.CurrentItemCheckoutOwnerId;

	public string ContextUri
	{
		get
		{
			if (!string.IsNullOrEmpty(pageRenamedContextUri))
			{
				contextUri = pageRenamedContextUri;
			}
			else if (contextUri == null)
			{
				if (SPAlternateUrl.ContextUri == null)
				{
					contextUri = string.Empty;
				}
				else
				{
					contextUri = SPAlternateUrl.ContextUri.PathAndQuery;
				}
			}
			return contextUri;
		}
	}

	protected RibbonTrimmer RibbonTrimmer
	{
		get
		{
			return ribbonTrimmer;
		}
		set
		{
			ribbonTrimmer = value;
		}
	}

	internal bool IsPageSaveConflict
	{
		get
		{
			return isPageSaveConflict;
		}
		set
		{
			isPageSaveConflict = value;
		}
	}

	public string SerializedPageState
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PageState =");
			PageStateUtilities.JsonizeHashtable(stringBuilder, currentState);
			return stringBuilder.ToString();
		}
	}

	public bool HasError => remedialActionCount != 0;

	public string SerializedErrorState
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{ 'Message': '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(errorMessage));
			stringBuilder.Append("', 'Title' : '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(errorTitle));
			stringBuilder.Append("', 'ButtonCount' :");
			stringBuilder.Append(remedialActionCount);
			if (remedialActionCount != 0)
			{
				stringBuilder.Append(", 'ButtonText' : [");
				for (uint num = 0u; num < remedialActionCount; num++)
				{
					stringBuilder.Append("'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(remedialActionButtonText[num]));
					stringBuilder.Append("',");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("], 'ButtonCommand' : [");
				for (uint num2 = 0u; num2 < remedialActionCount; num2++)
				{
					stringBuilder.Append("'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(remedialActionCommand[num2]));
					stringBuilder.Append("',");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
				stringBuilder.Append("]");
			}
			if (!string.IsNullOrEmpty(remedialDialogScript))
			{
				stringBuilder.Append(", 'ShowErrorDialogScript' : '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(remedialDialogScript));
				stringBuilder.Append("'");
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}

	public string SerializedPageStatusMessages
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder.Append("SP.Ribbon.PageState.ImportedNativeData.StatusTitle = [");
			stringBuilder2.Append("SP.Ribbon.PageState.ImportedNativeData.StatusBody = [");
			for (int i = 0; i < statusMessages.Count; i++)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)statusMessages[i];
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
			stringBuilder.Append(ColorNameFromPriority[(int)StatusBarColor]);
			stringBuilder.Append("';");
			return stringBuilder.ToString();
		}
	}

	protected virtual PageStateStatusBarPriority StatusBarColor
	{
		get
		{
			PageStateStatusBarPriority result = PageStateStatusBarPriority.Low;
			if (currentState["ItemIsMinorVersion"] != null || currentState["ItemIsCheckedOutToCurrentUser"] != null || currentState["ItemIsCheckedOutToOtherUser"] != null)
			{
				result = PageStateStatusBarPriority.High;
			}
			return result;
		}
	}

	public string GetClientSideCommandAction(TransitionCommandHandler handlerType)
	{
		if (commandHandlers[(int)handlerType] == null)
		{
			return string.Empty;
		}
		return commandHandlers[(int)handlerType].HandlerCommand;
	}

	internal SPRibbonCommandHandler GetCommandHandler(TransitionCommandHandler handlerType)
	{
		return commandHandlers[(int)handlerType];
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public static SPPageStateControl GetCurrent(Page page)
	{
		if (page == null)
		{
			return null;
		}
		return page.Items[typeof(SPPageStateControl)] as SPPageStateControl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Items[typeof(SPPageStateControl)] = this;
		if (SPContext.Current.InSavePostBack || !Page.GetType().IsSubclassOf(typeof(WebPartPage)))
		{
			Visible = false;
		}
		if (SPPageStateContext.ContextualWeb != null && SPPageStateContext.ContextualWeb.UIVersion >= 4)
		{
			RibbonTrimmer = new RibbonTrimmer(SPRibbon.GetCurrent(Page));
		}
		else
		{
			RibbonTrimmer = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		using (new SPMonitoredScope("SPPageStateControl:OnLoad", TraceSeverity.Verbose, new SPExecutionTimeCounter(500u), new SPSqlQueryCounter()))
		{
			base.OnLoad(e);
			if (Visible && (!SPUtilityInternal.IsUserAuthenticated || PageStateUtilities.IsFormPage() || !SPContext.Current.ShowRibbon(Page)))
			{
				Visible = false;
			}
			if (!Visible)
			{
				return;
			}
			PageStateActionButton current = PageStateActionButton.GetCurrent(Page);
			if (current != null)
			{
				current.Visible = SiteActions.ShouldShowEditPageMenuItem(Page);
			}
			string text = string.Empty;
			string text2 = string.Empty;
			if (Page.IsPostBack)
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
			SPPageContentManager.RegisterHiddenField(Page, "MSOAuthoringConsole_FormContext", text);
			SPPageContentManager.RegisterHiddenField(Page, "MSOAC_EditDuringWorkflow", text2);
			SPPageContentManager.RegisterHiddenField(Page, InputCommentsClientId, "");
			PopulateCommandHandlers();
			for (int i = 0; i < commandHandlers.Length; i++)
			{
				if (commandHandlers[i] != null)
				{
					Controls.Add(commandHandlers[i]);
				}
			}
			if (SPPageStateContext.IsPageCurrentlyInSomeEditMode(Page))
			{
				SPContext.Current.FormContext.EnableInputFieldLabels = true;
			}
		}
	}

	protected void EnsurePageCheckedOut()
	{
		SPList contextualList = SPPageStateContext.ContextualList;
		if (contextualList == null || !contextualList.ForceCheckout)
		{
			return;
		}
		SPFile contextualFile = SPPageStateContext.ContextualFile;
		if (contextualFile == null || WebPartManager.GetCurrentWebPartManager(Page).Personalization.Scope != PersonalizationScope.Shared)
		{
			return;
		}
		if (contextualFile.CheckOutType == SPFile.SPCheckOutType.None)
		{
			if (!Page.IsPostBack && !SPPageStateContext.ContextualWeb.AllowUnsafeUpdates)
			{
				ULS.SendTraceTag(1664120168u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Current page can not be edited because it is a GET request: {0}", ContextUri);
				SetErrorCondition(SPResource.GetString("PageStateCheckOutFailedGetRequest"), 1u, new string[1] { SPResource.GetString("PageStateOkButton") }, new string[1] { GetClientSideCommandAction(TransitionCommandHandler.Edit) });
			}
			else
			{
				contextualFile.CheckOut();
				contextualFile.Update();
				OnPageStateChanged();
			}
		}
		else if (SPPageStateContext.IsCheckedOutByOtherUser(contextualFile))
		{
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(ContextUri);
			ULS.SendTraceTag(1664120169u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Current page can not be edited because it is checked out by another user: {0}", text);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SP.Ribbon.PageState.PageStateHandler.EnableSaveBeforeNavigate(false);");
			stringBuilder.Append("SP.Utilities.HttpUtility.navigateTo('");
			stringBuilder.Append(text);
			stringBuilder.Append("');");
			SetErrorCondition(SPResource.GetString("PageStatePageCheckedOutBySomebodyElse"), 1u, new string[1] { SPResource.GetString("PageStateOkButton") }, new string[1] { stringBuilder.ToString() });
		}
	}

	public bool EnsureItemSavedIfEditMode(string eventArgument)
	{
		bool forceSave = false;
		if (string.CompareOrdinal(eventArgument, "forceSave") == 0)
		{
			forceSave = true;
		}
		return EnsureItemSavedIfEditMode(forceSave);
	}

	public virtual bool EnsureItemSavedIfEditMode(bool forceSave)
	{
		SaveAndStopEditCommandHandler saveAndStopEditCommandHandler = GetCommandHandler(TransitionCommandHandler.SaveAndStopEditing) as SaveAndStopEditCommandHandler;
		string overwriteCommandHandler = string.Empty;
		if (saveAndStopEditCommandHandler != null)
		{
			overwriteCommandHandler = saveAndStopEditCommandHandler.ForceSaveCommand;
		}
		return EnsureItemSavedIfEditMode(forceSave, overwriteCommandHandler, GetClientSideCommandAction(TransitionCommandHandler.DontSaveAndStopEdit));
	}

	public bool EnsureItemSavedIfEditMode(bool forceSave, string overwriteCommandHandler, string discardChangesCommandHandler)
	{
		bool flag = false;
		if (SPPageStateContext.FormContextMode == SPControlMode.Edit && WebPartManager.GetCurrentWebPartManager(Page).Personalization.Scope == PersonalizationScope.Shared)
		{
			Page.Validate();
			if (Page.IsValid)
			{
				SPContext context = SPContext.GetContext(HttpContext.Current);
				if (context.Item is SPListItem sPListItem)
				{
					WikiEditPage wikiEditPage = Page as WikiEditPage;
					try
					{
						if (wikiEditPage != null)
						{
							wikiEditPage.SavePageContent(forceSave);
						}
						else
						{
							SPWebPartManager wpmgr = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
							WikiPageWebPartSaver.SaveWebPartsInRichText(wpmgr);
							if (!forceSave)
							{
								if (CurrentItemVersion != SPPageStateContext.AuthoredItemVersion)
								{
									ULS.SendTraceTag(909391978u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Item {0}, version {1} tried to save on top of version {2}: ", ContextUri, SPPageStateContext.AuthoredItemVersion, CurrentItemVersion);
									flag = false;
									string[] array = new string[3]
									{
										SPResource.GetString("PageStatePreviewButton"),
										SPResource.GetString("PageStateOverwriteButton"),
										SPResource.GetString("PageStateExitNoSaveButton")
									};
									string text = PageStateUtilities.PreviewUrl(SPAlternateUrl.ContextUri);
									StringBuilder stringBuilder = new StringBuilder();
									stringBuilder.Append("window.top.open('");
									stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
									stringBuilder.Append("', '_blank');");
									string[] array2 = new string[3]
									{
										stringBuilder.ToString(),
										overwriteCommandHandler,
										discardChangesCommandHandler
									};
									SetErrorCondition(SPResource.GetString("PageStateSaveConflict"), (uint)array.GetLength(0), array, array2);
									if (wikiEditPage != null)
									{
										SetErrorDialogScript(wikiEditPage.BuildWikiPopupConflictScript("PageStateGroupSave"));
									}
									else
									{
										SetErrorDialogScript(BuildSaveConflictDialogScript(sPListItem, text, discardChangesCommandHandler, overwriteCommandHandler));
									}
									IsPageSaveConflict = true;
									return flag;
								}
								sPListItem.Update();
							}
							else
							{
								sPListItem.SystemUpdate();
							}
							pageRenamedContextUri = null;
							string text2 = SPHttpUtility.UrlPathEncodeEx(SPUtility.ConcatUrls(context.Web.ServerRelativePath, sPListItem.Path));
							if (!string.IsNullOrEmpty(text2))
							{
								int num = ContextUri.IndexOf('?');
								if (num > 0)
								{
									text2 += ContextUri.Substring(num);
								}
								pageRenamedContextUri = text2;
							}
						}
						OnPageStateChanged();
						ULS.SendTraceTag(909391977u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Item saved: {0}", ContextUri);
						flag = true;
					}
					catch (SPException ex)
					{
						SetGenericBlockingMessage(ex.Message);
						flag = false;
					}
				}
				if (flag)
				{
					RefreshAuthoredItemVersion();
				}
			}
			else
			{
				ULS.SendTraceTag(909402416u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Failed to save item due to page validation");
				AddErrorStatus(SPResource.GetString("PageStateValidationFailure"));
			}
		}
		else
		{
			flag = true;
		}
		return flag;
	}

	protected virtual void RefreshAuthoredItemVersion()
	{
		SPPageStateContext.SetAuthoredItemInformation(Page, CurrentItemVersion, CurrentItemCheckoutOwner);
	}

	internal static string BuildSaveConflictDialogScript(SPListItem item, string mergeChangesUrl, string discardScript, string overwriteScript)
	{
		int num = 0;
		object obj = item["Editor"];
		if (obj != null)
		{
			SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(SPContext.Current.Web, obj.ToString());
			num = sPFieldUserValue.LookupId;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("showSaveConflictDialog(");
		stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append(",'");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("WikiSaveConflictContinueEditing")), new object[1] { "<a href='#' onclick=\"CommandUIExecuteCommand('PageStateGroupSave');return false;\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("WikiSaveConflictSavePage")) + "</a>" })));
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(mergeChangesUrl));
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(SPResource.GetString("WikiSaveConflictMergeChangesSource"))));
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(discardScript));
		stringBuilder.Append("','");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(overwriteScript));
		stringBuilder.Append("');");
		return stringBuilder.ToString();
	}

	public void SetGenericBlockingMessage(string msg)
	{
		SetErrorCondition(msg, 1u, new string[1] { SPResource.GetString("PageStateOkButton") }, new string[1] { "SP.Ribbon.PageState.PageStateHandler.dismissErrorDialog();" });
	}

	public void SetErrorCondition(string ErrorMessage, uint RemedialActionCount, string[] RemedialActionButtonText, string[] RemedialActionCommand)
	{
		errorTitle = SPResource.GetString("PageStateErrorTitle");
		errorMessage = ErrorMessage;
		remedialActionCount = RemedialActionCount;
		remedialActionButtonText = RemedialActionButtonText;
		remedialActionCommand = RemedialActionCommand;
	}

	public void SetErrorDialogScript(string dialogScript)
	{
		remedialDialogScript = dialogScript;
	}

	internal string GetStateUpdateScript()
	{
		currentState.Clear();
		PopulateStates();
		PopulateStatusMessages();
		return "ExecuteOrDelayUntilScriptLoaded(function () {\r\nif (window.SP && SP.Ribbon && SP.Ribbon.PageState && SP.Ribbon.PageState.ImportedNativeData) \r\n{\r\n" + SerializedPageState + "\r\n    SP.Ribbon.PageState.ImportedNativeData.PageState = PageState;\r\n" + SerializedPageStatusMessages + "\r\n    SP.Ribbon.PageState.PageStateHandler.showPageStatus();\r\n}\r\n}, 'sp.ribbon.js');";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		using (new SPMonitoredScope("SPPageStateControl:OnPreRender", 500u, new SPSqlQueryCounter()))
		{
			base.OnPreRender(e);
			if (SPPageStateContext.IsPageCurrentlyInSomeEditMode(Page))
			{
				EnsurePageCheckedOut();
			}
			currentState.Clear();
			PopulateStates();
			PageStateActionButton current = PageStateActionButton.GetCurrent(Page);
			SPRibbon current2 = SPRibbon.GetCurrent(Page);
			if (!Visible || current2 == null || !current2.Visible || !current2.CommandUIVisible)
			{
				if (current != null)
				{
					current.Visible = false;
				}
				if (current2 == null || !currentState.ContainsKey("ForceShowStatus"))
				{
					return;
				}
			}
			PopulateStatusMessages();
			if (!currentState.ContainsKey("UserHasContributorRights"))
			{
				current2.TrimById("Ribbon.EditingTools.CPEditTab.EditAndCheckout");
				current2.TrimById("Ribbon.WikiPageTab.EditAndCheckout");
			}
			if (!currentState.ContainsKey("UserHasApproverRights"))
			{
				current2.TrimById("Ribbon.PublishTab.Publishing.Approve");
				current2.TrimById("Ribbon.PublishTab.Publishing.Reject");
			}
			if (!currentState.ContainsKey("UserHasManageWebRights"))
			{
				current2.TrimById("Ribbon.WikiPageTab.PageActions.SetHomePage");
			}
			if (RibbonTrimmer != null)
			{
				RibbonTrimmer.Trim();
			}
			if (!IsPageSaveConflict)
			{
				RefreshAuthoredItemVersion();
			}
			if (currentState["ViewModeIsEdit"] != null)
			{
				if (string.IsNullOrEmpty(current2.ActiveTabId) && string.IsNullOrEmpty(current2.InitialTabId))
				{
					current2.SetInitialTabId("Ribbon.WikiPageTab", "WSSPageStateVisibilityContext");
					current2.Minimized = false;
					current2.ServerRendered = false;
				}
				SPPageContentManager.RegisterStartupScript(Page, typeof(EditCommandHandler), "SaveBeforeNavigate", "ExecuteOrDelayUntilScriptLoaded(\r\n        function()\r\n        {\r\n            SP.Ribbon.PageState.PageStateHandler.EnableSaveBeforeNavigate(true);\r\n        },\r\n    \"sp.ribbon.js\");");
				SPPageContentManager.RegisterOnSubmitStatement(Page, typeof(SaveBeforeNavigateHandler), "disableSaveBeforePostback", "SP.Ribbon.PageState.PageStateHandler.ignoreNextUnload = true;");
			}
			if (current != null && current.Visible)
			{
				current.Action = ((currentState["ViewModeIsEdit"] != null) ? PageStateAction.Save : PageStateAction.Edit);
			}
		}
		ScriptManager.RegisterOnSubmitStatement(Page, typeof(SPPageStateControl), "pageStateOnSubmit", "if (typeof(SP) != 'undefined' && SP.Ribbon && SP.Ribbon.PageState && SP.Ribbon.PageState.PageStateHandler && SP.Ribbon.PageState.PageStateHandler.pageStateOnSubmit) SP.Ribbon.PageState.PageStateHandler.pageStateOnSubmit();");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var PageState = {};");
		stringBuilder.Append("var PageStateEnabledHandler = {};");
		stringBuilder.Append("var PageStateCommandHandler = {};");
		stringBuilder.Append(SerializedPageState);
		stringBuilder.Append("PageStateEnabledHandler = {");
		for (int i = 0; i < commandHandlers.Length; i++)
		{
			if (commandHandlers[i] != null)
			{
				SPRibbonCommandHandler sPRibbonCommandHandler = commandHandlers[i];
				stringBuilder.Append("'");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPRibbonCommandHandler.ClientSideCommandId));
				stringBuilder.Append("':'");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPRibbonCommandHandler.IsEnabledHandler));
				stringBuilder.Append("',");
			}
		}
		if (commandHandlers.Length > 0)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		stringBuilder.Append("};");
		stringBuilder.Append("PageStateCommandHandler = {");
		for (int j = 0; j < commandHandlers.Length; j++)
		{
			if (commandHandlers[j] != null)
			{
				SPRibbonCommandHandler sPRibbonCommandHandler2 = commandHandlers[j];
				stringBuilder.Append("'");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPRibbonCommandHandler2.ClientSideCommandId));
				stringBuilder.Append("':'");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(sPRibbonCommandHandler2.HandlerCommand));
				stringBuilder.Append("',");
			}
		}
		if (commandHandlers.Length > 0)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		stringBuilder.Append("};");
		stringBuilder.Append("var Notification = {};var PageErrorState = {};");
		stringBuilder.Append("PageErrorState = ");
		stringBuilder.Append(SerializedErrorState);
		stringBuilder.Append(";");
		stringBuilder.Append("\r\nfunction InitPageStateHandler()\r\n{\r\n    SP.Ribbon.PageState.ImportedNativeData = function SP_Ribbon_PageStateHandler_ImportedNativeData()\r\n    {\r\n    }\r\n    SP.Ribbon.PageState.NativeErrorState = function SP_Ribbon_PageStateHandler_NativeErrorState()\r\n    {\r\n    }\r\n    SP.Ribbon.PageState.ImportedNativeData.PageState = PageState;\r\n    SP.Ribbon.PageState.ImportedNativeData.CommandHandlers = PageStateCommandHandler;\r\n    SP.Ribbon.PageState.ImportedNativeData.EnabledHandlers = PageStateEnabledHandler;\r\n    SP.Ribbon.PageState.NativeErrorState = PageErrorState;");
		stringBuilder.Append(SerializedPageStatusMessages);
		stringBuilder.Append("\r\n    SP.Ribbon.PageState.CallNativeFunction = function SP_Ribbon_PageState_PageStateHandler_CallNativeFunction(fnName)\r\n    {\r\n        return eval(fnName);\r\n    }\r\n    pm = SP.Ribbon.PageManager.get_instance();\r\n    var psh = new SP.Ribbon.PageState.PageStateHandler();\r\n    pm.addPageComponent(psh);\r\n    SP.Ribbon.PageState.Handlers.registerCommentsHandler();\r\n    pm.get_commandDispatcher().executeCommand(Commands.CommandIds.ApplicationStateChanged, null)\r\n}\r\nfunction DelayUntilRibbonLoaded()\r\n{\r\n    ExecuteOrDelayUntilScriptLoaded(InitPageStateHandler, \"sp.ribbon.js\");\r\n}\r\n_spBodyOnLoadFunctionNames.push(\"DelayUntilRibbonLoaded\")\r\n");
		if (DeltaPage.IsRenderingDelta(Page))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(SPPageStateControl), "RibbonPageState", stringBuilder.ToString());
		}
		else
		{
			Page.ClientScript.RegisterStartupScript(typeof(SPPageStateControl), "RibbonPageState", stringBuilder.ToString(), addScriptTags: true);
		}
	}

	public virtual void OnPageStateChanged()
	{
		SPContext.Current.ResetItem();
	}

	protected virtual void PopulateCommandHandlers()
	{
		commandHandlers[3] = new EditCommandHandler(this);
		commandHandlers[0] = new SaveCommandHandler(this);
		commandHandlers[1] = new SaveBeforeNavigateHandler(this);
		commandHandlers[4] = new DontSaveAndStopCommandHandler(this);
		commandHandlers[2] = new SaveAndStopEditCommandHandler(this);
		commandHandlers[17] = new SaveAndPublishCommandHandler(this);
		commandHandlers[5] = new CheckinCommandHandler(this);
		commandHandlers[6] = new CheckoutCommandHandler(this);
		commandHandlers[7] = new OverrideCheckoutCommandHandler(this);
		commandHandlers[8] = new DiscardCheckoutCommandHandler(this);
		commandHandlers[11] = new PublishCommandHandler(this);
		commandHandlers[12] = new UnpublishCommandHandler(this);
		commandHandlers[9] = new SubmitForApprovalCommandHandler(this);
		commandHandlers[10] = new CancelApprovalCommandHandler(this);
		commandHandlers[13] = new ApproveCommandHandler(this);
		commandHandlers[14] = new RejectCommandHandler(this);
		commandHandlers[15] = new DeleteCommandHandler(this);
		commandHandlers[16] = new UpdatePageStateCommandHandler(this);
	}

	public virtual void PopulateStates()
	{
		SPUser contextualUser = SPPageStateContext.ContextualUser;
		SPList contextualList = SPPageStateContext.ContextualList;
		SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
		SPFile contextualFile = SPPageStateContext.ContextualFile;
		CombinedBasePermissions combinedBasePermissions = new CombinedBasePermissions();
		SPControlMode formContextMode = SPPageStateContext.FormContextMode;
		Page page = Page;
		SPControlMode contextualControlMode = SPPageStateContext.GetContextualControlMode(page);
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(page);
		if (PageStateUtilities.IsFormPage())
		{
			currentState["ItemIsFormsPage"] = "1";
		}
		if (contextualListItem != null && SPUtility.IsCheckedOut(contextualListItem))
		{
			try
			{
				SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(SPPageStateContext.ContextualWeb, (string)contextualListItem["CheckoutUser"]);
				if (sPFieldUserValue == null || contextualUser == null)
				{
					currentState["ItemIsCheckedOutToOtherUser"] = "";
				}
				else if (sPFieldUserValue.LookupId == contextualUser.ID)
				{
					currentState["ItemIsCheckedOutToCurrentUser"] = "1";
				}
				else
				{
					currentState["ItemIsCheckedOutToOtherUser"] = sPFieldUserValue.Title;
					if (sPFieldUserValue.LookupId == 1073741823)
					{
						currentState["ItemIsCheckedOutToSystemUser"] = bool.TrueString;
					}
				}
			}
			catch (SPException)
			{
				currentState["ItemIsCheckedOutToOtherUser"] = "";
			}
		}
		if (contextualListItem != null && contextualFile != null && (combinedBasePermissions.ListItemPermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems && (combinedBasePermissions.ListItemPermissions & SPBasePermissions.ViewVersions) == SPBasePermissions.ViewVersions && (!SPUtility.IsCheckedOut(contextualListItem) || (!contextualListItem.ParentList.EnableMinorVersions && contextualFile.MajorVersion > 1) || (contextualListItem.ParentList.EnableMinorVersions && (contextualFile.MajorVersion >= 1 || contextualFile.MinorVersion > 1))))
		{
			currentState["ItemHasCheckedInVersion"] = "1";
		}
		if (contextualListItem != null)
		{
			switch (PageStateUtilities.GetModerationStatus(contextualListItem))
			{
			case SPModerationStatusType.Scheduled:
				currentState["ItemIsScheduled"] = "1";
				break;
			case SPModerationStatusType.Denied:
				currentState["ItemIsRejected"] = "1";
				break;
			case SPModerationStatusType.Pending:
				currentState["ItemIsPendingApproval"] = "1";
				break;
			}
		}
		if (formContextMode == SPControlMode.Edit)
		{
			currentState["ViewModeIsEdit"] = "1";
		}
		if (contextualControlMode == SPControlMode.Edit)
		{
			currentState["ViewModeIsWebPartDesign"] = "1";
		}
		if (contextualListItem != null && contextualFile != null)
		{
			switch (contextualListItem.Level)
			{
			case SPFileLevel.Checkout:
				currentState["ItemIsCheckedOutToCurrentUser"] = "1";
				break;
			case SPFileLevel.Draft:
				currentState["ItemIsMinorVersion"] = "1";
				break;
			case SPFileLevel.Published:
				currentState["ItemIsMajorVersion"] = "1";
				break;
			}
		}
		if (PageStateUtilities.IsDocLibListItem(contextualListItem))
		{
			currentState["ItemIsInLibrary"] = "1";
		}
		if (currentWebPartManager == null || currentWebPartManager.Personalization.Scope == PersonalizationScope.Shared)
		{
			currentState["ItemIsInSharedView"] = "1";
		}
		else
		{
			currentState["ItemIsInPersonalView"] = "1";
		}
		if (contextualListItem != null && contextualFile != null && SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.IsWebWelcomePage)
		{
			currentState["ItemIsDefaultPage"] = "1";
		}
		bool flag = false;
		bool flag2 = false;
		if (currentWebPartManager != null && currentWebPartManager.Zones != null && currentWebPartManager.Zones.Count > 0)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPartZone zone in currentWebPartManager.Zones)
			{
				if (zone is Microsoft.SharePoint.WebPartPages.WebPartZone webPartZone2)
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
				currentState["ItemHasPersonalizableZones"] = "1";
			}
			if (flag2)
			{
				currentState["ItemHasCustomizableZones"] = "1";
			}
		}
		if (contextualList != null && contextualList.EnableMinorVersions)
		{
			currentState["DocLibMinorVersionsEnabled"] = "1";
		}
		if (contextualList != null && contextualList.ForceCheckout)
		{
			currentState["DocLibCheckoutRequired"] = "1";
		}
		if (contextualList != null && contextualList.EnableModeration)
		{
			currentState["DocLibApprovalEnabled"] = "1";
		}
		if (contextualList != null && contextualList.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			currentState["ItemIsWikiPage"] = "1";
		}
		SPFormContext formContext = SPContext.Current.FormContext;
		if (formContext != null && formContext.FieldControlCollection != null && formContext.FieldControlCollection.Count != 0)
		{
			currentState["ItemHasFieldControls"] = "1";
		}
		if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.EditListItems) != 0)
		{
			currentState["UserHasContributorRights"] = "1";
		}
		if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.CancelCheckout) != 0)
		{
			currentState["UserHasOverrideCheckoutRights"] = "1";
		}
		if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.ApproveItems) != 0)
		{
			currentState["UserHasApproverRights"] = "1";
		}
		if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.DeleteListItems) != 0)
		{
			currentState["UserHasDeleteRights"] = "1";
		}
		if ((combinedBasePermissions.SitePermissions & SPBasePermissions.ManageWeb) != 0)
		{
			currentState["UserHasManageWebRights"] = "1";
		}
		if ((combinedBasePermissions.ListItemPermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems && contextualList != null && contextualList.DefaultContentApprovalWorkflowId != Guid.Empty)
		{
			currentState["DocLibWorkflowEnabled"] = "1";
		}
	}

	public void AddErrorStatus(string msg)
	{
		SetErrorCondition(msg, 0u, null, null);
		statusMessages.Insert(0, new DictionaryEntry(SPResource.GetString("PageStatusErrorHeader"), msg));
	}

	public virtual void PopulateStatusMessages()
	{
		SPListItem contextualListItem = SPPageStateContext.ContextualListItem;
		string value = string.Empty;
		if (contextualListItem != null && currentState["ItemIsFormsPage"] == null)
		{
			if (currentState["ItemIsInLibrary"] != null && currentState["DocLibMinorVersionsEnabled"] != null)
			{
				statusMessages.Add(new DictionaryEntry(SPResource.GetString("PageModeVersion"), contextualListItem["_UIVersionString"] as string));
			}
			SPModerationStatusType sPModerationStatusType = ((contextualListItem.ModerationInformation != null) ? contextualListItem.ModerationInformation.Status : SPModerationStatusType.Approved);
			if (currentState["ItemIsInPersonalView"] != null)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageInPersonalMode"));
			}
			else if (currentState["ItemIsCheckedOutToCurrentUser"] != null)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusBeingEditedByCurrentUser"));
			}
			else if (currentState["ItemIsCheckedOutToSystemUser"] != null)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusCheckedOutToSystem"));
			}
			else if (currentState["ItemIsCheckedOutToOtherUser"] != null)
			{
				value = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("PageStatusBeingEditedByOtherUser"), new object[1] { currentState["ItemIsCheckedOutToOtherUser"] }));
			}
			else if (currentState["ItemIsPendingApproval"] != null)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusPending"));
			}
			else if (sPModerationStatusType == SPModerationStatusType.Denied)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusDenied"));
			}
			else if (currentState["ItemIsMinorVersion"] != null)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusUnderReview"));
			}
			else if (sPModerationStatusType == SPModerationStatusType.Approved)
			{
				value = SPHttpUtility.HtmlEncode(SPResource.GetString("PageStatusLive"));
			}
			DictionaryEntry dictionaryEntry = new DictionaryEntry(SPResource.GetString("PageStatusHeader"), value);
			if (!statusMessages.Contains(dictionaryEntry))
			{
				statusMessages.Add(dictionaryEntry);
			}
		}
	}

	public static void RedirectToEditPropertiesPageIfAnyMissingRequiredFields(bool isUpload)
	{
		string editPropertiesURLIfAnyMissingRequiredFields = GetEditPropertiesURLIfAnyMissingRequiredFields(isUpload);
		if (editPropertiesURLIfAnyMissingRequiredFields != null)
		{
			PageStateUtilities.CleanRedirect(editPropertiesURLIfAnyMissingRequiredFields, encodeUrl: true, endResponse: true);
		}
	}

	public static string GetEditPropertiesURLIfAnyMissingRequiredFields(bool isUpload)
	{
		string result = null;
		SPContext current = SPContext.Current;
		if (current != null)
		{
			SPList list = current.List;
			SPListItem listItem = current.ListItem;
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
				result = stringBuilder.ToString();
			}
		}
		return result;
	}
}

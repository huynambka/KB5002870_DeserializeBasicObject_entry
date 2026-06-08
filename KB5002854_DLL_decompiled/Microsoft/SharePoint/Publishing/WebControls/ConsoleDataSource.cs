using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConsoleDataSource : WebControl, IHierarchicalDataSource
{
	internal const string ResourcesLink = "consoleCheckResourcesLink";

	private ConsoleNode rootNode;

	private ConsoleNode untrimmedRootNode;

	private ConsolePostBackContainer postBackContainer;

	private AuthoringStates currentState;

	private bool isDataSourcePopulated;

	private bool pageCheckOutAttempted;

	private bool hideDisabledItems;

	private static readonly object EventDataSourceChanged = new object();

	private static string prevMode = "PreviousAuthoringControlMode";

	private static string prevVersion = "PreviousAuthoringItemVersion";

	private static string prevUser = "PreviousAuthoringItemOwner";

	private bool loadHasBeenDoneAlready;

	public ConsoleNode RootNode => rootNode;

	public bool HideDisabledItems
	{
		get
		{
			return hideDisabledItems;
		}
		set
		{
			hideDisabledItems = value;
		}
	}

	internal ConsoleNode UntrimmedRootNode
	{
		get
		{
			return untrimmedRootNode;
		}
		set
		{
			untrimmedRootNode = value;
		}
	}

	private SPControlMode PreviousControlMode
	{
		get
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (ViewState[prevMode] == null)
			{
				return (SPControlMode)0;
			}
			return (SPControlMode)ViewState[prevMode];
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			ViewState[prevMode] = value;
		}
	}

	private string AuthoredItemVersion
	{
		get
		{
			return ViewState[prevVersion].ToString();
		}
		set
		{
			ViewState[prevVersion] = value;
		}
	}

	private string AuthoredItemOwner
	{
		get
		{
			return ViewState[prevUser].ToString();
		}
		set
		{
			ViewState[prevUser] = value;
		}
	}

	public event EventHandler DataSourceChanged
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		add
		{
			base.Events.AddHandler(EventDataSourceChanged, value);
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		remove
		{
			base.Events.RemoveHandler(EventDataSourceChanged, value);
		}
	}

	public ConsoleDataSource()
	{
		rootNode = new ConsoleNode();
		untrimmedRootNode = new ConsoleNode();
		postBackContainer = null;
		currentState = AuthoringStates.EmptyMask;
		pageCheckOutAttempted = false;
	}

	public ConsoleDataSource(ConsoleNode rootTreeNode)
	{
		rootNode = new ConsoleNode();
		untrimmedRootNode = rootTreeNode;
		postBackContainer = null;
		currentState = AuthoringStates.EmptyMask;
		pageCheckOutAttempted = false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public HierarchicalDataSourceView GetHierarchicalView(string viewPath)
	{
		if (!isDataSourcePopulated)
		{
			PopulateDataSource();
		}
		return new ConsoleDataSourceView(this, viewPath);
	}

	public virtual void PopulateDataSource()
	{
		ULS.SendTraceTag(913274478u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Begin Populate DataSource.");
		if (Visible || Enabled)
		{
			currentState = ConsoleNode.CurrentState(Page);
			ULS.SendTraceTag(913274479u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNodeCollection to be context trimmed for DataSource.");
			rootNode = trimActionTreeForContext(rootNode);
			ULS.SendTraceTag(913274480u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNodeCollection has been context trimmed for DataSource.");
		}
		isDataSourcePopulated = true;
		ULS.SendTraceTag(913274481u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "End Populate DataSource.");
	}

	internal void LoadDataSource()
	{
		ULS.SendTraceTag(913274482u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNodeCollection to be security trimmed for DataSource.");
		rootNode = ConsoleNode.TrimNodeForSecurity(this, untrimmedRootNode);
		ULS.SendTraceTag(913274483u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNodeCollection has been security trimmed for DataSource.");
		postBackContainer = new ConsolePostBackContainer(rootNode);
		Controls.Add(postBackContainer);
		EnsurePageNotInLockingWorkflowIfInEditMode();
		if (ConsoleUtilities.ContextualWeb.UIVersion == 3)
		{
			EnsurePageCheckedOutIfInEditMode();
			SetSaveOverlapProtectionIfInEditMode();
		}
	}

	private ConsoleNode trimActionTreeForContext(ConsoleNode treeNode)
	{
		if (treeNode == null)
		{
			return null;
		}
		ConsoleNode childlessClone = treeNode.ChildlessClone;
		treeNode.ReadyToCreateChildNodes = true;
		childlessClone.Enabled = treeNode.IsCurrentlyEnabled(currentState);
		if (treeNode.IsSpecificallyHidden(currentState) || (!childlessClone.Enabled && (hideDisabledItems || childlessClone.HideIfDisabled)))
		{
			return null;
		}
		ConsoleNodeCollection childConsoleNodes = treeNode.ChildConsoleNodes;
		foreach (ConsoleNode item in childConsoleNodes)
		{
			ConsoleNode consoleNode = trimActionTreeForContext(item);
			if (consoleNode != null)
			{
				childlessClone.ChildConsoleNodes.Add(consoleNode);
			}
		}
		return childlessClone;
	}

	private void retrieveItemVersion()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (ConsoleVisibleUtilities.CanConsoleCurrentlyBeVisible())
		{
			if ((int)PreviousControlMode == 0)
			{
				AuthoredItemVersion = ConsoleContext.CurrentItemVersion;
				AuthoredItemOwner = ConsoleContext.CurrentItemCheckoutOwnerId;
			}
			PreviousControlMode = ConsoleUtilities.FormContextMode;
			ConsoleContext.AuthoringItemVersion = AuthoredItemVersion;
			ConsoleContext.AuthoringItemCheckoutOwnerId = AuthoredItemOwner;
		}
	}

	private void persistItemVersion()
	{
		if (ConsoleVisibleUtilities.CanConsoleCurrentlyBeVisible())
		{
			AuthoredItemVersion = ConsoleContext.AuthoringItemVersion;
			AuthoredItemOwner = ConsoleContext.AuthoringItemCheckoutOwnerId;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		ConsoleUtilities.InitializeFormMode(Page);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!loadHasBeenDoneAlready)
		{
			if (!Page.IsPostBack)
			{
				retrieveItemVersion();
			}
			LoadDataSource();
			base.OnLoad(e);
			loadHasBeenDoneAlready = true;
		}
	}

	public void ForceInitLoad(EventArgs e)
	{
		OnInit(e);
		OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		base.LoadViewState(savedState);
		retrieveItemVersion();
	}

	private static void returnCheckOutFailedOnEditModeError(string errorMessageName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ConsoleUtilities.GetContextualFormModeFromPostedForm() != 1)
		{
			HttpContext current = HttpContext.Current;
			SPUtility.Redirect(ConsoleUtilities.AddQueryStringParameterToUrl(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.AbsoluteUri), "AuthoringError", errorMessageName), (SPRedirectFlags)64, current);
			return;
		}
		throw new SPException(Resources.GetFormattedString("CheckOutFailedGetRequestExceptionCase"));
	}

	private static void returnEditModeLockedByWorkflowError()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)ConsoleUtilities.GetContextualFormModeFromPostedForm() != 1)
		{
			HttpContext current = HttpContext.Current;
			SPUtility.Redirect(ConsoleUtilities.AddQueryStringParameterToUrl(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.AbsoluteUri), "AuthoringError", "EditModeLockedByWorkflow"), (SPRedirectFlags)64, current);
		}
	}

	private void SetSaveOverlapProtectionIfInEditMode()
	{
		if (ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
		{
			SPPageContentManager.RegisterHiddenField(Page, "MSO_PageAlreadySaved", "0");
			string text = "\nvar saveOverlapPrevReadyState = '';\nif (document.onreadystatechange != null)\n{\n   saveOverlapPrevReadyState = document.onreadystatechange;\n}\ndocument.onreadystatechange=fnCheckIfPageAlreadySaved;\nfunction fnCheckIfPageAlreadySaved()\n{\n   if (document.readyState==\"complete\")\n   {\n      if (document.forms['" + SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name) + "'].MSO_PageAlreadySaved.value == \"1\") {\n         if (g_bWarnBeforeLeave != undefined && g_bWarnBeforeLeave != null) { g_bWarnBeforeLeave = false; };\n             showConsoleMessage('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetFormattedString("NoClickingBackToEditMode")) + "', true);\n      }\n      if(saveOverlapPrevReadyState != null && saveOverlapPrevReadyState != '')\n      {\n          eval(saveOverlapPrevReadyState);\n      }\n   }\n}";
			string text2 = "function ConsoleExitWithoutSaving() {if (confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentCulture, Resources.GetString("ExitNoSaveConfirmation"))) + "')) {g_bWarnBeforeLeave = false;window.navigate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.OriginalString)) + "');}}";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ConsoleErrorDisplay), "exitWithoutSave", text2);
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(ConsoleDataSource), "avoidSaveConflict", text);
			SPPageContentManager.RegisterOnSubmitStatement(Page, typeof(ConsoleDataSource), "acknowledgeSave", "document.forms['" + SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name) + "'].MSO_PageAlreadySaved.value = \"1\";");
			ScriptLink.Register(Page, "EditingMenu.js", SPUtility.ContextCompatibilityLevel < 15);
		}
	}

	private void EnsurePageCheckedOutIfInEditMode()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		SPList contextualList = ConsoleUtilities.ContextualList;
		if (contextualList != null && contextualList.ForceCheckout && !pageCheckOutAttempted && ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
		{
			SPFile contextualFile = ConsoleUtilities.ContextualFile;
			if (contextualFile != null && WebPartManager.GetCurrentWebPartManager(Page).Personalization.Scope == PersonalizationScope.Shared)
			{
				if ((int)contextualFile.CheckOutType == 2)
				{
					if (!Page.IsPostBack && !ConsoleUtilities.ContextualWeb.AllowUnsafeUpdates)
					{
						ULS.SendTraceTag(913274484u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Current page can not be edited because it is a GET request: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
						returnCheckOutFailedOnEditModeError("NoUpdatesOnGetRequest");
					}
					else
					{
						contextualFile.CheckOut();
						contextualFile.Update();
						CachedObjectFactoryUtils.FlushCurrentItemCachedState();
					}
				}
				else if (ConsoleUtilities.IsCheckedOutByOtherUser(contextualFile))
				{
					ULS.SendTraceTag(913274485u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Current page can not be edited because it is checked out by another user: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
					returnCheckOutFailedOnEditModeError("AlreadyCheckedOut");
				}
			}
		}
		pageCheckOutAttempted = true;
	}

	private void EnsurePageNotInLockingWorkflowIfInEditMode()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		bool flag = false;
		if (!ConsoleUtilities.AllowEditingDuringRunningWorkflow() && ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached != null)
			{
				foreach (CachedWorkflow workflow in contextualListItemCached.Workflows)
				{
					if ((workflow.InternalState & 2) == 2)
					{
						flag = WorkflowUtilities.DoesWorkflowCancelWhenItemEdited(workflow);
						if (flag)
						{
							break;
						}
					}
				}
			}
		}
		if (flag)
		{
			returnEditModeLockedByWorkflowError();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Invalid comparison between Unknown and I4
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I4
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Invalid comparison between Unknown and I4
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Invalid comparison between Unknown and I4
		if (!Visible && !Enabled)
		{
			return;
		}
		EnsurePageNotInLockingWorkflowIfInEditMode();
		if (ConsoleUtilities.ContextualWeb.UIVersion == 3)
		{
			EnsurePageCheckedOutIfInEditMode();
		}
		ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
		ICachedPage pageForCurrentItem = managerForContextSite.ObjectFactory.GetPageForCurrentItem();
		bool flag = false;
		if (pageForCurrentItem != null)
		{
			string recordHoldStatusMessage = ConsoleUtilities.GetRecordHoldStatusMessage(pageForCurrentItem);
			if (!string.IsNullOrEmpty(recordHoldStatusMessage))
			{
				flag = true;
				ConsoleUtilities.SetCurrentMessage(new ConsoleMessage(recordHoldStatusMessage));
				ConsoleErrorDisplay.CurrentMessage.AlreadyEncoded = false;
			}
		}
		bool flag2 = false;
		if (!flag && (pageForCurrentItem == null || pageForCurrentItem.HasCheckedOutVersion))
		{
			flag2 = ConsoleUtilities.IsCheckedOutByOtherUser();
		}
		if (flag2)
		{
			ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
			string userLoginName = null;
			string userName = null;
			string userEmail = null;
			if (contextualListItemCached != null)
			{
				userLoginName = contextualListItemCached.CheckedOutByUserLoginName;
				userName = contextualListItemCached.CheckedOutByUserName;
				userEmail = contextualListItemCached.CheckedOutByUserEmail;
			}
			ConsoleUtilities.SetCurrentMessage(new ConsoleMessage(ConsoleUtilities.GetPageCheckedOutMessage(userLoginName, userName, userEmail)));
			ConsoleErrorDisplay.CurrentMessage.AlreadyEncoded = true;
		}
		bool flag3 = false;
		if (!flag && !flag2 && pageForCurrentItem != null && (int)SPContext.Current.FileLevel != 1)
		{
			ICachedListItem contextualListItemCached2 = ConsoleUtilities.ContextualListItemCached;
			if (contextualListItemCached2 != null && contextualListItemCached2.ModerationStatusHasValue && (int)contextualListItemCached2.ModerationStatus == 2)
			{
				flag3 = true;
			}
		}
		if (flag3)
		{
			ConsoleNode consoleNode = new ConsoleNode();
			consoleNode.Action = new ShowUnapprovedResourcesAction();
			consoleNode.Action.ID = "consoleCheckResourcesLink";
			ConsoleUtilities.SetCurrentReminder(new ConsoleReminder(consoleNode));
		}
		ICachedListItem contextualListItemCached3 = ConsoleUtilities.ContextualListItemCached;
		if (contextualListItemCached3 != null)
		{
			CachedWorkflow runningDefaultApprovalWorkflow = WorkflowUtilities.GetRunningDefaultApprovalWorkflow(contextualListItemCached3);
			if (runningDefaultApprovalWorkflow != null && ((runningDefaultApprovalWorkflow.InternalState & 0x80) == 128 || (runningDefaultApprovalWorkflow.InternalState & 0x40) == 64))
			{
				string format = SPHttpUtility.HtmlEncode(Resources.GetString("ErrorApprovalWorkflowFailure1"));
				string displayText = Resources.GetString("ErrorApprovalWorkflowFailure2");
				string text = ConsoleUtilities.GenerateActionAnchorTag(WorkflowStatusAction.GetWorkflowStatusUrl(runningDefaultApprovalWorkflow), displayText);
				string message = string.Format(Thread.CurrentThread.CurrentUICulture, format, new object[1] { text });
				ConsoleError consoleError = new ConsoleError(message);
				consoleError.AlreadyEncoded = true;
				ConsoleUtilities.SetCurrentError(consoleError);
			}
		}
		persistItemVersion();
		base.OnPreRender(e);
	}
}

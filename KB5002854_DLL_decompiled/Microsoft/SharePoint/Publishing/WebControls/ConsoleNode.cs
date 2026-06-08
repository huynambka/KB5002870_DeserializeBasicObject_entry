using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConsoleNode
{
	private const string CachedStatesId = "currentAuthoringStates";

	private const string CachedStatesExId = "currentAuthoringStatesEx";

	private const string CachedPermissionsId = "currentPermissions";

	private ConsoleAction action;

	private ConstructorInfo actionConstructor;

	private bool readyToCreateChildNodes;

	private string displayText;

	private ConsoleNodeCollection children;

	private ConsoleNode parent;

	private SPBasePermissions userRights;

	private AuthoringStates requiredStates;

	private List<AuthoringStates> hideStates;

	private string navigateUrl;

	private string imageUrl;

	private string description;

	private string title;

	private string accessKey;

	private int sequence;

	private int menuGroupId;

	private int uiVersion;

	private ConfigMenuOptions configMenu;

	private bool useActionNavigateUrl;

	private bool useActionText;

	private bool useActionImageUrl;

	private bool useActionRightsMask;

	private bool useActionStatesMask;

	private bool isSeparatorImage;

	private bool hideIfDisabled;

	private bool siteRelativeUrl;

	private PermissionMode rightsMode;

	private string myId;

	private string myOriginalId;

	private string changedNodeId;

	private bool enabled;

	private bool visible;

	private Page internalPage;

	private NameValueCollection allAttributes;

	private PermissionContext permissionContext;

	public virtual ConsoleAction Action
	{
		get
		{
			if (action == null)
			{
				try
				{
					if (!(ActionConstructor != null))
					{
						return null;
					}
					object obj = ActionConstructor.Invoke(new object[0]);
					action = obj as ConsoleAction;
					if (action == null)
					{
						throw new NotConsoleActionException(obj.GetType().ToString());
					}
					action.ID = Id;
				}
				catch (TypeLoadException ex)
				{
					ULS.SendTraceTag(913274487u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TypeLoadException thrown: {0}", ex.Message);
					throw new ConsoleActionTypeNonexistentException(Text, ex);
				}
			}
			return action;
		}
		set
		{
			action = value;
		}
	}

	internal ConstructorInfo ActionConstructor
	{
		get
		{
			return actionConstructor;
		}
		set
		{
			actionConstructor = value;
		}
	}

	internal bool ReadyToCreateChildNodes
	{
		get
		{
			return readyToCreateChildNodes;
		}
		set
		{
			readyToCreateChildNodes = value;
		}
	}

	public virtual SPBasePermissions UserRights
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return userRights;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			userRights = value;
		}
	}

	public virtual PermissionContext PermissionContext
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return permissionContext;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			permissionContext = value;
		}
	}

	public virtual AuthoringStates RequiredStates
	{
		get
		{
			return requiredStates;
		}
		set
		{
			requiredStates = value;
		}
	}

	public virtual int Sequence
	{
		get
		{
			return sequence;
		}
		set
		{
			sequence = value;
		}
	}

	public virtual int UIVersion
	{
		get
		{
			return uiVersion;
		}
		set
		{
			uiVersion = value;
		}
	}

	public virtual int MenuGroupId
	{
		get
		{
			return menuGroupId;
		}
		set
		{
			menuGroupId = value;
		}
	}

	public virtual ConfigMenuOptions ConfigMenu
	{
		get
		{
			return configMenu;
		}
		set
		{
			configMenu = value;
		}
	}

	public virtual List<AuthoringStates> HideStates
	{
		get
		{
			return hideStates;
		}
		set
		{
			hideStates = value;
		}
	}

	public bool UseActionText
	{
		get
		{
			return useActionText;
		}
		set
		{
			useActionText = value;
		}
	}

	public bool UseActionNavigateUrl
	{
		get
		{
			return useActionNavigateUrl;
		}
		set
		{
			useActionNavigateUrl = value;
		}
	}

	public bool UseActionImageUrl
	{
		get
		{
			return useActionImageUrl;
		}
		set
		{
			useActionImageUrl = value;
		}
	}

	public bool UseActionRightsMask
	{
		get
		{
			return useActionRightsMask;
		}
		set
		{
			useActionRightsMask = value;
		}
	}

	public bool UseActionStatesMask
	{
		get
		{
			return useActionStatesMask;
		}
		set
		{
			useActionStatesMask = value;
		}
	}

	public bool IsSiteRelative
	{
		get
		{
			return siteRelativeUrl;
		}
		set
		{
			siteRelativeUrl = value;
		}
	}

	public PermissionMode RightsMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return rightsMode;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			rightsMode = value;
		}
	}

	public string Id
	{
		get
		{
			return myId;
		}
		set
		{
			myId = value;
		}
	}

	public string OriginalId
	{
		get
		{
			return myOriginalId;
		}
		set
		{
			myOriginalId = value;
		}
	}

	public string ChangedNodeId
	{
		get
		{
			return changedNodeId;
		}
		set
		{
			changedNodeId = value;
		}
	}

	public string AccessKey
	{
		get
		{
			return accessKey;
		}
		set
		{
			accessKey = value;
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	public string Description
	{
		get
		{
			if (Action != null && UseActionText)
			{
				return Action.Description;
			}
			if (description != null)
			{
				return description;
			}
			return string.Empty;
		}
		set
		{
			description = value;
		}
	}

	public string DisplayText
	{
		get
		{
			if (Action != null && UseActionText)
			{
				return Action.DisplayText;
			}
			if (displayText != null)
			{
				return displayText;
			}
			return string.Empty;
		}
		set
		{
			displayText = value;
		}
	}

	public bool IsSeparatorImage
	{
		get
		{
			return isSeparatorImage;
		}
		set
		{
			isSeparatorImage = value;
		}
	}

	public virtual string Text
	{
		get
		{
			if (Action != null && UseActionText)
			{
				return Action.DisplayText;
			}
			if (displayText != null)
			{
				return displayText;
			}
			return string.Empty;
		}
		set
		{
			displayText = value;
		}
	}

	public virtual string NavigateUrl
	{
		get
		{
			string text;
			if (Action != null && UseActionNavigateUrl)
			{
				text = Action.NavigateUrl;
			}
			else
			{
				text = navigateUrl;
				if (text != null && IsSiteRelative)
				{
					text = SiteAdminUrls.GetServerRelativeWebUrl() + "/" + text.TrimStart('/');
				}
			}
			return text;
		}
		set
		{
			navigateUrl = value;
		}
	}

	public virtual string ImageUrl
	{
		get
		{
			if (Action != null && UseActionImageUrl)
			{
				return Action.ImageUrl;
			}
			return imageUrl;
		}
		set
		{
			imageUrl = value;
		}
	}

	public NameValueCollection Attributes => allAttributes;

	public ConsoleNode ParentNode
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
		}
	}

	public static string Type => "ConsoleNode";

	public bool HasChildNodes => children.Count > 0;

	public virtual ConsoleNodeCollection ChildConsoleNodes => children;

	public virtual bool Enabled
	{
		get
		{
			return enabled;
		}
		set
		{
			enabled = value;
		}
	}

	public virtual bool Visible
	{
		get
		{
			if (Action != null)
			{
				return Action.Visible;
			}
			return visible;
		}
		set
		{
			visible = value;
		}
	}

	public virtual bool HideIfDisabled
	{
		get
		{
			return hideIfDisabled;
		}
		set
		{
			hideIfDisabled = value;
		}
	}

	internal ConsoleNode ChildlessClone
	{
		get
		{
			ConsoleNode consoleNode = MemberwiseClone() as ConsoleNode;
			consoleNode.children = new ConsoleNodeCollection(consoleNode);
			return consoleNode;
		}
	}

	internal Page Page
	{
		get
		{
			return internalPage;
		}
		set
		{
			internalPage = value;
			if (Action != null)
			{
				Action.Page = value;
			}
		}
	}

	public ConsoleNode()
	{
		parent = null;
		initializeObject();
	}

	public ConsoleNode(ConsoleNode nodeParent)
	{
		parent = nodeParent;
		initializeObject();
	}

	private void initializeObject()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		displayText = string.Empty;
		accessKey = string.Empty;
		title = string.Empty;
		navigateUrl = string.Empty;
		imageUrl = string.Empty;
		sequence = 0;
		uiVersion = 0;
		configMenu = ConfigMenuOptions.Add;
		children = new ConsoleNodeCollection(this);
		useActionText = true;
		useActionNavigateUrl = true;
		useActionImageUrl = true;
		useActionRightsMask = true;
		useActionStatesMask = true;
		siteRelativeUrl = false;
		allAttributes = new NameValueCollection();
		userRights = (SPBasePermissions)long.MaxValue;
		requiredStates = AuthoringStates.EmptyMask;
		hideStates = new List<AuthoringStates> { AuthoringStates.FullMask };
		rightsMode = (PermissionMode)0;
		isSeparatorImage = false;
		myId = string.Empty;
		myOriginalId = string.Empty;
		changedNodeId = string.Empty;
		enabled = true;
		visible = true;
		readyToCreateChildNodes = false;
		permissionContext = (PermissionContext)2;
	}

	public virtual bool UserHasRights()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		CombinedBasePermissions combinedBasePermissions = CurrentPermissions();
		SPBasePermissions userPermissions = (SPBasePermissions)0;
		if ((int)permissionContext == 2)
		{
			userPermissions = combinedBasePermissions.ListItemPermissions;
		}
		else if ((int)permissionContext == 1)
		{
			userPermissions = combinedBasePermissions.ListPermissions;
		}
		else if ((int)permissionContext == 0)
		{
			userPermissions = combinedBasePermissions.SitePermissions;
		}
		else if ((int)permissionContext == 3)
		{
			userPermissions = combinedBasePermissions.RootSitePermissions;
		}
		if (Action != null && UseActionRightsMask)
		{
			return UserHasRightsBasedOnEffectiveBasePermissions(Action.UserRights, userPermissions, RightsMode);
		}
		return UserHasRightsBasedOnEffectiveBasePermissions(UserRights, userPermissions, RightsMode);
	}

	public virtual bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		if (Action != null && useActionStatesMask)
		{
			return Action.IsCurrentlyEnabled(currentState);
		}
		return IsValidStateForNode(RequiredStates, currentState);
	}

	internal bool IsSpecificallyHidden(AuthoringStates currentState)
	{
		return HideStates.Aggregate(seed: false, (bool firstPredicate, AuthoringStates hideState) => firstPredicate || IsValidStateForNode(hideState, currentState));
	}

	internal static ConsoleNode TrimNodeForSecurity(Control thisControl, ConsoleNode treeNode)
	{
		ConsoleNode consoleNode = null;
		if (treeNode.ConfigMenu == ConfigMenuOptions.Modify || treeNode.ConfigMenu == ConfigMenuOptions.Delete || treeNode.UserHasRights())
		{
			treeNode.Page = thisControl.Page;
			consoleNode = treeNode.ChildlessClone;
			ConsoleNodeCollection childConsoleNodes = treeNode.ChildConsoleNodes;
			{
				foreach (ConsoleNode item in childConsoleNodes)
				{
					ConsoleNode consoleNode2 = TrimNodeForSecurity(thisControl, item);
					if (consoleNode2 != null)
					{
						consoleNode.ChildConsoleNodes.Add(consoleNode2);
					}
				}
				return consoleNode;
			}
		}
		return null;
	}

	internal static bool IsValidStateForNode(AuthoringStates requiredState, AuthoringStates currentState)
	{
		return (requiredState & currentState) == requiredState;
	}

	internal static bool UserHasRightsBasedOnEffectiveBasePermissions(SPBasePermissions requiredPermissions, SPBasePermissions userPermissions, PermissionMode userPermissionMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if ((int)userPermissionMode == 0)
		{
			return (SPBasePermissions)(requiredPermissions & userPermissions) == requiredPermissions;
		}
		SPBasePermissions[] array = ExpandedPermissions(requiredPermissions);
		SPBasePermissions[] array2 = array;
		foreach (SPBasePermissions val in array2)
		{
			if ((SPBasePermissions)(val & userPermissions) == val)
			{
				return true;
			}
		}
		return false;
	}

	internal static SPBasePermissions[] ExpandedPermissions(SPBasePermissions permissions)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I8
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I8
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		List<SPBasePermissions> list = new List<SPBasePermissions>();
		SPBasePermissions val = (SPBasePermissions)1;
		while ((long)val != 0)
		{
			if ((long)(permissions & val) != 0)
			{
				list.Add(val);
			}
			val = (SPBasePermissions)(val << 1);
		}
		return list.ToArray();
	}

	internal static CombinedBasePermissions CurrentPermissions()
	{
		HttpContext current = HttpContext.Current;
		if (current.Items["currentPermissions"] != null)
		{
			return (CombinedBasePermissions)current.Items["currentPermissions"];
		}
		CombinedBasePermissions combinedBasePermissions = new CombinedBasePermissions();
		current.Items["currentPermissions"] = combinedBasePermissions;
		return combinedBasePermissions;
	}

	internal static AuthoringStates CurrentState(Page currentPage)
	{
		return CurrentState(currentPage, cacheResult: true);
	}

	internal static AuthoringStates CurrentState(Page currentPage, bool cacheResult)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I8
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Invalid comparison between Unknown and I8
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I8
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Invalid comparison between Unknown and I4
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I8
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Invalid comparison between Unknown and I4
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Invalid comparison between Unknown and I4
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Invalid comparison between Unknown and I4
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Invalid comparison between Unknown and I4
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Invalid comparison between Unknown and I4
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Invalid comparison between Unknown and I4
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Invalid comparison between Unknown and I4
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Invalid comparison between Unknown and I4
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Invalid comparison between Unknown and I4
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Expected O, but got Unknown
		HttpContext current = HttpContext.Current;
		if (current.Items["currentAuthoringStates"] != null)
		{
			return (AuthoringStates)current.Items["currentAuthoringStates"];
		}
		AuthoringStates authoringStates = AuthoringStates.EmptyMask;
		SPMonitoredScope val = new SPMonitoredScope("ConsoleNode.CurrentState", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPContext current2 = SPContext.Current;
			SPControlMode formContextMode = ConsoleUtilities.FormContextMode;
			SPControlMode contextualControlMode = ConsoleUtilities.GetContextualControlMode(currentPage);
			SPWeb web = current2.Web;
			SPList list = current2.List;
			SPUser currentUser = web.CurrentUser;
			CombinedBasePermissions combinedBasePermissions = CurrentPermissions();
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(currentPage);
			if ((long)(combinedBasePermissions.ListItemPermissions & 4) == 4)
			{
				ICachedListItem contextualListItemCached = ConsoleUtilities.ContextualListItemCached;
				if (contextualListItemCached != null && contextualListItemCached.IsCheckedOut)
				{
					authoringStates |= AuthoringStates.CheckedOutVersionExistsTrue;
					try
					{
						if (currentUser == null || contextualListItemCached.CheckedOutByUserId != ((SPMember)currentUser).ID)
						{
							authoringStates |= AuthoringStates.IsCheckedOutToOtherUserTrue;
						}
					}
					catch (SPException)
					{
						ULS.SendTraceTag(1667315257u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNode: Page {0} is checked out to a deleted user.", CommonUtilities.CurrentUri);
						authoringStates |= AuthoringStates.IsCheckedOutToOtherUserTrue;
					}
				}
				else
				{
					authoringStates |= AuthoringStates.CheckedOutVersionExistsFalse;
					authoringStates |= AuthoringStates.IsCheckedOutToOtherUserFalse;
				}
			}
			if (SPContext.Current.ListItem != null && (long)(combinedBasePermissions.ListItemPermissions & 4) == 4 && (long)(combinedBasePermissions.ListItemPermissions & 0x40) == 64)
			{
				ICachedListItem contextualListItemCached2 = ConsoleUtilities.ContextualListItemCached;
				if (contextualListItemCached2 != null)
				{
					authoringStates = ((!contextualListItemCached2.HasMajorVersion && !contextualListItemCached2.HasMinorVersion && contextualListItemCached2.FileUIVersion <= 1) ? (authoringStates | AuthoringStates.CheckedInVersionExistsFalse) : (authoringStates | AuthoringStates.CheckedInVersionExistsTrue));
				}
			}
			bool flag = false;
			if ((long)(combinedBasePermissions.ListItemPermissions & 4) == 4 || (int)SPContext.Current.FileLevel == 255 || (list != null && ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)4) && ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048)))
			{
				CachedWorkflow cachedWorkflow = null;
				ICachedListItem contextualListItemCached3 = ConsoleUtilities.ContextualListItemCached;
				ICachedPage cachedPage = contextualListItemCached3 as ICachedPage;
				if (contextualListItemCached3 != null)
				{
					SPModerationStatusType val2 = (SPModerationStatusType)CachedListItemUtils.GetValueAsEnum(contextualListItemCached3, SPBuiltInFieldId._ModerationStatus, typeof(SPModerationStatusType), (object)(SPModerationStatusType)3);
					authoringStates = (((int)val2 != 4) ? (authoringStates | AuthoringStates.IsScheduledStatusFalse) : (authoringStates | AuthoringStates.IsScheduledStatusTrue));
					if (contextualListItemCached3 != null && WorkflowUtilities.IsApprovalWorkflowTaskActiveForUser(contextualListItemCached3))
					{
						authoringStates |= AuthoringStates.IsApprovalWorkflowTaskActiveForUserTrue;
					}
					List<ICachedWorkflowTask> currentUserWorkflowTasks = WorkflowUtilities.GetCurrentUserWorkflowTasks(contextualListItemCached3);
					int count = currentUserWorkflowTasks.Count;
					if (count > 0)
					{
						authoringStates |= AuthoringStates.UserWorkflowTaskExistsTrue;
					}
					authoringStates = ((contextualListItemCached3.Workflows.Count <= 0) ? (authoringStates | AuthoringStates.ActiveWorkflowsExistFalse) : (authoringStates | AuthoringStates.ActiveWorkflowsExistTrue));
					authoringStates = ((!WorkflowUtilities.IsDefaultApprovalWorkflowConfigured(contextualListItemCached3)) ? (authoringStates | AuthoringStates.IsApprovalWorkflowConfiguredFalse) : (authoringStates | AuthoringStates.IsApprovalWorkflowConfiguredTrue));
					cachedWorkflow = WorkflowUtilities.GetRunningDefaultApprovalWorkflow(contextualListItemCached3);
					if (cachedWorkflow != null)
					{
						flag = true;
					}
					else
					{
						authoringStates |= AuthoringStates.IsApprovalWorkflowRunningFalse;
						flag = false;
					}
					if (cachedWorkflow != null && list != null && currentUser != null && ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)4) && (((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048) || cachedWorkflow.Author == ((SPMember)currentUser).ID))
					{
						authoringStates |= AuthoringStates.IsApprovalWorkflowCancelEnabledTrue;
					}
					bool flag2 = false;
					if (contextualListItemCached3 != null && contextualListItemCached3.ModerationStatusHasValue && (int)contextualListItemCached3.ModerationStatus == 2)
					{
						authoringStates |= AuthoringStates.IsPendingApprovalTrue;
						flag2 = true;
					}
					else
					{
						authoringStates |= AuthoringStates.IsPendingApprovalFalse;
						flag2 = false;
					}
					if (flag || flag2)
					{
						authoringStates |= AuthoringStates.IsItemWaitingForApprovalTrue;
					}
					if ((int)formContextMode == 2)
					{
						authoringStates |= AuthoringStates.InEditModeTrue;
						authoringStates = ((!currentPage.IsPostBack || !(ConsoleContext.AuthoringItemVersion != ConsoleContext.CurrentItemVersion)) ? (authoringStates | AuthoringStates.SaveConflictExistsFalse) : (authoringStates | AuthoringStates.SaveConflictExistsTrue));
					}
					else
					{
						authoringStates |= AuthoringStates.InEditModeFalse;
						authoringStates |= AuthoringStates.SaveConflictExistsFalse;
					}
					try
					{
						authoringStates = ((cachedPage == null || !(cachedPage.EndDate < ConsoleUtilities.CorrectDate(DateTime.Now))) ? (authoringStates | AuthoringStates.PageIsExpiredFalse) : (authoringStates | AuthoringStates.PageIsExpiredTrue));
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1668050231u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ConsoleNode: Failed to acquire end date of page {0}", CommonUtilities.CurrentUri);
						authoringStates |= AuthoringStates.PageIsExpiredFalse;
					}
					if (!contextualListItemCached3.HasFile)
					{
						authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserFalse;
						authoringStates |= AuthoringStates.IsCheckedOutToOtherUserFalse;
						authoringStates |= AuthoringStates.IsMinorVersionFalse;
						authoringStates |= AuthoringStates.IsMajorVersionFalse;
					}
					else if ((int)contextualListItemCached3.Level == 255)
					{
						authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserTrue;
						authoringStates |= AuthoringStates.IsCheckedOutToOtherUserFalse;
						authoringStates |= AuthoringStates.IsMinorVersionFalse;
						authoringStates |= AuthoringStates.IsMajorVersionFalse;
					}
					else if ((int)contextualListItemCached3.Level == 2)
					{
						authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserFalse;
						authoringStates |= AuthoringStates.IsMinorVersionTrue;
						authoringStates |= AuthoringStates.IsMajorVersionFalse;
					}
					else if ((int)contextualListItemCached3.Level == 1)
					{
						authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserFalse;
						authoringStates |= AuthoringStates.IsMajorVersionTrue;
						authoringStates |= AuthoringStates.IsMinorVersionFalse;
					}
				}
				else
				{
					authoringStates |= AuthoringStates.IsApprovalWorkflowTaskActiveForUserFalse;
					authoringStates |= AuthoringStates.ActiveWorkflowsExistFalse;
					authoringStates |= AuthoringStates.IsApprovalWorkflowConfiguredFalse;
					authoringStates |= AuthoringStates.IsApprovalWorkflowRunningFalse;
					authoringStates |= AuthoringStates.InEditModeFalse;
					authoringStates |= AuthoringStates.SaveConflictExistsFalse;
					authoringStates |= AuthoringStates.IsPendingApprovalFalse;
					authoringStates |= AuthoringStates.PageIsExpiredFalse;
				}
			}
			else
			{
				authoringStates |= AuthoringStates.IsApprovalWorkflowTaskActiveForUserFalse;
				authoringStates |= AuthoringStates.ActiveWorkflowsExistFalse;
				authoringStates |= AuthoringStates.IsApprovalWorkflowConfiguredFalse;
				authoringStates |= AuthoringStates.IsApprovalWorkflowRunningFalse;
				authoringStates |= AuthoringStates.InEditModeFalse;
				authoringStates |= AuthoringStates.SaveConflictExistsFalse;
				authoringStates |= AuthoringStates.IsPendingApprovalFalse;
				authoringStates |= AuthoringStates.PageIsExpiredFalse;
				if (!SPContext.RenderingFromCurrentMetainfo && (SPContext.Current.ItemId == 0 || SPContext.Current.File == null))
				{
					authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserFalse;
					authoringStates |= AuthoringStates.IsCheckedOutToOtherUserFalse;
					authoringStates |= AuthoringStates.IsMinorVersionFalse;
					authoringStates |= AuthoringStates.IsMajorVersionFalse;
				}
				else if ((int)SPContext.Current.FileLevel == 255)
				{
					authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserTrue;
					authoringStates |= AuthoringStates.IsCheckedOutToOtherUserFalse;
					authoringStates |= AuthoringStates.IsMinorVersionFalse;
					authoringStates |= AuthoringStates.IsMajorVersionFalse;
				}
				else if ((int)SPContext.Current.FileLevel == 2)
				{
					authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserFalse;
					authoringStates |= AuthoringStates.IsMinorVersionTrue;
					authoringStates |= AuthoringStates.IsMajorVersionFalse;
				}
				else if ((int)SPContext.Current.FileLevel == 1)
				{
					authoringStates |= AuthoringStates.IsCheckedOutToCurrentUserFalse;
					authoringStates |= AuthoringStates.IsMajorVersionTrue;
					authoringStates |= AuthoringStates.IsMinorVersionFalse;
				}
			}
			authoringStates = (((int)contextualControlMode != 2) ? (authoringStates | AuthoringStates.InWebPartDesignModeFalse) : (authoringStates | AuthoringStates.InWebPartDesignModeTrue));
			authoringStates = ((!ConsoleVisibleUtilities.GetConsoleFullyVisible()) ? (authoringStates | AuthoringStates.EditingMenuDisabled) : (authoringStates | AuthoringStates.EditingMenuEnabled));
			authoringStates = ((SPContext.Current.ItemId == 0 || (!SPContext.RenderingFromCurrentMetainfo && SPContext.Current.File == null)) ? (authoringStates | AuthoringStates.IsDocLibListItemFalse) : (authoringStates | AuthoringStates.IsDocLibListItemTrue));
			authoringStates = ((!ConsoleUtilities.IsFormPage(currentPage)) ? (authoringStates | AuthoringStates.IsFormPageFalse) : (authoringStates | AuthoringStates.IsFormPageTrue));
			authoringStates = ((!PublishingWeb.IsPublishingWeb(web)) ? (authoringStates | AuthoringStates.IsPublishingSiteFalse) : (authoringStates | AuthoringStates.IsPublishingSiteTrue));
			authoringStates = ((SPContext.Current.List == null || !PublishingPage.IsPagesLibrary(SPContext.Current.List)) ? (authoringStates | AuthoringStates.IsPublishingPageFalse) : (authoringStates | AuthoringStates.IsPublishingPageTrue));
			authoringStates = ((currentWebPartManager != null && currentWebPartManager.Personalization.Scope != PersonalizationScope.Shared) ? (authoringStates | AuthoringStates.InPersonalView) : (authoringStates | AuthoringStates.InSharedView));
			authoringStates = ((SPContext.Current.ContextPageInfo == null || !SPContext.Current.ContextPageInfo.IsWebWelcomePage) ? (authoringStates | AuthoringStates.IsDefaultPageFalse) : (authoringStates | AuthoringStates.IsDefaultPageTrue));
			authoringStates = ((!ConsoleUtilities.IsMasterPageGalleryUrlForSite()) ? (authoringStates | AuthoringStates.IsMasterPageGalleryFileFalse) : (authoringStates | AuthoringStates.IsMasterPageGalleryFileTrue));
			bool flag3 = false;
			bool flag4 = false;
			if (currentWebPartManager == null || currentWebPartManager.Zones == null || currentWebPartManager.Zones.Count == 0)
			{
				authoringStates |= AuthoringStates.PageHasCustomizableZonesFalse | AuthoringStates.PageHasPersonalizableZonesFalse;
			}
			else
			{
				foreach (WebPartZone zone in currentWebPartManager.Zones)
				{
					WebPartZone val3 = (WebPartZone)(object)((zone is WebPartZone) ? zone : null);
					if (val3 != null)
					{
						if (val3.AllowPersonalization)
						{
							flag3 = true;
						}
						if (val3.AllowCustomization)
						{
							flag4 = true;
						}
					}
				}
				authoringStates = ((!flag3) ? (authoringStates | AuthoringStates.PageHasPersonalizableZonesFalse) : (authoringStates | AuthoringStates.PageHasPersonalizableZonesTrue));
				authoringStates = ((!flag4) ? (authoringStates | AuthoringStates.PageHasCustomizableZonesFalse) : (authoringStates | AuthoringStates.PageHasCustomizableZonesTrue));
			}
			authoringStates = ((list == null || !list.EnableMinorVersions) ? (authoringStates | AuthoringStates.MinorVersionsEnabledFalse) : (authoringStates | AuthoringStates.MinorVersionsEnabledTrue));
			authoringStates = ((list == null || !list.ForceCheckout) ? (authoringStates | AuthoringStates.CheckOutRequiredFalse) : (authoringStates | AuthoringStates.CheckOutRequiredTrue));
			authoringStates = ((list == null || !list.EnableModeration) ? (authoringStates | AuthoringStates.ContentApprovalEnabledFalse) : (authoringStates | AuthoringStates.ContentApprovalEnabledTrue));
			authoringStates = ((current2.FormContext == null || current2.FormContext.FieldControlCollection == null || current2.FormContext.FieldControlCollection.Count == 0) ? (authoringStates | AuthoringStates.PageHasFieldControlsFalse) : (authoringStates | AuthoringStates.PageHasFieldControlsTrue));
			if (SPKillSwitch.IsActivated(new Guid("{36334ADD-1E49-41A9-A969-DEA768C895FB}"), "12/12/2016", "Do not treat Unauthorized as No Scheduling permitted"))
			{
				if (list != null && !ScheduledItem.GetIsSchedulingEnabledOnList(list))
				{
					authoringStates |= AuthoringStates.IsSchedulingEnabledFalse;
				}
			}
			else
			{
				SuppressAccessDeniedRedirectInScope val4 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					if (list != null && !ScheduledItem.GetIsSchedulingEnabledOnList(list))
					{
						authoringStates |= AuthoringStates.IsSchedulingEnabledFalse;
					}
				}
				catch (UnauthorizedAccessException)
				{
					authoringStates |= AuthoringStates.IsSchedulingEnabledFalse;
					ULS.SendTraceTag(21001736u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Unauthorized Exception is thrown while trying to check GetIsSchedulingEnabledOnList.");
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			if (ConsoleVisibleUtilities.IsRibbonAlwaysShownByDefault(web))
			{
				authoringStates = (AuthoringStates)((ulong)authoringStates | 0x8000000000000000uL);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (cacheResult)
		{
			current.Items["currentAuthoringStatesEx"] = CurrentStateEx();
			current.Items["currentAuthoringStates"] = authoringStates;
		}
		return authoringStates;
	}

	internal static AuthoringStatesEx CurrentStateEx()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		HttpContext current = HttpContext.Current;
		if (current.Items["currentAuthoringStatesEx"] != null)
		{
			return (AuthoringStatesEx)current.Items["currentAuthoringStatesEx"];
		}
		AuthoringStatesEx authoringStatesEx = AuthoringStatesEx.EmptyMask;
		SPMonitoredScope val = new SPMonitoredScope("ConsoleNode.CurrentStateEx", 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPContext current2 = SPContext.Current;
			SPWeb web = current2.Web;
			bool flag = false;
			if (TaxonomyNavigation.AreFriendlyUrlsEnabledForWeb(web))
			{
				authoringStatesEx |= AuthoringStatesEx.ManagedNavigationEnabledTrue;
				TaxonomyNavigationContext current3 = TaxonomyNavigationContext.Current;
				if (current3 != null)
				{
					authoringStatesEx = (AuthoringStatesEx)((ulong)authoringStatesEx | (ulong)((current3.HasFriendlyUrl || current3.HasCatalogUrl) ? 1 : 2));
					authoringStatesEx = (AuthoringStatesEx)((ulong)authoringStatesEx | (ulong)(current3.HasCatalogUrl ? 4 : 8));
					if (current3.FriendlyUrlTerm != null)
					{
						flag = TaxonomyNavigation.DoesUserHaveNavigationAuthorPermissions(current3.FriendlyUrlTerm.TermSet, web);
					}
				}
				else
				{
					authoringStatesEx |= AuthoringStatesEx.PageAccessedUsingFriendlyUrlFalse;
					authoringStatesEx |= AuthoringStatesEx.IsCatalogUrlPageFalse;
				}
				SPListItem listItem = SPContext.Current.ListItem;
				if (listItem != null)
				{
					IList<NavigationTerm> friendlyUrlsForListItem = TaxonomyNavigation.GetFriendlyUrlsForListItem(listItem, includeInheritedSettings: true);
					authoringStatesEx = ((friendlyUrlsForListItem != null && friendlyUrlsForListItem.Count != 0) ? (authoringStatesEx | AuthoringStatesEx.PageHasFriendlyUrlTrue) : (authoringStatesEx | AuthoringStatesEx.PageHasFriendlyUrlFalse));
				}
				else
				{
					authoringStatesEx |= AuthoringStatesEx.PageHasFriendlyUrlTrue;
				}
			}
			else
			{
				authoringStatesEx |= AuthoringStatesEx.PageHasFriendlyUrlFalse;
				authoringStatesEx |= AuthoringStatesEx.ManagedNavigationEnabledFalse;
				authoringStatesEx |= AuthoringStatesEx.IsCatalogUrlPageFalse;
				authoringStatesEx |= AuthoringStatesEx.PageAccessedUsingFriendlyUrlFalse;
			}
			return (AuthoringStatesEx)((ulong)authoringStatesEx | (ulong)(flag ? 256 : 512));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void ClearCachedState()
	{
		HttpContext.Current.Items["currentAuthoringStates"] = null;
		HttpContext.Current.Items["currentAuthoringStatesEx"] = null;
	}
}

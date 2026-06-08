using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SharingStrategy
{
	[Flags]
	protected enum MailType
	{
		None = 0,
		WelcomeToResource = 1,
		Invite = 2,
		AccessRequestToAdmin = 4
	}

	protected enum AllowableSharingType
	{
		GrantInternal,
		GrantExternal,
		NoGrantInternal,
		NoGrantExternal
	}

	private SPSecurableObject targetObject;

	private ObjectType targetObjectType;

	private bool forInternalUsers;

	private bool isDeferred;

	private bool alreadyHasSufficientPermissions;

	private handler performSharing;

	private handler sendInvite;

	private handler sendAccessRequestMailToAdmin;

	private handler sendResourceMail;

	private handler enableAnonymousLink;

	protected bool? canGrantPermissions;

	private bool? canBreakInheritance;

	private Dictionary<string, object> state;

	public static readonly string AuthenticatedSharingLinkKey = "AuthenticatedSharingLink";

	public static readonly string AnonymousLinkKey = "AnonymousLink";

	public static readonly string GroupKey = "Group";

	public static readonly string UsersAddedToGroupKey = "AddedToGroup";

	public static readonly string ShareResultKey = "ShareResult";

	public static readonly string AccessRequestKey = "AccessRequest";

	public static readonly string InvitationResultKey = "InvitationResult";

	protected virtual bool CanBeSharedAnonymously => false;

	protected bool CanBreakInheritance
	{
		get
		{
			if (!canBreakInheritance.HasValue)
			{
				canBreakInheritance = targetObjectType == ObjectType.DOCLIB || targetObjectType == ObjectType.DOCLIBFOLDER || targetObjectType == ObjectType.DOCUMENT || targetObjectType == ObjectType.LIST || targetObjectType == ObjectType.FOLDER || targetObjectType == ObjectType.LISTITEM;
			}
			return canBreakInheritance.Value;
		}
	}

	protected virtual bool CanGrantPermissions
	{
		get
		{
			if (!canGrantPermissions.HasValue)
			{
				canGrantPermissions = (TargetObject.HasUniqueRoleAssignments || CanBreakInheritance) && (TargetObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || (targetObjectType == ObjectType.WEB && !SPMembersCanShareUtility.CanMembersShareWebs(TargetObject as SPWeb)));
			}
			return canGrantPermissions.Value;
		}
	}

	public SPSecurableObject TargetObject => targetObject;

	public ObjectType TargetObjectType => targetObjectType;

	public bool ForInternalUsers
	{
		get
		{
			return forInternalUsers;
		}
		set
		{
			forInternalUsers = value;
		}
	}

	public bool IsDeferred
	{
		get
		{
			return isDeferred;
		}
		set
		{
			isDeferred = value;
		}
	}

	public bool AlreadyHasSufficientPermissions
	{
		get
		{
			return alreadyHasSufficientPermissions;
		}
		set
		{
			alreadyHasSufficientPermissions = value;
		}
	}

	public handler PerformSharing
	{
		get
		{
			return performSharing;
		}
		set
		{
			performSharing = value;
		}
	}

	public handler SendInvite
	{
		get
		{
			return sendInvite;
		}
		set
		{
			sendInvite = value;
		}
	}

	public handler SendAccessRequestMailToAdmin
	{
		get
		{
			return sendAccessRequestMailToAdmin;
		}
		set
		{
			sendAccessRequestMailToAdmin = value;
		}
	}

	public handler SendResourceMail
	{
		get
		{
			return sendResourceMail;
		}
		set
		{
			sendResourceMail = value;
		}
	}

	public handler EnableAnonymousLink
	{
		get
		{
			return enableAnonymousLink;
		}
		set
		{
			enableAnonymousLink = value;
		}
	}

	public Dictionary<string, object> State
	{
		get
		{
			if (state == null)
			{
				state = new Dictionary<string, object>();
			}
			return state;
		}
	}

	internal static SharingStrategy EstablishStrategy(SPSecurableObject targetObject, ObjectType targetObjectType, handler performSharing, handler sendInvite, handler sendAccessRequestMailToAdmin, handler sendResourceMail, handler enableAnonymousLink, bool useSharingAPI)
	{
		if (targetObject == null)
		{
			throw new NotSupportedException();
		}
		SharingStrategy sharingStrategy = null;
		sharingStrategy = targetObjectType switch
		{
			ObjectType.WEB => new WebSharingStrategy(), 
			ObjectType.DOCLIB => new DoclibSharingStrategy(), 
			ObjectType.DOCLIBFOLDER => new DoclibFolderSharingStrategy(), 
			ObjectType.DOCUMENT => (!useSharingAPI) ? new DocumentSharingStrategy() : new DocumentSharingAPIStrategy(), 
			ObjectType.LIST => new ListSharingStrategy(), 
			ObjectType.FOLDER => new FolderSharingStrategy(), 
			ObjectType.LISTITEM => new ListItemSharingStrategy(), 
			ObjectType.GROUP => new GroupSharingStrategy(), 
			_ => throw new NotSupportedException(), 
		};
		sharingStrategy.targetObject = targetObject;
		sharingStrategy.targetObjectType = targetObjectType;
		sharingStrategy.alreadyHasSufficientPermissions = false;
		sharingStrategy.PerformSharing = performSharing;
		sharingStrategy.SendInvite = sendInvite;
		sharingStrategy.SendAccessRequestMailToAdmin = sendAccessRequestMailToAdmin;
		sharingStrategy.SendResourceMail = sendResourceMail;
		sharingStrategy.EnableAnonymousLink = enableAnonymousLink;
		return sharingStrategy;
	}

	protected SharingStrategy()
	{
		forInternalUsers = true;
	}

	protected virtual bool IsShareable()
	{
		return false;
	}

	protected virtual MailType GetStageOneMailType()
	{
		return MailType.None;
	}

	protected virtual MailType GetStageTwoMailType()
	{
		return MailType.None;
	}

	protected AllowableSharingType GetAllowedSharingType()
	{
		AllowableSharingType allowableSharingType = AllowableSharingType.NoGrantInternal;
		if (CanGrantPermissions)
		{
			if (ForInternalUsers)
			{
				return AllowableSharingType.GrantInternal;
			}
			return AllowableSharingType.GrantExternal;
		}
		if (ForInternalUsers)
		{
			return AllowableSharingType.NoGrantInternal;
		}
		return AllowableSharingType.NoGrantExternal;
	}

	protected void Unreachable()
	{
		throw new NotSupportedException();
	}

	protected SPGroup GetGroupFromState()
	{
		SPGroup result = null;
		if (State != null && state.ContainsKey(GroupKey))
		{
			result = State[GroupKey] as SPGroup;
		}
		return result;
	}

	private void SendMail(MailType mailType)
	{
		if (SendResourceMail != null && (mailType & MailType.WelcomeToResource) == MailType.WelcomeToResource)
		{
			SendResourceMail();
		}
		if (SendInvite != null && (mailType & MailType.Invite) == MailType.Invite)
		{
			SendInvite();
		}
		if (SendAccessRequestMailToAdmin != null && (mailType & MailType.AccessRequestToAdmin) == MailType.AccessRequestToAdmin)
		{
			SendAccessRequestMailToAdmin();
		}
	}

	public virtual void Share()
	{
		if (!IsShareable())
		{
			throw new NotSupportedException();
		}
		if (!AlreadyHasSufficientPermissions && IsDeferred && !CanGrantPermissions)
		{
			throw new NotSupportedException();
		}
		if (PerformSharing != null)
		{
			PerformSharing();
		}
		if (EnableAnonymousLink != null && CanBeSharedAnonymously && !IsDeferred)
		{
			EnableAnonymousLink();
		}
		SendMail(IsDeferred ? GetStageTwoMailType() : GetStageOneMailType());
	}
}

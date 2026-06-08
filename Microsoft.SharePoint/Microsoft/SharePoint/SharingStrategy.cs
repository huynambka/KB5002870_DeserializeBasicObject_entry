using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E5E RID: 7774
	internal class SharingStrategy
	{
		// Token: 0x0601334D RID: 78669 RVA: 0x0075F73C File Offset: 0x0075D93C
		internal static SharingStrategy EstablishStrategy(SPSecurableObject targetObject, ObjectType targetObjectType, handler performSharing, handler sendInvite, handler sendAccessRequestMailToAdmin, handler sendResourceMail, handler enableAnonymousLink, bool useSharingAPI)
		{
			if (targetObject == null)
			{
				throw new NotSupportedException();
			}
			SharingStrategy sharingStrategy;
			switch (targetObjectType)
			{
			case ObjectType.WEB:
				sharingStrategy = new WebSharingStrategy();
				break;
			case ObjectType.LIST:
				sharingStrategy = new ListSharingStrategy();
				break;
			case ObjectType.GROUP:
				sharingStrategy = new GroupSharingStrategy();
				break;
			case ObjectType.DOCLIB:
				sharingStrategy = new DoclibSharingStrategy();
				break;
			case ObjectType.DOCUMENT:
				if (useSharingAPI)
				{
					sharingStrategy = new DocumentSharingAPIStrategy();
				}
				else
				{
					sharingStrategy = new DocumentSharingStrategy();
				}
				break;
			case ObjectType.FOLDER:
				sharingStrategy = new FolderSharingStrategy();
				break;
			case ObjectType.LISTITEM:
				sharingStrategy = new ListItemSharingStrategy();
				break;
			case ObjectType.DOCLIBFOLDER:
				sharingStrategy = new DoclibFolderSharingStrategy();
				break;
			default:
				throw new NotSupportedException();
			}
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

		// Token: 0x0601334E RID: 78670 RVA: 0x0075F80C File Offset: 0x0075DA0C
		protected SharingStrategy()
		{
			this.forInternalUsers = true;
		}

		// Token: 0x0601334F RID: 78671 RVA: 0x0075F81B File Offset: 0x0075DA1B
		protected virtual bool IsShareable()
		{
			return false;
		}

		// Token: 0x06013350 RID: 78672 RVA: 0x0075F81E File Offset: 0x0075DA1E
		protected virtual SharingStrategy.MailType GetStageOneMailType()
		{
			return SharingStrategy.MailType.None;
		}

		// Token: 0x06013351 RID: 78673 RVA: 0x0075F821 File Offset: 0x0075DA21
		protected virtual SharingStrategy.MailType GetStageTwoMailType()
		{
			return SharingStrategy.MailType.None;
		}

		// Token: 0x17005D1A RID: 23834
		// (get) Token: 0x06013352 RID: 78674 RVA: 0x0075F824 File Offset: 0x0075DA24
		protected virtual bool CanBeSharedAnonymously
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06013353 RID: 78675 RVA: 0x0075F828 File Offset: 0x0075DA28
		protected SharingStrategy.AllowableSharingType GetAllowedSharingType()
		{
			SharingStrategy.AllowableSharingType allowableSharingType;
			if (this.CanGrantPermissions)
			{
				if (this.ForInternalUsers)
				{
					allowableSharingType = SharingStrategy.AllowableSharingType.GrantInternal;
				}
				else
				{
					allowableSharingType = SharingStrategy.AllowableSharingType.GrantExternal;
				}
			}
			else if (this.ForInternalUsers)
			{
				allowableSharingType = SharingStrategy.AllowableSharingType.NoGrantInternal;
			}
			else
			{
				allowableSharingType = SharingStrategy.AllowableSharingType.NoGrantExternal;
			}
			return allowableSharingType;
		}

		// Token: 0x17005D1B RID: 23835
		// (get) Token: 0x06013354 RID: 78676 RVA: 0x0075F860 File Offset: 0x0075DA60
		protected bool CanBreakInheritance
		{
			get
			{
				if (this.canBreakInheritance == null)
				{
					this.canBreakInheritance = new bool?(this.targetObjectType == ObjectType.DOCLIB || this.targetObjectType == ObjectType.DOCLIBFOLDER || this.targetObjectType == ObjectType.DOCUMENT || this.targetObjectType == ObjectType.LIST || this.targetObjectType == ObjectType.FOLDER || this.targetObjectType == ObjectType.LISTITEM);
				}
				return this.canBreakInheritance.Value;
			}
		}

		// Token: 0x17005D1C RID: 23836
		// (get) Token: 0x06013355 RID: 78677 RVA: 0x0075F8CC File Offset: 0x0075DACC
		protected virtual bool CanGrantPermissions
		{
			get
			{
				if (this.canGrantPermissions == null)
				{
					this.canGrantPermissions = new bool?((this.TargetObject.HasUniqueRoleAssignments || this.CanBreakInheritance) && (this.TargetObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) || (this.targetObjectType == ObjectType.WEB && !SPMembersCanShareUtility.CanMembersShareWebs(this.TargetObject as SPWeb))));
				}
				return this.canGrantPermissions.Value;
			}
		}

		// Token: 0x06013356 RID: 78678 RVA: 0x0075F948 File Offset: 0x0075DB48
		protected void Unreachable()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06013357 RID: 78679 RVA: 0x0075F950 File Offset: 0x0075DB50
		protected SPGroup GetGroupFromState()
		{
			SPGroup spgroup = null;
			if (this.State != null && this.state.ContainsKey(SharingStrategy.GroupKey))
			{
				spgroup = this.State[SharingStrategy.GroupKey] as SPGroup;
			}
			return spgroup;
		}

		// Token: 0x06013358 RID: 78680 RVA: 0x0075F990 File Offset: 0x0075DB90
		private void SendMail(SharingStrategy.MailType mailType)
		{
			if (this.SendResourceMail != null && (mailType & SharingStrategy.MailType.WelcomeToResource) == SharingStrategy.MailType.WelcomeToResource)
			{
				this.SendResourceMail();
			}
			if (this.SendInvite != null && (mailType & SharingStrategy.MailType.Invite) == SharingStrategy.MailType.Invite)
			{
				this.SendInvite();
			}
			if (this.SendAccessRequestMailToAdmin != null && (mailType & SharingStrategy.MailType.AccessRequestToAdmin) == SharingStrategy.MailType.AccessRequestToAdmin)
			{
				this.SendAccessRequestMailToAdmin();
			}
		}

		// Token: 0x17005D1D RID: 23837
		// (get) Token: 0x06013359 RID: 78681 RVA: 0x0075F9E8 File Offset: 0x0075DBE8
		public SPSecurableObject TargetObject
		{
			get
			{
				return this.targetObject;
			}
		}

		// Token: 0x17005D1E RID: 23838
		// (get) Token: 0x0601335A RID: 78682 RVA: 0x0075F9F0 File Offset: 0x0075DBF0
		public ObjectType TargetObjectType
		{
			get
			{
				return this.targetObjectType;
			}
		}

		// Token: 0x17005D1F RID: 23839
		// (get) Token: 0x0601335B RID: 78683 RVA: 0x0075F9F8 File Offset: 0x0075DBF8
		// (set) Token: 0x0601335C RID: 78684 RVA: 0x0075FA00 File Offset: 0x0075DC00
		public bool ForInternalUsers
		{
			get
			{
				return this.forInternalUsers;
			}
			set
			{
				this.forInternalUsers = value;
			}
		}

		// Token: 0x17005D20 RID: 23840
		// (get) Token: 0x0601335D RID: 78685 RVA: 0x0075FA09 File Offset: 0x0075DC09
		// (set) Token: 0x0601335E RID: 78686 RVA: 0x0075FA11 File Offset: 0x0075DC11
		public bool IsDeferred
		{
			get
			{
				return this.isDeferred;
			}
			set
			{
				this.isDeferred = value;
			}
		}

		// Token: 0x17005D21 RID: 23841
		// (get) Token: 0x0601335F RID: 78687 RVA: 0x0075FA1A File Offset: 0x0075DC1A
		// (set) Token: 0x06013360 RID: 78688 RVA: 0x0075FA22 File Offset: 0x0075DC22
		public bool AlreadyHasSufficientPermissions
		{
			get
			{
				return this.alreadyHasSufficientPermissions;
			}
			set
			{
				this.alreadyHasSufficientPermissions = value;
			}
		}

		// Token: 0x17005D22 RID: 23842
		// (get) Token: 0x06013361 RID: 78689 RVA: 0x0075FA2B File Offset: 0x0075DC2B
		// (set) Token: 0x06013362 RID: 78690 RVA: 0x0075FA33 File Offset: 0x0075DC33
		public handler PerformSharing
		{
			get
			{
				return this.performSharing;
			}
			set
			{
				this.performSharing = value;
			}
		}

		// Token: 0x17005D23 RID: 23843
		// (get) Token: 0x06013363 RID: 78691 RVA: 0x0075FA3C File Offset: 0x0075DC3C
		// (set) Token: 0x06013364 RID: 78692 RVA: 0x0075FA44 File Offset: 0x0075DC44
		public handler SendInvite
		{
			get
			{
				return this.sendInvite;
			}
			set
			{
				this.sendInvite = value;
			}
		}

		// Token: 0x17005D24 RID: 23844
		// (get) Token: 0x06013365 RID: 78693 RVA: 0x0075FA4D File Offset: 0x0075DC4D
		// (set) Token: 0x06013366 RID: 78694 RVA: 0x0075FA55 File Offset: 0x0075DC55
		public handler SendAccessRequestMailToAdmin
		{
			get
			{
				return this.sendAccessRequestMailToAdmin;
			}
			set
			{
				this.sendAccessRequestMailToAdmin = value;
			}
		}

		// Token: 0x17005D25 RID: 23845
		// (get) Token: 0x06013367 RID: 78695 RVA: 0x0075FA5E File Offset: 0x0075DC5E
		// (set) Token: 0x06013368 RID: 78696 RVA: 0x0075FA66 File Offset: 0x0075DC66
		public handler SendResourceMail
		{
			get
			{
				return this.sendResourceMail;
			}
			set
			{
				this.sendResourceMail = value;
			}
		}

		// Token: 0x17005D26 RID: 23846
		// (get) Token: 0x06013369 RID: 78697 RVA: 0x0075FA6F File Offset: 0x0075DC6F
		// (set) Token: 0x0601336A RID: 78698 RVA: 0x0075FA77 File Offset: 0x0075DC77
		public handler EnableAnonymousLink
		{
			get
			{
				return this.enableAnonymousLink;
			}
			set
			{
				this.enableAnonymousLink = value;
			}
		}

		// Token: 0x17005D27 RID: 23847
		// (get) Token: 0x0601336B RID: 78699 RVA: 0x0075FA80 File Offset: 0x0075DC80
		public Dictionary<string, object> State
		{
			get
			{
				if (this.state == null)
				{
					this.state = new Dictionary<string, object>();
				}
				return this.state;
			}
		}

		// Token: 0x0601336C RID: 78700 RVA: 0x0075FA9C File Offset: 0x0075DC9C
		public virtual void Share()
		{
			if (!this.IsShareable())
			{
				throw new NotSupportedException();
			}
			if (!this.AlreadyHasSufficientPermissions && this.IsDeferred && !this.CanGrantPermissions)
			{
				throw new NotSupportedException();
			}
			if (this.PerformSharing != null)
			{
				this.PerformSharing();
			}
			if (this.EnableAnonymousLink != null && this.CanBeSharedAnonymously && !this.IsDeferred)
			{
				this.EnableAnonymousLink();
			}
			this.SendMail(this.IsDeferred ? this.GetStageTwoMailType() : this.GetStageOneMailType());
		}

		// Token: 0x0400C8CF RID: 51407
		private SPSecurableObject targetObject;

		// Token: 0x0400C8D0 RID: 51408
		private ObjectType targetObjectType;

		// Token: 0x0400C8D1 RID: 51409
		private bool forInternalUsers;

		// Token: 0x0400C8D2 RID: 51410
		private bool isDeferred;

		// Token: 0x0400C8D3 RID: 51411
		private bool alreadyHasSufficientPermissions;

		// Token: 0x0400C8D4 RID: 51412
		private handler performSharing;

		// Token: 0x0400C8D5 RID: 51413
		private handler sendInvite;

		// Token: 0x0400C8D6 RID: 51414
		private handler sendAccessRequestMailToAdmin;

		// Token: 0x0400C8D7 RID: 51415
		private handler sendResourceMail;

		// Token: 0x0400C8D8 RID: 51416
		private handler enableAnonymousLink;

		// Token: 0x0400C8D9 RID: 51417
		protected bool? canGrantPermissions;

		// Token: 0x0400C8DA RID: 51418
		private bool? canBreakInheritance;

		// Token: 0x0400C8DB RID: 51419
		private Dictionary<string, object> state;

		// Token: 0x0400C8DC RID: 51420
		public static readonly string AuthenticatedSharingLinkKey = "AuthenticatedSharingLink";

		// Token: 0x0400C8DD RID: 51421
		public static readonly string AnonymousLinkKey = "AnonymousLink";

		// Token: 0x0400C8DE RID: 51422
		public static readonly string GroupKey = "Group";

		// Token: 0x0400C8DF RID: 51423
		public static readonly string UsersAddedToGroupKey = "AddedToGroup";

		// Token: 0x0400C8E0 RID: 51424
		public static readonly string ShareResultKey = "ShareResult";

		// Token: 0x0400C8E1 RID: 51425
		public static readonly string AccessRequestKey = "AccessRequest";

		// Token: 0x0400C8E2 RID: 51426
		public static readonly string InvitationResultKey = "InvitationResult";

		// Token: 0x02001E5F RID: 7775
		[Flags]
		protected enum MailType
		{
			// Token: 0x0400C8E4 RID: 51428
			None = 0,
			// Token: 0x0400C8E5 RID: 51429
			WelcomeToResource = 1,
			// Token: 0x0400C8E6 RID: 51430
			Invite = 2,
			// Token: 0x0400C8E7 RID: 51431
			AccessRequestToAdmin = 4
		}

		// Token: 0x02001E60 RID: 7776
		protected enum AllowableSharingType
		{
			// Token: 0x0400C8E9 RID: 51433
			GrantInternal,
			// Token: 0x0400C8EA RID: 51434
			GrantExternal,
			// Token: 0x0400C8EB RID: 51435
			NoGrantInternal,
			// Token: 0x0400C8EC RID: 51436
			NoGrantExternal
		}
	}
}

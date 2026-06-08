using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E61 RID: 7777
	internal class WebSharingStrategy : SharingStrategy
	{
		// Token: 0x0601336F RID: 78703 RVA: 0x0075FB84 File Offset: 0x0075DD84
		protected override bool IsShareable()
		{
			bool flag = false;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				flag = !base.IsDeferred;
				break;
			case SharingStrategy.AllowableSharingType.GrantExternal:
				flag = true;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantInternal:
				flag = true;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				flag = false;
				break;
			}
			return flag;
		}

		// Token: 0x17005D28 RID: 23848
		// (get) Token: 0x06013370 RID: 78704 RVA: 0x0075FBCC File Offset: 0x0075DDCC
		protected override bool CanGrantPermissions
		{
			get
			{
				SPGroup groupFromState = base.GetGroupFromState();
				if (groupFromState != null)
				{
					return groupFromState.CanCurrentUserEditMembership;
				}
				if (this.canGrantPermissions == null)
				{
					this.canGrantPermissions = new bool?(base.TargetObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions));
				}
				return this.canGrantPermissions.Value;
			}
		}

		// Token: 0x06013371 RID: 78705 RVA: 0x0075FC20 File Offset: 0x0075DE20
		protected override SharingStrategy.MailType GetStageOneMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				mailType = SharingStrategy.MailType.WelcomeToResource;
				break;
			case SharingStrategy.AllowableSharingType.GrantExternal:
				mailType = SharingStrategy.MailType.Invite;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantInternal:
				mailType = SharingStrategy.MailType.AccessRequestToAdmin;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				base.Unreachable();
				break;
			}
			return mailType;
		}

		// Token: 0x06013372 RID: 78706 RVA: 0x0075FC64 File Offset: 0x0075DE64
		protected override SharingStrategy.MailType GetStageTwoMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				base.Unreachable();
				break;
			case SharingStrategy.AllowableSharingType.GrantExternal:
				mailType = SharingStrategy.MailType.WelcomeToResource;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantInternal:
				mailType = SharingStrategy.MailType.WelcomeToResource;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				base.Unreachable();
				break;
			}
			return mailType;
		}
	}
}

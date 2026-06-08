using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E69 RID: 7785
	internal class GroupSharingStrategy : SharingStrategy
	{
		// Token: 0x17005D2A RID: 23850
		// (get) Token: 0x0601338E RID: 78734 RVA: 0x007602DC File Offset: 0x0075E4DC
		protected override bool CanGrantPermissions
		{
			get
			{
				SPGroup groupFromState = base.GetGroupFromState();
				return groupFromState != null && groupFromState.CanCurrentUserEditMembership;
			}
		}

		// Token: 0x0601338F RID: 78735 RVA: 0x007602FC File Offset: 0x0075E4FC
		protected override bool IsShareable()
		{
			bool flag = false;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				flag = true;
				break;
			case SharingStrategy.AllowableSharingType.GrantExternal:
				flag = false;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantInternal:
				flag = false;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				flag = false;
				break;
			}
			return flag;
		}

		// Token: 0x06013390 RID: 78736 RVA: 0x0076033C File Offset: 0x0075E53C
		protected override SharingStrategy.MailType GetStageOneMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				mailType = SharingStrategy.MailType.WelcomeToResource;
				break;
			case SharingStrategy.AllowableSharingType.GrantExternal:
				base.Unreachable();
				break;
			case SharingStrategy.AllowableSharingType.NoGrantInternal:
				base.Unreachable();
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				base.Unreachable();
				break;
			}
			return mailType;
		}

		// Token: 0x06013391 RID: 78737 RVA: 0x00760388 File Offset: 0x0075E588
		protected override SharingStrategy.MailType GetStageTwoMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				mailType = SharingStrategy.MailType.WelcomeToResource;
				break;
			case SharingStrategy.AllowableSharingType.GrantExternal:
				base.Unreachable();
				break;
			case SharingStrategy.AllowableSharingType.NoGrantInternal:
				base.Unreachable();
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				base.Unreachable();
				break;
			}
			return mailType;
		}
	}
}

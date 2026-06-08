using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E68 RID: 7784
	internal class ListItemSharingStrategy : ListSharingStrategy
	{
		// Token: 0x0601338A RID: 78730 RVA: 0x00760200 File Offset: 0x0075E400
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

		// Token: 0x0601338B RID: 78731 RVA: 0x00760248 File Offset: 0x0075E448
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
				mailType = SharingStrategy.MailType.WelcomeToResource | SharingStrategy.MailType.AccessRequestToAdmin;
				break;
			case SharingStrategy.AllowableSharingType.NoGrantExternal:
				base.Unreachable();
				break;
			}
			return mailType;
		}

		// Token: 0x0601338C RID: 78732 RVA: 0x0076028C File Offset: 0x0075E48C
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

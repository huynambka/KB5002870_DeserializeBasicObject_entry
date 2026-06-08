using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E67 RID: 7783
	internal class FolderSharingStrategy : ListSharingStrategy
	{
		// Token: 0x06013386 RID: 78726 RVA: 0x00760124 File Offset: 0x0075E324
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

		// Token: 0x06013387 RID: 78727 RVA: 0x0076016C File Offset: 0x0075E36C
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

		// Token: 0x06013388 RID: 78728 RVA: 0x007601B0 File Offset: 0x0075E3B0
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

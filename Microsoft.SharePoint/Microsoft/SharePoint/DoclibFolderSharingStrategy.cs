using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E63 RID: 7779
	internal class DoclibFolderSharingStrategy : DoclibSharingStrategy
	{
		// Token: 0x06013378 RID: 78712 RVA: 0x0075FE78 File Offset: 0x0075E078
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

		// Token: 0x06013379 RID: 78713 RVA: 0x0075FEC0 File Offset: 0x0075E0C0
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

		// Token: 0x0601337A RID: 78714 RVA: 0x0075FF04 File Offset: 0x0075E104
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

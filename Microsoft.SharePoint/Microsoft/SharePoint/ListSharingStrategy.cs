using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E66 RID: 7782
	internal class ListSharingStrategy : SharingStrategy
	{
		// Token: 0x06013382 RID: 78722 RVA: 0x00760038 File Offset: 0x0075E238
		protected override bool IsShareable()
		{
			bool flag = false;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				flag = !base.IsDeferred;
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

		// Token: 0x06013383 RID: 78723 RVA: 0x00760080 File Offset: 0x0075E280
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

		// Token: 0x06013384 RID: 78724 RVA: 0x007600CC File Offset: 0x0075E2CC
		protected override SharingStrategy.MailType GetStageTwoMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			switch (base.GetAllowedSharingType())
			{
			case SharingStrategy.AllowableSharingType.GrantInternal:
				base.Unreachable();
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

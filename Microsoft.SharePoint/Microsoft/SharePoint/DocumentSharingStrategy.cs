using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E64 RID: 7780
	internal class DocumentSharingStrategy : SharingStrategy
	{
		// Token: 0x0601337C RID: 78716 RVA: 0x0075FF54 File Offset: 0x0075E154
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

		// Token: 0x0601337D RID: 78717 RVA: 0x0075FF9C File Offset: 0x0075E19C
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

		// Token: 0x0601337E RID: 78718 RVA: 0x0075FFE0 File Offset: 0x0075E1E0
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

		// Token: 0x17005D29 RID: 23849
		// (get) Token: 0x0601337F RID: 78719 RVA: 0x00760025 File Offset: 0x0075E225
		protected override bool CanBeSharedAnonymously
		{
			get
			{
				return true;
			}
		}
	}
}

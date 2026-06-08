using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E62 RID: 7778
	internal class DoclibSharingStrategy : SharingStrategy
	{
		// Token: 0x06013374 RID: 78708 RVA: 0x0075FCB4 File Offset: 0x0075DEB4
		protected override bool IsShareable()
		{
			bool flag = false;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot))
			{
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
			}
			else
			{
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
			}
			return flag;
		}

		// Token: 0x06013375 RID: 78709 RVA: 0x0075FD48 File Offset: 0x0075DF48
		protected override SharingStrategy.MailType GetStageOneMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot))
			{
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
			}
			else
			{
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
			}
			return mailType;
		}

		// Token: 0x06013376 RID: 78710 RVA: 0x0075FDD8 File Offset: 0x0075DFD8
		protected override SharingStrategy.MailType GetStageTwoMailType()
		{
			SharingStrategy.MailType mailType = SharingStrategy.MailType.None;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot))
			{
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
			}
			else
			{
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
			}
			return mailType;
		}
	}
}

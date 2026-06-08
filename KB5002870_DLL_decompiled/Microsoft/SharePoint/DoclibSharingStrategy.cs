using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint;

internal class DoclibSharingStrategy : SharingStrategy
{
	protected override bool IsShareable()
	{
		bool result = false;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot))
		{
			switch (GetAllowedSharingType())
			{
			case AllowableSharingType.GrantInternal:
				result = !base.IsDeferred;
				break;
			case AllowableSharingType.GrantExternal:
				result = true;
				break;
			case AllowableSharingType.NoGrantInternal:
				result = true;
				break;
			case AllowableSharingType.NoGrantExternal:
				result = false;
				break;
			}
		}
		else
		{
			switch (GetAllowedSharingType())
			{
			case AllowableSharingType.GrantInternal:
				result = !base.IsDeferred;
				break;
			case AllowableSharingType.GrantExternal:
				result = false;
				break;
			case AllowableSharingType.NoGrantInternal:
				result = false;
				break;
			case AllowableSharingType.NoGrantExternal:
				result = false;
				break;
			}
		}
		return result;
	}

	protected override MailType GetStageOneMailType()
	{
		MailType result = MailType.None;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot))
		{
			switch (GetAllowedSharingType())
			{
			case AllowableSharingType.GrantInternal:
				result = MailType.WelcomeToResource;
				break;
			case AllowableSharingType.GrantExternal:
				result = MailType.Invite;
				break;
			case AllowableSharingType.NoGrantInternal:
				result = MailType.WelcomeToResource | MailType.AccessRequestToAdmin;
				break;
			case AllowableSharingType.NoGrantExternal:
				Unreachable();
				break;
			}
		}
		else
		{
			switch (GetAllowedSharingType())
			{
			case AllowableSharingType.GrantInternal:
				result = MailType.WelcomeToResource;
				break;
			case AllowableSharingType.GrantExternal:
				Unreachable();
				break;
			case AllowableSharingType.NoGrantInternal:
				Unreachable();
				break;
			case AllowableSharingType.NoGrantExternal:
				Unreachable();
				break;
			}
		}
		return result;
	}

	protected override MailType GetStageTwoMailType()
	{
		MailType result = MailType.None;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingOfDocLibRoot))
		{
			switch (GetAllowedSharingType())
			{
			case AllowableSharingType.GrantInternal:
				Unreachable();
				break;
			case AllowableSharingType.GrantExternal:
				result = MailType.WelcomeToResource;
				break;
			case AllowableSharingType.NoGrantInternal:
				result = MailType.WelcomeToResource;
				break;
			case AllowableSharingType.NoGrantExternal:
				Unreachable();
				break;
			}
		}
		else
		{
			switch (GetAllowedSharingType())
			{
			case AllowableSharingType.GrantInternal:
				Unreachable();
				break;
			case AllowableSharingType.GrantExternal:
				Unreachable();
				break;
			case AllowableSharingType.NoGrantInternal:
				Unreachable();
				break;
			case AllowableSharingType.NoGrantExternal:
				Unreachable();
				break;
			}
		}
		return result;
	}
}

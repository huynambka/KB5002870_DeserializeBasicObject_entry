namespace Microsoft.SharePoint;

internal class ListSharingStrategy : SharingStrategy
{
	protected override bool IsShareable()
	{
		bool result = false;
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
		return result;
	}

	protected override MailType GetStageOneMailType()
	{
		MailType result = MailType.None;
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
		return result;
	}

	protected override MailType GetStageTwoMailType()
	{
		MailType result = MailType.None;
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
		return result;
	}
}

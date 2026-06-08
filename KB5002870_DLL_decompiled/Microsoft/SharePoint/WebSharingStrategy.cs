namespace Microsoft.SharePoint;

internal class WebSharingStrategy : SharingStrategy
{
	protected override bool CanGrantPermissions
	{
		get
		{
			SPGroup groupFromState = GetGroupFromState();
			if (groupFromState != null)
			{
				return groupFromState.CanCurrentUserEditMembership;
			}
			if (!canGrantPermissions.HasValue)
			{
				canGrantPermissions = base.TargetObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			}
			return canGrantPermissions.Value;
		}
	}

	protected override bool IsShareable()
	{
		bool result = false;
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
			result = MailType.Invite;
			break;
		case AllowableSharingType.NoGrantInternal:
			result = MailType.AccessRequestToAdmin;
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
			result = MailType.WelcomeToResource;
			break;
		case AllowableSharingType.NoGrantInternal:
			result = MailType.WelcomeToResource;
			break;
		case AllowableSharingType.NoGrantExternal:
			Unreachable();
			break;
		}
		return result;
	}
}

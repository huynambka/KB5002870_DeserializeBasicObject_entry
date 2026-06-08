namespace Microsoft.SharePoint.Activities;

internal class SPUserActivityUser : ISPActivityUser
{
	private SPUser spuser;

	public string Email => spuser.Email;

	public string Title => spuser.Name;

	public string LoginName => spuser.LoginName;

	public bool IsActive => true;

	public bool IsShareByLinkGuestUser => spuser.IsShareByLinkGuestUser;

	public bool IsShareByEmailGuestUser => spuser.IsShareByEmailGuestUser;

	public string SystemUserKey => spuser.SystemUserKey;

	internal SPUserActivityUser(SPUser user)
	{
		spuser = user;
	}

	public void SetIdentity(ActivityIdentity identity)
	{
		identity.Name = Title;
		identity.Email = Email;
		identity.UserPrincipalName = ActivityUtils.UpnFromLoginName(LoginName);
		identity.UserKey = SystemUserKey;
	}
}

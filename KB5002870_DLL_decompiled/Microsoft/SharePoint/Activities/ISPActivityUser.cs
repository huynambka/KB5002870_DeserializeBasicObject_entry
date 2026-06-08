namespace Microsoft.SharePoint.Activities;

internal interface ISPActivityUser
{
	string Email { get; }

	string Title { get; }

	string LoginName { get; }

	bool IsActive { get; }

	bool IsShareByLinkGuestUser { get; }

	bool IsShareByEmailGuestUser { get; }

	void SetIdentity(ActivityIdentity identity);
}

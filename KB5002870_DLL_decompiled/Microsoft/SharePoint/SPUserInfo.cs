namespace Microsoft.SharePoint;

public struct SPUserInfo
{
	public string LoginName;

	public string Name;

	public string Email;

	public string Notes;

	internal bool IsExternalUser;

	internal string OtherMails;
}

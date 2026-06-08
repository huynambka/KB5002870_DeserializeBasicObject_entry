namespace Microsoft.SharePoint;

internal class SPAppLicenseUser
{
	public string Identity { get; private set; }

	public string Key { get; private set; }

	public SPAppLicenseUser(string identity, string key)
	{
		Identity = identity;
		Key = key;
	}
}

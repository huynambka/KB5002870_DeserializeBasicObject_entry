using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal class WopiTokenContext
{
	private SPBasePermissions _perms;

	public string ItemUniqueId { get; set; }

	public string ProofKeyId { get; set; }

	public string UserUniqueId { get; set; }

	public bool CanRead { get; private set; }

	public SPUrlZone Zone { get; set; }

	public bool HasEditLicense { get; set; }

	public string Restriction { get; set; }

	public SPBasePermissions Permissions
	{
		get
		{
			return _perms;
		}
		set
		{
			_perms = value;
			CanRead = (_perms & SPBasePermissions.ViewListItems) == SPBasePermissions.ViewListItems || (_perms & SPBasePermissions.OpenItems) == SPBasePermissions.OpenItems;
		}
	}

	public string ApplicationId { get; set; }
}

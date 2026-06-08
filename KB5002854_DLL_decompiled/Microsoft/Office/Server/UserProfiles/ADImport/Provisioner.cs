using System.DirectoryServices.Protocols;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class Provisioner
{
	internal LdapConnection LdapConnection;

	internal Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration ProfileConfig;

	internal virtual Microsoft.Office.Server.UserProfiles.ADImport.ItemInfo Item
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Provisioner(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, LdapConnection ldapConnection, bool isProfileMultiTenant)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.ADImport.Provisioner CreateProvisioner(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig, LdapConnection ldapConnection, SearchResultEntry entry, bool isProfileMultiTenant)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

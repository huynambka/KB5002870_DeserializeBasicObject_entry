using System.DirectoryServices;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Security;

internal static class LDAP
{
	public static AuthenticationTypes GetDSAuth(bool useSSL)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public static DirectoryEntry GetDirectoryEntry(string server, int port, string pathDN, bool useSSL, string username, string password)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[DirectoryServicesPermission(SecurityAction.Demand, Unrestricted = true)]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public static bool FindOneObject(DirectoryEntry searchRoot, string filter, SearchScope scope, string[] propertiesToLoad, out ResultPropertyCollection entryProperties)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

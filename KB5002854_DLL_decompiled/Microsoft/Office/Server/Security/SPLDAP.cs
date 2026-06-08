using System.DirectoryServices;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Security;

internal static class SPLDAP
{
	public static string EncodeLDAPFilterString(string search)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string EncodeLDAPFilterStringAllowingWildChar(string search)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public static string GetStringProp(ResultPropertyCollection propertyCollection, string propertyName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

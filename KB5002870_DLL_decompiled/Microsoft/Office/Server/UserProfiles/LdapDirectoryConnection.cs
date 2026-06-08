using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class LdapDirectoryConnection : DirectoryServiceConnection
{
	internal const string DefaultLDAPUserMapping = "uid";

	internal override CategoryType Category
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal override string DisplayNamePrefix
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int Port
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string ProviderName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string UserIDAttribute
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal LdapDirectoryConnection(ConnectionManager ds, ConnectionType type, MAConfiguration maConfiguration)
	{
	}

	internal LdapDirectoryConnection(ConnectionManager ds, ConnectionType type, string displayName, string server, int port, bool useSSL, string accountUsername, SecureString accountPassword, string userIdAttribute, string providerName, List<DirectoryServiceNamingContext> namingContexts, string spsClaimProviderTypeValue, string spsClaimProviderIdValue)
	{
	}

	public void SetCredentials(string username, SecureString password)
	{
	}

	internal override PrivateConfigurationBase CreatePrivateConfiguration()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override string CreateCustomData(DirectoryServiceNamingContext partition)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal override void AddAttributeFlows(MVConfiguration mvConfiguration, DSML dsmlMASchema, List<string> attributeInclusions)
	{
	}

	internal override void AddJoinsAndProjections(DSML dsmlMASchema)
	{
	}
}

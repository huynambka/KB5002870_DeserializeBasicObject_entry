using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ActiveDirectoryConnection : DirectoryServiceConnection
{
	internal const int ActiveDirectoryNonSslPort = 389;

	internal const int ActiveDirectorySslPort = 636;

	internal const string mailMAAttribute = "mail";

	public string AccountDomain
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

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

	internal ActiveDirectoryConnection(ConnectionManager ds, MAConfiguration maConfiguration)
	{
	}

	internal ActiveDirectoryConnection(ConnectionManager ds, ConnectionType type, string displayName, string server, bool useSSL, string accountDomain, string accountUsername, SecureString accountPassword, List<DirectoryServiceNamingContext> namingContexts, string spsClaimProviderTypeValue, string spsClaimProviderIdValue)
	{
	}

	internal ActiveDirectoryConnection(ConnectionManager ds, ConnectionType type, string displayName, string server, bool useSSL, string accountDomain, string accountUsername, SecureString accountPassword, List<DirectoryServiceNamingContext> namingContexts, string spsClaimProviderTypeValue, string spsClaimProviderIdValue, string adClaimIDMapAttribute)
	{
	}

	internal override void SetProjectionType(ProjectionType projectionType)
	{
	}

	internal static bool SetProjectionType(MAConfiguration maConfiguration, ProjectionType projectionType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SetCredentials(string domain, string username, SecureString password)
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

using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class DirectoryServiceConnection : Connection
{
	protected List<DirectoryServiceNamingContext> namingContexts;

	protected string spsClaimProviderTypeValue;

	public string AccountUsername
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal abstract CategoryType Category { get; }

	public List<DirectoryServiceNamingContext> NamingContexts
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Server
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public bool UseSSL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DirectoryServiceConnection(ConnectionManager ds, ConnectionType type, MAConfiguration maConfiguration)
	{
	}

	internal DirectoryServiceConnection(ConnectionManager ds, ConnectionType type, string displayName, string server, bool useSSL, string accountUsername, SecureString accountPassword, List<DirectoryServiceNamingContext> namingContexts, string spsClaimProviderTypeValue, string spsClaimProviderIdValue)
	{
	}

	internal void Initialize(string srv, bool ssl, string username)
	{
	}

	internal void _SetCredentials(string username, SecureString password)
	{
	}

	internal List<FilterSet> GetExclusionFilters()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetExclusionFilters(List<FilterSet> exclusionFilters)
	{
	}

	public void RefreshSchema(SecureString password)
	{
	}

	internal void CheckNetBIOSDomainNameSupport(bool isNew)
	{
	}

	internal override void UpdateInternal()
	{
	}

	internal abstract PrivateConfigurationBase CreatePrivateConfiguration();

	internal abstract string CreateCustomData(DirectoryServiceNamingContext partition);

	internal abstract void AddAttributeFlows(MVConfiguration mvConfiguration, DSML dsmlMASchema, List<string> attributeInclusions);

	internal abstract void AddJoinsAndProjections(DSML dsmlMASchema);

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static void ValidateImportAccount(bool isAD, string strServer, int port, bool useSSL, string UserID, SecureString Password)
	{
	}

	internal void AddCommonUserPropertiesAttributeFlows(ProfileTypePropertyManager ptpmUser, MVConfiguration mvConfiguration, DSMLObject dsmlObject, DSML dsmlMASchema, List<string> attributeInclusions, bool fisLDAP, bool fProxyAddressesAvailable)
	{
	}

	internal void AddClaimFlows(ProfileTypePropertyManager ptpmUser, MVConfiguration mvConfiguration, List<string> attributeInclusions)
	{
	}
}

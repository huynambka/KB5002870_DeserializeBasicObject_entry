using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.Office.Server.UserProfiles.ADImport;

namespace Microsoft.Office.Server.UserProfiles;

public class ActiveDirectoryImportConnection : Connection
{
	internal const int ActiveDirectoryNonSslPort = 389;

	internal const int ActiveDirectorySslPort = 636;

	internal const string mailMAAttribute = "mail";

	internal string AccountDomain
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string AccountUsername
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

	internal List<bool> FilterOutUnlicensed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string LdapFilter
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal List<DirectoryServiceNamingContext> NamingContexts
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string Server
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool UseDisabledFilter
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool UseSSL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal ActiveDirectoryImportConnection(ConnectionManager ds, Guid dcId, string displayName, string server, bool useSSL, bool useDisabledFilter, string ldapFilter, string accountDomain, string accountUsername, SecureString accountPassword, List<DirectoryServiceNamingContext> namingContexts, string spsClaimProviderTypeValue, string spsClaimProviderIdValue, string adClaimIDMapAttribute)
	{
	}

	internal ActiveDirectoryImportConnection(ConnectionManager ds, Guid dcId, string displayName, string server, bool useSSL, bool useDisabledFilter, string ldapFilter, string accountDomain, string accountUsername, SecureString accountPassword, List<DirectoryServiceNamingContext> namingContexts, List<bool> filterOutUnlicensed, string spsClaimProviderTypeValue, string spsClaimProviderIdValue, string adClaimIDMapAttribute)
	{
	}

	internal ActiveDirectoryImportConnection(ConnectionManager ds, Guid dcId, string displayName, string server, bool useSSL, bool useDisabledFilter, string ldapFilter, string accountDomain, string accountUsername, SecureString accountPassword, string spsClaimProviderTypeValue, string spsClaimProviderIdValue, string adClaimIDMapAttribute)
	{
	}

	public override void Update()
	{
	}

	internal override void UpdateInternal()
	{
	}

	internal void AddImportOUs(List<string> importOUs)
	{
	}

	internal void AddImportOUs(List<string> importOUs, List<bool> filterOutUnlicensedIn)
	{
	}

	internal void RemoveImportOUs(List<string> importOUs)
	{
	}

	public override void Delete()
	{
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMappingCollection ADImportPropertyMappings()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddPropertyMapping(string dcAttribute, string profileProperty)
	{
	}

	public void AddPropertyMapping(string dcAttribute, string profileProperty, Guid partitionId)
	{
	}

	public void AddConstantPropertyMapping(string constantValue, string profileProperty)
	{
	}

	public void AddConstantPropertyMapping(string constantValue, string profileProperty, Guid partitionId)
	{
	}

	public void RemovePropertyMapping(string profileProperty)
	{
	}

	public void RemovePropertyMapping(string profileProperty, Guid partitionId)
	{
	}

	internal void SetCredentials(string domain, string username, SecureString password)
	{
	}

	internal void _SetCredentials(string domain, string username, SecureString password)
	{
	}
}

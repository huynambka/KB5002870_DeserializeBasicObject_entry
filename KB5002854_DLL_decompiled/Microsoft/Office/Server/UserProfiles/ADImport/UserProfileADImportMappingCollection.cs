using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal sealed class UserProfileADImportMappingCollection : IEnumerable
{
	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping this[int index]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping this[Guid dcId]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping this[string connectionName]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool SupportOUFullImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserProfileADImportMappingCollection(Microsoft.Office.Server.Administration.UserProfileApplication upa)
	{
	}

	internal UserProfileADImportMappingCollection(Microsoft.Office.Server.Administration.UserProfileApplication upa, bool queryAttributeSyncStatus)
	{
	}

	internal List<Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping> GetSyncStartTimeSortedList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IEnumerator<Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Add(Guid dcId, string connectionName, string dcName, string rootDn, string filter, bool useSSL, bool useDisabledFilter, string domainName, string userName, SecureString password, byte[] syncCookie)
	{
	}

	internal void SetCredentials(Guid dcId, string domainName, string userName, SecureString password)
	{
	}

	internal void UpdateExtendedProperties(Guid dcId, string filter, bool useSSL, bool useDisabledFilter)
	{
	}

	internal void AddImportOUs(Guid dcId, List<string> importOUs, List<bool> filterOutUnlicensed)
	{
	}

	internal static void AddImportOU(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, string connectionName, string importOU, bool filterOutUnlicensed)
	{
	}

	internal void RemoveImportOUs(Guid dcId, List<string> importOUs)
	{
	}

	internal static void RemoveImportOU(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, string connectionName, string importOU)
	{
	}

	internal static SecureString Decrypt(Microsoft.Office.Server.Administration.UserProfileApplication upa, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping mapping, byte[] encrypted, bool fThrow)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

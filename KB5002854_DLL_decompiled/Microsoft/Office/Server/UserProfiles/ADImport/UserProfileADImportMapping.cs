using System;
using System.Collections.Generic;
using System.Security;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal sealed class UserProfileADImportMapping
{
	internal string ConnectionName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid DcId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string DcName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string Filter
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal IList<Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportOU> ImportOUs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SecureString Password
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SecureString PasswordNoThrow
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMappingCollection PropertyMapping
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string RootDn
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal byte[] SyncCookie
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime? SyncEndTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime? SyncStartTime
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool UseDisabledFilter
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool UseSSL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string UserName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplication UserProfileApplication
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserProfileADImportMapping(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId, string connectionName, string dcName, string rootDn, string filter, bool useSSL, bool useDisabledFilter, string userName, byte[] encryptedPassword, byte[] syncCookie)
	{
	}

	internal void GetProfileExportItems(out List<MinimalItemInfo> lastAddedItems, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> lastFailedItems, out int countAdds, out int countDeletes, out int countUpdates)
	{
	}

	internal void AddProfileExportItems(List<Guid> lastAddedItems, Dictionary<Guid, string> lastFailedItems, int countAdds, int countDeletes, int countUpdates)
	{
	}

	internal void RemoveProfileExportItems()
	{
	}

	internal static bool TryGetDCFromPartitionID(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID, bool considerOnlyEdu, out Guid dcId, out string dcName, out string rootDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ForceImportItemsWithUPN(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid dcId, string dcName, string rootDN, string[] upns)
	{
	}

	internal static void ForceImportItems(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid dcId, string dcName, string rootDN, string strQuery)
	{
	}
}

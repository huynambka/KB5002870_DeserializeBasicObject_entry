using System;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class ItemInfo
{
	internal SearchResultEntry entry;

	internal bool filterOutUserCreation;

	internal bool hasLicense;

	internal bool isDeleted;

	internal bool isProfileMultiTenant;

	internal string itemDN;

	internal int itemType;

	internal IDictionary<string, DirectoryAttribute> mappedAttributes;

	internal Guid objectGuid;

	internal string tenantDN;

	internal SearchResultEntry Entry
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool FilterOutUserCreation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool HasLicense
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsDeleted
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsProfileMultiTenant
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string ItemDN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int ItemType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime? LastModified
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid ObjectGuid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string TenantDN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal long USNChanged
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ItemInfo(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig, bool isProfileMultiTenant)
	{
	}

	internal static string TenantDNFromItemDN(string itemDN, bool isProfileMultiTenant)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetEntry(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig, SearchResultEntry searchEntry)
	{
	}

	internal static string GetTenantDNFromSearchEntry(SearchResultEntry searchEntry, bool isProfileMultiTenant)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

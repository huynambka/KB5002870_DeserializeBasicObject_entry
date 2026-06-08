using System;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles.ManagementAgent;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal static class UserProfileADImportFailedItems
{
	internal struct Failure
	{
		private int __Asmmeta_Private_Field;

		internal ChangeTypes ChangeType
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal string ErrorMessage
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
			set
			{
			}
		}

		internal Guid? PartitionId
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
	}

	internal static Failure CreateItem(string message, string tenantDN, ChangeTypes changeType = ChangeTypes.None)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Failure CreateItem(string message, ProfileChangeData changeData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Failure CreateItem(string message, Guid partitionId, ChangeTypes changeType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Failure CreateItem(string message, MinimalItemInfo minInfo)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Failure CreateItem(string message, SearchResultEntry entry, bool isProfileMultiTenant)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void Add(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId, Dictionary<Guid, Failure> items)
	{
	}

	internal static void Add(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid dcId, Dictionary<Guid, Failure> items)
	{
	}

	internal static Dictionary<Guid, Failure> Remove(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId, List<Guid> itemIds, bool needRemovedItems)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void RemoveAll(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId)
	{
	}

	internal static Dictionary<Guid, Failure> GetItems(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId, ref Guid lastItemId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Dictionary<Guid, Failure> GetCurrentRunItems(Microsoft.Office.Server.Administration.UserProfileApplication upa, Guid dcId, ref Guid lastItemId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

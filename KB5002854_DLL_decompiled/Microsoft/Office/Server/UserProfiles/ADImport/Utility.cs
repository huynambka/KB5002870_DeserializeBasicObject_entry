using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class Utility
{
	internal static void AddDNLookupTable(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID, long recordId, string objectType, string distinguishedName)
	{
	}

	internal static void DeleteDNLookupTable(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID, long recordId, string objectType)
	{
	}

	internal static void MarkProfileForForceImport(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID, long recordId, Guid objectGuid, string userDN, Guid dcId)
	{
	}

	internal static Dictionary<string, object> GetADProperties(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID, string[] directoryPropertiesToFetch, string adFilter, out Guid dcId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void Shuffle<T>(IList<T> list)
	{
	}
}

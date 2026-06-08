using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices.Protocols;
using Microsoft.Office.Server.UserProfiles.ManagementAgent;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class ProfileDispatcher
{
	internal const long nTicksTo1601 = 504911232000000000L;

	internal static int MaxBatchesPerDispatcher
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Dictionary<string, Microsoft.Office.Server.UserProfiles.ADImport.ProfileChangeBatch> ProfileChangeBatches
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static string RemoveInvalidXMLCharacters(string input)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void RemoveInvalidXMLCharacters(IEnumerable<PropertyChangeData> propertyList)
	{
	}

	internal static ProfileChangeData GetProfileChangeData(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig, LdapConnection ldapConnection, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMappingCollection propertyMapping, Microsoft.Office.Server.UserProfiles.ADImport.ItemInfo item, ProfileTypePropertyManager propManager)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void FillAllProperties(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig, LdapConnection ldapConnection, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportPropertyMappingCollection propertyMapping, Microsoft.Office.Server.UserProfiles.ADImport.ItemInfo item, ProfileChangeData newProfile, ProfileTypePropertyManager propManager, IDictionary<string, PropertyChangeData> propertyChanges)
	{
	}

	public static void ParseProxyAddresses(object[] proxyAddresses, out string sipAddress, out string workEmail)
	{
	}

	internal static void RangeQuery(List<object> valuesList, LdapConnection ldapConnection, long uSNChanged, string dn, string attribute, Type valueType)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.ADImport.ProfileDispatcher GetDispatcher(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void QueueItemChange(Microsoft.Office.Server.UserProfiles.ADImport.Provisioner item, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping adMapping, bool isDeleted, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, int loopCount, ProfileTypePropertyManager propManager, out int countAdds, out int countDeletes, out int countUpdates)
	{
	}

	internal static void QueueRetryDeletionChange(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, Guid failureId, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure failure, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, out int countAdds, out int countDeletes, out int countUpdates)
	{
	}

	internal static void Flush(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, bool flushConnections, bool finalizeProfileImport, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, out int countAdds, out int countDeletes, out int countUpdates)
	{
	}
}

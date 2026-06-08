using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.DirectoryServices.Protocols;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class ProfileConfiguration : Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration
{
	internal const long DefaultDelayBetweenLastModifiedCollectionSeconds = 60L;

	internal const int DefaultDelaySecondsBetweenRetries = 30;

	internal const int DefaultMaxBatchesPerDispatcher = 50;

	internal const int DefaultMaxBufferSize = 4194304;

	internal const int DefaultMaxPayloadsPerBatch = 2000;

	internal const int DefaultMaxProfileRetryCount = 3;

	internal const int DefaultMaxReceiveBufferSize = 4194304;

	internal static Guid DefaultPartitionId;

	internal const int DefaultTimeoutSeconds = 300;

	internal const int DirSyncLinkAttributeMaxValueCount = 5000;

	internal const long InvalidImportExportId = -1L;

	internal int MaximumFailedDeletionsPerLog;

	internal long MaximumFailuresPerDirSyncScan;

	internal int MaximumTermsPerLdapFilter;

	internal const string ProfileImportExportDirectProtocolPrefix = "direct://";

	internal const string ProfileImportExportDirectSecureProtocolPrefix = "directs://";

	internal const string ProfileImportExportHttpProtocolPrefix = "http://";

	internal const string ProfileImportExportServicePath = "/_vti_bin/profileimportexportservice.asmx";

	internal int batchSize;

	internal int bufferSize;

	internal Guid dcid;

	internal int delaySecondsBetweenRetries;

	internal bool isMultiTenant;

	internal Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping mapping;

	internal int maxBatches;

	internal ProfileTypePropertyManager propManager;

	internal int receiveBufferSize;

	internal int retryCount;

	internal int timeoutSeconds;

	internal Microsoft.Office.Server.Administration.UserProfileApplication upa;

	internal Guid upaAppId;

	internal string upaHost;

	internal int upaPort;

	internal Microsoft.Office.Server.UserProfiles.ADImport.ImportPhase ADImportPhase
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool BailedOut
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid DCId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal long DelayBetweenLastModifiedCollectionSeconds
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int DelaySecondsBetweenRetries
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string ImportDomain
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsCrossForest
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool IsFullSync
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal DateTime LastModifiedTimeCollection
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxBatchesPerDispatcher
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxBufferSize
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxPayloadsPerBatch
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxProfileRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxReceiveBufferSize
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal string PreferredDc
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool SawOldData
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool ShouldStop
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int TimeoutSeconds
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal ProfileConfiguration()
	{
	}

	internal ProfileConfiguration(Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportMapping mapping, string rootDn, Microsoft.Office.Server.Administration.UserProfileApplication upa)
	{
	}

	internal static long GetDelayBetweenLastModifiedCollectionSeconds(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetMaxPayloadsPerBatch(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetMaxBufferSize(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetMaxReceiveBufferSize(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetTimeoutSeconds(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetDelaySecondsBetweenRetries(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetMaxProfileRetryCount(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetMaxBatchesPerDispatcher(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration profileConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetImportDomain(LdapConnection ldapConnection, string userName, string password)
	{
	}

	internal string GetDomain(LdapConnection ldapConnection, string rootDN, string dcName, string userName, string password, bool doNotChaseReferrals)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetProfileServiceProtocolPrefix(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetProfileServiceProtocolPrefix()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<string> GetProfileServiceHostNames(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<string> GetProfileServiceHostNames()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int GetProfileServicePort(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetProfileServicePort()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Guid GetProfileServiceApplicationId(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Guid GetProfileServiceApplicationId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsMappedTenant(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfrig, LdapConnection ldapConnection, string rootDn, string tenantDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsMappedTenant(LdapConnection ldapConnection, string rootDn, string tenantDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool MustFilterOutUnlicensed(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig, LdapConnection ldapConnection, string rootDn, string tenantDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool MustFilterOutUnlicensed(LdapConnection ldapConnection, string rootDn, string tenantDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsProfileMultiTenant(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsProfileMultiTenant()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Guid GetDCId(Microsoft.Office.Server.UserProfiles.ADImport.ServerConfiguration serverConfig)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool QueueSearchResultEntry(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, LdapConnection ldapConnection, string rootDn, SearchResultEntry entry, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, out List<MinimalItemInfo> itemIdOUFiltered, Stopwatch externalTimeSpent, int loopCount, out int countAdds, out int countDeletes, out int countUpdates)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool QueueFailedDeleteRetry(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, Guid failureId, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure failure, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, out int countAdds, out int countDeletes, out int countUpdates)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void Flush(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, bool bFinalCall, bool finalizeProfileImport, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, out int countAdds, out int countDeletes, out int countUpdates)
	{
	}

	internal string CookieToLogString(byte[] cookie)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string LdapServersToLogString(LdapConnection ldapConnection)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal byte[] RetrieveCookie(LdapConnection ldapConnection, string rootDn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SaveCookie(LdapConnection ldapConnection, string rootDn, byte[] cookie, bool bMoreData)
	{
	}

	internal void SaveFailures(Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures)
	{
	}

	internal void RetrieveFailures(out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, ref Guid lastItemId)
	{
	}

	internal void RemoveFailures(List<Guid> itemIds)
	{
	}

	internal void RemoveAllFailures()
	{
	}

	internal bool SetNewPreferredDc()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

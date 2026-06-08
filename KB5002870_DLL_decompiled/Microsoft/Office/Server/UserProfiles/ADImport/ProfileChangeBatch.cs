using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Server.UserProfiles.ManagementAgent;

namespace Microsoft.Office.Server.UserProfiles.ADImport;

internal class ProfileChangeBatch
{
	internal object m_syncBatch;

	internal DateTime? BatchLastModified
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
	}

	internal long ImportExportId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MaxBufferSize
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MaxPayloadsPerBatch
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MaxProfileRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MaxReceiveBufferSize
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string ProfileServiceEndPoint
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string TenantDN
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
	}

	internal static Microsoft.Office.Server.UserProfiles.ManagementAgent.ProfileImportExportDirect CreateProfileImportExportClient(string profileServiceEndPoint, int timeoutSeconds, Stopwatch externalTimeSpent)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void FlushProfileImportExportClients()
	{
	}

	internal ProfileChangeBatch(string tenantDN, string profileServiceEndPoint, int maxPayloadsPerBatch, int maxBufferSize, int maxReceiveBufferSize, int timeoutSeconds, int delaySecondsBetweenRetries, int maxProfileRetryCount)
	{
	}

	internal ProfileChangeBatch(string tenantDN, string profileServiceEndPoint, Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig)
	{
	}

	internal void SetProfileServiceEndPoint(string protocolPrefix, string hostname, int port, Guid applicationId)
	{
	}

	internal void SetImportExportId(long importExportId)
	{
	}

	internal void SetEarliestLastModifiedForBatch(Microsoft.Office.Server.UserProfiles.ADImport.Provisioner item, ProfileChangeData itemData)
	{
	}

	internal bool AddProfileChangeData(Microsoft.Office.Server.UserProfiles.ADImport.Provisioner item, ProfileChangeData itemData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool AddProfileChangeData(ProfileChangeData itemData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal long SendCurrentBatch(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration profileConfig, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, out int countAdds, out int countDeletes, out int countUpdates)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void EndBatchSeries(Microsoft.Office.Server.UserProfiles.ADImport.ProfileConfiguration serverConfig, bool finalizeProfileImport, long? importExportId, out List<MinimalItemInfo> itemIdSuccesses, out Dictionary<Guid, Microsoft.Office.Server.UserProfiles.ADImport.UserProfileADImportFailedItems.Failure> itemIdFailures, Stopwatch externalTimeSpent, out int countAdds, out int countDeletes, out int countUpdates)
	{
	}
}

using System;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

internal class ProfileImportExportDirect : Microsoft.Office.Server.WebServiceDirectProxy, Microsoft.Office.Server.UserProfiles.ManagementAgent.IProfileImportExportService
{
	public ProfileImportExportDirect(Uri uri)
	{
	}

	public long InitializeProfileImportExportProcess()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void FinalizeProfileImportExportProcess(long importExportId)
	{
	}

	public string GetProfileImportClientMode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Guid[] GetPartitionIds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ImportExportProperties[] GetImportProperties()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ProfileChangeDataContainer RetrieveProfileChangeDataFull(long importExportId, string objectClass, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ProfileChangeDataContainer RetrieveProfileChangeDataDelta(long importExportId, string objectClass, string[] propertyList, string changeToken, int pageSize, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ProfileChangeDataContainer RetrieveBDCProfileChangeData(string instanceName, string entityNameSpace, string entityName, string filterName, string mossJoinAttribute, string bdcJoinAttribute, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool UpdateWithProfileChangeData(long importExportId, ProfileChangeData[] profileChangeData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}

using System;
using System.ComponentModel;
using System.Web.Services.Protocols;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

[DesignerCategory("code")]
public class ProfileImportExportService : SoapHttpClientProtocol
{
	public new string Url
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public new bool UseDefaultCredentials
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public event FinalizeProfileImportExportProcessCompletedEventHandler FinalizeProfileImportExportProcessCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event GetImportPropertiesCompletedEventHandler GetImportPropertiesCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event GetPartitionIdsCompletedEventHandler GetPartitionIdsCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event GetProfileImportClientModeCompletedEventHandler GetProfileImportClientModeCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event InitializeProfileImportExportProcessCompletedEventHandler InitializeProfileImportExportProcessCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event RetrieveBDCProfileChangeDataCompletedEventHandler RetrieveBDCProfileChangeDataCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event RetrieveProfileChangeDataDeltaCompletedEventHandler RetrieveProfileChangeDataDeltaCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event RetrieveProfileChangeDataFullCompletedEventHandler RetrieveProfileChangeDataFullCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public event UpdateWithProfileChangeDataCompletedEventHandler UpdateWithProfileChangeDataCompleted
	{
		add
		{
		}
		remove
		{
		}
	}

	public long InitializeProfileImportExportProcess()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void InitializeProfileImportExportProcessAsync()
	{
	}

	public void InitializeProfileImportExportProcessAsync(object userState)
	{
	}

	public void FinalizeProfileImportExportProcess(long importExportId)
	{
	}

	public void FinalizeProfileImportExportProcessAsync(long importExportId)
	{
	}

	public void FinalizeProfileImportExportProcessAsync(long importExportId, object userState)
	{
	}

	public string GetProfileImportClientMode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void GetProfileImportClientModeAsync()
	{
	}

	public void GetProfileImportClientModeAsync(object userState)
	{
	}

	public Guid[] GetPartitionIds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void GetPartitionIdsAsync()
	{
	}

	public void GetPartitionIdsAsync(object userState)
	{
	}

	public ImportExportProperties[] GetImportProperties()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void GetImportPropertiesAsync()
	{
	}

	public void GetImportPropertiesAsync(object userState)
	{
	}

	public ProfileChangeDataContainer RetrieveProfileChangeDataFull(long importExportId, string objectClass, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void RetrieveProfileChangeDataFullAsync(long importExportId, string objectClass, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
	}

	public void RetrieveProfileChangeDataFullAsync(long importExportId, string objectClass, string[] propertyList, long recordId, int pageSize, Guid partitionId, object userState)
	{
	}

	public ProfileChangeDataContainer RetrieveProfileChangeDataDelta(long importExportId, string objectClass, string[] propertyList, string changeToken, int pageSize, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void RetrieveProfileChangeDataDeltaAsync(long importExportId, string objectClass, string[] propertyList, string changeToken, int pageSize, Guid partitionId)
	{
	}

	public void RetrieveProfileChangeDataDeltaAsync(long importExportId, string objectClass, string[] propertyList, string changeToken, int pageSize, Guid partitionId, object userState)
	{
	}

	public ProfileChangeDataContainer RetrieveBDCProfileChangeData(string instanceName, string entityNameSpace, string entityName, string filterName, string mossJoinAttribute, string bdcJoinAttribute, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void RetrieveBDCProfileChangeDataAsync(string instanceName, string entityNameSpace, string entityName, string filterName, string mossJoinAttribute, string bdcJoinAttribute, string[] propertyList, long recordId, int pageSize, Guid partitionId)
	{
	}

	public void RetrieveBDCProfileChangeDataAsync(string instanceName, string entityNameSpace, string entityName, string filterName, string mossJoinAttribute, string bdcJoinAttribute, string[] propertyList, long recordId, int pageSize, Guid partitionId, object userState)
	{
	}

	public bool UpdateWithProfileChangeData(long importExportId, ProfileChangeData[] profileChangeData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void UpdateWithProfileChangeDataAsync(long importExportId, ProfileChangeData[] profileChangeData)
	{
	}

	public void UpdateWithProfileChangeDataAsync(long importExportId, ProfileChangeData[] profileChangeData, object userState)
	{
	}

	public new void CancelAsync(object userState)
	{
	}
}

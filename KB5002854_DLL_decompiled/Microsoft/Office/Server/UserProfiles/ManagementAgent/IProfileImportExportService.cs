using System;

namespace Microsoft.Office.Server.UserProfiles.ManagementAgent;

internal interface IProfileImportExportService
{
	long InitializeProfileImportExportProcess();

	void FinalizeProfileImportExportProcess(long importExportId);

	string GetProfileImportClientMode();

	Guid[] GetPartitionIds();

	ImportExportProperties[] GetImportProperties();

	ProfileChangeDataContainer RetrieveProfileChangeDataFull(long importExportId, string objectClass, string[] propertyList, long recordId, int pageSize, Guid partitionId);

	ProfileChangeDataContainer RetrieveProfileChangeDataDelta(long importExportId, string objectClass, string[] propertyList, string changeToken, int pageSize, Guid partitionId);

	ProfileChangeDataContainer RetrieveBDCProfileChangeData(string instanceName, string entityNameSpace, string entityName, string filterName, string mossJoinAttribute, string bdcJoinAttribute, string[] propertyList, long recordId, int pageSize, Guid partitionId);

	bool UpdateWithProfileChangeData(long importExportId, ProfileChangeData[] profileChangeData);
}

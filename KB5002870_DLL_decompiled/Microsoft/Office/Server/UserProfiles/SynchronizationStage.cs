namespace Microsoft.Office.Server.UserProfiles;

public enum SynchronizationStage
{
	ActiveDirectoryConfirmingImport = 14,
	ActiveDirectoryExport = 12,
	ActiveDirectoryFullImport = 18,
	ActiveDirectoryFullSync = 19,
	ActiveDirectoryImport = 2,
	ActiveDirectoryResourceFullSync = 20,
	ActiveDirectoryResourceSync = 7,
	ActiveDirectorySync = 5,
	BusinessDataCatalogFullImport = 25,
	BusinessDataCatalogFullSync = 26,
	BusinessDataCatalogImport = 15,
	BusinessDataCatalogSync = 16,
	LdapDirectoryConfirmingImport = 13,
	LdapDirectoryExport = 11,
	LdapDirectoryFullImport = 21,
	LdapDirectoryFullSync = 22,
	LdapDirectoryImport = 3,
	LdapDirectorySync = 6,
	MossExport = 9,
	MossFinalExport = 17,
	MossFullImport = 23,
	MossFullSync = 24,
	MossImport = 4,
	MossSync = 10,
	None = 0,
	PostProcessing = 28,
	PreProcessing = 27,
	StartExportSteps = 8,
	StartSynchronization = 1
}

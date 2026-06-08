namespace Microsoft.Office.SecureStoreService.Server.KeyManagement;

internal enum KeyManagementOperation
{
	None,
	ChangeMasterSecretKey,
	IsMasterSecretKeyPopulated,
	SetMasterSecretKey,
	SetChangeKeyPassphrase
}

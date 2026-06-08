using Microsoft.Office.SecureStoreService.Server.GlobalEnums;

namespace Microsoft.Office.SecureStoreService.Server.Common;

internal sealed class SecureStoreOperation
{
	private static readonly SecureStoreOperation _masterKeyNotFound = new SecureStoreOperation
	{
		Feature = SPFeatureId.SecureStore_KeyManagement,
		Operation = SPOperationId.SecureStore_KeyManagement_MasterKeyNotFound
	};

	private static readonly SecureStoreOperation _refreshExchangeKeyStatus = new SecureStoreOperation
	{
		Feature = SPFeatureId.SecureStore_KeyManagement,
		Operation = SPOperationId.SecureStore_KeyManagement_RefreshExchangeKeyStatus
	};

	internal SPComponentId Component => SPComponentId.SecureStore;

	internal SPFeatureId Feature { get; private set; }

	internal SPOperationId Operation { get; private set; }

	internal static SecureStoreOperation MasterKeyNotFound => _masterKeyNotFound;

	internal static SecureStoreOperation RefreshExchangeKeyStatus => _refreshExchangeKeyStatus;

	private SecureStoreOperation()
	{
	}
}

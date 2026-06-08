using System;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.SecureStoreService.Server;

internal interface IConnectionSettingsManager
{
	void CreateConnectionSettings(Guid partitionId, ConnectionSettings connectionSettings);

	void DeleteConnectionSettings(Guid partitionId, string name);

	IEnumerable<ConnectionSettings> GetAllConnectionSettings(Guid partitionId, ConnectionSettingsType type);

	ConnectionSettings GetChildConnectionSettings(Guid partitionId, string parentName);

	ConnectionSettings GetConnectionSettings(Guid partitionId, string name, bool includeCredentials, out SerializableSecureStoreCredentialCollection targetCredentials, out SerializableSecureStoreCredentialCollection proxyCredentials);

	void UpdateConnectionSettings(Guid partitionId, ConnectionSettings connectionSettings);
}

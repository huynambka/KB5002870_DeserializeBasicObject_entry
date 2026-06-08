using System.Collections.Generic;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public interface IConnectionSettingsProvider
{
	void CreateConnectionSettings(ConnectionSettings connectionSettings);

	IEnumerable<ConnectionSettings> GetAllConnectionSettings(ConnectionSettingsType type);

	ConnectionSettings GetChildConnectionSettings(string parentName);

	ConnectionSettings GetConnectionSettings(string name, bool includeCredentials);

	void UpdateConnectionSettings(ConnectionSettings connectionSettings);

	void DeleteConnectionSettings(string name);
}

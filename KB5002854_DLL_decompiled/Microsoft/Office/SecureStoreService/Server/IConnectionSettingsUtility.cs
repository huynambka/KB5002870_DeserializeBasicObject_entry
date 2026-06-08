using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IConnectionSettingsUtility
{
	void CreateConnectionSettings(ConnectionSettings connectionSettings);

	void DeleteConnectionSettings(string name);

	IEnumerable<ConnectionSettings> GetAllConnectionSettings(ConnectionSettingsType type);

	ConnectionSettings GetChildConnectionSettings(string parentName);

	ConnectionSettings GetConnectionSettings(string name, bool includeCredentials);

	void UpdateConnectionSettings(ConnectionSettings connectionSettings);
}

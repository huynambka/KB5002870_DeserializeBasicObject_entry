using System;
using System.Collections.Generic;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal interface ICopyManager : IDisposable
{
	void GetDatabaseCopyStatus(out Dictionary<string, DatabaseStatus> primaryCopyStatuses, out Dictionary<string, DatabaseStatus> secondaryCopyStatuses);

	void GetDatabaseCopyStatus(out Dictionary<string, List<DatabaseStatus>> primaryCopyStatuses, out Dictionary<string, List<DatabaseStatus>> secondaryCopyStatuses);

	void GetLoginsForServer(out Dictionary<string, DatabaseLogin> primaryLoginStatuses, out Dictionary<string, DatabaseLogin> secondaryLoginStatuses);

	void StartCopy(string databaseName);

	void ResetCopy(string databaseName, bool stopOnPrimary, bool stopOnSecondary);

	void StopCopy(string databaseName, string secondaryServerName);

	void SyncLogins(IDatabaseConfiguration databaseConfiguration, IEnumerable<LoginConfiguration> logins, IDictionary<string, SecurityIdentifier> sidsForLogins);

	void SyncLoginsEnabled(IEnumerable<DatabaseLoginRelationship> databaseLogins);
}

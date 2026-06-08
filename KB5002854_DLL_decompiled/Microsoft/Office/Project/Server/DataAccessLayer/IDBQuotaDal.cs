using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal interface IDBQuotaDal
{
	IDBQuotaSettings GetDatabaseQuotaSettings();

	void UpdateQuotaSettings(IDBQuotaSettings settings);

	int CurrentDatabaseSizeMB();

	void ClearProjectDatabaseSizeLimit();

	void SetProjectDatabaseSizeLimit(int megaByteLimit);

	DataSet GetDatabaseUsageByTable();

	DataSet GetRowCountsBySiteId();

	void SetQuotaUsage(Dictionary<Guid, double> totalUsageBySiteId);
}

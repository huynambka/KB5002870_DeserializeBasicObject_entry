using System;
using System.Data;

namespace Microsoft.AnalysisServices.BackEnd;

internal interface IDataRefreshUtilityImpl
{
	void RefreshGroup(DataRefreshGroup group);

	void RefreshGroup(DataRefreshGroup group, bool refreshAll);

	void RefreshGroup(DataRefreshDatabaseGroup group);

	void RefreshGroup(DataRefreshPartitionsGroup group);

	void ClearDatabase();

	void PushDataFromReader(DataModelingTable table, IDbCommand command, Action<int> progressAction);
}

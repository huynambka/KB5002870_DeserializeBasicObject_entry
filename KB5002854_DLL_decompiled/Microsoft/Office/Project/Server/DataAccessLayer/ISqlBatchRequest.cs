using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal interface ISqlBatchRequest
{
	bool IsBatchPending { get; }

	void RequestExecuteNonQuery(SqlCommand command, Action callback = null);

	T RequestExecuteNonQuery<T>(SqlCommand command, Action<T> callback = null) where T : BatchResultForNonQuery, new();

	T RequestExecuteDataSet<T>(SqlCommand command, IReadOnlyList<string> tableNames = null, IReadOnlyList<IEnumerable<string>> primaryKeys = null, Action<T> callback = null, DataSet dataSetToFill = null) where T : BatchResultForQuery<DataSet>, new();

	T RequestExecuteTypedDataSet<T, DS>(SqlCommand command, IReadOnlyList<string> tableNames = null, Action<T> callback = null) where T : BatchResultForQuery<DS>, new() where DS : DataSet, new();

	void AddSecondaryCallback(Action callback);

	void ProcessRequests(bool instrumentBatchRequest = false);
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class DatabaseTable : ITable
{
	private enum TableOperationType
	{
		AddData,
		DeleteData,
		UpdateData,
		CreateIndex,
		GetData,
		CountRows
	}

	private readonly string m_tableName;

	public abstract IDatabase Database { get; }

	public string Name => m_tableName;

	internal DatabaseTable(string tableName)
	{
		m_tableName = tableName;
	}

	public void AddData(DataTable data)
	{
		ExecuteTableOperation(delegate
		{
			AddDataInternal(data);
		}, TableOperationType.AddData);
	}

	public void DeleteData(IDictionary<string, object> filters)
	{
		ExecuteTableOperation(delegate
		{
			DeleteDataInternal(filters);
		}, TableOperationType.DeleteData);
	}

	public void UpdateData(IDictionary<string, object> columns, IDictionary<string, object> filters = null)
	{
		ExecuteTableOperation(delegate
		{
			UpdateDataInternal(filters, columns);
		}, TableOperationType.UpdateData);
	}

	public void CreateIndex(string name, string column, bool clustered = false)
	{
		ExecuteTableOperation(delegate
		{
			CreateIndexInternal(name, column, clustered);
		}, TableOperationType.CreateIndex);
		ULS.SendTraceTag(7868736u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Table.CreateIndex: TableName='{0}'; IndexName='{1}'; Column='{2}'; Clustered='{3}'.", Name, name, column, clustered);
	}

	public DataTable GetData(IDictionary<string, object> filters = null, IList<string> columns = null, CultureInfo culture = null)
	{
		DataTable data = new DataTable
		{
			Locale = (culture ?? CultureInfo.InvariantCulture)
		};
		ExecuteTableOperation(delegate
		{
			data = GetDataInternal(filters, columns, culture);
		}, TableOperationType.GetData);
		ULS.SendTraceTag(7868737u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Table.GetData: TableName='{0}'; Count='{1}'.", Name, data.Rows.Count);
		return data;
	}

	public int CountRows(IDictionary<string, object> filters = null)
	{
		int count = -1;
		ExecuteTableOperation(delegate
		{
			count = CountRowsInternal(filters);
		}, TableOperationType.CountRows);
		ULS.SendTraceTag(7868738u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Table.CountRows: TableName='{0}'; Count='{1}'.", Name, count);
		return count;
	}

	protected abstract void AddDataInternal(DataTable data);

	protected abstract void DeleteDataInternal(IDictionary<string, object> filter);

	protected abstract void UpdateDataInternal(IDictionary<string, object> filters, IDictionary<string, object> columns);

	protected abstract void CreateIndexInternal(string name, string column, bool clustered);

	protected abstract DataTable GetDataInternal(IDictionary<string, object> filters, IList<string> columns, CultureInfo culture);

	protected abstract int CountRowsInternal(IDictionary<string, object> filters);

	private void ExecuteTableOperation(Action operation, TableOperationType operationType)
	{
		ULS.SendTraceTag(7868739u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Table.{0}: DatabaseName='{1}'; TableName='{2}'. Start", operationType, Database.Name, Name);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.Database, "Table." + operationType))
		{
			monitoredScopeToLogResponseData.AppendNote("TableName", Name);
			monitoredScopeToLogResponseData.UsageData.DatabaseName = Database.Name;
			try
			{
				operation();
			}
			catch (Exception ex)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				ULS.SendTraceTag(7868740u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Table.{0}: DatabaseName='{1}'; TableName='{2}'. Failed with exception: {3}", operationType, Database.Name, Name, ex);
				throw;
			}
		}
		ULS.SendTraceTag(7868741u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Table.{0}: DatabaseName='{1}'; TableName='{2}'. End", operationType, Database.Name, Name);
	}
}

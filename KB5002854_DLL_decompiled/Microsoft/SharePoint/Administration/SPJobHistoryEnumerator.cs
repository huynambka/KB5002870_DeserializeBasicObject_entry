using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPJobHistoryEnumerator : IEnumerator<SPJobHistory>, IDisposable, IEnumerator
{
	private enum JobHistoryFields
	{
		Id,
		JobId,
		JobTitle,
		WebApplicationId,
		WebApplicationName,
		ServiceId,
		ServerId,
		ServerName,
		Status,
		StartTime,
		EndTime,
		DatabaseName,
		ErrorMessage
	}

	internal enum HistoryScope
	{
		Job,
		Server,
		WebApplication,
		Service,
		Farm
	}

	private Queue<SPJobHistory> m_queue = new Queue<SPJobHistory>();

	private SPFarm m_farm;

	private Guid m_scopeId;

	private HistoryScope m_scope;

	private SPRunningJobStatus? m_jobStatus = null;

	private long m_startMaxId;

	private long m_startMinId;

	private uint m_rowsPerFetch;

	private string m_databasename;

	SPJobHistory IEnumerator<SPJobHistory>.Current => m_queue.Peek();

	object IEnumerator.Current => m_queue.Peek();

	internal SPJobHistoryEnumerator(SPFarm farm, HistoryScope scope, Guid scopeId)
		: this(farm, scope, scopeId, 100u)
	{
	}

	internal SPJobHistoryEnumerator(SPFarm farm, HistoryScope scope, Guid scopeId, string dbName)
		: this(farm, scope, scopeId)
	{
		m_databasename = dbName;
	}

	internal SPJobHistoryEnumerator(SPFarm farm, HistoryScope scope, Guid scopeId, uint rowsPerFetch)
		: this(farm, scope, scopeId, -1L, -1L, rowsPerFetch)
	{
	}

	internal SPJobHistoryEnumerator(SPFarm farm, SPRunningJobStatus jobStatus, long startMinId, long startMaxId, uint rowsPerFetch)
		: this(farm, HistoryScope.Farm, farm.Id, startMinId, startMaxId, rowsPerFetch)
	{
		m_jobStatus = jobStatus;
	}

	internal SPJobHistoryEnumerator(SPFarm farm, HistoryScope scope, Guid scopeId, long startMinId, long startMaxId, uint rowsPerFetch)
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		if (rowsPerFetch == 0)
		{
			throw new ArgumentOutOfRangeException("rowsPerFetch");
		}
		m_farm = farm;
		m_scope = scope;
		m_scopeId = scopeId;
		m_startMaxId = startMaxId;
		m_startMinId = startMinId;
		m_rowsPerFetch = rowsPerFetch;
	}

	bool IEnumerator.MoveNext()
	{
		if (m_queue.Count > 1)
		{
			m_queue.Dequeue();
			return true;
		}
		long num = m_startMaxId;
		if (m_queue.Count == 1)
		{
			num = m_queue.Dequeue().HistoryId - 1;
			if (num <= 0)
			{
				return false;
			}
		}
		FillQueue(num);
		return m_queue.Count > 0;
	}

	void IEnumerator.Reset()
	{
		m_queue.Clear();
	}

	void IDisposable.Dispose()
	{
	}

	internal static HistoryScope GetHistoryScope(SPPersistedObject parent)
	{
		if (parent is SPFarm)
		{
			return HistoryScope.Farm;
		}
		if (parent is SPService)
		{
			return HistoryScope.Service;
		}
		if (parent is SPServer)
		{
			return HistoryScope.Server;
		}
		if (parent is SPWebApplication)
		{
			return HistoryScope.WebApplication;
		}
		if (parent is SPJobDefinition)
		{
			return HistoryScope.Job;
		}
		throw new InvalidOperationException();
	}

	private void FillQueue(long maximumId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_GetTimerJobHistoryEx((m_scope == HistoryScope.Service) ? new Guid?(m_scopeId) : ((Guid?)null), (m_scope == HistoryScope.WebApplication) ? new Guid?(m_scopeId) : ((Guid?)null), (m_scope == HistoryScope.Server) ? new Guid?(m_scopeId) : ((Guid?)null), (m_scope == HistoryScope.Job) ? new Guid?(m_scopeId) : ((Guid?)null), (int?)m_jobStatus, MinimumId: (maximumId < 0) ? m_startMinId : (-1), MaximumId: maximumId, MaximumRows: (int)m_rowsPerFetch, DatabaseName: (m_scope == HistoryScope.Job) ? m_databasename : null);
		using SqlDataReader sqlDataReader = m_farm.ConfigurationDatabase.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			Guid webApplicationId = (sqlDataReader.IsDBNull(3) ? Guid.Empty : sqlDataReader.GetGuid(3));
			m_queue.Enqueue(new SPJobHistory(sqlDataReader.GetInt64(0), sqlDataReader.GetGuid(1), sqlDataReader.GetString(2), webApplicationId, sqlDataReader.GetString(4), sqlDataReader.GetGuid(5), sqlDataReader.GetGuid(6), sqlDataReader.GetString(7), (SPRunningJobStatus)sqlDataReader.GetInt32(8), sqlDataReader.GetDateTime(9), sqlDataReader.GetDateTime(10), sqlDataReader.GetString(11), sqlDataReader.GetString(12)));
		}
	}
}

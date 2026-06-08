using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal class IdNameMapping
{
	private SearchServiceApplication ssa;

	private ReaderWriterLock lockName;

	private Dictionary<string, int> name2Id;

	private Dictionary<int, string> id2Name;

	private string tableName;

	internal IdNameMapping(SearchServiceApplication ssa, string TableName)
	{
		this.ssa = ssa;
		tableName = TableName;
		name2Id = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		id2Name = new Dictionary<int, string>();
		lockName = new ReaderWriterLock();
	}

	internal int GetId(string name)
	{
		int idLocked = GetIdLocked(name);
		if (idLocked >= 0)
		{
			return idLocked;
		}
		Refresh();
		return GetIdLocked(name);
	}

	internal string GetName(int id)
	{
		string nameLocked = GetNameLocked(id);
		if (!string.IsNullOrEmpty(nameLocked))
		{
			return nameLocked;
		}
		Refresh();
		return GetNameLocked(id);
	}

	internal int Add(string name, int id = -1)
	{
		lockName.AcquireWriterLock(-1);
		try
		{
			int idLocked = GetIdLocked(name);
			if (idLocked >= 0)
			{
				if (id != -1 && idLocked != id)
				{
					ULS.SendTraceTag(1337434u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "IdNameMapping: Name mapping already exists in table {0} with id {1}. The requested id is {2}.", tableName, idLocked, id);
					throw new InvalidOperationException();
				}
				return idLocked;
			}
			DataVerification.ThrowIfNull(ssa, "ssa");
			SqlSession searchSettingsStoreSqlSession = ssa.SearchSettingsStoreSqlSession;
			DataVerification.ThrowIfNull(searchSettingsStoreSqlSession, "session");
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddIdNameMapping_" + tableName);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@name", SqlDbType.NVarChar).Value = name;
			sqlCommand.Parameters.Add("@id", SqlDbType.Int).Value = id;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			bool flag = false;
			try
			{
				searchSettingsStoreSqlSession.ExecuteNonQuery(sqlCommand);
			}
			catch (SqlException ex)
			{
				if (ex.Number != 2601)
				{
					throw;
				}
				flag = true;
			}
			if (flag)
			{
				Refresh();
				return GetIdLocked(name);
			}
			id = (int)sqlCommand.Parameters["@ReturnValue"].Value;
			id2Name.Add(id, name);
			name2Id.Add(name, id);
			return id;
		}
		finally
		{
			lockName.ReleaseWriterLock();
		}
	}

	private void Refresh()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		DataVerification.ThrowIfNull(ssa, "ssa");
		SqlSession searchSettingsStoreSqlSession = ssa.SearchSettingsStoreSqlSession;
		DataVerification.ThrowIfNull(searchSettingsStoreSqlSession, "session");
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetIdNameMapping_" + tableName))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = searchSettingsStoreSqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				int num = (int)sqlDataReader["id"];
				string text = (string)sqlDataReader["name"];
				dictionary.Add(num, text);
				dictionary2.Add(text, num);
			}
		}
		lockName.AcquireReaderLock(-1);
		try
		{
			id2Name = dictionary;
			name2Id = dictionary2;
		}
		finally
		{
			lockName.ReleaseReaderLock();
		}
	}

	private int GetIdLocked(string name)
	{
		lockName.AcquireReaderLock(-1);
		try
		{
			if (name2Id.ContainsKey(name))
			{
				return name2Id[name];
			}
		}
		finally
		{
			lockName.ReleaseReaderLock();
		}
		return -1;
	}

	private string GetNameLocked(int id)
	{
		lockName.AcquireReaderLock(-1);
		try
		{
			if (id2Name.ContainsKey(id))
			{
				return id2Name[id];
			}
		}
		finally
		{
			lockName.ReleaseReaderLock();
		}
		return string.Empty;
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal abstract class BaseDao<T>
{
	protected ISearchServiceApplicationAccessor SsaAccessor;

	protected IDbSession SqlSession => SsaAccessor.SearchAdminDatabaseSqlSession;

	protected BaseDao(ISearchServiceApplicationAccessor ssa)
	{
		SsaAccessor = ssa;
	}

	public abstract T Load(Guid guid);

	public abstract List<T> LoadAllForParent(Guid parentGuid);

	public abstract void Store(T t);

	protected abstract T Load(IDataRecord record);

	public virtual void LoadReferences(T t)
	{
	}

	protected T LoadFirst(string sqlCommand, Dictionary<string, object> parameters = null)
	{
		List<T> list = LoadAll(sqlCommand, parameters);
		if (list.Count <= 0)
		{
			return default(T);
		}
		return list[0];
	}

	protected List<T> LoadAll(string sqlCommand, Dictionary<string, object> parameters = null)
	{
		using SqlCommand sqlCommand2 = new SqlCommand(sqlCommand);
		if (parameters != null)
		{
			foreach (KeyValuePair<string, object> parameter in parameters)
			{
				sqlCommand2.Parameters.AddWithValue(parameter.Key, parameter.Value);
			}
		}
		return LoadAll(SqlSession.ExecuteReader(sqlCommand2));
	}

	private List<T> LoadAll(IDataReader reader)
	{
		List<T> list = new List<T>();
		try
		{
			while (reader.Read())
			{
				list.Add(Load(reader));
			}
		}
		finally
		{
			reader.Close();
		}
		foreach (T item in list)
		{
			LoadReferences(item);
		}
		return list;
	}
}

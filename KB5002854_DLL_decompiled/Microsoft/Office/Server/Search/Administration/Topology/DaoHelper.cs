using System;
using System.Data.SqlClient;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal abstract class DaoHelper<T>
{
	protected abstract void IterateFields(T t, Action<string, object> func);

	protected abstract void IterateFields(Action<string> func);

	public string AppendWithSep(string sep, Func<string, string> append)
	{
		string retVal = "";
		IterateFields(delegate(string s)
		{
			if (retVal.Length > 0)
			{
				retVal += sep;
			}
			retVal += append(s);
		});
		return retVal;
	}

	internal string Fields()
	{
		return AppendWithSep(",", (string s) => s);
	}

	internal string Refs()
	{
		return AppendWithSep(",", (string s) => "@" + s);
	}

	internal string SetFields()
	{
		return AppendWithSep(",", (string s) => s + "=@" + s);
	}

	internal string SelectFields()
	{
		return AppendWithSep(" AND ", (string s) => s + "=@old" + s);
	}

	internal void AddFieldParameters(string prefix, SqlCommand command, T data)
	{
		IterateFields(data, delegate(string key, object val)
		{
			command.Parameters.AddWithValue("@" + prefix + key, val);
		});
	}

	internal void Store(IDbSession sqlSession, string tableName, T data)
	{
		string cmdText = "INSERT INTO " + tableName + "(" + Fields() + ") VALUES (" + Refs() + ")";
		using SqlCommand command = new SqlCommand(cmdText);
		AddFieldParameters("", command, data);
		try
		{
			sqlSession.ExecuteNonQuery(command);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4468824u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Database exception: " + ex);
			throw new InvalidOperationException("Caught database exception: " + ex.Message, ex);
		}
	}

	internal void UpdateData(IDbSession sqlSession, string tableName, T newData, T oldData)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		string cmdText = "UPDATE " + tableName + " SET " + SetFields() + " WHERE " + SelectFields();
		using SqlCommand command = new SqlCommand(cmdText);
		AddFieldParameters("", command, newData);
		AddFieldParameters("old", command, oldData);
		if (sqlSession.ExecuteNonQuery(command) == 0)
		{
			throw new OutdatedUpdateException(string.Concat("Found no content: ", oldData, " to update."));
		}
	}
}

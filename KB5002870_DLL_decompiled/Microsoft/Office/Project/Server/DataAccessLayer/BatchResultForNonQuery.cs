using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Microsoft.Office.Project.Server.Exceptions;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

public class BatchResultForNonQuery
{
	private IReadOnlyDictionary<string, SqlParameter> _outParameters;

	public void SetData(SqlParameterCollection parameters)
	{
		_outParameters = (from p in parameters.OfType<SqlParameter>()
			where p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput
			select p).ToDictionary((SqlParameter p) => p.ParameterName);
	}

	public T GetOutParameterValue<T>(string name)
	{
		if (_outParameters == null)
		{
			throw new SqlBatchStillPendingException();
		}
		object value = _outParameters[name].Value;
		if (!DBNull.Value.Equals(value))
		{
			return (T)value;
		}
		return default(T);
	}
}

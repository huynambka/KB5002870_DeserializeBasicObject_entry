using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class SProcCommand
{
	[Serializable]
	internal class Parameter
	{
		private SqlParameter _sqlParameter;

		internal string Name { get; set; }

		internal object Value { get; set; }

		internal DbType DbType { get; private set; }

		internal SqlParameter SqlParameter
		{
			get
			{
				if (_sqlParameter != null)
				{
					return _sqlParameter;
				}
				SqlParameter sqlParameter = new SqlParameter(Name, (Value == null) ? DBNull.Value : Value);
				sqlParameter.DbType = DbType;
				switch (DbType)
				{
				case DbType.Decimal:
					sqlParameter.Precision = Math.Max(sqlParameter.Precision, (byte)25);
					sqlParameter.Scale = Math.Max(sqlParameter.Scale, (byte)6);
					break;
				case DbType.AnsiString:
				case DbType.Binary:
				case DbType.String:
				case DbType.AnsiStringFixedLength:
				case DbType.StringFixedLength:
					sqlParameter.Size = -1;
					break;
				}
				return sqlParameter;
			}
		}

		internal Parameter(string name, object paramValue, DbType dbType)
		{
			Name = name;
			Value = paramValue;
			DbType = dbType;
		}

		internal Parameter(SqlParameter sqlParameter)
		{
			_sqlParameter = sqlParameter;
		}
	}

	private string _spName;

	private List<Parameter> _parameters;

	internal string SPName => _spName;

	internal List<Parameter> Parameters => _parameters;

	internal SProcCommand(string spName, List<Parameter> parameters)
	{
		_spName = spName;
		_parameters = parameters;
	}
}

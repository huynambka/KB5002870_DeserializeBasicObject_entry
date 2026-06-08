using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPSQLQueryIODataProvider : SPSQLDiagnosticDataProvider
{
	private List<Dictionary<string, object>> m_ResultSet = new List<Dictionary<string, object>>();

	public override string Name => "SQL queries IO information";

	public override string Description => "Show the queries with top IO operations";

	public override string DiagnosticData
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (Dictionary<string, object> item in m_ResultSet)
			{
				foreach (KeyValuePair<string, object> item2 in item)
				{
					stringBuilder.Append(item2.Key);
					stringBuilder.Append(":");
					stringBuilder.Append(item2.Value.ToString());
				}
				stringBuilder.Append(Environment.NewLine);
			}
			return stringBuilder.ToString();
		}
	}

	public SPSQLQueryIODataProvider(SPDatabase database)
		: base(database)
	{
	}

	public List<Dictionary<string, object>> Collect(uint top, uint io, DateTime execuateTime)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.SetStoredProcedure(DMVSTOREPROCEDURES.GetStoreProcedureName(DMVSTOREPROCEDURES.DMVQUERYENUM.GETTOPIOQUERY));
			SqlParameter sqlParameter = sPSqlCommand.Parameters.Add("@Number", SqlDbType.Int);
			sqlParameter.Value = top;
			SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add("@Operation", SqlDbType.Int);
			sqlParameter2.Value = io;
			SqlParameter sqlParameter3 = sPSqlCommand.Parameters.Add("ExecuteTime", SqlDbType.DateTime);
			sqlParameter3.Value = execuateTime;
			try
			{
				using SqlDataReader sqlDataReader = m_Database.SqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					for (int i = 0; i < sqlDataReader.FieldCount; i++)
					{
						dictionary[sqlDataReader.GetName(i)] = sqlDataReader.GetValue(i);
					}
					list.Add(dictionary);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(892744309u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Faile to query the dmv for query's IO data. {0}", ex.Message);
			}
		}
		m_ResultSet = list;
		return m_ResultSet;
	}
}

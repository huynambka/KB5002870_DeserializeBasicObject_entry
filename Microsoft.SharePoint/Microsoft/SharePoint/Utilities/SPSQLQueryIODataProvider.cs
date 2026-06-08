using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FE9 RID: 8169
	internal sealed class SPSQLQueryIODataProvider : SPSQLDiagnosticDataProvider
	{
		// Token: 0x06014263 RID: 82531 RVA: 0x007CD967 File Offset: 0x007CBB67
		public SPSQLQueryIODataProvider(SPDatabase database)
			: base(database)
		{
		}

		// Token: 0x170060D9 RID: 24793
		// (get) Token: 0x06014264 RID: 82532 RVA: 0x007CD97B File Offset: 0x007CBB7B
		public override string Name
		{
			get
			{
				return "SQL queries IO information";
			}
		}

		// Token: 0x170060DA RID: 24794
		// (get) Token: 0x06014265 RID: 82533 RVA: 0x007CD982 File Offset: 0x007CBB82
		public override string Description
		{
			get
			{
				return "Show the queries with top IO operations";
			}
		}

		// Token: 0x170060DB RID: 24795
		// (get) Token: 0x06014266 RID: 82534 RVA: 0x007CD98C File Offset: 0x007CBB8C
		public override string DiagnosticData
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Dictionary<string, object> dictionary in this.m_ResultSet)
				{
					foreach (KeyValuePair<string, object> keyValuePair in dictionary)
					{
						stringBuilder.Append(keyValuePair.Key);
						stringBuilder.Append(":");
						stringBuilder.Append(keyValuePair.Value.ToString());
					}
					stringBuilder.Append(Environment.NewLine);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06014267 RID: 82535 RVA: 0x007CDA54 File Offset: 0x007CBC54
		public List<Dictionary<string, object>> Collect(uint top, uint io, DateTime execuateTime)
		{
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure(DMVSTOREPROCEDURES.GetStoreProcedureName(DMVSTOREPROCEDURES.DMVQUERYENUM.GETTOPIOQUERY));
				SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@Number", SqlDbType.Int);
				sqlParameter.Value = top;
				SqlParameter sqlParameter2 = spsqlCommand.Parameters.Add("@Operation", SqlDbType.Int);
				sqlParameter2.Value = io;
				SqlParameter sqlParameter3 = spsqlCommand.Parameters.Add("ExecuteTime", SqlDbType.DateTime);
				sqlParameter3.Value = execuateTime;
				try
				{
					using (SqlDataReader sqlDataReader = this.m_Database.SqlSession.ExecuteReader(spsqlCommand))
					{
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
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(892744309U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "Faile to query the dmv for query's IO data. {0}", new object[] { ex.Message });
				}
			}
			this.m_ResultSet = list;
			return this.m_ResultSet;
		}

		// Token: 0x0400D346 RID: 54086
		private List<Dictionary<string, object>> m_ResultSet = new List<Dictionary<string, object>>();
	}
}

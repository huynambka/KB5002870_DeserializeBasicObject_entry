using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001993 RID: 6547
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPUsageDBScopeStore : SPDiagnosticDataStore
	{
		// Token: 0x17005238 RID: 21048
		// (get) Token: 0x060108CD RID: 67789 RVA: 0x00659648 File Offset: 0x00657848
		public SPDiagnosticsMetricsProvider Provider
		{
			get
			{
				if (this.m_Provider == null && SPFarm.Local != null)
				{
					SPTimerService timerService = SPFarm.Local.TimerService;
					this.m_Provider = timerService.GetChild<SPDiagnosticsMetricsProvider>("job-diagnostics-performance-metric-provider");
				}
				return this.m_Provider;
			}
		}

		// Token: 0x17005239 RID: 21049
		// (get) Token: 0x060108CE RID: 67790 RVA: 0x00659692 File Offset: 0x00657892
		public override bool IsReady
		{
			get
			{
				return SPUsageApplication.DefaultApplication != null && SPUsageApplication.DefaultApplication.Status == SPObjectStatus.Online && SPUsageApplication.DefaultApplication.UsageDatabase != null;
			}
		}

		// Token: 0x060108D0 RID: 67792 RVA: 0x006597AC File Offset: 0x006579AC
		public override void Add(IList<SPMonitoredScopeData> scopes)
		{
			if (this.Provider == null)
			{
				return;
			}
			SecurityContext.RunAsProcess(delegate
			{
				using (SPBulkUsageDBProcessor spbulkUsageDBProcessor = new SPBulkUsageDBProcessor(this.Provider.TableName, this.Provider.SqlSession))
				{
					using (SPBulkUsageDBProcessor spbulkUsageDBProcessor2 = new SPBulkUsageDBProcessor(this.Provider.MonitoredScopeDiagnosticsDataTableName, this.Provider.SqlSession))
					{
						foreach (SPMonitoredScopeData spmonitoredScopeData in scopes)
						{
							this.WriteScope(spmonitoredScopeData, spbulkUsageDBProcessor, spbulkUsageDBProcessor2);
						}
						spbulkUsageDBProcessor.SubmitCacheDataToDatabase();
						spbulkUsageDBProcessor2.SubmitCacheDataToDatabase();
					}
				}
			});
		}

		// Token: 0x060108D1 RID: 67793 RVA: 0x006597F0 File Offset: 0x006579F0
		private void WriteScope(SPMonitoredScopeData scopeData, SPBulkUsageDBProcessor scopeProcessor, SPBulkUsageDBProcessor dataProcessor)
		{
			DateTime dateTime = ((scopeData.EndTimeUtc < SPBulkUsageDBProcessor.StartTimeInUtc) ? DateTime.UtcNow : scopeData.EndTimeUtc);
			scopeProcessor.WriteToCache(dateTime, this.Provider.Columns, (SPMonitoredScope.LocalMachine.Length < 128) ? SPMonitoredScope.LocalMachine : SPMonitoredScope.LocalMachine.Substring(0, 128), new object[]
			{
				scopeData.CorrelationId,
				(scopeData.Name.Length < 256) ? scopeData.Name : scopeData.Name.Substring(0, 256),
				scopeData.Id,
				scopeData.ParentId,
				scopeData.StartTimeUtc,
				scopeData.EndTimeUtc,
				(long)scopeData.AvailableDataCategory
			});
			if (scopeData.DiagnosticsData != null)
			{
				foreach (SPDiagnosticsData spdiagnosticsData in scopeData.DiagnosticsData)
				{
					if (spdiagnosticsData.CorrelationId == Guid.Empty)
					{
						spdiagnosticsData.CorrelationId = scopeData.CorrelationId;
					}
					if (spdiagnosticsData.ScopeId == 0L)
					{
						spdiagnosticsData.ScopeId = scopeData.Id;
					}
					this.WriteDiagnosticsData(spdiagnosticsData, dataProcessor);
				}
			}
			if (scopeData.Children != null)
			{
				foreach (SPMonitoredScopeData spmonitoredScopeData in scopeData.Children)
				{
					if (spmonitoredScopeData.CorrelationId == Guid.Empty)
					{
						spmonitoredScopeData.CorrelationId = scopeData.CorrelationId;
					}
					this.WriteScope(spmonitoredScopeData, scopeProcessor, dataProcessor);
				}
			}
		}

		// Token: 0x060108D2 RID: 67794 RVA: 0x00659A70 File Offset: 0x00657C70
		public override void Add(IList<SPDiagnosticsData> dataList)
		{
			if (this.Provider == null)
			{
				return;
			}
			SecurityContext.RunAsProcess(delegate
			{
				using (SPBulkUsageDBProcessor spbulkUsageDBProcessor = new SPBulkUsageDBProcessor(this.Provider.MonitoredScopeDiagnosticsDataTableName, this.Provider.SqlSession))
				{
					foreach (SPDiagnosticsData spdiagnosticsData in dataList)
					{
						this.WriteDiagnosticsData(spdiagnosticsData, spbulkUsageDBProcessor);
					}
					spbulkUsageDBProcessor.SubmitCacheDataToDatabase();
				}
			});
		}

		// Token: 0x060108D3 RID: 67795 RVA: 0x00659BB4 File Offset: 0x00657DB4
		public override IList<SPMonitoredScopeData> Get(Guid correlationId)
		{
			Dictionary<long, SPMonitoredScopeData> scopeDict = new Dictionary<long, SPMonitoredScopeData>();
			SecurityContext.RunAsProcess(delegate
			{
				using (SqlDataReader sqlDataReader = this.ReadScopesForCorrelationId(correlationId))
				{
					while (sqlDataReader.Read())
					{
						SPMonitoredScopeData spmonitoredScopeData = new SPMonitoredScopeData();
						spmonitoredScopeData.CorrelationId = sqlDataReader.GetGuid(0);
						spmonitoredScopeData.Name = sqlDataReader.GetString(1);
						spmonitoredScopeData.Id = sqlDataReader.GetInt64(2);
						spmonitoredScopeData.ParentId = sqlDataReader.GetInt64(3);
						spmonitoredScopeData.StartTimeUtc = new DateTime(sqlDataReader.GetDateTime(4).Ticks, DateTimeKind.Utc);
						spmonitoredScopeData.EndTimeUtc = new DateTime(sqlDataReader.GetDateTime(5).Ticks, DateTimeKind.Utc);
						spmonitoredScopeData.PutTimeUtc = new DateTime(sqlDataReader.GetDateTime(6).Ticks, DateTimeKind.Utc);
						spmonitoredScopeData.Machine = sqlDataReader.GetString(7);
						scopeDict.Add(spmonitoredScopeData.Id, spmonitoredScopeData);
					}
				}
			});
			return SPUsageDBScopeStore.ConvertFlatScopesToHierachy(scopeDict);
		}

		// Token: 0x060108D4 RID: 67796 RVA: 0x00659D20 File Offset: 0x00657F20
		public override IList<SPMonitoredScopeData> Get(string user, DateTime startTimeUtc)
		{
			List<SPMonitoredScopeData> scopes = new List<SPMonitoredScopeData>();
			SecurityContext.RunAsProcess(delegate
			{
				Dictionary<Guid, SPUsageDBScopeStore.MatchFlag> dictionary = new Dictionary<Guid, SPUsageDBScopeStore.MatchFlag>();
				using (SqlDataReader sqlDataReader = this.ReaderUserAndAddress(startTimeUtc))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						string @string = sqlDataReader.GetString(1);
						string string2 = sqlDataReader.GetString(2);
						SPUsageDBScopeStore.MatchFlag matchFlag;
						if (!dictionary.TryGetValue(guid, out matchFlag))
						{
							matchFlag = (SPUsageDBScopeStore.MatchFlag)0;
							dictionary.Add(guid, matchFlag);
						}
						if (@string == "CurrentUser" && !string.IsNullOrEmpty(string2) && string2.Equals(user, StringComparison.OrdinalIgnoreCase))
						{
							Dictionary<Guid, SPUsageDBScopeStore.MatchFlag> dictionary2;
							Guid guid2;
							(dictionary2 = dictionary)[guid2 = guid] = dictionary2[guid2] | SPUsageDBScopeStore.MatchFlag.UserNameMatch;
						}
					}
				}
				foreach (KeyValuePair<Guid, SPUsageDBScopeStore.MatchFlag> keyValuePair in dictionary)
				{
					if ((keyValuePair.Value & SPUsageDBScopeStore.MatchFlag.UserNameMatch) != (SPUsageDBScopeStore.MatchFlag)0)
					{
						scopes.AddRange(this.Get(keyValuePair.Key));
					}
				}
			});
			return scopes;
		}

		// Token: 0x060108D5 RID: 67797 RVA: 0x00659F74 File Offset: 0x00658174
		public override SPMonitoredScopeData Get(Guid correlationId, long scopeId)
		{
			SPUsageDBScopeStore.<>c__DisplayClassd CS$<>8__locals1 = new SPUsageDBScopeStore.<>c__DisplayClassd();
			CS$<>8__locals1.correlationId = correlationId;
			CS$<>8__locals1.scopeId = scopeId;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.scope = null;
			using (SqlCommand command = new SqlCommand("dbo.proc_GetMonitoredScope"))
			{
				command.CommandType = CommandType.StoredProcedure;
				command.Parameters.Add(new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)).Value = CS$<>8__locals1.correlationId;
				command.Parameters.Add(new SqlParameter("@ScopeId", SqlDbType.BigInt)).Value = CS$<>8__locals1.scopeId;
				SecurityContext.RunAsProcess(delegate
				{
					using (CS$<>8__locals1.reader = CS$<>8__locals1.<>4__this.Provider.SqlSession.ExecuteReader(command))
					{
						if (CS$<>8__locals1.reader.Read())
						{
							CS$<>8__locals1.scope = new SPMonitoredScopeData();
							CS$<>8__locals1.scope.CorrelationId = CS$<>8__locals1.reader.GetGuid(0);
							CS$<>8__locals1.scope.Name = CS$<>8__locals1.reader.GetString(1);
							CS$<>8__locals1.scope.Id = CS$<>8__locals1.reader.GetInt64(2);
							CS$<>8__locals1.scope.ParentId = CS$<>8__locals1.reader.GetInt64(3);
							CS$<>8__locals1.scope.StartTimeUtc = new DateTime(CS$<>8__locals1.reader.GetDateTime(4).Ticks, DateTimeKind.Utc);
							CS$<>8__locals1.scope.EndTimeUtc = new DateTime(CS$<>8__locals1.reader.GetDateTime(5).Ticks, DateTimeKind.Utc);
							CS$<>8__locals1.scope.PutTimeUtc = new DateTime(CS$<>8__locals1.reader.GetDateTime(6).Ticks, DateTimeKind.Utc);
							CS$<>8__locals1.scope.Machine = CS$<>8__locals1.reader.GetString(7);
							CS$<>8__locals1.scope.DiagnosticsData = CS$<>8__locals1.<>4__this.ReadDiagnosticsData(CS$<>8__locals1.correlationId, new long?(CS$<>8__locals1.scopeId), null);
						}
					}
				});
			}
			return CS$<>8__locals1.scope;
		}

		// Token: 0x060108D6 RID: 67798 RVA: 0x0065A068 File Offset: 0x00658268
		public override IList<SPDiagnosticsData> GetData(Guid correlationId)
		{
			return this.ReadDiagnosticsData(correlationId, null, null);
		}

		// Token: 0x060108D7 RID: 67799 RVA: 0x0065A088 File Offset: 0x00658288
		public override IList<SPDiagnosticsData> GetData(Guid correlationId, string name)
		{
			return this.ReadDiagnosticsData(correlationId, null, name);
		}

		// Token: 0x060108D8 RID: 67800 RVA: 0x0065A0A8 File Offset: 0x006582A8
		public override object GetAggregatedData(Guid correlationId, string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			IList<SPMonitoredScopeData> list = this.Get(correlationId);
			IList<SPDiagnosticsData> data = this.GetData(correlationId, name);
			if (data.Count == 0)
			{
				return null;
			}
			Type type = null;
			long num = 0L;
			double num2 = 0.0;
			if (data[0].Value.GetType() == typeof(long))
			{
				type = typeof(long);
			}
			else
			{
				if (!(data[0].Value.GetType() == typeof(double)))
				{
					throw new InvalidOperationException("Cannot aggregate on types other than Int64 and Double");
				}
				type = typeof(double);
			}
			HashSet<long> hashSet = new HashSet<long>();
			foreach (SPMonitoredScopeData spmonitoredScopeData in list)
			{
				hashSet.Add(spmonitoredScopeData.Id);
			}
			foreach (SPDiagnosticsData spdiagnosticsData in data)
			{
				if (hashSet.Contains(spdiagnosticsData.ScopeId) && spdiagnosticsData.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && spdiagnosticsData.Value.GetType() == type)
				{
					if (type == typeof(long))
					{
						num += (long)spdiagnosticsData.Value;
					}
					else if (type == typeof(double))
					{
						num2 += (double)spdiagnosticsData.Value;
					}
				}
			}
			return (type == typeof(long)) ? ((double)num) : num2;
		}

		// Token: 0x060108D9 RID: 67801 RVA: 0x0065A278 File Offset: 0x00658478
		public override IList<SPDiagnosticsData> GetData(Guid correlationId, long scopeId, string name)
		{
			return this.ReadDiagnosticsData(correlationId, new long?(scopeId), name);
		}

		// Token: 0x060108DA RID: 67802 RVA: 0x0065A288 File Offset: 0x00658488
		private SqlDataReader ReadScopesForCorrelationId(Guid correlationId)
		{
			SqlDataReader sqlDataReader;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetMonitoredScopes"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)).Value = correlationId;
				sqlDataReader = this.Provider.SqlSession.ExecuteReader(sqlCommand);
			}
			return sqlDataReader;
		}

		// Token: 0x060108DB RID: 67803 RVA: 0x0065A2F8 File Offset: 0x006584F8
		private SqlDataReader ReaderUserAndAddress(DateTime startTimeUtc)
		{
			SqlDataReader sqlDataReader;
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetCorrelationIdAndUsers"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime2, -1)).Value = startTimeUtc;
				sqlDataReader = this.Provider.SqlSession.ExecuteReader(sqlCommand);
			}
			return sqlDataReader;
		}

		// Token: 0x060108DC RID: 67804 RVA: 0x0065A5C4 File Offset: 0x006587C4
		private List<SPDiagnosticsData> ReadDiagnosticsData(Guid correlationId, long? scopeId, string name)
		{
			List<SPDiagnosticsData> dataList = new List<SPDiagnosticsData>();
			using (SqlCommand command = new SqlCommand("dbo.proc_GetDiagnosticsData"))
			{
				command.CommandType = CommandType.StoredProcedure;
				command.Parameters.Add(new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)).Value = correlationId;
				command.Parameters.Add(new SqlParameter("@ScopeId", SqlDbType.BigInt)).Value = ((scopeId != null) ? scopeId : null);
				int rowNumber = -1;
				command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 256)).Value = (string.IsNullOrEmpty(name) ? null : SPUsageDBScopeStore.GetNameSearchString(name, out rowNumber));
				SqlDataReader reader;
				SecurityContext.RunAsProcess(delegate
				{
					int num = 0;
					using (reader = this.Provider.SqlSession.ExecuteReader(command))
					{
						while (reader.Read())
						{
							if (rowNumber == -1 || num == rowNumber)
							{
								SPDiagnosticsData spdiagnosticsData = new SPDiagnosticsData();
								spdiagnosticsData.CorrelationId = reader.GetGuid(0);
								spdiagnosticsData.ScopeId = reader.GetInt64(1);
								spdiagnosticsData.Name = reader.GetString(2);
								if (reader[3] != DBNull.Value)
								{
									spdiagnosticsData.Value = reader.GetInt64(3);
								}
								else if (reader[4] != DBNull.Value)
								{
									spdiagnosticsData.Value = reader.GetDouble(4);
								}
								else if (reader[5] != DBNull.Value)
								{
									spdiagnosticsData.Value = reader.GetString(5);
								}
								else if (reader[6] != DBNull.Value)
								{
									byte[] buffer = reader.GetSqlBytes(6).Buffer;
									if (buffer.Length > 2 && buffer[0] == 31 && buffer[1] == 139)
									{
										spdiagnosticsData.Value = SPDiagnosticDataStore.DecompressBinaryToString(buffer);
									}
								}
								spdiagnosticsData.TimeStampUtc = new DateTime(reader.GetDateTime(7).Ticks, DateTimeKind.Utc);
								spdiagnosticsData.PutTimeUtc = new DateTime(reader.GetDateTime(8).Ticks, DateTimeKind.Utc);
								dataList.Add(spdiagnosticsData);
							}
							num++;
						}
					}
				});
			}
			return dataList;
		}

		// Token: 0x060108DD RID: 67805 RVA: 0x0065A704 File Offset: 0x00658904
		private static IList<SPMonitoredScopeData> ConvertFlatScopesToHierachy(Dictionary<long, SPMonitoredScopeData> scopes)
		{
			List<SPMonitoredScopeData> list = new List<SPMonitoredScopeData>();
			foreach (SPMonitoredScopeData spmonitoredScopeData in scopes.Values)
			{
				if (spmonitoredScopeData.ParentId != -1L)
				{
					SPMonitoredScopeData spmonitoredScopeData2;
					if (scopes.TryGetValue(spmonitoredScopeData.ParentId, out spmonitoredScopeData2))
					{
						if (spmonitoredScopeData2.Children == null)
						{
							spmonitoredScopeData2.Children = new List<SPMonitoredScopeData>();
						}
						if (spmonitoredScopeData.StartTimeUtc < spmonitoredScopeData2.StartTimeUtc)
						{
							TimeSpan timeSpan = spmonitoredScopeData2.StartTimeUtc - spmonitoredScopeData.StartTimeUtc;
							spmonitoredScopeData.StartTimeUtc += timeSpan;
							spmonitoredScopeData.EndTimeUtc += timeSpan;
						}
						spmonitoredScopeData2.Children.Add(spmonitoredScopeData);
					}
				}
				else
				{
					list.Add(spmonitoredScopeData);
				}
			}
			return list;
		}

		// Token: 0x060108DE RID: 67806 RVA: 0x0065A7EC File Offset: 0x006589EC
		private void WriteDiagnosticsData(SPDiagnosticsData data, SPBulkUsageDBProcessor dataProcessor)
		{
			DateTime dateTime = ((data.TimeStampUtc < SPBulkUsageDBProcessor.StartTimeInUtc) ? DateTime.UtcNow : data.TimeStampUtc);
			object[] array = SPUsageDBScopeStore.CreateValuesPerDataType(data.Value);
			List<object> list = new List<object>
			{
				data.CorrelationId,
				data.ScopeId,
				(data.Name.Length <= 256) ? data.Name : data.Name.Substring(0, 256),
				(long)data.Flag
			};
			list.AddRange(array);
			dataProcessor.WriteToCache(dateTime, this.Provider.MonitoredScopeDiagnosticsDataColumns, SPMonitoredScope.LocalMachine, list.ToArray());
		}

		// Token: 0x060108DF RID: 67807 RVA: 0x0065A8B8 File Offset: 0x00658AB8
		private static string GetNameSearchString(string name, out int rowNumber)
		{
			rowNumber = -1;
			int num = name.LastIndexOf('[');
			int num2 = name.LastIndexOf(']');
			if (num >= 0 && num2 > num)
			{
				if (int.TryParse(name.Substring(num + 1, num2 - num - 1), out rowNumber))
				{
					name = name.Substring(0, num);
				}
				else
				{
					rowNumber = -1;
				}
			}
			string text = name + "%";
			return text.Replace("..", ".%.");
		}

		// Token: 0x060108E0 RID: 67808 RVA: 0x0065A928 File Offset: 0x00658B28
		internal static object[] CreateValuesPerDataType(object value)
		{
			object[] array = new object[4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = DBNull.Value;
			}
			switch (SPDiagnosticsEventProvider.GetDataType(value))
			{
			case SPDiagnosticsEventProvider.DataType.Int64:
				array[0] = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				break;
			case SPDiagnosticsEventProvider.DataType.Double:
				array[1] = Convert.ToDouble(value, CultureInfo.InvariantCulture);
				break;
			case SPDiagnosticsEventProvider.DataType.String:
			{
				string text = value.ToString();
				if (text.Length < 512)
				{
					array[2] = text;
				}
				else
				{
					array[3] = SPDiagnosticDataStore.CompressStringToBinary(text);
				}
				break;
			}
			case SPDiagnosticsEventProvider.DataType.Binary:
				array[3] = value;
				break;
			}
			return array;
		}

		// Token: 0x0400A924 RID: 43300
		private SPDiagnosticsMetricsProvider m_Provider;

		// Token: 0x02001994 RID: 6548
		[Flags]
		private enum MatchFlag
		{
			// Token: 0x0400A926 RID: 43302
			UserNameMatch = 1,
			// Token: 0x0400A927 RID: 43303
			ClientAddressMatch = 2
		}
	}
}

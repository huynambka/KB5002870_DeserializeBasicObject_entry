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

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageDBScopeStore : SPDiagnosticDataStore
{
	[Flags]
	private enum MatchFlag
	{
		UserNameMatch = 1,
		ClientAddressMatch = 2
	}

	private SPDiagnosticsMetricsProvider m_Provider;

	public SPDiagnosticsMetricsProvider Provider
	{
		get
		{
			if (m_Provider == null && SPFarm.Local != null)
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				m_Provider = timerService.GetChild<SPDiagnosticsMetricsProvider>("job-diagnostics-performance-metric-provider");
			}
			return m_Provider;
		}
	}

	public override bool IsReady
	{
		get
		{
			if (SPUsageApplication.DefaultApplication != null && SPUsageApplication.DefaultApplication.Status == SPObjectStatus.Online)
			{
				return SPUsageApplication.DefaultApplication.UsageDatabase != null;
			}
			return false;
		}
	}

	public override void Add(IList<SPMonitoredScopeData> scopes)
	{
		if (Provider == null)
		{
			return;
		}
		SecurityContext.RunAsProcess(delegate
		{
			using SPBulkUsageDBProcessor sPBulkUsageDBProcessor = new SPBulkUsageDBProcessor(Provider.TableName, Provider.SqlSession);
			using SPBulkUsageDBProcessor sPBulkUsageDBProcessor2 = new SPBulkUsageDBProcessor(Provider.MonitoredScopeDiagnosticsDataTableName, Provider.SqlSession);
			foreach (SPMonitoredScopeData scope in scopes)
			{
				WriteScope(scope, sPBulkUsageDBProcessor, sPBulkUsageDBProcessor2);
			}
			sPBulkUsageDBProcessor.SubmitCacheDataToDatabase();
			sPBulkUsageDBProcessor2.SubmitCacheDataToDatabase();
		});
	}

	private void WriteScope(SPMonitoredScopeData scopeData, SPBulkUsageDBProcessor scopeProcessor, SPBulkUsageDBProcessor dataProcessor)
	{
		DateTime logTime = ((scopeData.EndTimeUtc < SPBulkUsageDBProcessor.StartTimeInUtc) ? DateTime.UtcNow : scopeData.EndTimeUtc);
		scopeProcessor.WriteToCache(logTime, Provider.Columns, (SPMonitoredScope.LocalMachine.Length < 128) ? SPMonitoredScope.LocalMachine : SPMonitoredScope.LocalMachine.Substring(0, 128), scopeData.CorrelationId, (scopeData.Name.Length < 256) ? scopeData.Name : scopeData.Name.Substring(0, 256), scopeData.Id, scopeData.ParentId, scopeData.StartTimeUtc, scopeData.EndTimeUtc, (long)scopeData.AvailableDataCategory);
		if (scopeData.DiagnosticsData != null)
		{
			foreach (SPDiagnosticsData diagnosticsDatum in scopeData.DiagnosticsData)
			{
				if (diagnosticsDatum.CorrelationId == Guid.Empty)
				{
					diagnosticsDatum.CorrelationId = scopeData.CorrelationId;
				}
				if (diagnosticsDatum.ScopeId == 0)
				{
					diagnosticsDatum.ScopeId = scopeData.Id;
				}
				WriteDiagnosticsData(diagnosticsDatum, dataProcessor);
			}
		}
		if (scopeData.Children == null)
		{
			return;
		}
		foreach (SPMonitoredScopeData child in scopeData.Children)
		{
			if (child.CorrelationId == Guid.Empty)
			{
				child.CorrelationId = scopeData.CorrelationId;
			}
			WriteScope(child, scopeProcessor, dataProcessor);
		}
	}

	public override void Add(IList<SPDiagnosticsData> dataList)
	{
		if (Provider == null)
		{
			return;
		}
		SecurityContext.RunAsProcess(delegate
		{
			using SPBulkUsageDBProcessor sPBulkUsageDBProcessor = new SPBulkUsageDBProcessor(Provider.MonitoredScopeDiagnosticsDataTableName, Provider.SqlSession);
			foreach (SPDiagnosticsData data in dataList)
			{
				WriteDiagnosticsData(data, sPBulkUsageDBProcessor);
			}
			sPBulkUsageDBProcessor.SubmitCacheDataToDatabase();
		});
	}

	public override IList<SPMonitoredScopeData> Get(Guid correlationId)
	{
		Dictionary<long, SPMonitoredScopeData> scopeDict = new Dictionary<long, SPMonitoredScopeData>();
		SecurityContext.RunAsProcess(delegate
		{
			using SqlDataReader sqlDataReader = ReadScopesForCorrelationId(correlationId);
			while (sqlDataReader.Read())
			{
				SPMonitoredScopeData sPMonitoredScopeData = new SPMonitoredScopeData
				{
					CorrelationId = sqlDataReader.GetGuid(0),
					Name = sqlDataReader.GetString(1),
					Id = sqlDataReader.GetInt64(2),
					ParentId = sqlDataReader.GetInt64(3),
					StartTimeUtc = new DateTime(sqlDataReader.GetDateTime(4).Ticks, DateTimeKind.Utc),
					EndTimeUtc = new DateTime(sqlDataReader.GetDateTime(5).Ticks, DateTimeKind.Utc),
					PutTimeUtc = new DateTime(sqlDataReader.GetDateTime(6).Ticks, DateTimeKind.Utc),
					Machine = sqlDataReader.GetString(7)
				};
				scopeDict.Add(sPMonitoredScopeData.Id, sPMonitoredScopeData);
			}
		});
		return ConvertFlatScopesToHierachy(scopeDict);
	}

	public override IList<SPMonitoredScopeData> Get(string user, DateTime startTimeUtc)
	{
		List<SPMonitoredScopeData> scopes = new List<SPMonitoredScopeData>();
		SecurityContext.RunAsProcess(delegate
		{
			Dictionary<Guid, MatchFlag> dictionary = new Dictionary<Guid, MatchFlag>();
			using (SqlDataReader sqlDataReader = ReaderUserAndAddress(startTimeUtc))
			{
				while (sqlDataReader.Read())
				{
					Guid guid = sqlDataReader.GetGuid(0);
					string text = sqlDataReader.GetString(1);
					string text2 = sqlDataReader.GetString(2);
					if (!dictionary.TryGetValue(guid, out var value))
					{
						value = (MatchFlag)0;
						dictionary.Add(guid, value);
					}
					if (text == "CurrentUser" && !string.IsNullOrEmpty(text2) && text2.Equals(user, StringComparison.OrdinalIgnoreCase))
					{
						dictionary[guid] |= MatchFlag.UserNameMatch;
					}
				}
			}
			foreach (KeyValuePair<Guid, MatchFlag> item in dictionary)
			{
				if ((item.Value & MatchFlag.UserNameMatch) != 0)
				{
					scopes.AddRange(Get(item.Key));
				}
			}
		});
		return scopes;
	}

	public override SPMonitoredScopeData Get(Guid correlationId, long scopeId)
	{
		SPMonitoredScopeData scope = null;
		SqlCommand command = new SqlCommand("dbo.proc_GetMonitoredScope");
		try
		{
			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add(new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)).Value = correlationId;
			command.Parameters.Add(new SqlParameter("@ScopeId", SqlDbType.BigInt)).Value = scopeId;
			SecurityContext.RunAsProcess(delegate
			{
				SqlDataReader reader;
				using (reader = Provider.SqlSession.ExecuteReader(command))
				{
					if (reader.Read())
					{
						scope = new SPMonitoredScopeData();
						scope.CorrelationId = reader.GetGuid(0);
						scope.Name = reader.GetString(1);
						scope.Id = reader.GetInt64(2);
						scope.ParentId = reader.GetInt64(3);
						scope.StartTimeUtc = new DateTime(reader.GetDateTime(4).Ticks, DateTimeKind.Utc);
						scope.EndTimeUtc = new DateTime(reader.GetDateTime(5).Ticks, DateTimeKind.Utc);
						scope.PutTimeUtc = new DateTime(reader.GetDateTime(6).Ticks, DateTimeKind.Utc);
						scope.Machine = reader.GetString(7);
						scope.DiagnosticsData = ReadDiagnosticsData(correlationId, scopeId, null);
					}
				}
			});
		}
		finally
		{
			if (command != null)
			{
				((IDisposable)command).Dispose();
			}
		}
		return scope;
	}

	public override IList<SPDiagnosticsData> GetData(Guid correlationId)
	{
		return ReadDiagnosticsData(correlationId, null, null);
	}

	public override IList<SPDiagnosticsData> GetData(Guid correlationId, string name)
	{
		return ReadDiagnosticsData(correlationId, null, name);
	}

	public override object GetAggregatedData(Guid correlationId, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		IList<SPMonitoredScopeData> list = Get(correlationId);
		IList<SPDiagnosticsData> data = GetData(correlationId, name);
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
		foreach (SPMonitoredScopeData item in list)
		{
			hashSet.Add(item.Id);
		}
		foreach (SPDiagnosticsData item2 in data)
		{
			if (hashSet.Contains(item2.ScopeId) && item2.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && item2.Value.GetType() == type)
			{
				if (type == typeof(long))
				{
					num += (long)item2.Value;
				}
				else if (type == typeof(double))
				{
					num2 += (double)item2.Value;
				}
			}
		}
		return (type == typeof(long)) ? ((double)num) : num2;
	}

	public override IList<SPDiagnosticsData> GetData(Guid correlationId, long scopeId, string name)
	{
		return ReadDiagnosticsData(correlationId, scopeId, name);
	}

	private SqlDataReader ReadScopesForCorrelationId(Guid correlationId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetMonitoredScopes");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)).Value = correlationId;
		return Provider.SqlSession.ExecuteReader(sqlCommand);
	}

	private SqlDataReader ReaderUserAndAddress(DateTime startTimeUtc)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetCorrelationIdAndUsers");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@StartTime", SqlDbType.DateTime2, -1)).Value = startTimeUtc;
		return Provider.SqlSession.ExecuteReader(sqlCommand);
	}

	private List<SPDiagnosticsData> ReadDiagnosticsData(Guid correlationId, long? scopeId, string name)
	{
		List<SPDiagnosticsData> dataList = new List<SPDiagnosticsData>();
		SqlCommand command = new SqlCommand("dbo.proc_GetDiagnosticsData");
		try
		{
			command.CommandType = CommandType.StoredProcedure;
			command.Parameters.Add(new SqlParameter("@CorrelationId", SqlDbType.UniqueIdentifier)).Value = correlationId;
			command.Parameters.Add(new SqlParameter("@ScopeId", SqlDbType.BigInt)).Value = scopeId ?? ((long?)null);
			int rowNumber = -1;
			command.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 256)).Value = (string.IsNullOrEmpty(name) ? null : GetNameSearchString(name, out rowNumber));
			SecurityContext.RunAsProcess(delegate
			{
				int num = 0;
				SqlDataReader reader;
				using (reader = Provider.SqlSession.ExecuteReader(command))
				{
					while (reader.Read())
					{
						if (rowNumber == -1 || num == rowNumber)
						{
							SPDiagnosticsData sPDiagnosticsData = new SPDiagnosticsData
							{
								CorrelationId = reader.GetGuid(0),
								ScopeId = reader.GetInt64(1),
								Name = reader.GetString(2)
							};
							if (reader[3] != DBNull.Value)
							{
								sPDiagnosticsData.Value = reader.GetInt64(3);
							}
							else if (reader[4] != DBNull.Value)
							{
								sPDiagnosticsData.Value = reader.GetDouble(4);
							}
							else if (reader[5] != DBNull.Value)
							{
								sPDiagnosticsData.Value = reader.GetString(5);
							}
							else if (reader[6] != DBNull.Value)
							{
								byte[] buffer = reader.GetSqlBytes(6).Buffer;
								if (buffer.Length > 2 && buffer[0] == 31 && buffer[1] == 139)
								{
									sPDiagnosticsData.Value = SPDiagnosticDataStore.DecompressBinaryToString(buffer);
								}
							}
							sPDiagnosticsData.TimeStampUtc = new DateTime(reader.GetDateTime(7).Ticks, DateTimeKind.Utc);
							sPDiagnosticsData.PutTimeUtc = new DateTime(reader.GetDateTime(8).Ticks, DateTimeKind.Utc);
							dataList.Add(sPDiagnosticsData);
						}
						num++;
					}
				}
			});
		}
		finally
		{
			if (command != null)
			{
				((IDisposable)command).Dispose();
			}
		}
		return dataList;
	}

	private static IList<SPMonitoredScopeData> ConvertFlatScopesToHierachy(Dictionary<long, SPMonitoredScopeData> scopes)
	{
		List<SPMonitoredScopeData> list = new List<SPMonitoredScopeData>();
		foreach (SPMonitoredScopeData value2 in scopes.Values)
		{
			if (value2.ParentId != -1)
			{
				if (scopes.TryGetValue(value2.ParentId, out var value))
				{
					if (value.Children == null)
					{
						value.Children = new List<SPMonitoredScopeData>();
					}
					if (value2.StartTimeUtc < value.StartTimeUtc)
					{
						TimeSpan timeSpan = value.StartTimeUtc - value2.StartTimeUtc;
						value2.StartTimeUtc += timeSpan;
						value2.EndTimeUtc += timeSpan;
					}
					value.Children.Add(value2);
				}
			}
			else
			{
				list.Add(value2);
			}
		}
		return list;
	}

	private void WriteDiagnosticsData(SPDiagnosticsData data, SPBulkUsageDBProcessor dataProcessor)
	{
		DateTime logTime = ((data.TimeStampUtc < SPBulkUsageDBProcessor.StartTimeInUtc) ? DateTime.UtcNow : data.TimeStampUtc);
		object[] collection = CreateValuesPerDataType(data.Value);
		List<object> list = new List<object>();
		list.Add(data.CorrelationId);
		list.Add(data.ScopeId);
		list.Add((data.Name.Length <= 256) ? data.Name : data.Name.Substring(0, 256));
		list.Add((long)data.Flag);
		List<object> list2 = list;
		list2.AddRange(collection);
		dataProcessor.WriteToCache(logTime, Provider.MonitoredScopeDiagnosticsDataColumns, SPMonitoredScope.LocalMachine, list2.ToArray());
	}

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
		case SPDiagnosticsEventProvider.DataType.Binary:
			array[3] = value;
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
		}
		return array;
	}
}

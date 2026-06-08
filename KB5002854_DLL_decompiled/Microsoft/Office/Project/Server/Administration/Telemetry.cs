using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal static class Telemetry
{
	private static class SqlTelemetryColumns
	{
		public const int Tag = 0;

		public const int LogGuid = 1;

		public const int Level = 2;

		public const int LogTime = 3;

		public const int Message = 4;

		public const int FirstParameter = 5;
	}

	private static class TraceConstants
	{
		public static class Columns
		{
			public const string Tag = "TraceTag";

			public const string Id = "TraceGuid";

			public const string Level = "TraceLevel";

			public const string Time = "TraceTime";

			public const string Message = "TraceMessage";
		}

		public static class TraceLevel
		{
			public const int Comment = 1;

			public const int Warning = 2;

			public const int Error = 3;
		}

		public static readonly Guid TraceGuid = new Guid("0000c54d-4016-4848-b108-bbdb0093430f");
	}

	private const string SqlTelemetryFormat = "Sql Telemetry : {0}";

	private const string SqlTelemetryWarningAsErrorFormat = "Sql Telemetry : Warning as Error : {0}";

	public static void ExecuteScriptWithTelemetry(ISqlSession sqlSession, string commandText, SPLog log, bool areWarningsErrors)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = commandText;
		sqlCommand.Parameters.Add(new SqlParameter("@UpgraderTraceId", TraceConstants.TraceGuid));
		using SqlDataReader reader = sqlSession.ExecuteReader(sqlCommand);
		LogSqlTelemetry(reader, log, areWarningsErrors);
	}

	private static void LogSqlTelemetry(SqlDataReader reader, SPLog log, bool areWarningsErrors)
	{
		while (true)
		{
			if (reader.Read())
			{
				if (!IsTraceRow(reader))
				{
					continue;
				}
				uint num = Convert.ToUInt32(reader.GetValue(0));
				int num2 = Convert.ToInt32(reader.GetValue(2));
				string sqlTelemetryMessage = GetSqlTelemetryMessage(reader);
				switch (num2)
				{
				case 3:
					log.ErrorTag(num, "Sql Telemetry : {0}", new object[1] { sqlTelemetryMessage });
					break;
				case 2:
					if (areWarningsErrors)
					{
						log.ErrorTag(num, "Sql Telemetry : Warning as Error : {0}", new object[1] { sqlTelemetryMessage });
					}
					else
					{
						log.WarningTag(num, "Sql Telemetry : {0}", new object[1] { sqlTelemetryMessage });
					}
					break;
				default:
					log.InfoTag(num, "Sql Telemetry : {0}", new object[1] { sqlTelemetryMessage });
					break;
				}
			}
			else if (!reader.NextResult())
			{
				break;
			}
		}
	}

	private static string GetSqlTelemetryMessage(SqlDataReader reader)
	{
		string text = reader.GetValue(4).ToString();
		List<object> list = new List<object>();
		for (int i = 5; i < reader.FieldCount; i++)
		{
			list.Add(reader.GetValue(i));
		}
		if (list.Count == 0)
		{
			return text;
		}
		try
		{
			return string.Format(CultureInfo.InvariantCulture, text, list.ToArray());
		}
		catch (FormatException)
		{
			list.Insert(0, "Message: " + text);
			return string.Join("; ", list);
		}
	}

	private static bool IsTraceRow(SqlDataReader reader)
	{
		if (reader.FieldCount >= 5 && reader.GetName(0) == "TraceTag" && reader.GetName(1) == "TraceGuid" && reader.GetName(2) == "TraceLevel" && reader.GetName(3) == "TraceTime" && reader.GetName(4) == "TraceMessage" && typeof(Guid) == reader.GetFieldType(1))
		{
			return TraceConstants.TraceGuid.Equals((Guid)reader.GetValue(1));
		}
		return false;
	}
}

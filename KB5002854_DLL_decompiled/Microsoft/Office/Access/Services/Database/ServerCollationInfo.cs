using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ServerCollationInfo
{
	private const string SupportedCollationsResourceName = "SupportedCollations.csv";

	private static readonly Dictionary<uint, List<Tuple<string, ComparisonStyles>>> SupportedCultureMappings;

	private static ConcurrentDictionary<string, ServerCollationInfo> s_supportedServerCollations;

	private Dictionary<string, Dictionary<ComparisonStyles, List<string>>> m_supportedCollationNames = new Dictionary<string, Dictionary<ComparisonStyles, List<string>>>();

	private Dictionary<string, Dictionary<string, CollationInfo>> m_supportedCollations = new Dictionary<string, Dictionary<string, CollationInfo>>();

	static ServerCollationInfo()
	{
		try
		{
			Int32Converter int32Converter = new Int32Converter();
			UInt32Converter uInt32Converter = new UInt32Converter();
			SupportedCultureMappings = new Dictionary<uint, List<Tuple<string, ComparisonStyles>>>();
			s_supportedServerCollations = new ConcurrentDictionary<string, ServerCollationInfo>();
			using StreamReader streamReader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("SupportedCollations.csv"));
			string text;
			while (!string.IsNullOrEmpty(text = streamReader.ReadLine()))
			{
				string[] array = text.Split(',');
				if (3 != array.Length)
				{
					ULS.SendTraceTag(1431553u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "Unexpected number of row values in collation mappings file. Expected {0}, but found {1}.", 3, array.Length);
				}
				string text2 = array[0];
				uint key = (uint)uInt32Converter.ConvertFromInvariantString(array[1]);
				ComparisonStyles item = CollationInfo.ConvertSqlComparisonStyles((int)int32Converter.ConvertFromInvariantString(array[2]));
				try
				{
					CultureInfo.GetCultureInfo(text2);
				}
				catch (CultureNotFoundException)
				{
					ULS.SendTraceTag(1431554u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "Not adding collation information for invalid culture name: {0}.", text2);
					continue;
				}
				if (SupportedCultureMappings.TryGetValue(key, out var value))
				{
					value.Add(new Tuple<string, ComparisonStyles>(text2, item));
					continue;
				}
				SupportedCultureMappings.Add(key, new List<Tuple<string, ComparisonStyles>>
				{
					new Tuple<string, ComparisonStyles>(text2, item)
				});
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1861785u, ULSCat.msoulscat_ACCSRV_Database, ex2, "Failed to load culture-collation mappings. Database provisioning will fail without this data.");
			throw;
		}
	}

	internal static ServerCollationInfo GetServerCollationInfo(IDatabaseServerConfiguration databaseConfiguration)
	{
		return s_supportedServerCollations.GetOrAdd(databaseConfiguration.ServerName, (string serverName) => QueryServerCollationInfo(databaseConfiguration));
	}

	private static ServerCollationInfo QueryServerCollationInfo(IDatabaseServerConfiguration databaseConfiguration)
	{
		using ElevatedSqlConnectionScope connectionScope = DataHost.OpenConnectionForDatabaseManagement(databaseConfiguration);
		return new ServerCollationInfo(connectionScope);
	}

	private ServerCollationInfo(ElevatedSqlConnectionScope connectionScope)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "ServerCollationInfo");
		using SecureSqlCommand secureSqlCommand = connectionScope.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Constant("SELECT [name] AS [Collation], CONVERT(INT, COLLATIONPROPERTY([name], 'LCID')) AS [LCID], CONVERT(INT, COLLATIONPROPERTY([name], 'ComparisonStyle')) AS [ComparisonStyle] FROM [sys].[fn_helpcollations]();");
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged();
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(0);
			uint @int = (uint)sqlDataReader.GetInt32(1);
			ComparisonStyles comparisonStyles = CollationInfo.ConvertSqlComparisonStyles(sqlDataReader.GetInt32(2));
			if (text.Contains("_SC"))
			{
				comparisonStyles = comparisonStyles;
			}
			if (!SupportedCultureMappings.TryGetValue(@int, out var value))
			{
				continue;
			}
			foreach (string item in value.Select((Tuple<string, ComparisonStyles> supportedCultureSubMapping) => supportedCultureSubMapping.Item1))
			{
				if (m_supportedCollationNames.TryGetValue(item, out var value2))
				{
					if (value2.TryGetValue(comparisonStyles, out var value3))
					{
						value3.Add(text);
					}
					else
					{
						value2.Add(comparisonStyles, new List<string> { text });
					}
				}
				else
				{
					m_supportedCollationNames.Add(item, new Dictionary<ComparisonStyles, List<string>> { 
					{
						comparisonStyles,
						new List<string> { text }
					} });
				}
				if (m_supportedCollations.TryGetValue(item, out var value4))
				{
					value4.Add(text, new CollationInfo(new CultureInfo(item), comparisonStyles));
					continue;
				}
				m_supportedCollations.Add(item, new Dictionary<string, CollationInfo> { 
				{
					text,
					new CollationInfo(new CultureInfo(item), comparisonStyles)
				} });
			}
		}
	}

	internal static ComparisonStyles GetDefaultComparisonStyles(string cultureName)
	{
		foreach (List<Tuple<string, ComparisonStyles>> value in SupportedCultureMappings.Values)
		{
			foreach (Tuple<string, ComparisonStyles> item in value)
			{
				if (item.Item1.Equals(cultureName, StringComparison.OrdinalIgnoreCase))
				{
					return item.Item2;
				}
			}
		}
		return ComparisonStyles.Supplementary;
	}

	internal string GetCollationName(CollationInfo collationInfo)
	{
		return GetCollationName(collationInfo.CultureName, CollationInfo.GetComparisonStyles(collationInfo.IsCaseSensitive, collationInfo.IsAccentSensitive, collationInfo.IsKanaSensitive, collationInfo.IsWidthSensitive, collationInfo.SupportsSupplementaryCharacters));
	}

	internal string GetCollationName(string cultureName, ComparisonStyles comparisonStyles)
	{
		string bestSupportedCultureNameForSQL = CollationInfo.GetBestSupportedCultureNameForSQL(new CultureInfo(cultureName));
		string text = GetSupportedCollationNames(bestSupportedCultureNameForSQL, comparisonStyles).FirstOrDefault((string relatedCollationName) => ValidCollationName(relatedCollationName));
		if (string.IsNullOrEmpty(text))
		{
			throw new DataException(AccessServerMessageId.UnsupportedDatabaseCollation);
		}
		return text;
	}

	internal IList<string> GetSupportedCollationNames(string cultureName, ComparisonStyles comparisonStyles)
	{
		List<string> list = new List<string>();
		foreach (string item in m_supportedCollationNames.Keys.Where((string supportedCultureName) => supportedCultureName.Equals(cultureName, StringComparison.OrdinalIgnoreCase)))
		{
			if (m_supportedCollationNames[item].TryGetValue(comparisonStyles, out var value))
			{
				list.AddRange(value);
			}
		}
		return list;
	}

	internal void ValidateCollation(string collation)
	{
		bool flag = false;
		if (!ValidCollationName(collation) && !collation.Equals("SQL_Latin1_General_CP1_CI_AS", StringComparison.OrdinalIgnoreCase))
		{
			throw new DataException(AccessServerMessageId.UnsupportedDatabaseCollation);
		}
		foreach (Dictionary<ComparisonStyles, List<string>> value in m_supportedCollationNames.Values)
		{
			foreach (List<string> value2 in value.Values)
			{
				if (flag = !string.IsNullOrEmpty(value2.Find((string supportedCollationName) => supportedCollationName.Equals(collation, StringComparison.OrdinalIgnoreCase))))
				{
					return;
				}
			}
		}
		if (!flag)
		{
			throw new DataException(AccessServerMessageId.UnsupportedDatabaseCollation);
		}
	}

	private static bool ValidCollationName(string collation)
	{
		if (!collation.StartsWith("SQL_", StringComparison.Ordinal) && !collation.EndsWith("_SC", StringComparison.Ordinal))
		{
			return collation.Contains("_100");
		}
		return false;
	}
}

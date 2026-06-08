using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelatedTableStatistics
{
	private const string allRelatedRowsCountQueryWithFilter = "EVALUATE\r\n                                ROW(\r\n                                \"AllRelatedRowsCount\", CALCULATE(COUNTROWS('{0}'){1})\r\n                                )\r\n                            ";

	private const string queryWithFilter = "EVALUATE\r\n                                ADDCOLUMNS(\r\n                                VALUES('{0}'[{1}]),\r\n                                \"CountRelatedRows\", COUNTROWS(FILTER(RELATEDTABLE('{2}'), {3}))\r\n                                )\r\n                            ";

	private const string queryWithoutFilter = "EVALUATE\r\n                                ADDCOLUMNS(\r\n                                VALUES('{0}'[{1}]),\r\n                                \"CountRelatedRows\", COUNTROWS(RELATEDTABLE('{2}'))\r\n                                )\r\n                            ";

	public const long MAX_ROWCOUNT = 1000L;

	private Dictionary<string, long> valueDict;

	private long allRelatedRowsCount;

	private long unmatchedRowsCount;

	private DataModelingColumn primaryKeyColumn;

	private string foreignKeyTableName;

	private string fkTableFilterClause;

	private string pkTableFilterClause;

	public long AllRelatedRowsCount => allRelatedRowsCount;

	public long UnmatchedRowsCount => unmatchedRowsCount;

	public RelatedTableStatistics(DataModelingColumn primaryKeyColumn, string foreignKeyTableName)
	{
		this.primaryKeyColumn = primaryKeyColumn;
		this.foreignKeyTableName = foreignKeyTableName;
	}

	public void Refresh(string fkTableFilterClause, string pkTableFilterClause, long fkTableRowCount)
	{
		if (string.CompareOrdinal(this.fkTableFilterClause, fkTableFilterClause) != 0)
		{
			RefreshRelatedRowsCount(fkTableFilterClause);
			RefreshAllRelatedRowsCount(fkTableFilterClause, pkTableFilterClause, fkTableRowCount);
		}
		else if (string.CompareOrdinal(this.pkTableFilterClause, pkTableFilterClause) != 0)
		{
			RefreshAllRelatedRowsCount(fkTableFilterClause, pkTableFilterClause, fkTableRowCount);
		}
		this.fkTableFilterClause = fkTableFilterClause;
		this.pkTableFilterClause = pkTableFilterClause;
	}

	private void RefreshAllRelatedRowsCount(string fkTableFilterClause, string pkTableFilterClause, long fkTableRowCount)
	{
		fkTableFilterClause = fkTableFilterClause ?? string.Empty;
		pkTableFilterClause = pkTableFilterClause ?? string.Empty;
		string text = (fkTableFilterClause + " , " + pkTableFilterClause).Trim(' ', ',');
		if (string.IsNullOrEmpty(text))
		{
			allRelatedRowsCount = fkTableRowCount;
			return;
		}
		allRelatedRowsCount = 0L;
		string commandText = string.Format(CultureInfo.InvariantCulture, "EVALUATE\r\n                                ROW(\r\n                                \"AllRelatedRowsCount\", CALCULATE(COUNTROWS('{0}'){1})\r\n                                )\r\n                            ", foreignKeyTableName, RemoveMatchesRuleInDAXFilterClause(text));
		using (new GeminiAdomdCommand())
		{
			AdomdDataReader val = ExecuteCommand(commandText);
			try
			{
				if (val == null)
				{
					return;
				}
				while (val.Read())
				{
					object value = val.GetValue(0);
					if (value != null)
					{
						allRelatedRowsCount = (long)value;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void RefreshRelatedRowsCount(string fkTableFilterClause)
	{
		string text = ProcessFilterClause(fkTableFilterClause);
		string text2 = null;
		text2 = (string.IsNullOrEmpty(text) ? string.Format(CultureInfo.InvariantCulture, "EVALUATE\r\n                                ADDCOLUMNS(\r\n                                VALUES('{0}'[{1}]),\r\n                                \"CountRelatedRows\", COUNTROWS(RELATEDTABLE('{2}'))\r\n                                )\r\n                            ", primaryKeyColumn.Table.Name, primaryKeyColumn.Name, foreignKeyTableName) : string.Format(CultureInfo.InvariantCulture, "EVALUATE\r\n                                ADDCOLUMNS(\r\n                                VALUES('{0}'[{1}]),\r\n                                \"CountRelatedRows\", COUNTROWS(FILTER(RELATEDTABLE('{2}'), {3}))\r\n                                )\r\n                            ", primaryKeyColumn.Table.Name, primaryKeyColumn.Name, foreignKeyTableName, text));
		using (new GeminiAdomdCommand())
		{
			AdomdDataReader val = ExecuteCommand(text2);
			try
			{
				unmatchedRowsCount = 0L;
				valueDict = new Dictionary<string, long>();
				if (val == null)
				{
					return;
				}
				while (val.Read())
				{
					object value = val.GetValue(0);
					object value2 = val.GetValue(1);
					long value3 = 0L;
					if (value2 != null)
					{
						value3 = (long)value2;
					}
					if (value != null)
					{
						valueDict.Add(value.ToString(), value3);
					}
					else
					{
						unmatchedRowsCount = value3;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public long RelatedRowsCount(string key)
	{
		return valueDict[key];
	}

	private string ProcessFilterClause(string filterClause)
	{
		if (string.IsNullOrEmpty(filterClause))
		{
			return null;
		}
		string[] array = filterClause.Split(',');
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!text.Contains("] MatchesRule(\"") && !string.IsNullOrEmpty(text.Trim()))
			{
				stringBuilder.AppendFormat(" && ({0})", text);
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString().Substring(4);
		}
		return stringBuilder.ToString();
	}

	private string RemoveMatchesRuleInDAXFilterClause(string filterClause)
	{
		if (string.IsNullOrEmpty(filterClause))
		{
			return null;
		}
		string[] array = filterClause.Split(',');
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!text.Contains("] MatchesRule(\"") && !string.IsNullOrEmpty(text.Trim()))
			{
				stringBuilder.AppendFormat(", {0}", text);
			}
		}
		return stringBuilder.ToString();
	}

	private AdomdDataReader ExecuteCommand(string commandText)
	{
		DataModelingSandbox sandbox = primaryKeyColumn.Table.Sandbox;
		try
		{
			return sandbox.AdomdConnectionManager.ExecuteReader(commandText);
		}
		catch (AdomdException)
		{
			return null;
		}
	}
}

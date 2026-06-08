using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.BackEnd.DataWarehouse.Design;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SqlQueryGenerator
{
	private RDMSCartridge cartridge;

	private bool isDataFeedProvider;

	public SqlQueryGenerator(RDMSCartridge cartridge)
	{
		Init(cartridge, isDataFeedProvider: false);
	}

	public SqlQueryGenerator(RDMSCartridge cartridge, bool isDataFeedProvider)
	{
		Init(cartridge, isDataFeedProvider);
	}

	private void Init(RDMSCartridge cartridge, bool isDataFeedProvider)
	{
		this.cartridge = cartridge;
		this.isDataFeedProvider = isDataFeedProvider;
	}

	public string SelectAllQuery(string schemaName, string tableName, int topRows)
	{
		if (isDataFeedProvider)
		{
			return tableName;
		}
		if (string.IsNullOrEmpty(schemaName))
		{
			schemaName = null;
		}
		RDMSTable rDMSTable = new RDMSTable(schemaName, tableName);
		RDMSSelect rDMSSelect = new RDMSSelect();
		RDMSColumn value = new RDMSColumn(rDMSTable, asterisk: true);
		rDMSSelect.Columns.Add(value);
		RDMSFrom rDMSFrom = new RDMSFrom();
		rDMSFrom.Tables.Add(rDMSTable);
		rDMSSelect.RDMSFrom = rDMSFrom;
		RDMSXmlWrapper rDMSXmlWrapper = new RDMSXmlWrapper();
		rDMSXmlWrapper.RDMSSelect = rDMSSelect;
		string text = rDMSXmlWrapper.Translate(cartridge);
		if (topRows != -1)
		{
			text = PrepareTopRows(text, topRows, distinct: false);
		}
		return text;
	}

	public string SelectAllQuery(string schemaName, string tableName)
	{
		return SelectAllQuery(schemaName, tableName, -1);
	}

	public string SelectQuery(string schemaName, string tableName, ReadOnlyCollection<string> columnList, int topRows)
	{
		if (isDataFeedProvider)
		{
			return tableName;
		}
		if (string.IsNullOrEmpty(schemaName))
		{
			schemaName = null;
		}
		if (columnList == null || columnList.Count == 0)
		{
			return SelectAllQuery(schemaName, tableName, topRows);
		}
		RDMSTable rDMSTable = new RDMSTable(schemaName, tableName);
		RDMSSelect rDMSSelect = new RDMSSelect();
		foreach (string column in columnList)
		{
			RDMSColumn rDMSColumn = new RDMSColumn(rDMSTable, column);
			if (rDMSColumn != null)
			{
				rDMSSelect.Columns.Add(rDMSColumn);
			}
		}
		RDMSFrom rDMSFrom = new RDMSFrom();
		rDMSFrom.Tables.Add(rDMSTable);
		rDMSSelect.RDMSFrom = rDMSFrom;
		RDMSXmlWrapper rDMSXmlWrapper = new RDMSXmlWrapper();
		rDMSXmlWrapper.RDMSSelect = rDMSSelect;
		return rDMSXmlWrapper.Translate(cartridge);
	}

	public string SelectQuery(string schemaName, string tableName, ReadOnlyCollection<string> columnList)
	{
		return SelectQuery(schemaName, tableName, columnList, -1);
	}

	public string SelectDistinctQuery(string schemaName, string tableName, string columnName)
	{
		if (string.IsNullOrEmpty(schemaName))
		{
			schemaName = null;
		}
		RDMSTable rDMSTable = new RDMSTable(schemaName, tableName);
		RDMSSelect rDMSSelect = new RDMSSelect();
		rDMSSelect.Distinct = true;
		RDMSColumn value = new RDMSColumn(rDMSTable, columnName);
		rDMSSelect.Columns.Add(value);
		RDMSFrom rDMSFrom = new RDMSFrom();
		rDMSFrom.Tables.Add(rDMSTable);
		rDMSSelect.RDMSFrom = rDMSFrom;
		RDMSXmlWrapper rDMSXmlWrapper = new RDMSXmlWrapper();
		rDMSXmlWrapper.RDMSSelect = rDMSSelect;
		string selectClause = rDMSXmlWrapper.Translate(cartridge);
		return PrepareTopRows(selectClause, 1001, distinct: true);
	}

	private string PrepareTopRows(string selectClause, int topRows, bool distinct)
	{
		if (!isDataFeedProvider)
		{
			selectClause = ((!distinct) ? selectClause.Replace("SELECT", string.Format(CultureInfo.InvariantCulture, "SELECT TOP {0} ", topRows)) : selectClause.Replace(" DISTINCT ", string.Format(CultureInfo.InvariantCulture, "DISTINCT TOP {0} ", topRows)));
		}
		return selectClause;
	}

	public string HandleTopRows(string selectClause, RelationalDataSourceConnection dataSourceConnection)
	{
		if (!isDataFeedProvider)
		{
			if (dataSourceConnection.IsRowNumSupported)
			{
				selectClause = selectClause.Trim();
				Regex regex = new Regex("^SELECT (TOP|DISTINCT TOP) (\\d.+?)", RegexOptions.IgnoreCase);
				Match match = regex.Match(selectClause);
				if (match.Success && int.TryParse(match.Groups[2].Value, out var result))
				{
					selectClause = selectClause.Replace(" TOP " + result, " ");
					selectClause = ((!selectClause.Contains(" WHERE ")) ? (selectClause + " WHERE ROWNUM<=" + result) : (selectClause + " AND ROWNUM<=" + result));
				}
			}
			else if (!dataSourceConnection.IsTopClauseSupported)
			{
				selectClause = selectClause.Trim();
				Regex regex2 = new Regex("^SELECT (TOP|DISTINCT TOP) (\\d.+?)", RegexOptions.IgnoreCase);
				Match match2 = regex2.Match(selectClause);
				if (match2.Success && int.TryParse(match2.Groups[2].Value, out var result2))
				{
					selectClause = selectClause.Replace(" TOP " + result2, " ");
				}
			}
		}
		return selectClause;
	}
}

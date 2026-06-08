using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

public static class CalendarTableUtil
{
	private const string expressionForGettingResidual = "EVALUATE ROW(\"x\", SUMX('{0}', MOD('{0}'[{1}], 1)))";

	private const string calendarAutoDaxFunction = "CalendarAuto()";

	private const string calendarDaxQuery = "Evaluate Calendar(\"{0}\",\"{1}\")";

	private const string calendarColumnNameHtml = "<Row><Cell><Data ss:Type=\"String\">Date</Data></Cell></Row>";

	private const string calendarSingleRowHtml = "<Row><Cell><Data ss:Type=\"DateTime\">{0}</Data></Cell></Row>";

	private const string calendarFullHtmlPattern = "<Table><caption>{0}</caption>{1}</Table>";

	private const string startEndDateQuery = "Evaluate Row(\"Min\", Min('{0}'[{1}]), \"Max\", Max('{0}'[{1}]))";

	public static bool HasTimeStamp(this DataModelingColumn column)
	{
		if (column.IsRowNumber)
		{
			return false;
		}
		DataModelingSandbox sandbox = column.Table.Sandbox;
		try
		{
			using (new GeminiAdomdCommand())
			{
				string commandText = string.Format("EVALUATE ROW(\"x\", SUMX('{0}', MOD('{0}'[{1}], 1)))", column.Table.Name, SandboxNameValidators.EscapeSpecialCharacters(column.Name));
				AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
				try
				{
					if (val.Read())
					{
						double num = Convert.ToDouble(val.GetValue(0));
						return num > 0.0;
					}
					return false;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch (AdomdConnectionException)
		{
			return false;
		}
		catch (AdomdErrorResponseException)
		{
			return false;
		}
	}

	public static bool IsDateTimeColumn(this DataModelingColumn column)
	{
		if (column.DataType == OleDbType.DBTime || column.DataType == OleDbType.DBTimeStamp || column.DataType == OleDbType.Date || column.DataType == OleDbType.DBDate)
		{
			return true;
		}
		return false;
	}

	public static void getStartEndDates(DataModelingSandbox sandbox, string tableName, string columnName, out string startDate, out string endDate)
	{
		startDate = null;
		endDate = null;
		string commandText = string.Format("Evaluate Row(\"Min\", Min('{0}'[{1}]), \"Max\", Max('{0}'[{1}]))", tableName, columnName);
		try
		{
			AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
			try
			{
				val.Read();
				startDate = val.GetValue(0).ToString();
				endDate = val.GetValue(1).ToString();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (AdomdException)
		{
		}
	}

	public static string GetCalendarTableHtmlForPaste(DataModelingSandbox sandbox, string calendarTableName, string from, string to)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Row><Cell><Data ss:Type=\"String\">Date</Data></Cell></Row>");
		string commandText = "Evaluate CalendarAuto()";
		if (from != null && to != null)
		{
			commandText = $"Evaluate Calendar(\"{from}\",\"{to}\")";
		}
		new List<object>();
		try
		{
			AdomdDataReader val = sandbox.AdomdConnectionManager.ExecuteReader(commandText);
			try
			{
				while (val.Read())
				{
					stringBuilder.AppendLine($"<Row><Cell><Data ss:Type=\"DateTime\">{Convert.ToDateTime(val.GetValue(0)).ToString(CultureInfo.GetCultureInfo(1033))}</Data></Cell></Row>");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (FormatException)
		{
			return null;
		}
		catch (AdomdException)
		{
			return null;
		}
		return $"<Table><caption>{calendarTableName}</caption>{stringBuilder.ToString()}</Table>";
	}

	public static string GetCalendarTableHtmlForPaste(DataModelingSandbox sandbox, string calendarTableName)
	{
		return GetCalendarTableHtmlForPaste(sandbox, calendarTableName, null, null);
	}

	private static void CreateMeasuresByTemplate(DataModelingSandbox sandbox, CalendarTableTemplate template, bool suspendImpactOnCreateMeasure, Dictionary<string, string> measureNameMap, DataModelingTable table)
	{
		foreach (CalendarTableTemplate.Measure measure in template.Measures)
		{
			string text = sandbox.NameValidators.MeasureName().MakeValidName(measure.Name, considerBaseName: true);
			if (suspendImpactOnCreateMeasure)
			{
				sandbox.SuspendImpact();
			}
			sandbox.CreateMeasure(text, measure.DAXFormula, table.Name);
			if (suspendImpactOnCreateMeasure)
			{
				sandbox.ResumeImpact();
			}
			if (string.CompareOrdinal(measure.Name, text) != 0)
			{
				measureNameMap.Add(measure.Name, text);
			}
		}
	}

	public static void CreateMeasuresByTemplate(DataModelingSandbox sandbox, CalendarTableTemplate template, string tableName, out Dictionary<string, string> measureNameMap)
	{
		measureNameMap = new Dictionary<string, string>();
		using SandboxTransaction sandboxTransaction = sandbox.CreateTransaction();
		DataModelingTable table = sandbox.Tables[tableName];
		CreateMeasuresByTemplate(sandbox, template, suspendImpactOnCreateMeasure: false, measureNameMap, table);
		sandboxTransaction.Commit();
	}

	public static bool CreateMinimumCalendarTable(DataModelingSandbox sandbox, CalendarTableTemplate template, out Dictionary<string, string> measureNameMap)
	{
		sandbox.EnsureTabularMetadata();
		measureNameMap = new Dictionary<string, string>();
		DataModelingTable dataModelingTable = null;
		string tableName = sandbox.NameValidators.TableName().MakeValidName(template.TableName, considerBaseName: true);
		using (SandboxTransaction sandboxTransaction = sandbox.CreateTransaction())
		{
			string name = sandbox.CreateCalculatedTable(tableName, string.Empty, "CalendarAuto()");
			sandboxTransaction.SaveAndContinue();
			sandbox.Refresh();
			dataModelingTable = sandbox.Tables[name];
			CreateMeasuresByTemplate(sandbox, template, suspendImpactOnCreateMeasure: true, measureNameMap, dataModelingTable);
			sandboxTransaction.Commit();
		}
		return true;
	}

	public static void PrepareCalendarTableCalcColumns(string dateColumnName, CalendarTableTemplate template, out IList<int> colIndices, out IList<string> names, out IList<string> expressions, out IList<int> displayIndices, Dictionary<string, string> measureNameMap)
	{
		colIndices = new List<int>();
		names = new List<string>();
		expressions = new List<string>();
		displayIndices = new List<int>();
		int num = 1;
		foreach (CalendarTableTemplate.Column column in template.Columns)
		{
			colIndices.Add(num);
			displayIndices.Add(num);
			names.Add(column.Name);
			expressions.Add(FixCalculatedColumnExpression(column.DAXFormula, dateColumnName, measureNameMap));
			num++;
		}
	}

	public static void CreateHierarchies(DataModelingTable table, string dateColumnName, CalendarTableTemplate template)
	{
		table.Hierarchies.SuspendUpdate();
		foreach (CalendarTableTemplate.Hierarchy hierarchy in template.Hierarchies)
		{
			table.CreateHierarchy(hierarchy.Name, hierarchy.Levels.Select((CalendarTableTemplate.HierarchyLevel l) => l.Name), hierarchy.Levels.Select((CalendarTableTemplate.HierarchyLevel l) => ResolveColumnName(l.ColumnName, dateColumnName)));
		}
		table.Hierarchies.ResumeUpdate();
	}

	public static string ResolveColumnName(string columnName, string dateColumnName)
	{
		return SandboxNameValidators.EscapeSpecialCharacters(columnName.Replace(CalendarTableTemplate.DateColumnNameToken, dateColumnName));
	}

	public static CalendarTableTemplate GetTemplateFromCalendarTable(DataModelingTable table)
	{
		return GetTemplateFromCalendarTable(table, isCalculatedCalendarTable: true);
	}

	public static CalendarTableTemplate GetTemplateFromStaticCalendarTable(DataModelingTable table)
	{
		return GetTemplateFromCalendarTable(table, isCalculatedCalendarTable: false);
	}

	public static CalendarTableTemplate GetTemplateFromCalendarTable(DataModelingTable table, bool isCalculatedCalendarTable)
	{
		CalendarTableTemplate calendarTableTemplate = new CalendarTableTemplate();
		string dateColumnName = GetDateColumnName(table, isCalculatedCalendarTable);
		calendarTableTemplate.TableName = table.Name;
		foreach (DataModelingMeasure measure in table.Measures)
		{
			calendarTableTemplate.Measures.Add(new CalendarTableTemplate.Measure
			{
				Name = ((IDataModelingObject)measure).Name,
				DAXFormula = PlaceToken(((IDataModelingMeasure)measure).Formula, dateColumnName, CalendarTableTemplate.DateColumnNameToken),
				Description = ((IDataModelingObject)measure).Description
			});
		}
		foreach (DataModelingColumn column in table.Columns)
		{
			if (column.IsCalculated)
			{
				calendarTableTemplate.Columns.Add(new CalendarTableTemplate.Column
				{
					Name = column.Name,
					DAXFormula = PlaceToken(column.Expression, dateColumnName, CalendarTableTemplate.DateColumnNameToken),
					SortByColumn = column.SortByColumnName,
					Hidden = column.IsPrivate
				});
			}
		}
		foreach (DataModelingHierarchy hierarchy in table.Hierarchies)
		{
			calendarTableTemplate.Hierarchies.Add(CreateTemplateHierarchy(dateColumnName, hierarchy));
		}
		return calendarTableTemplate;
	}

	public static bool HasCalendarTable(this DataModelingSandbox sandbox)
	{
		return sandbox.HasCalendarTable(isCalculatedCalendarTable: true);
	}

	public static bool HasStaticCalendarTable(this DataModelingSandbox sandbox)
	{
		return sandbox.HasCalendarTable(isCalculatedCalendarTable: false);
	}

	public static bool HasCalendarTable(this DataModelingSandbox sandbox, bool isCalculatedCalendarTable)
	{
		return sandbox.Tables.Any((DataModelingTable t) => t.IsCalendarTable(isCalculatedCalendarTable));
	}

	public static bool HasTableWithTimeStamp(this DataModelingSandbox sandbox)
	{
		return sandbox.Tables.Any((DataModelingTable t) => t.Columns.Any((DataModelingColumn c) => c.HasTimeStamp()));
	}

	public static bool HasTableWithNormalDateTimeColumn(this DataModelingSandbox sandbox)
	{
		return sandbox.Tables.Any((DataModelingTable t) => t.Columns.Any((DataModelingColumn c) => !c.IsSpecialColumn && c.IsDateTimeColumn()));
	}

	public static bool IsCalendarTable(this DataModelingTable table)
	{
		return table.IsCalendarTable(isCalculatedCalendarTable: true);
	}

	public static bool IsStaticCalendarTable(this DataModelingTable table)
	{
		return table.IsCalendarTable(isCalculatedCalendarTable: false);
	}

	public static bool IsCalendarTable(this DataModelingTable table, bool isCalculatedCalendarTable)
	{
		if (isCalculatedCalendarTable)
		{
			if (table.IsCalculated)
			{
				return string.CompareOrdinal(table.QueryForCalculatedTable, "CalendarAuto()") == 0;
			}
			return false;
		}
		if (table.Type != DataModelingTableType.Date)
		{
			return false;
		}
		IEnumerable<DataModelingColumn> source = table.Columns.Where((DataModelingColumn col) => !col.IsSpecialColumn);
		if (source.Count() != 1)
		{
			return false;
		}
		DataModelingColumn dataModelingColumn = source.ElementAt(0);
		if (dataModelingColumn.IsPrimaryKey)
		{
			return dataModelingColumn.IsDateTimeColumn();
		}
		return false;
	}

	private static string GetDateColumnName(DataModelingTable table, bool isCalculatedCalendarTable)
	{
		foreach (DataModelingColumn column in table.Columns)
		{
			if (!column.IsRowNumber)
			{
				if (isCalculatedCalendarTable && column.IsCalculatedTableNormalColumn)
				{
					return column.Name;
				}
				if (!isCalculatedCalendarTable && !column.IsCalculated && column.IsDateTimeColumn())
				{
					return column.Name;
				}
			}
		}
		throw new ArgumentException("The calendar table does not have date column");
	}

	private static string PlaceToken(string formula, string columnName, string token)
	{
		return formula.Replace($"[{SandboxNameValidators.EscapeSpecialCharacters(columnName)}]", $"[{token}]");
	}

	private static CalendarTableTemplate.Hierarchy CreateTemplateHierarchy(string dateColumnName, DataModelingHierarchy hierarchy)
	{
		CalendarTableTemplate.Hierarchy hierarchy2 = new CalendarTableTemplate.Hierarchy(hierarchy.Name);
		foreach (DataModelingHierarchyLevel level in hierarchy.Levels)
		{
			if (string.CompareOrdinal(dateColumnName, level.ColumnRef.ColumnName) == 0)
			{
				hierarchy2.Levels.Add(new CalendarTableTemplate.HierarchyLevel(level.Name, CalendarTableTemplate.DateColumnNameToken));
			}
			else
			{
				hierarchy2.Levels.Add(new CalendarTableTemplate.HierarchyLevel(level.Name, level.ColumnRef.ColumnName));
			}
		}
		return hierarchy2;
	}

	private static string FixCalculatedColumnExpression(string expression, string dateColumnName, Dictionary<string, string> measureNameMap)
	{
		expression = expression.Replace(CalendarTableTemplate.DateColumnNameToken, SandboxNameValidators.EscapeSpecialCharacters(dateColumnName));
		if (measureNameMap != null)
		{
			foreach (string key in measureNameMap.Keys)
			{
				string text = $"[{SandboxNameValidators.EscapeSpecialCharacters(key)}]";
				string newValue = $"[{SandboxNameValidators.EscapeSpecialCharacters(measureNameMap[key])}]";
				if (expression.Contains(text))
				{
					expression = expression.Replace(text, newValue);
				}
			}
		}
		return expression;
	}
}

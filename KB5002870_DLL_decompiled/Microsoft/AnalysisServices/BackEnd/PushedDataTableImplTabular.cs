using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class PushedDataTableImplTabular : PushedDataTableImpl
{
	private class RowsetColumnInfo : IComparable
	{
		public string RowsetColumn;

		public DataModelingColumnTabular Column;

		int IComparable.CompareTo(object obj)
		{
			RowsetColumnInfo rowsetColumnInfo = (RowsetColumnInfo)obj;
			int length = RowsetColumn.Length;
			int length2 = rowsetColumnInfo.RowsetColumn.Length;
			if (length != length2)
			{
				return length.CompareTo(length2);
			}
			return string.CompareOrdinal(RowsetColumn, rowsetColumnInfo.RowsetColumn);
		}
	}

	private class XLXMLParser
	{
		private readonly MarkupReader reader;

		public XLXMLParser(string xml)
		{
			reader = new MarkupReader(xml, 0);
		}

		public bool ParseElementBegin(string name)
		{
			bool result = false;
			MarkupTag markupTag = reader.ReadNext();
			if (markupTag != null)
			{
				Util.Verify(string.Equals(markupTag.Name, name, StringComparison.OrdinalIgnoreCase) && markupTag.Type == MarkupTagType.Element);
				result = true;
			}
			return result;
		}

		public void ParseElementEnd(string name)
		{
			MarkupTag markupTag = reader.ReadNext();
			Util.Verify(string.Equals(markupTag.Name, name, StringComparison.OrdinalIgnoreCase) && markupTag.Type == MarkupTagType.CloseTag);
		}

		public string ParseElementText(string name)
		{
			ParseElementBegin(name);
			MarkupTag markupTag = reader.ReadNext();
			Util.Verify(markupTag.Type == MarkupTagType.Text);
			int startPosition = markupTag.StartPosition;
			int endPosition = markupTag.EndPosition;
			string result = reader.text.Substring(startPosition, endPosition - startPosition + 1);
			ParseElementEnd(name);
			return result;
		}
	}

	private DataModelingSandboxTabular SandboxImpl => (DataModelingSandboxTabular)base.Sandbox.Impl;

	public PushedDataTableImplTabular(PushedDataTable parent)
		: base(parent)
	{
	}

	internal override void CreateTable(CreateTableParameters parameters)
	{
		try
		{
			string query = CreateDaxExpression(parameters, ((Database)SandboxImpl.Database).Language);
			base.Sandbox.CreateCalculatedTable(parameters.tableName, string.Empty, query);
		}
		catch (StorageOperationCancelledException)
		{
			throw;
		}
		catch (Exception innerException)
		{
			throw new StorageException(StorageSR.PastingDataFailed, innerException);
		}
		base.Sandbox.RequireProcessRecalc();
		base.Sandbox.RequireSandboxRefresh();
	}

	internal static string CreateDaxExpression(CreateTableParameters parameters, int dbLanguage)
	{
		parameters.pushedDataInfo.TableID = parameters.tableName;
		parameters.pushedDataInfo.TableName = parameters.tableName;
		if (parameters.pushedDataInfo.ColumnInfoList == null)
		{
			parameters.pushedDataInfo.ColumnInfoList = new List<DataModelingColumnInfo>();
			string[] columnNames = parameters.columnNames;
			foreach (string name in columnNames)
			{
				DataModelingColumnInfo dataModelingColumnInfo = new DataModelingColumnInfo();
				dataModelingColumnInfo.Name = name;
				dataModelingColumnInfo.DataTypeDetectionNeeded = true;
				parameters.pushedDataInfo.ColumnInfoList.Add(dataModelingColumnInfo);
			}
		}
		object[][] nextChunkOfRows = parameters.pushedDataSource.GetNextChunkOfRows(200);
		OleDbType[] array = null;
		if (parameters.pushedDataInfo.ColumnInfoList.Any((DataModelingColumnInfo c) => c.DataTypeDetectionNeeded))
		{
			array = parameters.pushedDataSource.GetSuggestedColumnDataTypes();
		}
		if (array == null)
		{
			array = parameters.columnTypes;
		}
		StringBuilder daxExpression = new StringBuilder("DataTable(");
		CreateDaxExpressionColumnNamesAndTypes(ref daxExpression, parameters.columnNames, array);
		if (nextChunkOfRows == null)
		{
			int count = parameters.pushedDataInfo.ColumnInfoList.Count;
			daxExpression.AppendLine("{{");
			for (int num = 0; num < count - 1; num++)
			{
				daxExpression.Append(",");
			}
			daxExpression.Append("}}" + Environment.NewLine + ")");
		}
		else
		{
			daxExpression.AppendLine("{");
			int num2 = nextChunkOfRows.Length;
			for (int num3 = 0; num3 < num2; num3++)
			{
				daxExpression.Append("\t");
				AppendDaxExpressionRow(ref daxExpression, nextChunkOfRows[num3], array, dbLanguage);
				if (num3 != num2 - 1)
				{
					daxExpression.Append(",");
				}
				daxExpression.AppendLine();
			}
			daxExpression.Append("}" + Environment.NewLine + ")");
		}
		return daxExpression.ToString();
	}

	internal static void CreateDaxExpressionColumnNamesAndTypes(ref StringBuilder daxExpression, string[] columnNames, OleDbType[] columnDataTypes)
	{
		for (int i = 0; i < columnNames.Length; i++)
		{
			string empty = string.Empty;
			switch (columnDataTypes[i])
			{
			case OleDbType.BigInt:
				empty = "INTEGER";
				break;
			case OleDbType.Date:
				empty = "DATETIME";
				break;
			case OleDbType.Double:
			case OleDbType.Currency:
			case OleDbType.Boolean:
				empty = columnDataTypes[i].ToString().ToUpper();
				break;
			default:
				empty = "STRING";
				break;
			}
			daxExpression.Append("\"" + columnNames[i].Replace("\"", "\"\"") + "\", " + empty + "," + Environment.NewLine);
		}
	}

	internal static void AppendDaxExpressionRow(ref StringBuilder daxExpression, object[] dataRow, OleDbType[] columnDataTypes, int dbLanguage)
	{
		int num = dataRow.Length;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(dbLanguage);
		daxExpression.Append("{");
		for (int i = 0; i < num; i++)
		{
			string value = string.Empty;
			try
			{
				if (dataRow[i] != null && !string.IsNullOrEmpty(dataRow[i].ToString()))
				{
					switch (columnDataTypes[i])
					{
					case OleDbType.WChar:
						value = "\"" + dataRow[i].ToString().Replace("\"", "\"\"") + "\"";
						break;
					case OleDbType.Date:
						value = "\"" + Convert.ToDateTime(dataRow[i]).ToString(cultureInfo) + "\"";
						break;
					case OleDbType.Boolean:
						value = Convert.ToBoolean(dataRow[i]).ToString(invariantCulture);
						break;
					case OleDbType.Double:
						value = Convert.ToDouble(dataRow[i]).ToString("G17", invariantCulture);
						break;
					case OleDbType.BigInt:
						value = Convert.ToInt64(dataRow[i]).ToString(invariantCulture);
						break;
					case OleDbType.Currency:
					{
						decimal result = 0m;
						value = ((!decimal.TryParse((string)dataRow[i], NumberStyles.Currency, cultureInfo, out result)) ? Convert.ToDecimal(dataRow[i]).ToString(invariantCulture) : result.ToString(invariantCulture));
						break;
					}
					default:
						value = Convert.ToString(dataRow[i], invariantCulture);
						break;
					}
				}
			}
			catch (InvalidCastException)
			{
				value = "\"" + Convert.ToString(dataRow[i], invariantCulture).Replace("\"", "\"\"") + "\"";
			}
			daxExpression.Append(value);
			if (i != num - 1)
			{
				daxExpression.Append(",");
			}
		}
		daxExpression.Append("}");
	}

	internal override void ConvertPastedTablesToMetadataEmbedding(out List<DataModelingTable> truncatedTables)
	{
		throw new TabularNotImplementedException("ConvertPastedTablesToMetadataEmbedding");
	}

	internal override void PushData(DataModelingTable table, PushedDataSource pushedDataSource, PushedDataInfo pushedDataInfo, Dictionary<string, int> newColumnOrderMap)
	{
		throw new TabularNotImplementedException("PushData");
	}

	internal static DataColumn CreateColumn(string name, OleDbType type, FormatInformation formatInfo, int dbCompatLevel = 1103)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		DataColumn val = new DataColumn();
		((NamedMetadataObject)val).Name = name;
		((Column)val).DataType = DatabaseModelUtil.ConvertToDataType(type);
		DataColumn val2 = val;
		if (formatInfo != null)
		{
			ApplyFormatInfo((Column)(object)val2, type, formatInfo, dbCompatLevel);
		}
		return val2;
	}

	internal static void SetShortColumnIdAnnotation(Column column, string value)
	{
		((NamedMetadataObjectCollection<Annotation, Column>)(object)column.Annotations).SetAnnotationValue<Column>("ShortColumnId", value);
	}

	private static void ApplyFormatInfo(Column column, OleDbType type, FormatInformation formatInfo, int dbCompatLevel = 1103)
	{
		BasicDataType basicDataType = DataModelingColumn.OleDbTypeToBasicDataType(type);
		if (!FormattingUtils.IsValidFormatting(basicDataType, formatInfo.Format, dbCompatLevel))
		{
			formatInfo = FormattingUtils.GetDefaultFormatInformationByType(basicDataType);
		}
		DataModelingColumnTabular.ApplyFormatting(column, formatInfo);
	}

	internal override void CreateLinkedTable(CreateTableParameters parameters, out string[] columnIDs)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		Table val = new Table();
		((NamedMetadataObject)val).Name = parameters.tableName;
		Table val2 = val;
		parameters.pushedDataInfo.TableID = parameters.tableName;
		parameters.pushedDataInfo.TableName = parameters.tableName;
		if (parameters.pushedDataInfo.ColumnInfoList == null)
		{
			parameters.pushedDataInfo.ColumnInfoList = new List<DataModelingColumnInfo>();
		}
		columnIDs = new string[parameters.columnNames.Length];
		for (int i = 0; i < parameters.columnNames.Length; i++)
		{
			DataColumn val3 = CreateColumn(parameters.columnNames[i], parameters.columnTypes[i], null);
			val3.SourceColumn = parameters.columnNames[i];
			DataModelingColumnInfo dataModelingColumnInfo = new DataModelingColumnInfo();
			dataModelingColumnInfo.Name = ((NamedMetadataObject)val3).Name;
			dataModelingColumnInfo.DataTypeDetectionNeeded = true;
			SetShortColumnIdAnnotation((Column)(object)val3, PushedDataTable.CreateExcelColumnName(i));
			((MetadataObjectCollection<Column, Table>)(object)val2.Columns).Add((Column)(object)val3);
			parameters.pushedDataInfo.ColumnInfoList.Add(dataModelingColumnInfo);
			columnIDs[i] = ((NamedMetadataObject)val3).Name;
		}
		PartitionCollection partitions = val2.Partitions;
		Partition val4 = new Partition();
		((NamedMetadataObject)val4).Name = ((NamedMetadataObject)val2).Name;
		((MetadataObjectCollection<Partition, Table>)(object)partitions).Add(val4);
		Model model = SandboxImpl.Model;
		((MetadataObjectCollection<Table, Model>)(object)model.Tables).Add(val2);
		model.SaveChanges();
	}

	internal override void PushDataForExcel(DataModelingTable table, string xml, bool lastChunk)
	{
		List<string> list = new List<string>();
		List<Type> list2 = new List<Type>();
		List<RowsetColumnInfo> list3 = new List<RowsetColumnInfo>();
		foreach (DataModelingColumnTabular column in table.Columns)
		{
			if (!column.IsSpecialColumn)
			{
				RowsetColumnInfo rowsetColumnInfo = new RowsetColumnInfo();
				rowsetColumnInfo.Column = column;
				rowsetColumnInfo.RowsetColumn = PushedDataTable.GetShortColumnId(column);
				RowsetColumnInfo rowsetColumnInfo2 = rowsetColumnInfo;
				Util.DebugVerify(!string.IsNullOrEmpty(rowsetColumnInfo2.RowsetColumn), "Refresh/pushed data code must set these annotations");
				list3.Add(rowsetColumnInfo2);
			}
		}
		list3.Sort();
		foreach (RowsetColumnInfo item in list3)
		{
			list.Add(item.Column.Name);
			list2.Add(StorageUtility.ConvertColumnType(item.Column.DataType));
		}
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(((Database)SandboxImpl.Database).Language);
		XLXMLParser xLXMLParser = new XLXMLParser(xml);
		List<object[]> list4 = new List<object[]>();
		while (xLXMLParser.ParseElementBegin("row"))
		{
			object[] array = new object[list3.Count];
			for (int i = 0; i < array.Length; i++)
			{
				object obj = xLXMLParser.ParseElementText(PushedDataTable.CreateExcelColumnName(i));
				if (list2[i] == typeof(DateTime))
				{
					obj = Convert.ToDateTime(obj).ToString(cultureInfo);
				}
				array[i] = obj;
			}
			xLXMLParser.ParseElementEnd("row");
			list4.Add(array);
		}
		Partition part = ((MetadataObjectCollection<Partition, Table>)(object)((DataModelingTableTabular)table).Table.Partitions)[0];
		PushedDataTabular pushedDataTabular = new PushedDataTabular(part);
		pushedDataTabular.SendChunk(list, list2, list4, lastChunk, (RefreshType)4);
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services;

internal sealed class RecordsetUtilities
{
	internal const string DateTimeFormatSpecifier = "s";

	internal const string TimeSpanFormatSpecifier = "c";

	internal static void GetRecordSetFromDataView(DataView dataView, SharedDataBaseInfo dataBaseInfo, IDictionary<string, FieldSchema> fieldSchemas, Recordset recordset)
	{
		if (dataView == null)
		{
			return;
		}
		if (dataBaseInfo.FetchSchema && dataView.Table != null && dataView.Table.Columns != null && dataView.Table.Columns.Count > 0)
		{
			FieldSchema[] array = new FieldSchema[dataView.Table.Columns.Count];
			FormatInfo[][] array2 = new FormatInfo[dataView.Table.Columns.Count][];
			for (int i = 0; i < dataView.Table.Columns.Count; i++)
			{
				if (fieldSchemas.ContainsKey(dataView.Table.Columns[i].ColumnName))
				{
					array[i] = fieldSchemas[dataView.Table.Columns[i].ColumnName];
				}
				else
				{
					array[i] = new FieldSchema();
					array[i].ColumnName = dataView.Table.Columns[i].ColumnName;
				}
				int fieldIndexFromDataBaseInfoFieldNames = GetFieldIndexFromDataBaseInfoFieldNames(dataBaseInfo.FieldNames, dataView.Table.Columns[i].ColumnName);
				if (fieldIndexFromDataBaseInfoFieldNames > -1)
				{
					array2[i] = dataBaseInfo.FormatInfos[fieldIndexFromDataBaseInfoFieldNames];
				}
			}
			recordset.Fields = array;
			dataBaseInfo.FormatInfos = array2;
		}
		ConvertDataTable(dataView.Table, dataBaseInfo, recordset);
		recordset.FormatInfos = dataBaseInfo.FormatInfos;
	}

	private static int GetFieldIndexFromDataBaseInfoFieldNames(string[] fieldNames, string fieldName)
	{
		for (int i = 0; i < fieldNames.Length; i++)
		{
			if (fieldName == fieldNames[i])
			{
				return i;
			}
		}
		return -1;
	}

	internal static void ConvertDataTable(DataTable table, SharedDataBaseInfo dbi, Recordset rs)
	{
		string[] fieldNames = dbi.FieldNames;
		FormatInfo[][] formatInfos = dbi.FormatInfos;
		object[][] array = null;
		string[][][] array2 = null;
		bool flag = formatInfos != null;
		RecordStatus[] array3 = null;
		if (table != null && table.Columns != null)
		{
			int count = table.Columns.Count;
			int num = 0;
			if (flag)
			{
				array2 = new string[table.DefaultView.Count][][];
			}
			array = new object[table.DefaultView.Count][];
			if (table.HasErrors)
			{
				array3 = new RecordStatus[array.Length];
			}
			FormattingUtilities.FormatValue[] array4 = FormattingUtilities.PrepareFormatting(table, dbi);
			for (int i = 0; i < table.DefaultView.Count; i++)
			{
				object[] array5 = (array[i + num] = new object[count]);
				if (flag)
				{
					array2[i] = new string[count][];
				}
				DataRowView dataRowView = table.DefaultView[i];
				if (dataRowView == null)
				{
					continue;
				}
				for (int j = 0; j < count; j++)
				{
					int num2 = ((fieldNames == null) ? j : (table.Columns[j]?.Ordinal ?? (-1)));
					if (num2 >= 0)
					{
						array5[j] = ((dataRowView[num2] == DBNull.Value) ? null : dataRowView[num2]);
						if (flag)
						{
							array2[i][j] = FormattingUtilities.FormatValues((array4.Length > j) ? array4[j] : null, (formatInfos.Length > j) ? formatInfos[j] : null, array5[j]);
						}
						if (array5[j] is DateTime)
						{
							array5[j] = ((DateTime)array5[j]).ToString("s", CultureInfo.InvariantCulture);
						}
						else if (array5[j] is TimeSpan)
						{
							array5[j] = ((TimeSpan)array5[j]).ToString("c", CultureInfo.InvariantCulture);
						}
					}
				}
				if (dataRowView.Row.HasErrors)
				{
					array3[i + num] = ((dataRowView.Row.RowError == "#Deleted") ? RecordStatus.Deleted : RecordStatus.Error);
				}
			}
		}
		rs.Values = array;
		rs.RecordStatuses = array3;
		rs.Localized = array2;
		rs.FormatInfos = dbi.FormatInfos;
	}
}

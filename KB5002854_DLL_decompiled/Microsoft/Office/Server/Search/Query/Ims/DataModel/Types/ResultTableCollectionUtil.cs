using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

public static class ResultTableCollectionUtil
{
	private const string ResultTableItems = "Items";

	private static readonly HashSet<string> EmptySet = new HashSet<string>();

	public static ResultTable CreateFromRecords(IEnumerable<IRecord> records, string tableType, bool isTotalRowsExact, int timeZoneId, int? totalHits, int? totalHitsIncludingDuplicates, IRecordTypeDescriptor descriptor = null, bool addIfEmpty = true, HashSet<string> filteredProperties = null)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		if (filteredProperties == null)
		{
			filteredProperties = EmptySet;
		}
		DataTable dataTable = new DataTable("Items");
		bool flag = false;
		int num = 0;
		foreach (IRecord record in records)
		{
			if (!flag)
			{
				InitializeTable(record, dataTable, filteredProperties);
				flag = true;
			}
			DataRow row = dataTable.NewRow();
			SetRowData(row, record, filteredProperties);
			dataTable.Rows.Add(row);
			num++;
		}
		if (!flag && !addIfEmpty)
		{
			return null;
		}
		if (!flag)
		{
			InitializedMinimalTable(dataTable, descriptor, filteredProperties);
		}
		ResultTable val;
		if (totalHits.HasValue)
		{
			val = new ResultTable(dataTable, tableType, num, totalHits.Value, isTotalRowsExact, timeZoneId);
			if (totalHitsIncludingDuplicates.HasValue)
			{
				val.TotalRowsIncludingDuplicates = totalHitsIncludingDuplicates.Value;
			}
		}
		else
		{
			val = new ResultTable(dataTable, tableType, num, 0, isTotalRowsExact, timeZoneId);
		}
		return val;
	}

	private static void InitializedMinimalTable(DataTable table, IRecordTypeDescriptor descriptor, HashSet<string> filteredProperties)
	{
		if (descriptor == null)
		{
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = Type.GetType("System.String");
			dataColumn.ColumnName = "Title";
			dataColumn.ReadOnly = true;
			dataColumn.Unique = false;
			DataColumn column = dataColumn;
			table.Columns.Add(column);
			return;
		}
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)descriptor)
		{
			if (!filteredProperties.Contains(item.Name))
			{
				AddNewColumn(table, item.Type, item.Name);
			}
		}
	}

	private static void SetRowData(DataRow row, IRecord record, HashSet<string> filteredProperties)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < ((IFieldTuple)record).Count; i++)
		{
			string text = record.Descriptor.Type.Name(i);
			if (!filteredProperties.Contains(text))
			{
				AddFieldToRow(row, ((IFieldTuple)record)[i], text, hashSet);
			}
		}
		if (!hashSet.Contains("OriginalPath") || !hashSet.Contains("Path"))
		{
			return;
		}
		string columnName = string.Empty;
		string columnName2 = string.Empty;
		foreach (string item in hashSet)
		{
			if ("OriginalPath".Equals(item, StringComparison.OrdinalIgnoreCase))
			{
				columnName = item;
			}
			else if ("Path".Equals(item, StringComparison.OrdinalIgnoreCase))
			{
				columnName2 = item;
			}
		}
		row[columnName2] = row[columnName];
	}

	private static void AddFieldToRow(DataRow row, IField field, string fieldName, HashSet<string> alreadyAddedFields)
	{
		IBucketField val = (IBucketField)(object)((field is IBucketField) ? field : null);
		if (val != null)
		{
			for (int i = 0; i < val.FieldCount; i++)
			{
				if (!alreadyAddedFields.Contains(val.Name(i)))
				{
					AddFieldToRow(row, val[i], val.Name(i), alreadyAddedFields);
				}
				else
				{
					AddFieldToRow(row, val[i], "bucket_" + val.Name(i), alreadyAddedFields);
				}
			}
		}
		else if (!alreadyAddedFields.Contains(fieldName))
		{
			AssignFieldValue(field, row, fieldName);
			alreadyAddedFields.Add(fieldName);
		}
	}

	private static void AssignFieldValue(IField field, DataRow row, string fieldName)
	{
		if (field.Value == null)
		{
			row[fieldName] = DBNull.Value;
		}
		IListField val = (IListField)(object)((field is IListField) ? field : null);
		if (val != null)
		{
			row[fieldName] = EncodeListField(val);
		}
		else
		{
			row[fieldName] = field.Value ?? DBNull.Value;
		}
	}

	private static object EncodeListField(IListField listField)
	{
		if (listField.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < listField.Count; i++)
		{
			stringBuilder.Append(listField[i].Value).Append(";");
		}
		return stringBuilder.ToString(0, stringBuilder.Length - 1);
	}

	private static void InitializeTable(IRecord record, DataTable table, HashSet<string> filteredProperties)
	{
		IRecordTypeDescriptor type = record.Descriptor.Type;
		if (type.Count <= 0)
		{
			InitializedMinimalTable(table, record.Descriptor.Type, filteredProperties);
			return;
		}
		foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)type)
		{
			AddNewColumn(table, ((IFieldTuple)record)[item.Position], item.Name, filteredProperties);
		}
	}

	private static void AddNewColumn(DataTable table, ITypeDescriptor fieldDescriptor, string fieldName)
	{
		if (fieldDescriptor is StringType)
		{
			DataColumn dataColumn = new DataColumn(fieldName);
			dataColumn.DataType = typeof(string);
			DataColumn column = dataColumn;
			table.Columns.Add(column);
		}
		else if (fieldDescriptor is Int32Type)
		{
			DataColumn dataColumn2 = new DataColumn(fieldName);
			dataColumn2.DataType = typeof(int);
			DataColumn column2 = dataColumn2;
			table.Columns.Add(column2);
		}
		else if (fieldDescriptor is Int64Type)
		{
			DataColumn dataColumn3 = new DataColumn(fieldName);
			dataColumn3.DataType = typeof(long);
			DataColumn column3 = dataColumn3;
			table.Columns.Add(column3);
		}
		else if (fieldDescriptor is BooleanType)
		{
			DataColumn dataColumn4 = new DataColumn(fieldName);
			dataColumn4.DataType = typeof(bool);
			DataColumn column4 = dataColumn4;
			table.Columns.Add(column4);
		}
		else if (fieldDescriptor is DateTimeType)
		{
			DataColumn dataColumn5 = new DataColumn(fieldName);
			dataColumn5.DataType = typeof(DateTime);
			DataColumn dataColumn6 = dataColumn5;
			dataColumn6.DateTimeMode = DataSetDateTime.Utc;
			table.Columns.Add(dataColumn6);
		}
		else if (fieldDescriptor is DecimalType)
		{
			DataColumn dataColumn7 = new DataColumn(fieldName);
			dataColumn7.DataType = typeof(decimal);
			DataColumn column5 = dataColumn7;
			table.Columns.Add(column5);
		}
		else if (fieldDescriptor is DoubleType)
		{
			DataColumn dataColumn8 = new DataColumn(fieldName);
			dataColumn8.DataType = typeof(double);
			DataColumn column6 = dataColumn8;
			table.Columns.Add(column6);
		}
		else if (fieldDescriptor is BlobType)
		{
			DataColumn dataColumn9 = new DataColumn(fieldName);
			dataColumn9.DataType = typeof(byte[]);
			DataColumn column7 = dataColumn9;
			table.Columns.Add(column7);
		}
		else if (fieldDescriptor is GuidType)
		{
			DataColumn dataColumn10 = new DataColumn(fieldName);
			dataColumn10.DataType = typeof(Guid);
			DataColumn column8 = dataColumn10;
			table.Columns.Add(column8);
		}
		else if (fieldDescriptor is ListType)
		{
			DataColumn dataColumn11 = new DataColumn(fieldName);
			dataColumn11.DataType = typeof(string);
			DataColumn column9 = dataColumn11;
			table.Columns.Add(column9);
		}
	}

	private static void AddNewColumn(DataTable table, IField field, string fieldName, HashSet<string> filteredProperties)
	{
		IBucketField val = (IBucketField)(object)((field is IBucketField) ? field : null);
		if (filteredProperties.Contains(fieldName))
		{
			return;
		}
		if (val != null)
		{
			for (int i = 0; i < val.FieldCount; i++)
			{
				if (!table.Columns.Contains(val.Name(i)))
				{
					AddNewColumn(table, val[i], val.Name(i), filteredProperties);
				}
				else
				{
					AddNewColumn(table, val[i], "bucket_" + val.Name(i), filteredProperties);
				}
			}
		}
		else
		{
			if (table.Columns.Contains(fieldName))
			{
				return;
			}
			IStringField val2 = (IStringField)(object)((field is IStringField) ? field : null);
			if (val2 != null)
			{
				DataColumn dataColumn = new DataColumn(fieldName);
				dataColumn.DataType = typeof(string);
				DataColumn column = dataColumn;
				table.Columns.Add(column);
				return;
			}
			IInt32Field val3 = (IInt32Field)(object)((field is IInt32Field) ? field : null);
			if (val3 != null)
			{
				DataColumn dataColumn2 = new DataColumn(fieldName);
				dataColumn2.DataType = typeof(int);
				DataColumn column2 = dataColumn2;
				table.Columns.Add(column2);
				return;
			}
			IInt64Field val4 = (IInt64Field)(object)((field is IInt64Field) ? field : null);
			if (val4 != null)
			{
				DataColumn dataColumn3 = new DataColumn(fieldName);
				dataColumn3.DataType = typeof(long);
				DataColumn column3 = dataColumn3;
				table.Columns.Add(column3);
				return;
			}
			IBooleanField val5 = (IBooleanField)(object)((field is IBooleanField) ? field : null);
			if (val5 != null)
			{
				DataColumn dataColumn4 = new DataColumn(fieldName);
				dataColumn4.DataType = typeof(bool);
				DataColumn column4 = dataColumn4;
				table.Columns.Add(column4);
				return;
			}
			IDateTimeField val6 = (IDateTimeField)(object)((field is IDateTimeField) ? field : null);
			if (val6 != null)
			{
				DataColumn dataColumn5 = new DataColumn(fieldName);
				dataColumn5.DataType = typeof(DateTime);
				DataColumn dataColumn6 = dataColumn5;
				dataColumn6.DateTimeMode = DataSetDateTime.Utc;
				table.Columns.Add(dataColumn6);
				return;
			}
			IDoubleField val7 = (IDoubleField)(object)((field is IDoubleField) ? field : null);
			if (val7 != null)
			{
				DataColumn dataColumn7 = new DataColumn(fieldName);
				dataColumn7.DataType = typeof(double);
				DataColumn column5 = dataColumn7;
				table.Columns.Add(column5);
				return;
			}
			IDecimalField val8 = (IDecimalField)(object)((field is IDecimalField) ? field : null);
			if (val8 != null)
			{
				DataColumn dataColumn8 = new DataColumn(fieldName);
				dataColumn8.DataType = typeof(decimal);
				DataColumn column6 = dataColumn8;
				table.Columns.Add(column6);
				return;
			}
			IBlobField val9 = (IBlobField)(object)((field is IBlobField) ? field : null);
			if (val9 != null)
			{
				DataColumn dataColumn9 = new DataColumn(fieldName);
				dataColumn9.DataType = typeof(byte[]);
				DataColumn column7 = dataColumn9;
				table.Columns.Add(column7);
				return;
			}
			IGuidField val10 = (IGuidField)(object)((field is IGuidField) ? field : null);
			if (val10 != null)
			{
				DataColumn dataColumn10 = new DataColumn(fieldName);
				dataColumn10.DataType = typeof(Guid);
				DataColumn column8 = dataColumn10;
				table.Columns.Add(column8);
				return;
			}
			IListField val11 = (IListField)(object)((field is IListField) ? field : null);
			if (val11 != null)
			{
				DataColumn dataColumn11 = new DataColumn(fieldName);
				dataColumn11.DataType = typeof(string);
				DataColumn column9 = dataColumn11;
				table.Columns.Add(column9);
			}
		}
	}
}

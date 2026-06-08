using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.Library;

public static class PSDBUtility
{
	private const int GUID_TEXT_LENGTH = 36;

	private const char LIST_DELIMITER_CHAR = ',';

	public static readonly byte DecimalStandardScale = 25;

	public static readonly byte DecimalStandardPrecision = 6;

	private static FormatterConverter _formatterConverter = new FormatterConverter();

	public static readonly DateTime SqlMinDateTime = SqlDateTime.MinValue.Value;

	public static readonly DateTime SqlMaxDateTime = SqlDateTime.MaxValue.Value;

	public static void CleanupDataTable(DataTable table, DataRowState[] expectedStates)
	{
		if (table == null || table.Rows == null || table.Rows.Count < 1 || expectedStates == null || expectedStates.Length < 1)
		{
			return;
		}
		for (int num = table.Rows.Count - 1; num >= 0; num--)
		{
			DataRow dataRow = table.Rows[num];
			bool flag = false;
			foreach (DataRowState dataRowState in expectedStates)
			{
				if (dataRowState == dataRow.RowState)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				table.Rows.Remove(dataRow);
			}
		}
	}

	[Obsolete("Deprecated in o15")]
	public static string ConvertXSDToXDR(DataSet[] dataSets)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		foreach (DataSet dataSet in dataSets)
		{
			if (dataSet == null || dataSet.Tables == null)
			{
				continue;
			}
			foreach (DataTable table in dataSet.Tables)
			{
				string text = (table.Columns.Contains("RES_UID") ? "RES_UID" : (table.Columns.Contains("TASK_UID") ? "TASK_UID" : (table.Columns.Contains("ASSN_UID") ? "ASSN_UID" : (table.Columns.Contains("PROJ_UID") ? "PROJ_UID" : null))));
				if (table.Columns.Contains("MD_PROP_UID") && table.Columns.Contains("CODE_VALUE") && text != null)
				{
					FixCustomFieldDataForActiveXGrid(table, text);
				}
				stringWriter.WriteLine("<soap:DS><?xml version=\"1.0\"?>");
				DataColumn[] primaryKey = table.PrimaryKey;
				StringBuilder stringBuilder = new StringBuilder("");
				stringBuilder.Append("<xml xmlns:s=\"");
				stringBuilder.Append("uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882\" ");
				stringBuilder.Append("xmlns:dt=\"");
				stringBuilder.Append("uuid:C2F41010-65B3-11d1-A29F-00AA00C14882\" ");
				stringBuilder.Append("xmlns:rs=\"urn:schemas-microsoft-com:rowset\" ");
				stringBuilder.Append("xmlns:z=\"#RowsetSchema\" ");
				stringBuilder.Append("xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" \r\n");
				stringBuilder.Append("xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\"> \r\n");
				stringWriter.Write(stringBuilder.ToString());
				stringBuilder = null;
				StringBuilder stringBuilder2 = new StringBuilder("");
				stringBuilder2.Append("<s:Schema id=\"RowsetSchema\">\r\n");
				stringBuilder2.Append("<s:ElementType name=\"row\" content=\"eltOnly\" rs:updatable=\"true\">\r\n");
				stringWriter.Write(stringBuilder2.ToString());
				stringBuilder2 = null;
				int num = 0;
				int num2 = 0;
				foreach (DataColumn column in table.Columns)
				{
					StringBuilder stringBuilder3 = new StringBuilder("");
					num++;
					stringBuilder3.Append("<s:AttributeType name=\"");
					stringBuilder3.Append(column.ColumnName);
					stringBuilder3.Append("\" rs:number=\"");
					stringBuilder3.Append(num.ToString(CultureInfo.InvariantCulture));
					stringBuilder3.Append("\" rs:write=\"true\"");
					if (num2 < primaryKey.Length)
					{
						DataColumn[] array = primaryKey;
						foreach (DataColumn dataColumn2 in array)
						{
							if (dataColumn2.ColumnName == column.ColumnName)
							{
								num2++;
								stringBuilder3.Append(" rs:keycolumn=\"true\"");
								break;
							}
						}
					}
					stringBuilder3.Append(">\r\n");
					stringBuilder3.Append("<s:datatype dt:type=\"");
					switch (column.DataType.FullName)
					{
					case "System.Boolean":
						stringBuilder3.Append("boolean\"");
						break;
					case "System.Byte":
						stringBuilder3.Append("ui1\" dt:maxLength=\"1\" rs:precision=\"3\" rs:fixedlength=\"true\"");
						break;
					case "System.Int16":
						stringBuilder3.Append("i2\" dt:maxLength=\"2\" rs:precision=\"5\" rs:fixedlength=\"true\"");
						break;
					case "System.Int32":
						stringBuilder3.Append("int\" dt:maxLength=\"4\" rs:precision=\"10\" rs:fixedlength=\"true\"");
						break;
					case "System.Decimal":
					case "System.Double":
						stringBuilder3.Append("number\" dt:maxLength=\"19\" rs:precision=\"25\" rs:scale=\"6\" rs:fixedlength=\"true\"");
						break;
					case "System.Guid":
					case "System.String":
						if (column.MaxLength == -1)
						{
							stringBuilder3.Append("string\" dt:maxLength=\"4294967295\"");
						}
						else
						{
							stringBuilder3.Append("string\" dt:maxLength=\"" + column.MaxLength + "\"");
						}
						break;
					case "System.DateTime":
						stringBuilder3.Append("dateTime\" rs:dbtype=\"timestamp\" dt:maxLength=\"16\" rs:precision=\"23\" rs:scale=\"3\" rs:fixedlength=\"true\"");
						break;
					default:
						stringBuilder3.Append("\"");
						break;
					}
					stringBuilder3.Append(" rs:maybenull=\"");
					if (column.AllowDBNull)
					{
						stringBuilder3.Append("true\"");
					}
					else
					{
						stringBuilder3.Append("false\"");
					}
					stringBuilder3.Append(" />\r\n");
					stringBuilder3.Append("</s:AttributeType>\r\n");
					stringWriter.Write(stringBuilder3.ToString());
					stringBuilder3 = null;
				}
				StringBuilder stringBuilder4 = new StringBuilder("");
				stringBuilder4.Append("<s:extends type=\"rs:rowbase\"/>\r\n");
				stringBuilder4.Append("</s:ElementType>\r\n");
				stringBuilder4.Append("</s:Schema>\r\n");
				stringWriter.Write(stringBuilder4.ToString());
				stringBuilder4 = null;
				stringWriter.WriteLine("<rs:data>");
				foreach (DataRowView item in table.DefaultView)
				{
					StringBuilder stringBuilder5 = new StringBuilder("<z:row ");
					foreach (DataColumn column2 in table.Columns)
					{
						if (!(item[column2.ColumnName].ToString() != "") && (!(column2.DataType.FullName == "System.String") || column2.AllowDBNull))
						{
							continue;
						}
						stringBuilder5.Append(column2.ColumnName);
						stringBuilder5.Append("=\"");
						if (column2.DataType.FullName == "System.DateTime")
						{
							DateTime dateTime = default(DateTime);
							stringBuilder5.Append(DateTime.Parse(item[column2.ColumnName].ToString(), CultureInfo.InvariantCulture).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss", CultureInfo.InvariantCulture));
						}
						else if (column2.DataType.FullName == "System.String")
						{
							string text2 = item[column2.ColumnName].ToString();
							StringBuilder stringBuilder6 = new StringBuilder();
							for (int k = 0; k < text2.Length; k++)
							{
								switch (text2[k])
								{
								case '&':
									stringBuilder6.Append("&amp;");
									break;
								case '<':
									stringBuilder6.Append("&lt;");
									break;
								case '>':
									stringBuilder6.Append("&gt;");
									break;
								case '"':
									stringBuilder6.Append("&quot;");
									break;
								case '\'':
									stringBuilder6.Append("&apos;");
									break;
								default:
									stringBuilder6.Append(text2[k]);
									break;
								}
							}
							stringBuilder5.Append(stringBuilder6.ToString());
						}
						else if (column2.DataType.FullName == "System.Decimal")
						{
							stringBuilder5.Append(((decimal)item[column2.ColumnName]).ToString(CultureInfo.InvariantCulture));
						}
						else
						{
							stringBuilder5.Append(item[column2.ColumnName].ToString());
						}
						stringBuilder5.Append("\" ");
					}
					stringBuilder5.Append(" />");
					stringWriter.WriteLine(stringBuilder5.ToString());
					stringBuilder5 = null;
				}
				stringWriter.WriteLine("</rs:data>");
				stringWriter.WriteLine("</xml>");
				stringWriter.WriteLine("</soap:DS>");
			}
		}
		return stringWriter.ToString();
	}

	private static void FixCustomFieldDataForActiveXGrid(DataTable customFields, string keyUidColumnName)
	{
		DataColumn column = customFields.Columns["MD_PROP_UID"];
		customFields.Columns.Add("CODE_VALUE_TEMP", typeof(string));
		for (int i = 0; i < customFields.Rows.Count; i++)
		{
			DataRow dataRow = customFields.Rows[i];
			DataRow[] array = customFields.Select("MD_PROP_UID='" + dataRow[column].ToString() + "' AND " + keyUidColumnName + "='" + dataRow[keyUidColumnName].ToString() + "'");
			string text = "";
			for (int j = 0; j < array.Length; j++)
			{
				if (j > 0)
				{
					text += ",";
				}
				text += array[j]["CODE_VALUE"].ToString();
			}
			dataRow["CODE_VALUE_TEMP"] = text;
			for (int k = 0; k < array.Length; k++)
			{
				if (array[k] != dataRow)
				{
					customFields.Rows.Remove(array[k]);
				}
			}
		}
		customFields.Columns.Remove("CODE_VALUE");
		customFields.Columns["CODE_VALUE_TEMP"].ColumnName = "CODE_VALUE";
	}

	public static string EnumerableToString(IEnumerable enumerable, string separator, bool ignoreEmptyEntries)
	{
		if (enumerable == null)
		{
			return string.Empty;
		}
		if (separator == null)
		{
			throw new ArgumentNullException("separator");
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		foreach (object item in enumerable)
		{
			if (item == null)
			{
				continue;
			}
			string value = _formatterConverter.ToString(item);
			if (!string.IsNullOrEmpty(value) || !ignoreEmptyEntries)
			{
				if (flag)
				{
					stringBuilder.Append(separator);
				}
				stringBuilder.Append(value);
				flag = true;
			}
		}
		return stringBuilder.ToString();
	}

	public static string EnumerableToString(IEnumerable enumerable, string separator)
	{
		return EnumerableToString(enumerable, separator, ignoreEmptyEntries: true);
	}

	public static string EnumerableToString(IEnumerable enumerable)
	{
		return EnumerableToString(enumerable, new string(',', 1), ignoreEmptyEntries: true);
	}

	public static IDictionary<T, object> SetFromEnumerable<T>(IEnumerable<T> enumerable)
	{
		Dictionary<T, object> dictionary = new Dictionary<T, object>();
		foreach (T item in enumerable)
		{
			dictionary[item] = null;
		}
		return dictionary;
	}

	public static DateTime SqlNow()
	{
		DateTime utcNow = DateTime.UtcNow;
		int num = utcNow.Millisecond % 10;
		return new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, utcNow.Minute, utcNow.Second, utcNow.Millisecond - num);
	}

	public static string GuidListToCommaDelimitedString(List<Guid> guidList)
	{
		if (guidList == null || guidList.Count < 1)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(37 * guidList.Count);
		for (int i = 0; i < guidList.Count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(guidList[i].ToString("D"));
		}
		return stringBuilder.ToString();
	}

	public static string GuidArrayToCommaDelimitedString(Guid[] arrayGuids)
	{
		if (arrayGuids == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(arrayGuids.Length * 30);
		if (arrayGuids.Length > 0)
		{
			for (int i = 0; i < arrayGuids.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(arrayGuids[i]);
			}
		}
		else
		{
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static Guid[] CommaDelimitedStringToGuidArray(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		string[] array = input.Split(',');
		Guid[] array2 = new Guid[array.Length];
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array2[i];
				reference = new Guid(array[i]);
			}
			return array2;
		}
		catch (FormatException innerException)
		{
			throw new ArgumentException("format exceltion encountered", "input", innerException);
		}
	}

	public static string GuidArrayToCommaDelimitedString(Guid[] arrayGuids, int startIndex, int endIndex)
	{
		if (arrayGuids == null)
		{
			return null;
		}
		if (startIndex < 0)
		{
			startIndex = 0;
		}
		if (endIndex > arrayGuids.Length)
		{
			endIndex = arrayGuids.Length;
		}
		StringBuilder stringBuilder = new StringBuilder(arrayGuids.Length * 30);
		if (startIndex < endIndex && arrayGuids.Length > 0)
		{
			for (int i = startIndex; i < endIndex; i++)
			{
				if (i > startIndex)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(arrayGuids[i]);
			}
		}
		else
		{
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string[] GuidArrayToCommaDelimitedStringArray(Guid[] arrayGuids)
	{
		if (arrayGuids == null || arrayGuids.Length == 0)
		{
			return new string[0];
		}
		int num = 18;
		int num2 = arrayGuids.Length / num + 1;
		string[] array = new string[num2];
		for (int i = 0; i < num2; i++)
		{
			int num3 = i * num;
			int num4 = Math.Min((i + 1) * num, arrayGuids.Length);
			StringBuilder stringBuilder = new StringBuilder((num4 - num3) * 39);
			for (int j = num3; j < num4; j++)
			{
				if (j > num3)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(arrayGuids[i]);
			}
			array[i] = stringBuilder.ToString();
		}
		return array;
	}

	public static byte[] GuidArrayToBlob(Guid[] arrayGuids)
	{
		if (arrayGuids == null || 0 >= arrayGuids.Length)
		{
			return null;
		}
		byte[] array = new byte[16 * arrayGuids.Length];
		MemoryStream memoryStream = new MemoryStream(array);
		BinaryWriter binaryWriter = null;
		try
		{
			binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < arrayGuids.Length; i++)
			{
				binaryWriter.Write(arrayGuids[i].ToByteArray());
			}
			binaryWriter.Flush();
			return array;
		}
		finally
		{
			if (binaryWriter != null)
			{
				binaryWriter.Close();
			}
			else
			{
				memoryStream.Close();
			}
		}
	}

	public static string GuidArrayToCommaDelimitedString(Hashtable[] table)
	{
		if (table == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		if (table.Length > 0)
		{
			for (int i = 0; i < table.Length; i++)
			{
				if (table[i] != null && table[i].Count != 0)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					flag = false;
					stringBuilder.Append(GuidArrayToCommaDelimitedString(table[i]));
				}
			}
		}
		else
		{
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	public static string GuidArrayToCommaDelimitedString(Hashtable table)
	{
		if (table == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (Guid key in table.Keys)
		{
			if (!flag)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(key);
			flag = false;
		}
		stringBuilder.Append(" ");
		return stringBuilder.ToString();
	}

	[Obsolete("Deprecated in o15")]
	public static string StringArrayToCommaDelimitedString(DataTable table, string columnName)
	{
		if (table == null || table.Rows == null || table.Rows.Count == 0 || table.Columns == null)
		{
			return null;
		}
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		DataColumn dataColumn = table.Columns[columnName];
		if (dataColumn == null)
		{
			return null;
		}
		int ordinal = dataColumn.Ordinal;
		foreach (DataRow row in table.Rows)
		{
			if (!flag)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(row[ordinal]);
			flag = false;
		}
		return stringBuilder.ToString();
	}

	[Obsolete("Deprecated in o15")]
	public static string StringArrayToCommaDelimitedString(string[] strings)
	{
		if (strings == null || strings.Length == 0)
		{
			return null;
		}
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in strings)
		{
			if (!flag)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(value);
			flag = false;
		}
		return stringBuilder.ToString();
	}

	public static string IntArrayToCommaDelimitedString(int[] ints)
	{
		StringBuilder stringBuilder = new StringBuilder(ints.Length * 10);
		for (int i = 0; i < ints.Length; i++)
		{
			int value = ints[i];
			if (i > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(value);
		}
		stringBuilder.Append(" ");
		return stringBuilder.ToString();
	}

	public static Guid[] ExtractArrayOfUniqueKeysFromDataTable(DataTable tbl, string columnName)
	{
		if (tbl == null)
		{
			return new Guid[0];
		}
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		foreach (DataRow row in tbl.Rows)
		{
			dictionary[(Guid)row[columnName]] = null;
		}
		return new List<Guid>(dictionary.Keys).ToArray();
	}

	public static Guid[] ExtractArrayOfSpecificKeysFromDataTable(DataTable table, string columnName)
	{
		return ExtractArrayOfSpecificKeysFromDataTable(table, columnName, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true);
	}

	public static Guid[] ExtractArrayOfSpecificKeysFromDataTable(DataTable table, string columnName, bool includeFromAddedRows, bool includeFromModifiedRows, bool includeFromDeletedRows, bool includeFromUnchangedRows)
	{
		if (table == null || table.Rows == null || table.Columns == null)
		{
			throw new ArgumentNullException("table");
		}
		DataColumn dataColumn = table.Columns[columnName];
		if (dataColumn == null)
		{
			throw new ArgumentException("Invalid column name.", "columnName");
		}
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row in table.Rows)
		{
			bool flag = false;
			if (row != null)
			{
				flag = row.RowState switch
				{
					DataRowState.Added => includeFromAddedRows, 
					DataRowState.Deleted => includeFromDeletedRows, 
					DataRowState.Modified => includeFromModifiedRows, 
					DataRowState.Unchanged => includeFromUnchangedRows, 
					_ => throw new InvalidOperationException("dataRowState is invalid"), 
				};
			}
			if (flag)
			{
				DataRowVersion version = DataRowVersion.Default;
				if (row.RowState == DataRowState.Deleted)
				{
					version = DataRowVersion.Original;
				}
				arrayList.Add(row[dataColumn, version]);
			}
		}
		if (arrayList.Count == 0)
		{
			return null;
		}
		Guid[] array = new Guid[arrayList.Count];
		arrayList.CopyTo(array);
		return array;
	}

	public static Guid[] ExtractArrayOfSpecificKeysFromDataRows(DataRow[] rows, string columnName)
	{
		if (rows == null || rows.Length == 0 || rows[0] == null || rows[0].Table == null || rows[0].Table.Columns == null)
		{
			return new Guid[0];
		}
		Guid[] array = new Guid[rows.Length];
		DataColumn dataColumn = rows[0].Table.Columns[columnName];
		if (dataColumn == null)
		{
			throw new ArgumentException("Invalid column name.", "columnName");
		}
		int ordinal = dataColumn.Ordinal;
		for (int i = 0; i < rows.Length; i++)
		{
			ref Guid reference = ref array[i];
			reference = ((rows[i] != null) ? ((Guid)rows[i][ordinal]) : Guid.Empty);
		}
		return array;
	}

	public static Guid[] ExtractArrayOfSpecificKeysFromDataRows(DataRow[] rows, string columnName, DataRowState[] rowStates)
	{
		if (rows == null || rows.Length == 0 || rows[0] == null || rows[0].Table == null || rows[0].Table.Columns == null)
		{
			return new Guid[0];
		}
		DataColumn dataColumn = rows[0].Table.Columns[columnName];
		if (dataColumn == null)
		{
			throw new ArgumentException("Invalid column name.", "columnName");
		}
		int ordinal = dataColumn.Ordinal;
		List<Guid> list = new List<Guid>();
		foreach (DataRow dataRow in rows)
		{
			bool flag = false;
			if (rowStates != null && rowStates.Length > 0)
			{
				foreach (DataRowState dataRowState in rowStates)
				{
					if (dataRow != null && dataRow.RowState == dataRowState)
					{
						flag = true;
						break;
					}
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				list.Add((dataRow != null) ? ((Guid)dataRow[ordinal]) : Guid.Empty);
			}
		}
		return list.ToArray();
	}

	public static Guid[] ExtractArrayOfPrimaryKeysFromDataTable(DataTable table, bool includeFromAddedRows, bool includeFromModifiedRows, bool includeFromDeletedRows, bool includeFromUnchangedRows)
	{
		if (table == null || table.Rows == null || table.PrimaryKey == null || table.PrimaryKey.Length != 1 || table.PrimaryKey[0] == null || table.PrimaryKey[0].DataType != typeof(Guid))
		{
			throw new ArgumentException("table is not valid. It is eitehr null or some of its properties unavailable", "table");
		}
		ArrayList arrayList = new ArrayList();
		DataColumn column = table.PrimaryKey[0];
		foreach (DataRow row in table.Rows)
		{
			bool flag = false;
			if (row != null)
			{
				flag = row.RowState switch
				{
					DataRowState.Added => includeFromAddedRows, 
					DataRowState.Deleted => includeFromDeletedRows, 
					DataRowState.Modified => includeFromModifiedRows, 
					DataRowState.Unchanged => includeFromUnchangedRows, 
					_ => throw new InvalidOperationException("dataRowState is invalid"), 
				};
			}
			if (flag)
			{
				DataRowVersion version = DataRowVersion.Default;
				if (row.RowState == DataRowState.Deleted)
				{
					version = DataRowVersion.Original;
				}
				arrayList.Add(row[column, version]);
			}
		}
		if (arrayList.Count == 0)
		{
			return null;
		}
		Guid[] array = new Guid[arrayList.Count];
		arrayList.CopyTo(array);
		return array;
	}

	public static void ExtractColumnFromDataTablesIntoArrayLists(Hashtable[] added, Hashtable[] modified, Hashtable[] deleted, Hashtable[] unchanged, string colName, params DataTable[] tables)
	{
		if (tables == null)
		{
			return;
		}
		foreach (DataTable dataTable in tables)
		{
			if (dataTable == null)
			{
				continue;
			}
			DataColumn column = dataTable.Columns[colName];
			foreach (DataRow row in dataTable.Rows)
			{
				Hashtable[] array = null;
				DataRowVersion version = DataRowVersion.Default;
				if (row.RowState == DataRowState.Deleted)
				{
					version = DataRowVersion.Original;
				}
				object key = null;
				if (!row.IsNull(column, version))
				{
					key = row[column, version];
					array = row.RowState switch
					{
						DataRowState.Added => added, 
						DataRowState.Modified => modified, 
						DataRowState.Deleted => deleted, 
						DataRowState.Unchanged => unchanged, 
						_ => throw new InvalidOperationException("dataRowState is invalid"), 
					};
				}
				if (array == null)
				{
					continue;
				}
				Hashtable[] array2 = array;
				foreach (Hashtable hashtable in array2)
				{
					if (!hashtable.Contains(key))
					{
						hashtable.Add(key, null);
					}
				}
			}
		}
	}

	public static bool IsValidDecimal(byte scale, byte precision, double value)
	{
		decimal d = new decimal(value);
		d = decimal.Floor(d);
		try
		{
			new SqlDecimal((byte)(scale - precision), 0, fPositive: true, decimal.GetBits(d));
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	public static string FormatForSql(object objVal)
	{
		return FormatForSql(objVal, objVal.GetType());
	}

	public static string FormatForSql(object objVal, Type objType)
	{
		if (objType == null)
		{
			throw new ArgumentNullException("objType");
		}
		if (objType == typeof(DBNull))
		{
			return "NULL";
		}
		string empty = string.Empty;
		switch (objType.Name)
		{
		case "Boolean":
			return ((bool)objVal) ? "1" : "0";
		case "DateTime":
		{
			DateTime dateTime = (DateTime)objVal;
			return string.Format(CultureInfo.InvariantCulture, "{{ ts '{0}'}}", new object[1] { dateTime.ToString("yyyy-MM-dd HH:mm:ss", DateTimeFormatInfo.InvariantInfo) });
		}
		case "TimeSpan":
			throw new InvalidOperationException("No support for timespan.");
		case "Decimal":
		case "Double":
		case "Single":
			return string.Format(CultureInfo.InvariantCulture, "{0:G}", new object[1] { objVal });
		case "Int16":
		case "Int32":
		case "Int64":
		case "SByte":
		case "UInt16":
		case "UInt32":
		case "Byte":
		case "UInt64":
			return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { objVal });
		case "Char":
		case "String":
			return string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { Regex.Replace((string)objVal, "'", "''") });
		case "Guid":
			return string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { objVal });
		case "Object":
		{
			Type type = objVal.GetType();
			if (string.Compare(type.Name, "Object", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return null;
			}
			return FormatForSql(objVal, type);
		}
		default:
			throw new InvalidOperationException("Not a supported type");
		}
	}

	public static Dictionary<Guid, DataRow> BuildDictionaryTableIndex(DataTable dt, DataColumn keyCol)
	{
		Dictionary<Guid, DataRow> dictionary = new Dictionary<Guid, DataRow>();
		if (dt != null && dt.Rows != null)
		{
			foreach (DataRow row in dt.Rows)
			{
				if (row != null)
				{
					dictionary[(Guid)row[keyCol]] = row;
				}
			}
		}
		return dictionary;
	}

	public static string EscapeWildcardChars(string filter)
	{
		Regex regex = new Regex("([%_\\[\\]]{1})");
		return regex.Replace(filter, "[$1]");
	}

	public static void CopyDataTable(DataTable sourceTable, DataTable destTable)
	{
		foreach (DataColumn column in sourceTable.Columns)
		{
			if (!destTable.Columns.Contains(column.ColumnName))
			{
				destTable.Columns.Add(column.ColumnName, column.DataType);
			}
		}
		foreach (DataRow row in sourceTable.Rows)
		{
			destTable.ImportRow(row);
		}
	}
}

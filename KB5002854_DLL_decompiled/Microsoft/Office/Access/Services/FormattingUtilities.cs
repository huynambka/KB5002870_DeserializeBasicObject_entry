using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal sealed class FormattingUtilities
{
	internal delegate string FormatValue(object value, FormatInfo format);

	internal delegate FieldSchema GetField(string dataSourceName, string fieldName);

	internal const int DateTimeFormatInfoPrecision = -1;

	internal static void FixupDBInfoFormats(IDictionary<string, FieldSchema> fieldSchemas, SharedDataBaseInfo dataBaseInfo, GetField getFieldCallback, bool fixLookupInfoForFormatting = false)
	{
		VerifyFieldNames(dataBaseInfo, fieldSchemas);
		if (dataBaseInfo.FormatInfos == null)
		{
			dataBaseInfo.FormatInfos = new FormatInfo[fieldSchemas.Count][];
		}
		IEnumerable<FieldSchema> enumerable;
		int num;
		if (dataBaseInfo.FieldNames != null)
		{
			FieldSchema[] array = new FieldSchema[dataBaseInfo.FieldNames.Length];
			for (int i = 0; i < dataBaseInfo.FieldNames.Length; i++)
			{
				if (IsLookupFieldName(dataBaseInfo.FieldNames[i]))
				{
					array[i] = new FieldSchema();
					array[i].ColumnName = dataBaseInfo.FieldNames[i];
					string[] array2 = dataBaseInfo.FieldNames[i].Split(':');
					if (array2.Length == 4)
					{
						FieldSchema lookupDisplayField = getFieldCallback(array2[1], array2[3]);
						SetFormatInfo(lookupDisplayField, array[i]);
					}
				}
				else
				{
					array[i] = fieldSchemas[GetFieldNameInCurrentTable(dataBaseInfo.FieldNames[i])];
					if (fixLookupInfoForFormatting && array[i].IsTableQueryLookup)
					{
						FieldSchema lookupDisplayField2 = getFieldCallback(array[i].LookupSource, array[i].LookupDisplayField);
						SetFormatInfo(lookupDisplayField2, array[i]);
					}
				}
			}
			enumerable = array;
			num = array.Length;
		}
		else
		{
			enumerable = fieldSchemas.Values;
			num = fieldSchemas.Count;
		}
		if (dataBaseInfo.FormatInfos.Length < num)
		{
			FormatInfo[][] array3 = new FormatInfo[num][];
			dataBaseInfo.FormatInfos.CopyTo(array3, 0);
			dataBaseInfo.FormatInfos = array3;
		}
		int num2 = 0;
		foreach (FieldSchema item in enumerable)
		{
			FormatInfo formatInfoForColumn = GetFormatInfoForColumn(item);
			if (dataBaseInfo.FormatInfos[num2] == null)
			{
				dataBaseInfo.FormatInfos[num2] = new FormatInfo[1] { formatInfoForColumn };
			}
			else
			{
				List<FormatInfo> list = new List<FormatInfo>();
				list.Add(formatInfoForColumn);
				FormatInfo[] array4 = dataBaseInfo.FormatInfos[num2];
				foreach (FormatInfo formatInfo in array4)
				{
					if (!formatInfo.ValueEquals(formatInfoForColumn))
					{
						list.Add(formatInfo);
					}
				}
				dataBaseInfo.FormatInfos[num2] = list.ToArray();
			}
			dataBaseInfo.FormatInfos[num2] = AppendEditFormats(dataBaseInfo.FormatInfos[num2]);
			FixUpNumberFormats(dataBaseInfo.FormatInfos[num2], item);
			num2++;
		}
	}

	internal static void FixUpNumberFormats(FormatInfo[] formatInfos, FieldSchema column)
	{
		foreach (FormatInfo formatInfo in formatInfos)
		{
			if (column.CurrencySymbol != null)
			{
				formatInfo.Format = "currency";
				formatInfo.Currency = column.CurrencySymbol;
			}
			if (formatInfo.Precision < 0)
			{
				formatInfo.Precision = column.DecimalPlaces;
			}
		}
	}

	internal static FormatInfo[] AppendEditFormats(FormatInfo[] formatInfos)
	{
		List<FormatInfo> list = new List<FormatInfo>(formatInfos.Length);
		bool flag = false;
		bool flag2 = false;
		foreach (FormatInfo formatInfo in formatInfos)
		{
			list.Add(formatInfo);
			if (formatInfo.Format == "long date")
			{
				flag = true;
			}
			else if (formatInfo.Format == "short date")
			{
				flag2 = true;
			}
		}
		if (flag && !flag2)
		{
			list.Add(GetShortDateFormat());
		}
		return list.ToArray();
	}

	internal static FormatInfo GetShortDateFormat()
	{
		return new FormatInfo("short date", null, -1);
	}

	internal static FormatInfo GetFormatInfoForColumn(FieldSchema column)
	{
		return new FormatInfo(column.FormatString, column.CurrencySymbol, column.DecimalPlaces);
	}

	internal static FormatInfo[] GetFormatInfosForDateColumn()
	{
		return new FormatInfo[3]
		{
			new FormatInfo("short date", null, -1),
			new FormatInfo("general date", null, -1),
			new FormatInfo("long date", null, -1)
		};
	}

	internal static FormatInfo[] GetFormatInfosForTimeColumn()
	{
		return new FormatInfo[2]
		{
			new FormatInfo("short time", null, -1),
			new FormatInfo("long time", null, -1)
		};
	}

	internal static string[] FormatValues(FormatValue formattingCallback, FormatInfo[] formats, object value)
	{
		string[] array = null;
		if (formattingCallback != null && !(value is DBNull))
		{
			if (formats == null)
			{
				FormatInfo[] array2 = new FormatInfo[1];
				formats = array2;
			}
			array = new string[formats.Length];
			for (int i = 0; i < formats.Length; i++)
			{
				try
				{
					array[i] = formattingCallback(value, formats[i]);
				}
				catch (InvalidCastException ex)
				{
					ULS.SendTraceTag(2201540u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.VerboseEx, "AccessPortal.FormatValues - can't convert data: {0}", ex);
					return null;
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(2201541u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.VerboseEx, "AccessFormat.FormatValues - can't format data : {0}", ex2);
					return null;
				}
			}
		}
		return array;
	}

	internal static FormatValue[] PrepareFormatting(DataTable table, SharedDataBaseInfo dbi)
	{
		FormatValue[] array = null;
		if (dbi.FormatInfos != null)
		{
			NumberFormatInfo numberInfo = GlobalizationUtilities.GetCurrentNumberFormat();
			DateTimeFormatInfo dateTimeInfo = GlobalizationUtilities.GetCurrentDateTimeFormat();
			string[] fieldNames = dbi.FieldNames;
			int num = ((fieldNames == null) ? table.Columns.Count : fieldNames.Length);
			array = new FormatValue[num];
			for (int i = 0; i < num; i++)
			{
				DataColumn dataColumn = ((fieldNames == null) ? table.Columns[i] : table.Columns[fieldNames[i]]);
				FormatValue formatValue = delegate(object value, FormatInfo format)
				{
					TimeSpan? timeSpan = value as TimeSpan?;
					if (timeSpan.HasValue)
					{
						DateTime value2 = DateTime.MinValue.Add(timeSpan.Value);
						return FormatDateTime(value2, format, dateTimeInfo);
					}
					return (string)null;
				};
				FormatValue formatDate = delegate(object value, FormatInfo format)
				{
					DateTime? dateTime = value as DateTime?;
					return dateTime.HasValue ? FormatDateTime(dateTime.Value, format, dateTimeInfo) : null;
				};
				FormatValue formatNumber = delegate(object value, FormatInfo format)
				{
					double? num3 = value as double?;
					if (num3.HasValue)
					{
						return FormatNumber(num3.Value, format, numberInfo);
					}
					int? num4 = value as int?;
					if (num4.HasValue)
					{
						return FormatNumber(num4.Value, format, numberInfo);
					}
					decimal? num5 = value as decimal?;
					if (num5.HasValue)
					{
						return FormatNumber((double)num5.Value, format, numberInfo);
					}
					long? num6 = value as long?;
					if (num6.HasValue)
					{
						return FormatNumber(num6.Value, format, numberInfo);
					}
					short? num7 = value as short?;
					if (num7.HasValue)
					{
						return FormatNumber(num7.Value, format, numberInfo);
					}
					float? num8 = value as float?;
					return num8.HasValue ? FormatNumber(num8.Value, format, numberInfo) : null;
				};
				FormatValue formatBoolean = delegate(object value, FormatInfo format)
				{
					bool? flag5 = value as bool?;
					return flag5.HasValue ? FormatBoolean(flag5.Value) : null;
				};
				FormatValue formatValue2 = delegate(object value, FormatInfo format)
				{
					if (value is DateTime)
					{
						return formatDate(value, format);
					}
					if (value is int || value is double)
					{
						return formatNumber(value, format);
					}
					return (value is bool) ? formatBoolean(value, format) : null;
				};
				bool flag = false;
				bool flag2 = false;
				if (dbi.FormatInfos.Length > i && dbi.FormatInfos[i] != null)
				{
					FormatInfo[] array2 = dbi.FormatInfos[i];
					for (int num2 = 0; num2 < array2.Length; num2++)
					{
						if (array2[num2] != null)
						{
							if (IsNumberFormat(array2[num2].Format))
							{
								flag = true;
								break;
							}
							if (IsDateTimeFormat(array2[num2].Format))
							{
								flag2 = true;
								break;
							}
						}
					}
				}
				bool flag3 = dataColumn.DataType == typeof(double);
				bool flag4 = dataColumn.DataType == typeof(DateTime);
				if (dataColumn.DataType == typeof(TimeSpan))
				{
					array[i] = formatValue;
					if (dbi.FormatInfos.Length > i && dbi.FormatInfos[i] == null)
					{
						dbi.FormatInfos[i] = GetFormatInfosForTimeColumn();
					}
				}
				else if ((flag2 && !flag3) || flag4)
				{
					array[i] = formatDate;
					if (dbi.FormatInfos.Length > i && !flag2)
					{
						if (dbi.FormatInfos[i] == null)
						{
							dbi.FormatInfos[i] = GetFormatInfosForDateColumn();
							continue;
						}
						List<FormatInfo> list = new List<FormatInfo>(dbi.FormatInfos[i]);
						list.AddRange(GetFormatInfosForDateColumn());
						dbi.FormatInfos[i] = list.ToArray();
					}
				}
				else if ((flag && !flag4) || flag3)
				{
					array[i] = formatNumber;
				}
				else if (dataColumn.DataType == typeof(bool))
				{
					array[i] = formatBoolean;
				}
				else if (dataColumn.DataType == typeof(object))
				{
					array[i] = formatValue2;
				}
				else
				{
					array[i] = null;
				}
			}
		}
		return array;
	}

	internal static string GetFieldNameInCurrentTable(string fieldName)
	{
		if (IsLookupFieldName(fieldName))
		{
			return fieldName.Substring(0, fieldName.IndexOf(":", StringComparison.Ordinal));
		}
		return fieldName;
	}

	internal static void VerifyFieldNames(SharedDataBaseInfo dataBaseInfo, IDictionary<string, FieldSchema> fieldSchemas)
	{
		bool flag = dataBaseInfo.FieldNames == null || fieldSchemas != null;
		if (flag && dataBaseInfo.FieldNames != null)
		{
			int num = 0;
			while (flag && num < dataBaseInfo.FieldNames.Length)
			{
				if (!IsLookupFieldName(dataBaseInfo.FieldNames[num]))
				{
					flag = fieldSchemas.ContainsKey(GetFieldNameInCurrentTable(dataBaseInfo.FieldNames[num]));
					if (!flag)
					{
						throw new DataException(AccessServerMessageId.AccessSqlException_InvalidFieldName, dataBaseInfo.FieldNames[num]);
					}
				}
				num++;
			}
		}
		if (!flag)
		{
			throw new ArgumentException("invalid parameters");
		}
	}

	internal static string FormatNumber(double value, FormatInfo format, NumberFormatInfo numberInfo)
	{
		string text = "general number";
		int num = -1;
		if (format != null)
		{
			if (format.Format != null)
			{
				text = format.Format;
			}
			if (format.Precision >= 0)
			{
				num = format.Precision;
			}
			if (format.Currency != null)
			{
				numberInfo = (NumberFormatInfo)numberInfo.Clone();
				numberInfo.CurrencySymbol = format.Currency;
			}
		}
		string text2 = text;
		switch (text)
		{
		case "currency":
			text2 = "C";
			break;
		case "percent":
			text2 = "P";
			break;
		case "general number":
			num = -1;
			text2 = "G";
			break;
		case "standard":
			text2 = "N";
			break;
		case "fixed":
			text2 = "F";
			break;
		case "scientific":
			text2 = "E";
			if (num >= 0)
			{
				text2 += num.ToString(CultureInfo.InvariantCulture);
			}
			break;
		}
		int numberDecimalDigits = 0;
		int percentDecimalDigits = 0;
		int currencyDecimalDigits = 0;
		if (num >= 0)
		{
			numberDecimalDigits = numberInfo.NumberDecimalDigits;
			percentDecimalDigits = numberInfo.PercentDecimalDigits;
			currencyDecimalDigits = numberInfo.CurrencyDecimalDigits;
			numberInfo.NumberDecimalDigits = num;
			numberInfo.PercentDecimalDigits = num;
			numberInfo.CurrencyDecimalDigits = num;
		}
		try
		{
			return value.ToString(text2, numberInfo);
		}
		finally
		{
			if (num >= 0)
			{
				numberInfo.NumberDecimalDigits = numberDecimalDigits;
				numberInfo.PercentDecimalDigits = percentDecimalDigits;
				numberInfo.CurrencyDecimalDigits = currencyDecimalDigits;
			}
		}
	}

	internal static string FormatDateTime(DateTime value, FormatInfo format, DateTimeFormatInfo dateTimeInfo)
	{
		string formatString = ((format != null && format.Format != null) ? format.Format : "general date");
		return DataUtilities.FormatDateTime(value, formatString, dateTimeInfo);
	}

	internal static string FormatBoolean(bool value)
	{
		if (!value)
		{
			return StringManager.GetString(StringManager.StringId.BooleanFalseValue);
		}
		return StringManager.GetString(StringManager.StringId.BooleanTrueValue);
	}

	internal static bool IsDateTimeFormat(string format)
	{
		switch (format)
		{
		case "general date":
		case "long date":
		case "medium date":
		case "short date":
		case "long time":
		case "medium time":
		case "short time":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsNumberFormat(string format)
	{
		switch (format)
		{
		case "currency":
		case "percent":
		case "general number":
		case "standard":
		case "fixed":
		case "scientific":
			return true;
		default:
			return false;
		}
	}

	internal static bool IsLookupFieldName(string fieldName)
	{
		return fieldName.Contains(":");
	}

	private static void SetFormatInfo(FieldSchema lookupDisplayField, FieldSchema currentField)
	{
		if (lookupDisplayField != null)
		{
			if (lookupDisplayField.IsTableQueryLookup)
			{
				currentField.FormatString = lookupDisplayField.LookupFormatString;
				currentField.CurrencySymbol = lookupDisplayField.LookupCurrencySymbol;
				currentField.DecimalPlaces = lookupDisplayField.LookupDecimalPlaces;
			}
			else
			{
				currentField.FormatString = lookupDisplayField.FormatString;
				currentField.CurrencySymbol = lookupDisplayField.CurrencySymbol;
				currentField.DecimalPlaces = lookupDisplayField.DecimalPlaces;
			}
		}
	}
}

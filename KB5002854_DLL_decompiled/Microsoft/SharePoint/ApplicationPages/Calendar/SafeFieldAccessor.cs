using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class SafeFieldAccessor
{
	internal static string GetStringFieldValue(SPItem item, string fieldName)
	{
		string result = string.Empty;
		try
		{
			if (!string.IsNullOrEmpty(fieldName))
			{
				result = Convert.ToString(item[fieldName], CultureInfo.InvariantCulture);
			}
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (NullReferenceException)
		{
		}
		return result;
	}

	internal static string GetFieldValueAsText(SPItem item, string fieldName)
	{
		if (!string.IsNullOrEmpty(fieldName))
		{
			if (item is ExpandedCalendarItem expandedCalendarItem)
			{
				return expandedCalendarItem.GetFieldValueAsText(fieldName);
			}
			if (item is SPListItem sPListItem)
			{
				SPField fieldByInternalName = sPListItem.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
				if (fieldByInternalName is SPFieldCalculated { OutputType: SPFieldType.DateTime } sPFieldCalculated)
				{
					return SPUtility.FormatDate(fmt: (sPFieldCalculated.DateFormat != SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateOnly : SPDateFormat.DateTime, web: SPContext.Current.Web, date: GetDateTimeFieldValue(sPListItem, fieldName), toWebLocalTime: false);
				}
				if (fieldByInternalName != null)
				{
					return fieldByInternalName.GetFieldValueAsText(sPListItem[fieldName]);
				}
				return GetStringFieldValue(item, fieldName);
			}
			return GetStringFieldValue(item, fieldName);
		}
		return string.Empty;
	}

	internal static int GetIntegerFieldValue(SPItem item, string fieldName)
	{
		return Convert.ToInt32(item[fieldName], CultureInfo.InvariantCulture);
	}

	internal static bool GetBoolFieldValue(SPItem item, string fieldName)
	{
		bool? flag = null;
		string stringFieldValue = GetStringFieldValue(item, fieldName);
		try
		{
			flag = bool.Parse(stringFieldValue);
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (FormatException)
		{
		}
		if (!flag.HasValue)
		{
			flag = (string.IsNullOrEmpty(stringFieldValue) ? new bool?(false) : ((!(stringFieldValue == "0")) ? new bool?(true) : new bool?(false)));
		}
		return flag.Value;
	}

	internal static DateTime GetDateTimeFieldValue(SPItem item, string fieldName)
	{
		DateTime result = DateTime.MinValue;
		try
		{
			string text = item[fieldName] as string;
			if (text != null)
			{
				int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
				if (-1 < num)
				{
					text = text.Substring(num + 2);
				}
				result = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
			}
			else
			{
				result = Convert.ToDateTime(item[fieldName], CultureInfo.InvariantCulture);
			}
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (InvalidCastException)
		{
		}
		return result;
	}
}

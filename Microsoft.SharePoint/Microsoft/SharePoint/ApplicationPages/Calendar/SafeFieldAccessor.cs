using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA9 RID: 3497
	internal static class SafeFieldAccessor
	{
		// Token: 0x06009693 RID: 38547 RVA: 0x00408470 File Offset: 0x00406670
		internal static string GetStringFieldValue(SPItem item, string fieldName)
		{
			string text = string.Empty;
			try
			{
				if (!string.IsNullOrEmpty(fieldName))
				{
					text = Convert.ToString(item[fieldName], CultureInfo.InvariantCulture);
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
			return text;
		}

		// Token: 0x06009694 RID: 38548 RVA: 0x004084D4 File Offset: 0x004066D4
		internal static string GetFieldValueAsText(SPItem item, string fieldName)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				return string.Empty;
			}
			ExpandedCalendarItem expandedCalendarItem = item as ExpandedCalendarItem;
			if (expandedCalendarItem != null)
			{
				return expandedCalendarItem.GetFieldValueAsText(fieldName);
			}
			SPListItem splistItem = item as SPListItem;
			if (splistItem == null)
			{
				return SafeFieldAccessor.GetStringFieldValue(item, fieldName);
			}
			SPField fieldByInternalName = splistItem.Fields.GetFieldByInternalName(fieldName, false);
			SPFieldCalculated spfieldCalculated = fieldByInternalName as SPFieldCalculated;
			if (spfieldCalculated != null && spfieldCalculated.OutputType == SPFieldType.DateTime)
			{
				SPDateFormat spdateFormat;
				if (spfieldCalculated.DateFormat == SPDateTimeFieldFormatType.DateTime)
				{
					spdateFormat = SPDateFormat.DateTime;
				}
				else
				{
					spdateFormat = SPDateFormat.DateOnly;
				}
				return SPUtility.FormatDate(SPContext.Current.Web, SafeFieldAccessor.GetDateTimeFieldValue(splistItem, fieldName), spdateFormat, false);
			}
			if (fieldByInternalName != null)
			{
				return fieldByInternalName.GetFieldValueAsText(splistItem[fieldName]);
			}
			return SafeFieldAccessor.GetStringFieldValue(item, fieldName);
		}

		// Token: 0x06009695 RID: 38549 RVA: 0x0040857A File Offset: 0x0040677A
		internal static int GetIntegerFieldValue(SPItem item, string fieldName)
		{
			return Convert.ToInt32(item[fieldName], CultureInfo.InvariantCulture);
		}

		// Token: 0x06009696 RID: 38550 RVA: 0x00408590 File Offset: 0x00406790
		internal static bool GetBoolFieldValue(SPItem item, string fieldName)
		{
			bool? flag = null;
			string stringFieldValue = SafeFieldAccessor.GetStringFieldValue(item, fieldName);
			try
			{
				flag = new bool?(bool.Parse(stringFieldValue));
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
			if (flag == null)
			{
				if (string.IsNullOrEmpty(stringFieldValue))
				{
					flag = new bool?(false);
				}
				else if (stringFieldValue == "0")
				{
					flag = new bool?(false);
				}
				else
				{
					flag = new bool?(true);
				}
			}
			return flag.Value;
		}

		// Token: 0x06009697 RID: 38551 RVA: 0x00408630 File Offset: 0x00406830
		internal static DateTime GetDateTimeFieldValue(SPItem item, string fieldName)
		{
			DateTime dateTime = DateTime.MinValue;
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
					dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
				}
				else
				{
					dateTime = Convert.ToDateTime(item[fieldName], CultureInfo.InvariantCulture);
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
			return dateTime;
		}
	}
}

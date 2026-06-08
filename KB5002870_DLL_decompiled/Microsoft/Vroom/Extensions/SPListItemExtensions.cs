using System;
using System.Globalization;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.Extensions;

internal static class SPListItemExtensions
{
	public static DateTime GetValueAsDateTime(this SPListItem listItem, string name, bool shouldThrowIfMissing = true)
	{
		object valueAsObject = listItem.GetValueAsObject(name, shouldThrowIfMissing);
		if (valueAsObject == null)
		{
			return DateTime.UtcNow;
		}
		if (valueAsObject is DateTime)
		{
			return DateTimeExtensions.EnsureKind((DateTime)valueAsObject, DateTimeKind.Utc);
		}
		string text = valueAsObject.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return DateTime.UtcNow;
		}
		DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text);
		return DateTimeExtensions.EnsureKind(dateTime, DateTimeKind.Utc);
	}

	public static int GetValueAsInt32(this SPListItem listItem, string name, bool shouldThrowIfMissing = true)
	{
		object valueAsObject = listItem.GetValueAsObject(name, shouldThrowIfMissing);
		if (valueAsObject == null)
		{
			return 0;
		}
		if (valueAsObject is int)
		{
			return (int)valueAsObject;
		}
		string text = valueAsObject.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return int.Parse(text, CultureInfo.InvariantCulture);
	}

	public static long GetValueAsInt64(this SPListItem listItem, string name, bool shouldThrowIfMissing = true)
	{
		object valueAsObject = listItem.GetValueAsObject(name, shouldThrowIfMissing);
		if (valueAsObject == null)
		{
			return 0L;
		}
		if (valueAsObject is int)
		{
			return (int)valueAsObject;
		}
		string text = valueAsObject.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return 0L;
		}
		return long.Parse(text, CultureInfo.InvariantCulture);
	}

	public static object GetValueAsObject(this SPListItem listItem, string name, bool shouldThrowIfMissing = true)
	{
		try
		{
			return ((SPItem)listItem)[name];
		}
		catch (ArgumentException)
		{
			if (shouldThrowIfMissing)
			{
				throw;
			}
			return null;
		}
	}

	public static string GetValueAsString(this SPListItem listItem, string name, bool shouldThrowIfMissing = true)
	{
		return listItem.GetValueAsObject(name, shouldThrowIfMissing)?.ToString();
	}

	internal static DateTime SafeConvertToUniversal(DateTime value)
	{
		switch (value.Kind)
		{
		case DateTimeKind.Local:
			value = value.ToUniversalTime();
			break;
		case DateTimeKind.Unspecified:
			value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
			break;
		}
		return value;
	}
}

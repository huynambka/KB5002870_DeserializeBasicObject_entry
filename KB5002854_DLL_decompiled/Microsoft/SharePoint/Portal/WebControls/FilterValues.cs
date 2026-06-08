using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class FilterValues
{
	public static string EmptyValue => "%EMPTY%";

	public static string[] PairsToValues(ICollection<FilterValuePair> pairs)
	{
		if (pairs == null || pairs.Count == 0)
		{
			return null;
		}
		string[] array = new string[pairs.Count];
		int num = 0;
		foreach (FilterValuePair pair in pairs)
		{
			array[checked(num++)] = pair.Value;
		}
		return array;
	}

	public static string[] PairsToDescriptions(ICollection<FilterValuePair> pairs)
	{
		if (pairs == null || pairs.Count == 0)
		{
			return null;
		}
		string[] array = new string[pairs.Count];
		int num = 0;
		foreach (FilterValuePair pair in pairs)
		{
			array[checked(num++)] = pair.Description;
		}
		return array;
	}

	public static string[] StringToValues(string encodedValues)
	{
		if (string.IsNullOrEmpty(encodedValues))
		{
			return null;
		}
		string[] array = encodedValues.Split('&');
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = ((array[i] == EmptyValue) ? null : SPHttpUtility.UrlKeyValueDecode(array[i]));
		}
		return array;
	}

	public static string ValuesToString(ICollection<string> values)
	{
		if (values == null || values.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in values)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append('&');
			}
			stringBuilder.Append((value == null) ? EmptyValue : SPHttpUtility.UrlKeyValueEncode(value));
		}
		return stringBuilder.ToString();
	}

	public static FilterValuePair[] ValuesToPairs(ICollection<string> values)
	{
		if (values == null || values.Count == 0)
		{
			return null;
		}
		FilterValuePair[] array = new FilterValuePair[values.Count];
		int num = 0;
		foreach (string value in values)
		{
			ref FilterValuePair reference = ref array[checked(num++)];
			reference = new FilterValuePair(value);
		}
		return array;
	}

	public static string ValuesToString(ICollection<FilterValuePair> pairs)
	{
		return ValuesToString(PairsToValues(pairs));
	}

	public static string DescriptionsToString(ICollection<FilterValuePair> pairs)
	{
		return ValuesToString(PairsToDescriptions(pairs));
	}

	public static string PairsToString(ICollection<FilterValuePair> pairs)
	{
		if (pairs == null || pairs.Count == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (FilterValuePair pair in pairs)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append('&');
			}
			if (pair.Value == null)
			{
				stringBuilder.Append(EmptyValue);
				continue;
			}
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(pair.Value));
			if (pair.HasDescription)
			{
				stringBuilder.Append('=').Append(SPHttpUtility.UrlKeyValueEncode(pair.Description));
			}
		}
		return stringBuilder.ToString();
	}

	public static FilterValuePair[] StringToPairs(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		string[] array = str.Split('&');
		FilterValuePair[] array2 = new FilterValuePair[array.Length];
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (!(text == EmptyValue))
				{
					int num = text.IndexOf('=');
					if (num == -1)
					{
						ref FilterValuePair reference = ref array2[i];
						reference = new FilterValuePair(SPHttpUtility.UrlKeyValueDecode(text));
						continue;
					}
					string text2 = text.Substring(0, num);
					text2 = ((text2 == EmptyValue) ? null : SPHttpUtility.UrlKeyValueDecode(text2));
					ref FilterValuePair reference2 = ref array2[i];
					reference2 = new FilterValuePair(text2, SPHttpUtility.UrlKeyValueDecode(text.Substring(num + 1)));
				}
			}
			return array2;
		}
	}
}

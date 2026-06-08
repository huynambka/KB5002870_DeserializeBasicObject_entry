using System;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal static class SPFieldWrapperValueSourceHelper
{
	public static object NormalizeFieldValue(ISPFieldWrapper fieldWrapper, object value)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		if (value != null)
		{
			if (value.GetType() == typeof(DateTime))
			{
				return FileServiceHelper.EnsureUtc((DateTime)value);
			}
			if (fieldWrapper is ISPFieldCalculatedWrapper fieldCalculated)
			{
				return GetCalculatedFieldValue(fieldCalculated, value);
			}
			if (value is string value2 && (int)fieldWrapper.Type != 14 && (int)fieldWrapper.Type != 3 && (int)fieldWrapper.Type != 2 && !fieldWrapper.IsLookupStorageMetricsList && !fieldWrapper.IsLookupToDocsToStreams && !SPListItem.IsLookupToDocsField(fieldWrapper.InternalName))
			{
				value = fieldWrapper.GetFieldValue(value2);
			}
			SPFieldMultiChoiceValue val = (SPFieldMultiChoiceValue)((value is SPFieldMultiChoiceValue) ? value : null);
			if (val != null)
			{
				string[] array = new string[val.Count];
				for (int i = 0; i < val.Count; i++)
				{
					array[i] = val[i];
				}
				return array;
			}
		}
		return value;
	}

	private static object GetCalculatedFieldValue(ISPFieldCalculatedWrapper fieldCalculated, object value)
	{
		string text = (string)value;
		if (text.ToUpperInvariant().StartsWith("DATETIME;#"))
		{
			string s = text.Substring("DATETIME;#".Length);
			return DateTime.Parse(s, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
		}
		return fieldCalculated.GetCalculatedFieldValue(text);
	}
}

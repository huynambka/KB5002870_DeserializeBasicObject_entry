using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Data;

internal sealed class DataUtilities
{
	private static readonly string[] UrlDataDelimiters = new string[1] { "#" };

	internal static Type GetTypeFromSPFieldType(SPFieldType fieldType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected I4, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		Type type = null;
		switch ((int)fieldType)
		{
		default:
			if ((int)fieldType != 29)
			{
				break;
			}
			goto case 8;
		case 4:
			return typeof(DateTime);
		case 9:
		case 10:
			return typeof(double);
		case 7:
			return typeof(int);
		case 8:
		case 19:
		case 21:
		case 22:
			return typeof(bool);
		case 1:
		case 5:
			return typeof(int);
		case 0:
		case 24:
			return typeof(string);
		case 14:
			return typeof(Guid);
		case 17:
			return typeof(object);
		case 2:
		case 3:
		case 6:
		case 11:
		case 12:
		case 13:
		case 15:
		case 16:
		case 18:
		case 20:
		case 23:
			break;
		}
		return typeof(string);
	}

	internal static Type GetTypeFromSchemaField(SchemaField schemaField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetTypeFromSPFieldType(GetEvaluatedSPFieldTypeFromSchemaField(schemaField));
	}

	internal static SPFieldType GetEvaluatedSPFieldTypeFromSchemaField(SchemaField schemaField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)schemaField.Type == 17)
		{
			return schemaField.CalculatedOutputType;
		}
		return schemaField.Type;
	}

	internal static bool IsObjectNameValid(string name, bool isSystemQuery)
	{
		if (string.IsNullOrEmpty(name) || name[0] == ' ' || name[0] == '=' || name.IndexOfAny(AccessServerConstants.AccessServerInvalidServerObjectNameChars) != -1)
		{
			return false;
		}
		if (isSystemQuery)
		{
			return name.Length <= 72;
		}
		return name.Length <= 64;
	}

	internal static SPFieldUrlValue ConvertToUrlValue(string value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		string[] array = value.Split(UrlDataDelimiters, 4, StringSplitOptions.None);
		if (array.Length < 2)
		{
			SPFieldUrlValue val = new SPFieldUrlValue();
			val.Description = value;
			val.Url = value;
			return val;
		}
		string text = array[1];
		if (text.Length == 0)
		{
			ULS.SendTraceTag(1680895794u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "MacroExecutionHelper.ConvertToUrlValue: Malformed URL value string: {0}", value);
			throw new ArgumentException("Malformed URL value string.");
		}
		if (array.Length >= 3)
		{
			string text2 = array[2];
			if (text2.Length > 0)
			{
				text = text + UrlDataDelimiters[0] + text2;
			}
		}
		SPFieldUrlValue val2 = new SPFieldUrlValue();
		val2.Description = array[0];
		val2.Url = text;
		return val2;
	}

	internal static string PatchUrl(string sharePointUrl)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		if (sharePointUrl == null)
		{
			return null;
		}
		SPFieldUrlValue val = new SPFieldUrlValue(sharePointUrl);
		bool flag = !val.Url.Equals(val.Description, StringComparison.Ordinal);
		return string.Format(CultureInfo.InvariantCulture, "{0}#{1}#", new object[2]
		{
			flag ? val.Description : string.Empty,
			val.Url
		});
	}

	internal static int CollationLCIDFromWeb(SPWeb web)
	{
		return (int)web.RegionalSettings.CollationLCID;
	}

	internal static string FormatDateTime(DateTime value, string formatString, DateTimeFormatInfo dateTimeInfo)
	{
		switch (formatString)
		{
		case "GENERAL DATE":
			if (value.Hour == 0 && value.Minute == 0 && value.Second == 0 && value.Millisecond == 0)
			{
				return value.ToString("d", dateTimeInfo);
			}
			return value.ToString("G", dateTimeInfo);
		case "LONG DATE":
			return value.ToString("D", dateTimeInfo);
		case "MEDIUM DATE":
		case "SHORT DATE":
			return value.ToString("d", dateTimeInfo);
		case "LONG TIME":
			return value.ToString("T", dateTimeInfo);
		case "MEDIUM TIME":
		case "SHORT TIME":
			return value.ToString("t", dateTimeInfo);
		default:
			ULS.SendTraceTag(5276497u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "DataUtilities.FormatDateTime: Unknown format string: {0}", formatString);
			return value.ToString("G", dateTimeInfo);
		}
	}

	public static bool IsVersionConflictException(SPException spex)
	{
		if (spex.ErrorCode == -2130575339 || spex.ErrorCode == -2130575305 || spex.ErrorCode == -2130246326)
		{
			ULS.SendTraceTag(1731557685u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.VerboseEx, "Change conflict detected with error code {0}", spex.ErrorCode);
			return true;
		}
		return false;
	}
}

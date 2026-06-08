using System;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal static class DesignUtilities
{
	internal const int ObjectNameMaxLength = 64;

	private const int EmbeddedObjectNameMaxLength = 90;

	internal const int MaxLengthDefault = -1;

	private static string s_InvalidChars = "\\.\\p{Cc}\\!\\[\\]\\/\\\\\\:\\*\\?\\\"\\<\\>\\|\\#\\{\\}\\%\\~\\&";

	private static readonly Regex s_objectNameGrammar = new Regex("^[^\\s\\=" + s_InvalidChars + "]([^" + s_InvalidChars + "]*[^\\s" + s_InvalidChars + "])?$");

	internal static bool ViewsShouldUseOdata
	{
		get
		{
			AccessFeature accessFeature = new AccessFeature(AccessFeatureId.AccessODataConsumption);
			AccessFeature accessFeature2 = new AccessFeature(AccessFeatureId.AccessRaddata);
			if (accessFeature.IsFeatureFlighted())
			{
				return accessFeature2.IsFeatureFlighted();
			}
			return false;
		}
	}

	internal static bool IsValidAxlName(string name)
	{
		return IsValidAxlName(name, isEmbeddedObject: false);
	}

	internal static bool IsValidAxlName(string name, bool isEmbeddedObject)
	{
		if (!string.IsNullOrEmpty(name) && ((isEmbeddedObject && name.Length <= 90) || name.Length <= 64))
		{
			return s_objectNameGrammar.IsMatch(name);
		}
		return false;
	}

	internal static bool ValidQualifiedFieldName(string name)
	{
		if (name == null)
		{
			return false;
		}
		string[] array = name.Split('.');
		foreach (string name2 in array)
		{
			if (!IsValidAxlName(name2))
			{
				return false;
			}
		}
		return true;
	}

	internal static int GetUnicodeMaxLength(SqlDbType type, int maxLength)
	{
		if (type == SqlDbType.NVarChar && maxLength != -1)
		{
			return maxLength / 2;
		}
		return maxLength;
	}

	internal static TypeInformation GetTypeInformationFromAxlTypeAttribute(string typeAsString)
	{
		TypeInformation result = default(TypeInformation);
		switch (typeAsString)
		{
		case "TimeStamp":
			result.Type = SqlDbType.Timestamp;
			break;
		case "Number":
			result.Type = SqlDbType.Float;
			break;
		case "Integer":
			result.Type = SqlDbType.Int;
			break;
		case "Text":
			result.Type = SqlDbType.NVarChar;
			result.WidthString = "(4000)";
			break;
		case "LongText":
		case "Hyperlink":
			result.Type = SqlDbType.NVarChar;
			result.WidthString = "(Max)";
			break;
		case "Date/Time":
			result.Type = SqlDbType.DateTime2;
			result.WidthString = "(3)";
			break;
		case "Date":
			result.Type = SqlDbType.Date;
			break;
		case "Time":
			result.Type = SqlDbType.Time;
			result.WidthString = "(3)";
			break;
		case "Yes/No":
			result.Type = SqlDbType.Bit;
			break;
		case "Decimal":
		case "Currency":
			result.Type = SqlDbType.Decimal;
			result.WidthString = "(28,6)";
			break;
		default:
			ULS.SendTraceTag(833498u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DesignUtilities.GetTypeInformationFromAxlTypeAttribute: invalid parameter type provided. Type:{0}", typeAsString);
			throw new NotImplementedException();
		}
		return result;
	}
}

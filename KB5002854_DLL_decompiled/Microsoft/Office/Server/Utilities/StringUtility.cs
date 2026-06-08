using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal sealed class StringUtility : SPStringUtility
{
	private StringUtility()
	{
	}

	public static string AppendIfNotLastChar(string textToCheck, char characterToAppend)
	{
		if (textToCheck == null || textToCheck.Length <= 0)
		{
			return textToCheck;
		}
		if (textToCheck[checked(textToCheck.Length - 1)] != characterToAppend)
		{
			textToCheck += characterToAppend;
		}
		return textToCheck;
	}

	public static bool IsValidGuidFormat(string guid)
	{
		try
		{
			if (string.IsNullOrEmpty(guid))
			{
				return false;
			}
			new Guid(guid);
			return true;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	public static Guid ParseGuid(string guid)
	{
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(guid))
		{
			try
			{
				result = new Guid(guid);
			}
			catch (FormatException)
			{
			}
		}
		return result;
	}

	public static bool TryParseGuid(string guidValue, out Guid parsedGuid)
	{
		if (IsValidGuidFormat(guidValue))
		{
			parsedGuid = new Guid(guidValue);
			return true;
		}
		parsedGuid = Guid.Empty;
		return false;
	}
}

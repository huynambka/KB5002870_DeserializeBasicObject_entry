using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Utilities;

internal class SPSearchUtility
{
	public const string CommaSeperator = ",";

	public const string BoundVariableFieldItemFormatString = "<{{{0}}}=<{1}>>";

	public const string ActionQueriesFieldItemFormatString = "<<{0}>:<{1}>>";

	public static readonly Version O14ContractVersion = new Version("14.0.0.0");

	public static readonly Version O14Point5ContractVersion = new Version("14.5.0.0");

	public static readonly Version O15ContractVersion = new Version("15.0.0.0");

	private static List<string> BlockedFunctionsInSPOExpression = new List<string> { "IsMatch", "Match", "Matches", "ReplaceRegex", "IndexOfRegex" };

	public static string EncodeQueryRuleEvaluationFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		return value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
	}

	public static string DecodeQueryRuleEvaluationFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		return value.Replace(">", "&gt;").Replace("<", "&lt;").Replace("&", "&amp;");
	}

	public static bool IsVersionO14(Version version)
	{
		if (!(version == null))
		{
			return version.Equals(O14ContractVersion);
		}
		return true;
	}

	public static bool IsVersionO15(Version version)
	{
		if (version != null)
		{
			return version.Equals(O15ContractVersion);
		}
		return false;
	}

	public static bool IsVersionO14point5(Version version)
	{
		if (version != null)
		{
			return version.Equals(O14Point5ContractVersion);
		}
		return false;
	}

	public static DateTime ReadUtcTimeFromDb(SqlDataReader reader, int columnOrdinal)
	{
		return new DateTime(reader.GetDateTime(columnOrdinal).Ticks, DateTimeKind.Utc);
	}

	public static bool IsNonDefaultTenant(Guid subscriptionId)
	{
		if (subscriptionId == Guid.Empty || subscriptionId == SearchObjectOwner.DefaultTenantId)
		{
			return false;
		}
		return true;
	}

	public static bool ShouldBlockExpressionEvaluationInSPO(bool isSystem, string expression)
	{
		if (isSystem)
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(expression))
		{
			return false;
		}
		foreach (string item in BlockedFunctionsInSPOExpression)
		{
			for (int num = expression.IndexOf(item, StringComparison.Ordinal); num >= 0; num = ((num + item.Length >= expression.Length) ? (-1) : expression.IndexOf(item, num + item.Length, StringComparison.Ordinal)))
			{
				int num2 = num + item.Length - 1;
				if ((num == 0 || (num > 0 && !char.IsLetterOrDigit(expression[num - 1]) && expression[num - 1] != '_')) && (num2 + 1 > expression.Length || (!char.IsLetterOrDigit(expression[num2 + 1]) && expression[num2 + 1] != '_')))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool DoesUserHavePermissions(SPWeb spWeb, SPBasePermissions permissionsMask)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((SPSecurableObject)spWeb).DoesUserHavePermissions(permissionsMask);
	}
}

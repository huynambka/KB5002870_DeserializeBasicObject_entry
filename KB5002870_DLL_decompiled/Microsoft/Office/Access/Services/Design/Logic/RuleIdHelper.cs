using System;

namespace Microsoft.Office.Access.Services.Design.Logic;

internal static class RuleIdHelper
{
	private const string IdPrefix = "Rule_";

	private const string GuidFormat = "N";

	public static string GenerateRuleIdString(Guid ruleId)
	{
		return "Rule_" + ruleId.ToString("N");
	}

	public static bool IsValidRuleId(string id)
	{
		Guid ruleId;
		return TryParseRuleId(id, out ruleId);
	}

	public static bool TryParseRuleId(string id, out Guid ruleId)
	{
		if (id != null && id.StartsWith("Rule_", StringComparison.Ordinal))
		{
			return Guid.TryParseExact(id.Substring("Rule_".Length), "N", out ruleId);
		}
		ruleId = Guid.Empty;
		return false;
	}
}

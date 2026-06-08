using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal static class ComplianceItemPropertiesComparer
{
	public static bool Equals(ComplianceItemProperties first, ComplianceItemProperties second)
	{
		if (object.ReferenceEquals(first, null) || object.ReferenceEquals(second, null))
		{
			return object.ReferenceEquals(first, second);
		}
		if (!StringIEquals(first.UniqueId, second.UniqueId))
		{
			return false;
		}
		if (first.UserNotificationOption != second.UserNotificationOption)
		{
			return false;
		}
		IEnumerable<Guid> enumerable = first.Rules.Keys.OrderBy((Guid k) => k);
		IEnumerable<Guid> second2 = second.Rules.Keys.OrderBy((Guid k) => k);
		if (!enumerable.SequenceEqual(second2))
		{
			return false;
		}
		foreach (Guid item in enumerable)
		{
			ComplianceItemRuleInfo rule = first.Rules[item];
			ComplianceItemRuleInfo rule2 = second.Rules[item];
			if (!RuleEquals(rule, rule2))
			{
				return false;
			}
		}
		return true;
	}

	private static bool StringEquals(string string1, string string2)
	{
		return string.Equals(string1, string2, StringComparison.Ordinal);
	}

	private static bool StringIEquals(string string1, string string2)
	{
		return string.Equals(string1, string2, StringComparison.OrdinalIgnoreCase);
	}

	private static bool StringDictionaryEquals(IDictionary<string, string> dict1, IDictionary<string, string> dict2)
	{
		if (object.ReferenceEquals(dict1, null) || object.ReferenceEquals(dict2, null))
		{
			return object.ReferenceEquals(dict1, dict2);
		}
		if (!dict1.Keys.OrderBy((string k) => k).SequenceEqual(dict2.Keys.OrderBy((string k) => k)))
		{
			return false;
		}
		foreach (string key in dict1.Keys)
		{
			string @string = dict1[key];
			string string2 = dict2[key];
			if (!StringEquals(@string, string2))
			{
				return false;
			}
		}
		return true;
	}

	private static bool RuleEquals(ComplianceItemRuleInfo rule1, ComplianceItemRuleInfo rule2)
	{
		if (object.ReferenceEquals(rule1, null) || object.ReferenceEquals(rule2, null))
		{
			return object.ReferenceEquals(rule1, rule2);
		}
		if (!rule1.RuleId.Equals(rule2.RuleId))
		{
			return false;
		}
		if (rule1.Scenario != rule2.Scenario)
		{
			return false;
		}
		if (!StringDictionaryEquals(rule1.Properties, rule2.Properties))
		{
			return false;
		}
		if (rule1.Actions != null && rule2.Actions != null)
		{
			if (!rule1.Actions.Keys.OrderBy((string k) => k).SequenceEqual(rule2.Actions.Keys.OrderBy((string k) => k)))
			{
				return false;
			}
			foreach (string key in rule1.Actions.Keys)
			{
				ComplianceItemActionInfo action = rule1.Actions[key];
				ComplianceItemActionInfo action2 = rule2.Actions[key];
				if (!ActionEquals(action, action2))
				{
					return false;
				}
			}
		}
		else if (rule1.Actions != rule2.Actions)
		{
			return false;
		}
		return true;
	}

	private static bool ActionEquals(ComplianceItemActionInfo action1, ComplianceItemActionInfo action2)
	{
		if (object.ReferenceEquals(action1, null) || object.ReferenceEquals(action2, null))
		{
			return object.ReferenceEquals(action1, action2);
		}
		if (!StringIEquals(action1.ActionName, action2.ActionName))
		{
			return false;
		}
		if (!StringIEquals(action1.CodeVersion, action2.CodeVersion))
		{
			return false;
		}
		if (!StringIEquals(action1.RuleVersion, action2.RuleVersion))
		{
			return false;
		}
		if (!StringDictionaryEquals(action1.Properties, action2.Properties))
		{
			return false;
		}
		return true;
	}
}

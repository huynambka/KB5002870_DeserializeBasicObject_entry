using System;

namespace Common.App.AccessibilityChecker;

public static class AccessibilityRuleCategoryParser
{
	public static AccessibilityRuleCategory Parse(string categoryString)
	{
		return categoryString.ToLower() switch
		{
			"warnings" => AccessibilityRuleCategory.Warning, 
			"tips" => AccessibilityRuleCategory.Tip, 
			"errors" => AccessibilityRuleCategory.Error, 
			"intelligentservices" => AccessibilityRuleCategory.IntelligentService, 
			_ => throw new ArgumentException($"Invalid Accessibility result category: {categoryString}"), 
		};
	}
}

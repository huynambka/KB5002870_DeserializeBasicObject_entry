using Microsoft.Office.Web.Common.CrossCompiled.Attributes;

namespace Common.App.AccessibilityChecker;

[Record]
public class AccessibilityCheckRule
{
	[PreserveCase]
	public string RuleId;

	[PreserveCase]
	public string RuleName;

	[PreserveCase]
	public AccessibilityRuleCategory Category;
}

using Microsoft.Office.Web.Common.CrossCompiled.Attributes;

namespace Common.App.AccessibilityChecker;

[Record]
public class AccessibilityCheckResult
{
	[PreserveCase]
	public string ResultId;

	[PreserveCase]
	public string RuleId;

	[PreserveCase]
	public string ContentName;

	[PreserveCase]
	public object ContentId;
}

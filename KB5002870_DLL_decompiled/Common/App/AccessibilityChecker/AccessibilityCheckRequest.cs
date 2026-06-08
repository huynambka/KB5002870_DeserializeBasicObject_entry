using Microsoft.Office.Web.Common.CrossCompiled.Attributes;

namespace Common.App.AccessibilityChecker;

[Record]
public class AccessibilityCheckRequest
{
	[PreserveCase]
	public string FileId;
}

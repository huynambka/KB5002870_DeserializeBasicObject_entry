using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.Office.Web.Common.CrossCompiled.Attributes;

namespace Common.App.AccessibilityChecker;

public class AccessibilityCheckResultCollection
{
	[PreserveCase]
	public Dictionary<string, AccessibilityCheckRule> AccessibilityRules;

	[PreserveCase]
	public bool IsPartialResult;

	[PreserveCase]
	public bool IsSuccess;

	[PreserveCase]
	public AccessibilityCheckResult[] Results;

	public static string Serialize(AccessibilityCheckResultCollection collection)
	{
		using MemoryStream memoryStream = new MemoryStream();
		new DataContractJsonSerializer(typeof(AccessibilityCheckResultCollection)).WriteObject(memoryStream, collection);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}

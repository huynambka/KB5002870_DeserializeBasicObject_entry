using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class PlainCallstackDeobfuscator : ACallstackDeobfuscator
{
	private static readonly Regex SignatureRegex = new Regex("([^\\s@(]+)[@(]?http", RegexOptions.Compiled);

	private static readonly Regex LineNumberRegex = new Regex("([^/]*\\.js)[^/]*:([0-9]+):([0-9]+)[^/]*$", RegexOptions.Compiled);

	public PlainCallstackDeobfuscator(MethodNameResolver methodNameResolver)
		: base(methodNameResolver)
	{
	}

	public override string Deobfuscate(string callstack, bool deobfuscateWithSourceMaps = false)
	{
		callstack = callstack.Replace("<stack>", "").Replace("</stack>", "");
		List<string> stackFrames = new List<string>();
		if (callstack.Contains("@http"))
		{
			stackFrames = callstack.Split(' ', '\n').ToList();
		}
		else if (callstack.Contains(" at"))
		{
			callstack = callstack.Replace(" at", "\nat");
			stackFrames = callstack.Split('\n').ToList();
		}
		return Deobfuscate(stackFrames);
	}

	private string Deobfuscate(IEnumerable<string> stackFrames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string stackFrame in stackFrames)
		{
			if (string.IsNullOrWhiteSpace(stackFrame))
			{
				continue;
			}
			string deobfuscatedName = string.Empty;
			bool flag = false;
			Match match = LineNumberRegex.Match(stackFrame);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				int lineNumber = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
				int column = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
				flag = MethodNameResolver.TryGetMethodNameFromScriptPosition(value, lineNumber, column, out deobfuscatedName);
			}
			else
			{
				match = SignatureRegex.Match(stackFrame);
				if (match.Success)
				{
					string value2 = match.Groups[1].Value;
					value2 = value2.Replace("/&lt;", "");
					flag = MethodNameResolver.TryGetMethodNameFromObfuscatedName(value2, out deobfuscatedName);
				}
			}
			stringBuilder.AppendLine(flag ? deobfuscatedName : stackFrame);
		}
		return stringBuilder.ToString();
	}
}

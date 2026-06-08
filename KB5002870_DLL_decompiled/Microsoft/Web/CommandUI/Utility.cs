using System.IO;

namespace Microsoft.Web.CommandUI;

internal class Utility
{
	internal static void JSONAttributeEncode(string text, TextWriter writer)
	{
		WCUIHttpUtility.EcmaScriptStringLiteralEncode(text, writer);
	}

	internal static string HtmlEncode(string valueToEncode)
	{
		return WCUIHttpUtility.HtmlEncode(valueToEncode);
	}

	public static string EcmaScriptStringLiteralEncode(string scriptLiteralToEncode)
	{
		return WCUIHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode);
	}
}

using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

internal class Utility
{
	public enum TriState
	{
		NotSet = -1,
		False,
		True
	}

	public class Javascript
	{
		public class FunctionBuilder
		{
			private StringBuilder sb = new StringBuilder();

			public FunctionBuilder(string name)
			{
				if (string.IsNullOrEmpty(name))
				{
					throw new ArgumentNullException("name");
				}
				sb.Append("function ");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("(){return ({");
			}

			public void AppendVariable(string name, string value)
			{
				sb.Append("'");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("':'");
				sb.Append(EcmaScriptStringLiteralEncode(value));
				sb.Append("',");
			}

			public void AppendVariable(string name, int value)
			{
				sb.Append("'");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("':");
				sb.Append(value);
				sb.Append(",");
			}

			public void AppendVariable(string name, long value)
			{
				sb.Append("'");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("':");
				sb.Append(value);
				sb.Append(",");
			}

			public void AppendVariable(string name, bool value)
			{
				sb.Append("'");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("':");
				sb.Append(value ? "true" : "false");
				sb.Append(",");
			}

			public void AppendVariable(string name, double value)
			{
				sb.Append("'");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("':");
				sb.Append(value.ToString(CultureInfo.InvariantCulture));
				sb.Append(",");
			}

			public void AppendNullVariable(string name)
			{
				sb.Append("'");
				sb.Append(EcmaScriptStringLiteralEncode(name));
				sb.Append("':null,");
			}

			public override string ToString()
			{
				return sb.ToString(0, sb.Length - 1) + "})}";
			}
		}

		public static void AppendExternalFileSection(StringBuilder sb, string filePath)
		{
			sb.Append("<script type=\"text/javascript\" src=\"");
			sb.Append(HtmlUrlAttributeEncode(filePath));
			sb.Append("\"></script>");
		}

		public static void AppendSectionHead(StringBuilder sb)
		{
			sb.Append("<script type=\"text/javascript\">\n<!--\n");
		}

		public static void AppendSectionEnd(StringBuilder sb)
		{
			sb.Append("\n//-->\n</script>");
		}

		public static void AppendCode(StringBuilder sb, string code)
		{
			sb.Append(code);
		}

		private static string EcmaScriptStringLiteralEncode(string value)
		{
			return SPHttpUtility.EcmaScriptStringLiteralEncode(value);
		}

		private static string HtmlUrlAttributeEncode(string value)
		{
			return SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(value));
		}
	}

	public static TriState ParseTriState(string text)
	{
		return text.Trim() switch
		{
			"-1" => TriState.NotSet, 
			"0" => TriState.False, 
			"1" => TriState.True, 
			_ => throw new ArgumentException("Not a valid TriState value."), 
		};
	}

	public static bool IsTriState(TriState state)
	{
		switch (state)
		{
		case TriState.NotSet:
		case TriState.False:
		case TriState.True:
			return true;
		default:
			return false;
		}
	}
}

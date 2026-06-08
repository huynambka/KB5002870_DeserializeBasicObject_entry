using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class JavascriptBuilder
{
	private static class HtmlLiterals
	{
		internal const string ScriptHeader = "<script type=\"text/javascript\">";

		internal const string ScriptFooter = "</script>";
	}

	internal static class Literals
	{
		internal const string True = "true";

		internal const string False = "false";
	}

	private static class Fragments
	{
		internal const string FunctionStart = "function ";

		internal const string FunctionBodyStart = "() {";

		internal const string FunctionBodyEnd = "}";
	}

	private StringBuilder sb;

	internal StringBuilder Builder => sb;

	internal JavascriptBuilder()
	{
		sb = new StringBuilder();
	}

	internal JavascriptBuilder(StringBuilder existingStringBuilder)
	{
		sb = existingStringBuilder;
	}

	internal void AppendLine()
	{
		sb.AppendLine();
	}

	internal void AppendHtmlScriptHeader()
	{
		sb.Append("<script type=\"text/javascript\">");
	}

	internal void AppendHtmlScriptFooter()
	{
		sb.Append("</script>");
	}

	internal void Append(string script)
	{
		sb.Append(script);
	}

	internal void AppendFormat(string script, params object[] args)
	{
		sb.AppendFormat(CultureInfo.InvariantCulture, script, args);
	}

	internal void AppendFragments(params object[] fragments)
	{
		foreach (object value in fragments)
		{
			sb.Append(value);
		}
	}

	internal void AppendFunction(string functionName, string functionBody)
	{
		sb.Append("function ");
		sb.Append(functionName);
		sb.AppendLine("() {");
		sb.AppendLine(functionBody);
		sb.AppendLine();
		sb.AppendLine("}");
	}

	internal void AppendFunctionFormat(string functionName, string functionBodyFormat, params object[] args)
	{
		sb.Append("function ");
		sb.Append(functionName);
		sb.AppendLine("() {");
		sb.AppendFormat(CultureInfo.InvariantCulture, functionBodyFormat, args);
		sb.AppendLine();
		sb.AppendLine("}");
	}

	internal void AppendFunctionFragments(string functionName, params object[] functionBodyFragments)
	{
		sb.Append("function ");
		sb.Append(functionName);
		sb.AppendLine("() {");
		foreach (object value in functionBodyFragments)
		{
			sb.Append(value);
		}
		sb.AppendLine();
		sb.AppendLine("}");
	}

	internal void AppendGetLiteralFunction(string functionName, string literal)
	{
		sb.Append("function ");
		sb.Append(functionName);
		sb.Append("() { return '");
		sb.Append(literal);
		sb.AppendLine("'; }");
	}

	internal void AppendGetLiteralFunction(string functionName, bool literal)
	{
		sb.Append("function ");
		sb.Append(functionName);
		sb.Append("() { return ");
		sb.Append(literal ? "true" : "false");
		sb.AppendLine("; }");
	}

	internal void AppendGetLiteralFunction(string functionName, Guid literal)
	{
		AppendGetLiteralFunction(functionName, literal.ToString());
	}

	internal void AppendGetLiteralFunction(string functionName, int literal)
	{
		sb.Append("function ");
		sb.Append(functionName);
		sb.Append("() { return ");
		sb.Append(literal.ToString(CultureInfo.InvariantCulture));
		sb.AppendLine("; }");
	}

	internal void AppendGetEncodedLiteralFunction(string functionName, string literal)
	{
		AppendGetLiteralFunction(functionName, SPHttpUtility.EcmaScriptStringLiteralEncode(literal));
	}

	internal void AppendAssignment(string assignee, string value)
	{
		sb.Append(assignee);
		sb.Append(" = '");
		sb.Append(value);
		sb.AppendLine("';");
	}

	internal void AppendAssignment(string assignee, bool value)
	{
		sb.Append(assignee);
		sb.Append(" = ");
		sb.Append(value ? "true" : "false");
		sb.AppendLine(";");
	}

	internal void AppendEncodedAssignment(string assignee, string value)
	{
		AppendAssignment(assignee, SPHttpUtility.EcmaScriptStringLiteralEncode(value));
	}

	public override string ToString()
	{
		return sb.ToString();
	}
}

namespace Microsoft.SharePoint.Publishing;

internal static class DisplayTemplateTokenSyntax
{
	public static string TokenLogicCodeBegin => "<!--#_";

	public static string TokenLogicCodeEnd => "_#-->";

	public static string TokenRenderExpressionBegin => "_#=";

	public static string TokenRenderExpressionEnd => "=#_";

	public static string TokenRegexPreserveLogicScriptQuotes => "\"(?<=<!--#_([^#]*))'\"";

	public static string TokenRegexPreserveRenderingScriptQuotes => "\"(?<=_#=([^#]*))'\"";
}

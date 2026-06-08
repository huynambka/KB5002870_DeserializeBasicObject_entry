using System.Text.RegularExpressions;
using Microsoft.Office.Server.Infrastructure;

namespace Microsoft.Office.Project.Server.Library;

public static class HTMLTagsRemovalUtils
{
	private const string HTMLParagraphStartRegexPattern = "<p";

	private const string HTMLSpaceWithParagraphTag = "<p>&#160;</p>";

	private const string HTMLBreakRegexPattern = "<br>|</br>|<br\\s*/>";

	private const string HTMLMultiSpacesPattern = "(<p>&#160;</p>){2,}";

	private const string HTMLUnorderedListTag = "<ul";

	private const string HTMLOrderedListTag = "<ol";

	private const string HTMLListItemTag = "<li";

	private static RegexOptions rgxOption = RegexOptions.IgnoreCase;

	private static Regex rgxParagraphStart = new Regex("<p", rgxOption);

	private static Regex rgxBreak = new Regex("<br>|</br>|<br\\s*/>", rgxOption);

	private static Regex rgxMultiSpaces = new Regex("(<p>&#160;</p>){2,}", rgxOption);

	private static Regex rgxUnorderedList = new Regex("<ul", rgxOption);

	private static Regex rgxOrderedList = new Regex("<ol", rgxOption);

	private static Regex rgxListItem = new Regex("<li", rgxOption);

	private static string ReplaceWithRegex(Regex rgx, string input, string replacement)
	{
		return rgx.Replace(input, replacement);
	}

	private static string RemoveExtraSpaceAndHandleHTMLSpacing(string input)
	{
		string input2 = ReplaceWithRegex(rgxParagraphStart, input, "<p>&#160;</p><p");
		input2 = ReplaceWithRegex(rgxUnorderedList, input2, "<p>&#160;</p><ul");
		input2 = ReplaceWithRegex(rgxOrderedList, input2, "<p>&#160;</p><ol");
		input2 = ReplaceWithRegex(rgxListItem, input2, "<p>&#160;</p><li");
		string input3 = ReplaceWithRegex(rgxBreak, input2, "<p>&#160;</p>");
		return ReplaceWithRegex(rgxMultiSpaces, input3, "<p>&#160;</p>");
	}

	public static string StripHTMLToPlainText(string input)
	{
		return SafeHtmlWrapper.StripHtmlToPlainText(RemoveExtraSpaceAndHandleHTMLSpacing(input), includingNbsp: true, includingNCR: true);
	}
}

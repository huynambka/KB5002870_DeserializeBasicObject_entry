namespace Microsoft.Office.Visio.Server.Model;

internal static class Codepoint
{
	internal const char EndText = '\0';

	internal const char Backspace = '\b';

	internal const char Tab = '\t';

	internal const char EndPara = '\n';

	internal const char Wildcard = '\v';

	internal const char FormFeed = '\f';

	internal const char CarriageReturn = '\r';

	internal const char ShiftOut = '\u000e';

	internal const char NoBreakspace = '\u00a0';

	internal const char Dischyphen = '\u00ad';

	internal const char EscField = '￼';

	internal const char C0ControlLast = '\u001f';

	internal const char Space = ' ';

	internal const char QuotationMark = '"';

	internal const char Apostrophe = '\'';

	internal const char Hyphen = '-';

	internal const char SpaceFirst = '\u2000';

	internal const char SpaceLast = '\u200b';

	internal const char NoBreakHyphen = '‑';

	internal const char QuoteLeft = '‘';

	internal const char QuoteRight = '’';

	internal const char QuoteDoubleLeft = '“';

	internal const char QuoteDoubleRight = '”';

	internal const char NarrowNoBreakSpace = '\u202f';

	internal const char CJKIdeographicSpace = '\u3000';

	internal static bool IsCodepointValidForTextStream(char codePoint)
	{
		bool flag = IsCodepointInRange(codePoint, '\0', '\b') || IsCodepointInRange(codePoint, '\v', '\f') || IsCodepointInRange(codePoint, '\u000e', '\u001f') || codePoint >= '\ufffe';
		return !flag;
	}

	internal static bool IsCodepointSpace(char codePoint)
	{
		if (codePoint != ' ' && codePoint != '\u00a0' && !IsCodepointInRange(codePoint, '\u2000', '\u200b') && codePoint != '\u202f')
		{
			return codePoint == '\u3000';
		}
		return true;
	}

	internal static bool IsCodepointInRange(char codePoint, char first, char last)
	{
		if (codePoint >= first)
		{
			return codePoint <= last;
		}
		return false;
	}
}

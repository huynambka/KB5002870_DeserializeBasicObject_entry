using System.Text.RegularExpressions;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

internal sealed class WordSeparator
{
	private const string WordSeparators = "[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]";

	private static readonly Regex WordSeperatorsRegex = new Regex("[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex WordSeperatorsRegexKilled = new Regex("[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]");

	private static readonly Regex Pattern = new Regex("^[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]+|[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]+$|[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]+(?=[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba])", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex PatternKilled = new Regex("^[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]+|[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]+$|[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba]+(?=[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\%\\¤\\<\\>\\@\\=\\xa1\\xbf\\xaa\\xba])", RegexOptions.Compiled);

	public static string[] Tokenize(string term)
	{
		term = term ?? string.Empty;
		term = FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", Pattern, PatternKilled).Replace(term, string.Empty);
		return FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", WordSeperatorsRegex, WordSeperatorsRegexKilled).Split(term);
	}

	public static bool ContainsMultipleWords(string term)
	{
		return FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", WordSeperatorsRegex, WordSeperatorsRegexKilled).IsMatch(term);
	}
}

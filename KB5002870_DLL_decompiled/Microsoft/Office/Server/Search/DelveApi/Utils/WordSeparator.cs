using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.DelveApi.Utils;

internal sealed class WordSeparator
{
	private const string WordSeparators = "[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba]";

	public static string[] Tokenize(string term)
	{
		term = term ?? string.Empty;
		term = Regex.Replace(term, "^[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba]+|[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba]+$|[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba]+(?=[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba])", string.Empty);
		return Regex.Split(term, "[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba]");
	}

	public static bool ContainsMultipleWords(string term)
	{
		return Regex.IsMatch(term, "[\\.\\:\\;\\,\\s-_\\(\\)\\/\\\\\"\\u2018\\u2019\\u201c\\u201d\\xab\\xbb\\!\\?\\#\\&\\+\\¤\\<\\>\\@\\+\\=\\xa1\\xbf\\xaa\\xba]");
	}
}

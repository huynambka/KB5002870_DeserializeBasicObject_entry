using System.Text.RegularExpressions;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class LayoutsApplication : BaseApplication
{
	private const string LayoutsLcidRegexString = "^\\/_layouts\\/(\\d{2}\\/)?(?<lcid>\\d{4,})\\/";

	private static Regex s_LayoutsLangRegex;

	private static Regex LayoutsLangRegex
	{
		get
		{
			if (s_LayoutsLangRegex == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (s_LayoutsLangRegex == null)
					{
						s_LayoutsLangRegex = new Regex("^\\/_layouts\\/(\\d{2}\\/)?(?<lcid>\\d{4,})\\/", RegexOptions.Compiled);
					}
				}
			}
			return s_LayoutsLangRegex;
		}
	}

	internal static bool IsLcidPath(string path)
	{
		Match match = LayoutsLangRegex.Match(path);
		return match.Success;
	}
}

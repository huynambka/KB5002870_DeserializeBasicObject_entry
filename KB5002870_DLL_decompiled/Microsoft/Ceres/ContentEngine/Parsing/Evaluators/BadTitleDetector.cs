using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal static class BadTitleDetector
{
	private static readonly Dictionary<string, List<string>> badTitles;

	static BadTitleDetector()
	{
		badTitles = new Dictionary<string, List<string>>();
		badTitles.Add("Microsoft PowerPoint", new List<string> { "Slide 1", "PowerPoint Presentation", "Title of Presentation", "スライド 1", "PowerPoint プレゼンテーション" });
	}

	internal static bool IsBadTitleForFormat(string title, string formatName)
	{
		if (badTitles.ContainsKey(formatName))
		{
			return badTitles[formatName].Contains(title);
		}
		return false;
	}
}

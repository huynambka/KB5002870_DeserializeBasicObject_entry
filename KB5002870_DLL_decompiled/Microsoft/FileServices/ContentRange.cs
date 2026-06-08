using System.Text.RegularExpressions;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

internal class ContentRange
{
	private static readonly Regex Pattern = new Regex("^[Bb]ytes (?<start>[\\d]+)-(?<end>[\\d]+)/(?<totallength>[\\d]+)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex PatternKilled = new Regex("^[Bb]ytes (?<start>[\\d]+)-(?<end>[\\d]+)/(?<totallength>[\\d]+)$", RegexOptions.Compiled);

	public long StartOffset { get; private set; }

	public long EndOffset { get; private set; }

	public long TotalLength { get; private set; }

	public long Length { get; private set; }

	private ContentRange(long start, long end, long totalLength)
	{
		StartOffset = start;
		EndOffset = end;
		TotalLength = totalLength;
		Length = end - start + 1;
	}

	public static ContentRange TryParse(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			Match match = FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", Pattern, PatternKilled).Match(value);
			if (match.Success && TryExtractValue(match, "start", out var value2) && TryExtractValue(match, "end", out var value3) && TryExtractValue(match, "totallength", out var value4))
			{
				if (value2 < 0 || value3 < 0 || value4 <= 0 || value2 > value3 || value3 >= value4)
				{
					return null;
				}
				return new ContentRange(value2, value3, value4);
			}
		}
		return null;
	}

	private static bool TryExtractValue(Match match, string group, out long value)
	{
		value = 0L;
		Group obj = match.Groups[group];
		if (obj != null && obj.Captures.Count == 1)
		{
			return long.TryParse(obj.Captures[0].Value, out value);
		}
		return false;
	}
}

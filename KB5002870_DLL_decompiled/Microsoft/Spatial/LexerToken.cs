using System;

namespace Microsoft.Spatial;

internal class LexerToken
{
	public string Text { get; set; }

	public int Type { get; set; }

	public bool MatchToken(int targetType, string targetText, StringComparison comparison)
	{
		if (Type == targetType)
		{
			if (!string.IsNullOrEmpty(targetText))
			{
				return Text.Equals(targetText, comparison);
			}
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return "Type:[" + Type + "] Text:[" + Text + "]";
	}
}

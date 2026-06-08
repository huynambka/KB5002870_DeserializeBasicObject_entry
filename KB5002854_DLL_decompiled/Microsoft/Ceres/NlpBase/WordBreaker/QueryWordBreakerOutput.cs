namespace Microsoft.Ceres.NlpBase.WordBreaker;

public struct QueryWordBreakerOutput
{
	public string TokenText { get; private set; }

	public bool IsWildCard { get; private set; }

	public bool IsNormalized { get; private set; }

	public int Start { get; private set; }

	public int End { get; private set; }

	public int LengthOfSegment { get; set; }

	public float Weight { get; set; }

	public bool IsPhrase { get; set; }

	public QueryWordBreakerOutput(string tokenText, bool isWildCard, bool isNormalized, int start, int end, float weight)
	{
		this = default(QueryWordBreakerOutput);
		TokenText = tokenText;
		IsWildCard = isWildCard;
		IsNormalized = isNormalized;
		Start = start;
		End = end;
		LengthOfSegment = 0;
		Weight = weight;
	}
}

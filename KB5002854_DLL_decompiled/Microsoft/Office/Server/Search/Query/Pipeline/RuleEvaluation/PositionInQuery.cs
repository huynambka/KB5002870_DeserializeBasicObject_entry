using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal struct PositionInQuery
{
	public long Start;

	public long End;

	public MatchingOptions Where;

	public long RemainderStart;

	public long RemainderEnd;

	public long Length
	{
		get
		{
			if (End > Start)
			{
				return End - Start;
			}
			return 0L;
		}
	}
}

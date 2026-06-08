namespace Microsoft.Office.Server.Search.SubstrateSearch;

public static class SearchEvaluationModeExtensions
{
	public static bool IsBlocking(this SearchEvaluationMode mode)
	{
		switch (mode)
		{
		case SearchEvaluationMode.Canned:
		case SearchEvaluationMode.QueryForwarding:
			return true;
		default:
			return false;
		}
	}

	public static bool IsEcho(this SearchEvaluationMode mode)
	{
		switch (mode)
		{
		case SearchEvaluationMode.QueryEchoing:
		case SearchEvaluationMode.QueryEchoingFull:
		case SearchEvaluationMode.QueryExtendedEchoing:
		case SearchEvaluationMode.QueryExtendedEchoingFull:
			return true;
		default:
			return false;
		}
	}

	public static bool IsFullEcho(this SearchEvaluationMode mode)
	{
		switch (mode)
		{
		case SearchEvaluationMode.QueryEchoingFull:
		case SearchEvaluationMode.QueryExtendedEchoingFull:
			return true;
		default:
			return false;
		}
	}
}

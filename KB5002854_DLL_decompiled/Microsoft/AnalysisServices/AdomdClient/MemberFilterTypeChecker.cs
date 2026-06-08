namespace Microsoft.AnalysisServices.AdomdClient;

internal static class MemberFilterTypeChecker
{
	internal static bool IsValidMemberFilterType(MemberFilterType type)
	{
		if (type >= MemberFilterType.Equals)
		{
			return type <= MemberFilterType.Contains;
		}
		return false;
	}
}

namespace Microsoft.Office.Server.Search.Administration;

internal class SpecialTermsCommon
{
	internal const string Proc_AddSpecialTerm = "dbo.proc_MSS_AddSpecialTerm";

	internal const string Proc_DeleteSpecialTerm = "dbo.proc_MSS_DeleteSpecialTerm";

	internal const string Proc_AddSynonym = "dbo.proc_MSS_AddSynonym";

	internal const string Proc_DeleteSynonym = "dbo.proc_MSS_DeleteSynonym";

	internal const string Proc_GetSpecialTerms = "dbo.proc_MSS_GetSpecialTerms";

	internal const string Proc_GetSpecialTermsCount = "dbo.proc_MSS_GetSpecialTermsCount";

	internal const string Proc_GetSpecialTermsForBestBet = "dbo.proc_MSS_GetSpecialTermsForBestBet";

	internal const string Proc_GetSpecialTermsCountForBestBet = "dbo.proc_MSS_GetSpecialTermsCountForBestBet";

	internal const string Proc_GetSpecialTerm = "dbo.proc_MSS_GetSpecialTerm";

	internal const string Proc_UpdateSpecialTerm = "dbo.proc_MSS_UpdateSpecialTerm";

	internal const string Proc_GetAllBestBets = "dbo.proc_MSS_GetAllBestBets";

	internal const string Proc_GetBestBetsCount = "dbo.proc_MSS_GetBestBetsCount";

	internal const string Proc_GetAllBestBetsCount = "dbo.proc_MSS_GetAllBestBetsCount";

	internal const string Proc_GetBestBets = "dbo.proc_MSS_GetBestBets";

	internal const string Proc_GetBestBetsOrder = "dbo.proc_MSS_GetBestBetsOrder";

	internal const string Proc_GetBestBet = "dbo.proc_MSS_GetBestBet";

	internal const string Proc_GetBestBetForSpecialTerm = "dbo.proc_MSS_GetBestBetForSpecialTerm";

	internal const string Proc_GetSynonym = "dbo.proc_MSS_GetSynonym";

	internal const string Proc_GetSynonyms = "dbo.proc_MSS_GetSynonyms";

	internal const string Proc_GetSynonymsCount = "dbo.proc_MSS_GetSynonymsCount";

	internal const string Proc_AddBestBetLink = "dbo.proc_MSS_AddBestBetLink";

	internal const string Proc_DeleteBestBetLink = "dbo.proc_MSS_DeleteBestBetLink";

	internal const string Proc_AddBestBet = "dbo.proc_MSS_AddBestBet";

	internal const string Proc_UpdateBestBet = "dbo.proc_MSS_UpdateBestBet";

	internal const string Proc_UpdateBestBetOrder = "dbo.proc_MSS_UpdateBestBetOrder";

	internal const string SpecialTermError = "SPECIAL TERM ERROR";

	internal static int MaxCharactersInTerm = 100;

	internal static int MaxCharactersInDescription = 500;

	internal static int MaxCharactersInSourceTitle = 50;

	internal static int MaxCharactersInTitle = 100;

	internal static int MaxConsumerGpIdSize = 50;

	internal static int MaxUrlSize = 2048;

	internal static void ThrowIfParentIsNull(Keywords parent)
	{
	}

	internal static void ThrowIfParentIsNull(Keyword parent)
	{
	}

	internal static void ThrowIfParentIsNull(BestBet parent)
	{
	}
}

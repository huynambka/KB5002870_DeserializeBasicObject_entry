using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

internal sealed class WBSQM
{
	private const int DATAID_TCSCWebpartQueryLanguageCHT = 7297;

	private const int DATAID_TCSCWebpartSearchScopeBoth = 7298;

	private const int DATAID_TCSCWebpartSearchScopeCHS = 7299;

	private const int DATAID_TCSCWebpartSearchScopeCHT = 7300;

	private const int DATAID_TCSCWebpartDisplayCHSResultInCHT = 7301;

	private const int DATAID_TCSCWebpartDisplayCHTResultInCHS = 7302;

	private const int DATAID_TCSCWebpartQueryLanguageCHS = 7303;

	private const int DATAID_TCSCWebpartViewByRelevance = 7304;

	private const int DATAID_TCSCWebpartViewByLanguage = 7305;

	internal static void IncOne_TCSCWebpartQueryLanguageCHT()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTBROWSERLANGUAGE);
	}

	internal static void IncOne_TCSCWebpartSearchScopeBoth()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTSEARCHSCOPEBOTH);
	}

	internal static void IncOne_TCSCWebpartSearchScopeCHS()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTSEARCHSCOPECHS);
	}

	internal static void IncOne_TCSCWebpartSearchScopeCHT()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTSEARCHSCOPECHT);
	}

	internal static void IncOne_TCSCWebpartDisplayCHSResultInCHT()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTDISPLAYCHSRESULTINCHT);
	}

	internal static void IncOne_TCSCWebpartDisplayCHTResultInCHS()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTDISPLAYCHTRESULTINCHS);
	}

	internal static void IncOne_TCSCWebpartQueryLanguageCHS()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTDISPLAYRESULTINCURRENT);
	}

	internal static void IncOne_TCSCWebpartViewByRelevance()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTVIEWBYRELEVANCE);
	}

	internal static void IncOne_TCSCWebpartViewByLanguage()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_TCSCWEBPARTVIEWBYLANGUAGE);
	}
}

using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

internal interface IRefinementConfigPersistence
{
	TermRefinementConfig GetTermRefinementConfig(Term term);

	void SaveTermRefinementConfig(Term term, RefinementConfiguration refinementConfiguration);

	TermDescendantsInfo GetDescendantsInfo(Term term);
}

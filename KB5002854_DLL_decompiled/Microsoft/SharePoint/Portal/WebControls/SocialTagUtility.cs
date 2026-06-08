using System;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SocialTagUtility
{
	internal static string TermIDQueryString = "termid";

	internal static char NameDelimiter = ';';

	internal static char IDDelimiter = ' ';

	internal static Term GetTerm(Guid termID)
	{
		int WorkingLCID;
		return GetTerm(termID, out WorkingLCID);
	}

	internal static Term GetTerm(Guid termID, out int WorkingLCID)
	{
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		TaxonomySession taxonomySession = proxy.GetTaxonomySession(SPServiceContext.Current);
		WorkingLCID = taxonomySession.DefaultKeywordsTermStore.WorkingLanguage;
		return taxonomySession.GetTerm(termID);
	}

	internal static TermCollection GetTermsWithName(string termName, int LCID)
	{
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		TaxonomySession taxonomySession = proxy.GetTaxonomySession(SPServiceContext.Current);
		return taxonomySession.GetTerms(termName, LCID, trimUnavailable: true);
	}
}

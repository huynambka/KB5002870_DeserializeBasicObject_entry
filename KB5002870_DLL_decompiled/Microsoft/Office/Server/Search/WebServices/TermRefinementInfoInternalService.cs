using System;
using System.Security.Permissions;
using System.Web.Script.Services;
using System.Web.Services;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.RefinementUtilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebServices;

[ScriptService]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/office/server/search/termrefinementinfointernalservice/soap/", Name = "TermRefinementInfoInternalService internal web service", Description = "This web service is designed for Client side UI to load refinement configuration for a specific term")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class TermRefinementInfoInternalService : WebService
{
	private const string ClassLogPrefix = "TermRefinementInfoInternalService";

	public TermRefinementInfoInternalService()
	{
		InitializeComponent();
		base.Context.Response.AppendHeader("X-Content-Type-Options", "nosniff");
	}

	private void InitializeComponent()
	{
	}

	private static string GetEncodedResourceString(string key)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(key);
		return SPHttpUtility.HtmlEncode(stringByStringId);
	}

	private static Term RetrieveTerm(Guid termStoreGuid, Guid termSetGuid, Guid termGuid, bool retrieveEntireTermSet, out string errorMessage)
	{
		string text = "TermRefinementInfoInternalServiceRetrieveTerm";
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site, updateCache: true);
		Microsoft.SharePoint.Taxonomy.TermStore termStore = null;
		if (taxonomySession.TermStores != null && taxonomySession.TermStores.Count > 0)
		{
			foreach (Microsoft.SharePoint.Taxonomy.TermStore termStore2 in taxonomySession.TermStores)
			{
				if (termStore2.Id == termStoreGuid)
				{
					termStore = termStore2;
					break;
				}
			}
		}
		if (termStore == null)
		{
			errorMessage = string.Format(GetEncodedResourceString("IBFN_FacetedNavigationTab_TermStoreNotFoundErrorMessageFormat"), termStoreGuid);
			ULS.SendTraceTag(1954504u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text + "Failed to find term store, id:{0}", termStoreGuid);
			return null;
		}
		TermSet termSet = termStore.GetTermSet(termSetGuid);
		if (termSet == null)
		{
			errorMessage = string.Format(GetEncodedResourceString("IBFN_FacetedNavigationTab_TermSetNotFoundErrorMessageFormat"), termSetGuid);
			ULS.SendTraceTag(1954505u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text + "Failed to find term set {0} in term store {1}", termSetGuid, termStoreGuid);
			return null;
		}
		if (retrieveEntireTermSet)
		{
			termSet.GetAllTerms();
		}
		Term term = termSet.GetTerm(termGuid);
		if (term == null)
		{
			errorMessage = string.Format(GetEncodedResourceString("IBFN_FacetedNavigationTab_TermNotFoundErrorMessageFormat"), termGuid);
			ULS.SendTraceTag(1954506u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text + "Failed to find term {0} in term set {1} from term store {0}", termGuid, termSetGuid, termStoreGuid);
			return null;
		}
		errorMessage = null;
		return term;
	}

	[WebMethod]
	public TermRefinementInfoWebServiceResult GetTermRefinementInfo(Guid termStoreId, Guid termSetId, Guid termId)
	{
		string text = "TermRefinementInfoInternalServiceGetTermRefinementInfo:";
		ULS.SendTraceTag(2168004u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, text + "Enter, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
		TermRefinementInfoWebServiceResult termRefinementInfoWebServiceResult = new TermRefinementInfoWebServiceResult();
		string errorMessage = null;
		Term term = RetrieveTerm(termStoreId, termSetId, termId, retrieveEntireTermSet: false, out errorMessage);
		string encodedResourceString = GetEncodedResourceString("IBFN_FacetedNavigationTab_ConfigurationRetrievalFailedErrorMessage");
		if (term == null)
		{
			termRefinementInfoWebServiceResult.Error = errorMessage ?? encodedResourceString;
			ULS.SendTraceTag(1954507u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text + "Null term retrieved, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
			return termRefinementInfoWebServiceResult;
		}
		IRefinementConfigPersistence refinementConfigPersistence = new RefinementConfigPersistence();
		TermRefinementConfig termRefinementConfig = refinementConfigPersistence.GetTermRefinementConfig(term);
		if (termRefinementConfig == null)
		{
			termRefinementInfoWebServiceResult.Error = encodedResourceString;
			ULS.SendTraceTag(1954508u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text + "Null TermRefinementConfig retrieved, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
			return termRefinementInfoWebServiceResult;
		}
		TermRefinementInfo termRefinementInfo = new TermRefinementInfo();
		termRefinementInfo.RefinementConfiguration = termRefinementConfig.RefinementConfiguration;
		termRefinementInfo.InheritanceMode = termRefinementConfig.InheritanceMode;
		Term term2;
		if (!term.IsPinned)
		{
			term2 = ((termRefinementConfig.ConfigurationSource == null) ? null : termRefinementConfig.ConfigurationSource);
		}
		else
		{
			Term pinSource = RefinementConfigPersistence.GetPinSource(term);
			term2 = pinSource;
		}
		termRefinementInfo.ConfigurationSource = ((term2 == null) ? null : new TermInfo(term2));
		termRefinementInfoWebServiceResult.TermRefinementInfo = termRefinementInfo;
		ULS.SendTraceTag(2168005u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, text + "Leave, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
		return termRefinementInfoWebServiceResult;
	}

	[WebMethod]
	public TermDescendantsInfoWebServiceResult ComputeTermDescendantsInfo(Guid termStoreId, Guid termSetId, Guid termId)
	{
		string text = "TermRefinementInfoInternalServiceComputeTermDescendantsInfo:";
		ULS.SendTraceTag(2377415u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, text + "Enter, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
		TermDescendantsInfoWebServiceResult termDescendantsInfoWebServiceResult = new TermDescendantsInfoWebServiceResult();
		IRefinementConfigPersistence refinementConfigPersistence = new RefinementConfigPersistence();
		string errorMessage = null;
		Term term = RetrieveTerm(termStoreId, termSetId, termId, retrieveEntireTermSet: true, out errorMessage);
		if (term == null)
		{
			termDescendantsInfoWebServiceResult.Error = errorMessage;
			ULS.SendTraceTag(2377416u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, text + "Null term retrieved, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
			return termDescendantsInfoWebServiceResult;
		}
		TermDescendantsInfo descendantsInfo = refinementConfigPersistence.GetDescendantsInfo(term);
		termDescendantsInfoWebServiceResult.DescendantsInfo = descendantsInfo;
		ULS.SendTraceTag(2377417u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, text + "Leave, term store ID: {0}, term set ID: {1}, term ID: {2}", termStoreId, termSetId, termId);
		return termDescendantsInfoWebServiceResult;
	}
}

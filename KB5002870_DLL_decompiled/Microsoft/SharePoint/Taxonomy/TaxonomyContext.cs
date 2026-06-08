using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomyContext
{
	internal const string HttpContextKey = "TaxonomyContext";

	internal const string UrlKeyTermStoreId = "TERMSTOREID";

	internal const string UrlKeyTermSetId = "TERMSETID";

	internal const string UrlKeyTermId = "TERMID";

	private Term contextTerm;

	internal static TaxonomyContext Current
	{
		get
		{
			TaxonomyContext taxonomyContext = null;
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				taxonomyContext = current.Items["TaxonomyContext"] as TaxonomyContext;
				if (taxonomyContext == null)
				{
					taxonomyContext = new TaxonomyContext();
					current.Items["TaxonomyContext"] = taxonomyContext;
				}
			}
			return taxonomyContext;
		}
	}

	internal Term Term
	{
		get
		{
			if (contextTerm == null)
			{
				contextTerm = GetContextTerm();
			}
			return contextTerm;
		}
		set
		{
			if (contextTerm == null)
			{
				contextTerm = value;
				return;
			}
			throw new InvalidOperationException(Resources.GetString("TaxonomyContextErrorCannotModifyContext"));
		}
	}

	private TaxonomyContext()
	{
	}

	internal static string GetUrlParamString(Term term)
	{
		if (term == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(11);
		stringBuilder.Append("TERMSTOREID".ToLowerInvariant());
		stringBuilder.Append("=");
		stringBuilder.Append(term.TermStore.Id.ToString("D"));
		stringBuilder.Append("&");
		stringBuilder.Append("TERMSETID".ToLowerInvariant());
		stringBuilder.Append("=");
		stringBuilder.Append(term.TermSet.Id.ToString("D"));
		stringBuilder.Append("&");
		stringBuilder.Append("TERMID".ToLowerInvariant());
		stringBuilder.Append("=");
		stringBuilder.Append(term.Id.ToString("D"));
		return stringBuilder.ToString();
	}

	internal bool HasTerm()
	{
		if (HttpContext.Current != null)
		{
			if (contextTerm != null)
			{
				return true;
			}
			Guid termStoreId;
			Guid termSetId;
			Guid termId;
			return GetContextTermInfo(HttpContext.Current.Request, out termStoreId, out termSetId, out termId);
		}
		return false;
	}

	internal static Term GetTerm(Guid termStoreId, Guid termSetId, Guid termId)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		ULS.SendTraceTag(86159u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TaxonomyContext.GetTerm(termStoreId={0}, termSetId={1}, termId={2})", termStoreId.ToString(), termSetId.ToString(), termId.ToString());
		Term term = null;
		SPMonitoredScope val = new SPMonitoredScope("TaxonomyContext.GetTerm", 500u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (SPContext.Current != null)
			{
				TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
				TermStore item = taxonomySession.TermStores.GetItem(termStoreId);
				if (item != null)
				{
					term = item.GetTerm(termSetId, termId);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(86161u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TaxonomyContext.GetTerm(termStoreId={0}, termSetId={1}, termId={2}) - term {3}found", termStoreId, termSetId, termId, (term == null) ? "NOT " : string.Empty);
		return term;
	}

	internal static void ConfigureContextControl(TaxonomyWebTaggingControl contextControl, Guid termStoreId, Guid termSetId)
	{
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		list.Add(termStoreId);
		list2.Add(termSetId);
		ConfigureContextControl(contextControl, list, list2);
	}

	internal static void ConfigureContextControl(TaxonomyWebTaggingControl contextControl, List<Guid> termStoreIds, List<Guid> termSetIds)
	{
		CommonUtilities.ConfirmNotNull(contextControl, "contextControl");
		CommonUtilities.ConfirmNotNull(termStoreIds, "termStoreIds");
		CommonUtilities.ConfirmNotNull(termSetIds, "termSetIds");
		string listString = CommonUtilities.GetListString(termStoreIds, ';');
		string listString2 = CommonUtilities.GetListString(termSetIds, ';');
		CommonUtilities.ConfirmNotNull(listString, "termStoreList");
		CommonUtilities.ConfirmNotNull(listString2, "termSetList");
		bool flag = termSetIds.Count != 1 || termSetIds.Contains(Guid.Empty);
		contextControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		contextControl.IsMulti = false;
		contextControl.IsIncludeDeprecated = false;
		contextControl.Language = CultureInfo.CurrentUICulture.LCID;
		contextControl.SSPList = listString;
		contextControl.TermSetList = listString2;
		contextControl.IsSpanTermSets = flag;
		contextControl.IsSpanTermStores = flag || termStoreIds.Count > 1;
		contextControl.IsDisplayPickerButton = true;
		contextControl.Language = CultureInfo.CurrentUICulture.LCID;
		contextControl.IsAddTerms = false;
		contextControl.AllowFillIn = false;
		if (SPContext.Current.Site.Features[FeatureIds.Taxonomy] == null)
		{
			contextControl.Enabled = false;
		}
	}

	private static Term GetContextTerm()
	{
		Term result = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			result = GetContextTerm(current.Request);
		}
		return result;
	}

	private static Term GetContextTerm(HttpRequest httpRequest)
	{
		ULS.SendTraceTag(86162u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin: TaxonomyContext.GetTerm(HttpRequest)");
		Term result = null;
		if (httpRequest != null)
		{
			Guid termStoreId = Guid.Empty;
			Guid termSetId = Guid.Empty;
			Guid termId = Guid.Empty;
			if (GetContextTermInfo(httpRequest, out termStoreId, out termSetId, out termId))
			{
				result = GetTerm(termStoreId, termSetId, termId);
			}
		}
		ULS.SendTraceTag(86163u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End: TaxonomyContext.GetTerm(HttpRequest)");
		return result;
	}

	private static bool GetContextTermInfo(HttpRequest httpRequest, out Guid termStoreId, out Guid termSetId, out Guid termId)
	{
		termStoreId = Guid.Empty;
		termSetId = Guid.Empty;
		termId = Guid.Empty;
		if (httpRequest != null)
		{
			NameValueCollection queryString = httpRequest.QueryString;
			if (queryString != null)
			{
				int num = 0;
				foreach (string key in queryString.Keys)
				{
					if (key == null)
					{
						continue;
					}
					switch (key.ToUpperInvariant())
					{
					case "TERMSTOREID":
						if ((num & 4) == 0 && TryParseGuidParam(queryString.GetValues("TERMSTOREID"), out termStoreId))
						{
							num |= 4;
						}
						break;
					case "TERMSETID":
						if ((num & 2) == 0 && TryParseGuidParam(queryString.GetValues("TERMSETID"), out termSetId))
						{
							num |= 2;
						}
						break;
					case "TERMID":
						if ((num & 1) == 0 && TryParseGuidParam(queryString.GetValues("TERMID"), out termId))
						{
							num |= 1;
						}
						break;
					}
					if (num == 7)
					{
						break;
					}
				}
				if (num == 7)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool TryParseGuidParam(string[] values, out Guid guid)
	{
		if ((values != null) & (values.Length > 0))
		{
			string input = SPHttpUtility.UrlKeyValueDecode(values[0]);
			if (Guid.TryParse(input, out guid))
			{
				return true;
			}
		}
		guid = Guid.Empty;
		return false;
	}
}

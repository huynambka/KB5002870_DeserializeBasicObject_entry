using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true, ConcurrencyMode = ConcurrencyMode.Multiple)]
public class ImsQueryInternalLocalMonitoring : IImsService
{
	private readonly ImsQueryInternal Service;

	public ImsQueryInternalLocalMonitoring(ImsQueryInternal service)
	{
		Service = service;
	}

	public ResultTableCollection Execute(QueryProperties properties, Guid ssaId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		ClaimsIdentity val = new ClaimsIdentity();
		val.Claims.Add(new Claim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", string.Format(CultureInfo.InvariantCulture, "spo-grid-all-users/{0}", new object[1] { properties.PartitionId }), "http://www.w3.org/2001/XMLSchema#string", "Forms:rolemanager"));
		val.Claims.Add(new Claim(string.Format(CultureInfo.InvariantCulture, "http://sharepoint.microsoft.com/claims/2009/08/isauthenticated"), string.Format(CultureInfo.InvariantCulture, "True"), string.Format(CultureInfo.InvariantCulture, "http://www.w3.org/2001/XMLSchema#string"), "SharePoint", "SecurityTokenService"));
		ClaimsPrincipal currentPrincipal = new ClaimsPrincipal((IEnumerable<IClaimsIdentity>)(object)new ClaimsIdentity[1] { val });
		IPrincipal currentPrincipal2 = Thread.CurrentPrincipal;
		Thread.CurrentPrincipal = (IPrincipal)currentPrincipal;
		try
		{
			if (!properties.ContainsKey(ImsQueryInternalMonitoringConstants.ImsLocalMonitoringPropertyName))
			{
				properties[ImsQueryInternalMonitoringConstants.ImsLocalMonitoringPropertyName] = true;
			}
			return Service.Execute(properties, ssaId);
		}
		finally
		{
			Thread.CurrentPrincipal = currentPrincipal2;
		}
	}

	public QuerySuggestionResults GetQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fPreQuerySuggestions, bool fHitHighlighting, bool fCapitalizeFirstLetters, bool fPrefixMatchAllTerms)
	{
		throw new NotImplementedException();
	}

	public QuerySuggestionResults GetZeroTermsQuerySuggestionsWithResults(QueryProperties properties, int iNumberOfQuerySuggestions, int iNumberOfResultSuggestions, bool fCapitalizeFirstLetters)
	{
		throw new NotImplementedException();
	}

	public QueryAutoCompletionResults GetQueryCompletions(QueryProperties properties, int numberOfCompletions, string sources, int cursorPosition)
	{
		throw new NotImplementedException();
	}

	public string GetSearchTerms(KeywordQueryProperties properties)
	{
		throw new NotImplementedException();
	}

	public IDictionary<string, string> GetServiceProperties()
	{
		throw new NotImplementedException();
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		throw new NotImplementedException();
	}
}

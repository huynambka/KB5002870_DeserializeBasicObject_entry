using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST;

internal sealed class TaxonomySuggestionsSource : SharePointRestApiBase
{
	private const string SharePointTaxonomyInternalService = "_vti_bin/TaxonomyInternalService.json/GetSuggestions";

	public TaxonomySuggestionsSource(IDelveApiContext apiContext, IHttpClient httpClient)
		: base(apiContext, httpClient, DelveApiErrorCode.SPOTaxonomyAuthorizationError, DelveApiErrorCode.SPOTaxonomyForbiddenError, DelveApiErrorCode.SPOTaxonomyFailed)
	{
	}

	public Task<List<ProfilePropertySuggestions>> GetTaxonomySuggestions(string propertyName, string startPhrase)
	{
		propertyName = SharePointProfilePropertyNameMap.MapToSPoPropertyName(propertyName);
		ProfilePropertyTaxonomyRequest profilePropertyTaxonomyRequest = new ProfilePropertyTaxonomyRequest();
		profilePropertyTaxonomyRequest.Start = startPhrase;
		HttpContent content = new StringContent(JsonConvert.SerializeObject((object)profilePropertyTaxonomyRequest));
		return GetTaxonomySuggestionsRest(content);
	}

	private List<ProfilePropertySuggestions> ConvertPropertySuggestions(List<ProfilePropertyTaxonomySuggestionGroups> suggestionGroups)
	{
		List<ProfilePropertySuggestions> list = new List<ProfilePropertySuggestions>();
		foreach (ProfilePropertyTaxonomySuggestionGroups suggestionGroup in suggestionGroups)
		{
			foreach (ProfilePropertyTaxonomySuggestion suggestion in suggestionGroup.Suggestions)
			{
				ProfilePropertySuggestions profilePropertySuggestions = new ProfilePropertySuggestions();
				profilePropertySuggestions.DisplayName = suggestion.DefaultLabel;
				profilePropertySuggestions.TermPath = suggestion.Paths.FirstOrDefault();
				profilePropertySuggestions.TermId = suggestion.Id;
				profilePropertySuggestions.Synonyms = suggestion.Synonyms;
				list.Add(profilePropertySuggestions);
			}
		}
		return list;
	}

	public async Task<List<ProfilePropertySuggestions>> GetTaxonomySuggestionsRest(HttpContent content)
	{
		return ConvertPropertySuggestions((await PerformSharePointPostRequestAsync<JsonResponseWrapper<ProfilePropertyTaxonomySuggestionsContainer>>(base.SharePointServerUrl.Append("_vti_bin/TaxonomyInternalService.json/GetSuggestions"), content, "GetTaxonomySuggestionsRest").ConfigureAwait(continueOnCapturedContext: false)).D.Groups);
	}
}

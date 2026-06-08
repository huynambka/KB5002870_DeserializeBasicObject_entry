using System;
using System.Collections.Generic;
using Microsoft.SubstrateSearch.Api.PublicSchema;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class PersonalRelevanceContextQueryBuilder
{
	internal static JObject Build(SearchRequestConfig searchRequestConfig)
	{
		SpoSearchRequest spoSearchRequest = new SpoSearchRequest();
		spoSearchRequest.RawSpoRequestBody = "{\"request\": {\"Querytext\": \"DummyQueryText\"}}";
		spoSearchRequest.MultiGeoConfiguration = new SpoMultiGeoConfiguration
		{
			Endpoints = new List<SpoMultiGeoTarget>
			{
				new SpoMultiGeoTarget
				{
					Endpoint = new Uri("https://outlook.office.com"),
					GeoLocation = "Global"
				}
			}
		};
		spoSearchRequest.PersonalRelevanceContext = new PersonalRelevanceContext
		{
			Type = PersonalRelevanceType.Documents
		};
		spoSearchRequest.WarmupMode = SpoWarmupMode.Debug;
		spoSearchRequest.Scenario = "spoquery.PersonalRelevance_FetchContext";
		SpoSearchRequest spoSearchRequest2 = spoSearchRequest;
		return JObject.FromObject((object)spoSearchRequest2);
	}
}

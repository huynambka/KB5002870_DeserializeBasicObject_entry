using System;
using Microsoft.SubstrateSearch.Api.PublicSchema;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public class ResultConverter : JsonConverter
{
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		throw new NotImplementedException();
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		SearchResult searchResult = new SearchResult();
		serializer.Populate(reader, (object)searchResult);
		return searchResult;
	}

	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(Result);
	}
}

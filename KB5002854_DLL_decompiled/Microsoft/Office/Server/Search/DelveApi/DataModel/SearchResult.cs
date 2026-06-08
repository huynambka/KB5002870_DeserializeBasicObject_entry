using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
internal sealed class SearchResult<T> : IVersionable<SearchResult<T>> where T : IVersionable<T>
{
	[DataMember]
	public int TotalCount { get; set; }

	[DataMember]
	public int Count { get; set; }

	[DataMember]
	public int Offset { get; set; }

	[DataMember]
	public string QueryText { get; set; }

	[DataMember]
	public IList<T> Results { get; set; }

	public SearchResult<T> ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		if (version >= 1 && version < 1)
		{
			SearchResult<T> searchResult = new SearchResult<T>();
			searchResult.TotalCount = TotalCount;
			searchResult.Count = Count;
			searchResult.Offset = Offset;
			searchResult.Results = Results.Select((T x) => x.ToVersion(version)).ToList();
			searchResult.QueryText = QueryText;
			return searchResult;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}

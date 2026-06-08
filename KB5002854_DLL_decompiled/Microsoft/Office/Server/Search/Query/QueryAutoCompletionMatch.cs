using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Query;

[ClientCallableType(Name = "QueryAutoCompletionMatch", ServerTypeId = "{A2D57556-71DD-447A-8B8F-00EF0AE9AFD5}", ValueObject = true)]
[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class QueryAutoCompletionMatch
{
	[ClientCallable]
	[DataMember]
	public string MatchType { get; set; }

	[ClientCallable]
	[DataMember]
	public string SourceName { get; set; }

	[ClientCallable]
	[DataMember]
	public long Start { get; set; }

	[ClientCallable]
	[DataMember]
	public long Length { get; set; }

	[ClientCallable]
	[DataMember]
	public string Key { get; set; }

	[ClientCallable]
	[DataMember]
	public string Value { get; set; }

	[ClientCallable]
	[DataMember]
	public double Score { get; set; }

	[ClientCallable]
	[DataMember]
	public bool Alternation { get; set; }

	public QueryAutoCompletionMatch(string matchType, long start, long length, string key, string value, double score, bool alternation, string sourceName)
	{
		MatchType = matchType;
		Start = start;
		Length = length;
		Key = key;
		Value = value;
		Score = score;
		Alternation = alternation;
		SourceName = sourceName;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "QueryAutoCompletionMatch(MatchType={0}, Start={1}, Length={2}, Key={3}, Value={4}, Score={5}, Alternation={6}, SourceName={7})", MatchType, Start, Length, Key, Value, Score, Alternation, SourceName);
	}
}

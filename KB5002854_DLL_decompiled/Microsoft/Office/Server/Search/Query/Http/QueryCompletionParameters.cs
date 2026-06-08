using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Http;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
internal class QueryCompletionParameters
{
	[DataMember]
	public QueryProperties Properties { get; set; }

	[DataMember]
	public int NumberOfCompletions { get; set; }

	[DataMember]
	public string Sources { get; set; }

	[DataMember]
	public int CursorPosition { get; set; }
}

using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public struct ResultDefinition
{
	[DataMember]
	public string Sentence;

	[DataMember]
	public int TermOffset;

	[DataMember]
	public int TermLength;

	[DataMember]
	public string DocHref;

	[DataMember]
	public string DocTitle;
}

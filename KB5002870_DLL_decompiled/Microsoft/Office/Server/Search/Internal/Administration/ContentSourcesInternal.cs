using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
internal struct ContentSourcesInternal
{
	[DataMember]
	public ContentSourceInternal[] contentSourcesInternal;

	[DataMember]
	public string metadata;
}

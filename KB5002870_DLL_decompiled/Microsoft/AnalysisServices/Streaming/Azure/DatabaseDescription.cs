using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[DataContract]
public sealed class DatabaseDescription
{
	[DataMember]
	public string DatabaseName { get; set; }

	[DataMember]
	public string DatabaseUri { get; set; }
}

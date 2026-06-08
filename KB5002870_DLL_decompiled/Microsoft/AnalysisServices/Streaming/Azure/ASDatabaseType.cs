using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[DataContract]
public enum ASDatabaseType
{
	[EnumMember]
	Ephemeral,
	[EnumMember]
	Persistent
}

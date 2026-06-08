using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[DataContract]
public enum VSNameGenerationMethod
{
	[EnumMember]
	BySubscriptionAndAuthority,
	[EnumMember]
	Random,
	[EnumMember]
	BySuffix
}

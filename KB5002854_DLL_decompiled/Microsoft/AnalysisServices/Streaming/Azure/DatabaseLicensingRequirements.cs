using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.Streaming.Azure;

[DataContract]
public sealed class DatabaseLicensingRequirements
{
	[DataMember(IsRequired = true)]
	public bool LicenseRequired { get; private set; }

	[DataMember]
	public byte[] AdditionalDecisionData { get; private set; }
}

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainVerificationResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainVerificationResult : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DomainAvailability AvailabilityField;

	private EmailVerifiedDomainInformation EmailVerifiedInformationField;

	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public DomainAvailability Availability
	{
		get
		{
			return AvailabilityField;
		}
		set
		{
			AvailabilityField = value;
		}
	}

	[DataMember]
	public EmailVerifiedDomainInformation EmailVerifiedInformation
	{
		get
		{
			return EmailVerifiedInformationField;
		}
		set
		{
			EmailVerifiedInformationField = value;
		}
	}
}

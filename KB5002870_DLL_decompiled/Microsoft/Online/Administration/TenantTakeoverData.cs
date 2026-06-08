using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "TenantTakeoverData", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class TenantTakeoverData : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private EmailVerifiedDomainInformation EmailVerifiedInformationField;

	private TenantTakeoverStatus TakeoverStatusField;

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

	[DataMember]
	public TenantTakeoverStatus TakeoverStatus
	{
		get
		{
			return TakeoverStatusField;
		}
		set
		{
			TakeoverStatusField = value;
		}
	}
}

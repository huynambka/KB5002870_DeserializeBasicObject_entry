using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainDnsStatus : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DomainCapabilities? CapabilityField;

	private Guid? DomainDnsRecordIdField;

	private bool? IsHealthyField;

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
	public DomainCapabilities? Capability
	{
		get
		{
			return CapabilityField;
		}
		set
		{
			CapabilityField = value;
		}
	}

	[DataMember]
	public Guid? DomainDnsRecordId
	{
		get
		{
			return DomainDnsRecordIdField;
		}
		set
		{
			DomainDnsRecordIdField = value;
		}
	}

	[DataMember]
	public bool? IsHealthy
	{
		get
		{
			return IsHealthyField;
		}
		set
		{
			IsHealthyField = value;
		}
	}
}

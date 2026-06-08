using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(DomainDnsCnameRecord))]
[KnownType(typeof(DomainDnsMXRecord))]
[KnownType(typeof(DomainDnsNullRecord))]
[KnownType(typeof(DomainDnsSrvRecord))]
[KnownType(typeof(DomainDnsTxtRecord))]
internal class DomainDnsRecord : IExtensibleDataObject
{
	private ExtensionDataObject extensionDataField;

	private DomainCapabilities? CapabilityField;

	private bool? IsOptionalField;

	private string LabelField;

	private Guid? ObjectIdField;

	private int? TtlField;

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
	public bool? IsOptional
	{
		get
		{
			return IsOptionalField;
		}
		set
		{
			IsOptionalField = value;
		}
	}

	[DataMember]
	public string Label
	{
		get
		{
			return LabelField;
		}
		set
		{
			LabelField = value;
		}
	}

	[DataMember]
	public Guid? ObjectId
	{
		get
		{
			return ObjectIdField;
		}
		set
		{
			ObjectIdField = value;
		}
	}

	[DataMember]
	public int? Ttl
	{
		get
		{
			return TtlField;
		}
		set
		{
			TtlField = value;
		}
	}
}

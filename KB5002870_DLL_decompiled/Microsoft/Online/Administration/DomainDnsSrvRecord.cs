using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "DomainDnsSrvRecord", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainDnsSrvRecord : DomainDnsRecord
{
	private string NameTargetField;

	private int? PortField;

	private int? PriorityField;

	private string ProtocolField;

	private string ServiceField;

	private int? WeightField;

	[DataMember]
	public string NameTarget
	{
		get
		{
			return NameTargetField;
		}
		set
		{
			NameTargetField = value;
		}
	}

	[DataMember]
	public int? Port
	{
		get
		{
			return PortField;
		}
		set
		{
			PortField = value;
		}
	}

	[DataMember]
	public int? Priority
	{
		get
		{
			return PriorityField;
		}
		set
		{
			PriorityField = value;
		}
	}

	[DataMember]
	public string Protocol
	{
		get
		{
			return ProtocolField;
		}
		set
		{
			ProtocolField = value;
		}
	}

	[DataMember]
	public string Service
	{
		get
		{
			return ServiceField;
		}
		set
		{
			ServiceField = value;
		}
	}

	[DataMember]
	public int? Weight
	{
		get
		{
			return WeightField;
		}
		set
		{
			WeightField = value;
		}
	}
}

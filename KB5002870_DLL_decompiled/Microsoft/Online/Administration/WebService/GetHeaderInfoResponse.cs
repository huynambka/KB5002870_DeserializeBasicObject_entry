using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "GetHeaderInfoResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class GetHeaderInfoResponse : Response
{
	private Context ContextHeaderField;

	private string ContextHeaderNameField;

	private ContractVersionHeader ContractVersionHeaderField;

	private string ContractVersionHeaderNameField;

	private string DiagnosticDataHeaderNameField;

	private string DiagnosticHeaderNameField;

	private string HeaderNameSpaceField;

	private string IdentityHeaderNameField;

	private UserIdentityHeader ReturnValueField;

	private ServerHeader ServerHeaderField;

	private string ServerHeaderNameField;

	private TrackingHeader TrackingHeaderField;

	private string TrackingHeaderNameField;

	[DataMember]
	public Context ContextHeader
	{
		get
		{
			return ContextHeaderField;
		}
		set
		{
			ContextHeaderField = value;
		}
	}

	[DataMember]
	public string ContextHeaderName
	{
		get
		{
			return ContextHeaderNameField;
		}
		set
		{
			ContextHeaderNameField = value;
		}
	}

	[DataMember]
	public ContractVersionHeader ContractVersionHeader
	{
		get
		{
			return ContractVersionHeaderField;
		}
		set
		{
			ContractVersionHeaderField = value;
		}
	}

	[DataMember]
	public string ContractVersionHeaderName
	{
		get
		{
			return ContractVersionHeaderNameField;
		}
		set
		{
			ContractVersionHeaderNameField = value;
		}
	}

	[DataMember]
	public string DiagnosticDataHeaderName
	{
		get
		{
			return DiagnosticDataHeaderNameField;
		}
		set
		{
			DiagnosticDataHeaderNameField = value;
		}
	}

	[DataMember]
	public string DiagnosticHeaderName
	{
		get
		{
			return DiagnosticHeaderNameField;
		}
		set
		{
			DiagnosticHeaderNameField = value;
		}
	}

	[DataMember]
	public string HeaderNameSpace
	{
		get
		{
			return HeaderNameSpaceField;
		}
		set
		{
			HeaderNameSpaceField = value;
		}
	}

	[DataMember]
	public string IdentityHeaderName
	{
		get
		{
			return IdentityHeaderNameField;
		}
		set
		{
			IdentityHeaderNameField = value;
		}
	}

	[DataMember]
	public UserIdentityHeader ReturnValue
	{
		get
		{
			return ReturnValueField;
		}
		set
		{
			ReturnValueField = value;
		}
	}

	[DataMember]
	public ServerHeader ServerHeader
	{
		get
		{
			return ServerHeaderField;
		}
		set
		{
			ServerHeaderField = value;
		}
	}

	[DataMember]
	public string ServerHeaderName
	{
		get
		{
			return ServerHeaderNameField;
		}
		set
		{
			ServerHeaderNameField = value;
		}
	}

	[DataMember]
	public TrackingHeader TrackingHeader
	{
		get
		{
			return TrackingHeaderField;
		}
		set
		{
			TrackingHeaderField = value;
		}
	}

	[DataMember]
	public string TrackingHeaderName
	{
		get
		{
			return TrackingHeaderNameField;
		}
		set
		{
			TrackingHeaderNameField = value;
		}
	}
}

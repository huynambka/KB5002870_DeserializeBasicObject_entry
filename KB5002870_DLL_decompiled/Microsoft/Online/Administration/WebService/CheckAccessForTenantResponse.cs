using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "CheckAccessForTenantResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class CheckAccessForTenantResponse : Response
{
	private Guid CompanyContextIdField;

	private bool ReturnValueField;

	[DataMember]
	public Guid CompanyContextId
	{
		get
		{
			return CompanyContextIdField;
		}
		set
		{
			CompanyContextIdField = value;
		}
	}

	[DataMember]
	public bool ReturnValue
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
}

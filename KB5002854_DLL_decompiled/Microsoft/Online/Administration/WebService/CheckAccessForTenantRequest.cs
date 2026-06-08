using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "CheckAccessForTenantRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class CheckAccessForTenantRequest : Request
{
	private Guid TargetObjectField;

	private MsolTask TaskField;

	[DataMember]
	public Guid TargetObject
	{
		get
		{
			return TargetObjectField;
		}
		set
		{
			TargetObjectField = value;
		}
	}

	[DataMember]
	public MsolTask Task
	{
		get
		{
			return TaskField;
		}
		set
		{
			TaskField = value;
		}
	}
}

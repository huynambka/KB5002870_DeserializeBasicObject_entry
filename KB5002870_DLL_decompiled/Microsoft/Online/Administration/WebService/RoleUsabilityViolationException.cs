using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RoleUsabilityViolationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RoleUsabilityViolationException : MsolAdministrationException
{
	private Guid? RoleIdField;

	[DataMember]
	public Guid? RoleId
	{
		get
		{
			return RoleIdField;
		}
		set
		{
			RoleIdField = value;
		}
	}
}

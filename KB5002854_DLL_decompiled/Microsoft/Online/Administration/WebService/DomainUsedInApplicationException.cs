using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "DomainUsedInApplicationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class DomainUsedInApplicationException : DomainDataOperationException
{
	private Guid AppIdField;

	[DataMember]
	public Guid AppId
	{
		get
		{
			return AppIdField;
		}
		set
		{
			AppIdField = value;
		}
	}
}

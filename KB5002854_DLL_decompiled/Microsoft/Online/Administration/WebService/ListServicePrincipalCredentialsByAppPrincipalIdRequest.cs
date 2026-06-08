using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListServicePrincipalCredentialsByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListServicePrincipalCredentialsByAppPrincipalIdRequest : Request
{
	private Guid AppPrincipalIdField;

	private bool? ReturnKeyValuesField;

	[DataMember]
	public Guid AppPrincipalId
	{
		get
		{
			return AppPrincipalIdField;
		}
		set
		{
			AppPrincipalIdField = value;
		}
	}

	[DataMember]
	public bool? ReturnKeyValues
	{
		get
		{
			return ReturnKeyValuesField;
		}
		set
		{
			ReturnKeyValuesField = value;
		}
	}
}

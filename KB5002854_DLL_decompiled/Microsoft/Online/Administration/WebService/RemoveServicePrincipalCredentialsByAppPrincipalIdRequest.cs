using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveServicePrincipalCredentialsByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveServicePrincipalCredentialsByAppPrincipalIdRequest : Request
{
	private Guid AppPrincipalIdField;

	private Guid[] KeyIdsField;

	private bool? MsodsAsKeyStoreField;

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
	public Guid[] KeyIds
	{
		get
		{
			return KeyIdsField;
		}
		set
		{
			KeyIdsField = value;
		}
	}

	[DataMember]
	public bool? MsodsAsKeyStore
	{
		get
		{
			return MsodsAsKeyStoreField;
		}
		set
		{
			MsodsAsKeyStoreField = value;
		}
	}
}

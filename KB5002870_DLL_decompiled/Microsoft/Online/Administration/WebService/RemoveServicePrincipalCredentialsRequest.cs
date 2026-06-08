using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "RemoveServicePrincipalCredentialsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class RemoveServicePrincipalCredentialsRequest : Request
{
	private Guid[] KeyIdsField;

	private bool? MsodsAsKeyStoreField;

	private Guid ObjectIdField;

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

	[DataMember]
	public Guid ObjectId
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
}

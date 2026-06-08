using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "SetRightsManagementUserKeyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class SetRightsManagementUserKeyRequest : Request
{
	private string NetIdField;

	private RightsManagementUserKey UserKeyField;

	[DataMember]
	public string NetId
	{
		get
		{
			return NetIdField;
		}
		set
		{
			NetIdField = value;
		}
	}

	[DataMember]
	public RightsManagementUserKey UserKey
	{
		get
		{
			return UserKeyField;
		}
		set
		{
			UserKeyField = value;
		}
	}
}

using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ListUsersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class ListUsersRequest : Request
{
	private UserSearchDefinition UserSearchDefinitionField;

	[DataMember]
	public UserSearchDefinition UserSearchDefinition
	{
		get
		{
			return UserSearchDefinitionField;
		}
		set
		{
			UserSearchDefinitionField = value;
		}
	}
}

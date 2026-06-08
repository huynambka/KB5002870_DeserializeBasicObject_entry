using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ObjectAlreadyExistsException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(DelegationEntryAlreadyExistsException))]
[KnownType(typeof(DomainAlreadyExistsException))]
[KnownType(typeof(DomainAlreadyExistsInOldSystemException))]
[KnownType(typeof(DomainNameConflictException))]
[KnownType(typeof(GroupAlreadyExistsException))]
[KnownType(typeof(MemberAlreadyExistsException))]
[KnownType(typeof(UserAlreadyExistsException))]
internal class ObjectAlreadyExistsException : DataOperationException
{
	private string ObjectKeyField;

	[DataMember]
	public string ObjectKey
	{
		get
		{
			return ObjectKeyField;
		}
		set
		{
			ObjectKeyField = value;
		}
	}
}

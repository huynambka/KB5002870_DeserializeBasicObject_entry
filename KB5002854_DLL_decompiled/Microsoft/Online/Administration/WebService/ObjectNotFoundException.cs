using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ObjectNotFoundException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(AdministrativeUnitMemberNotFoundException))]
[KnownType(typeof(AdministrativeUnitNotFoundException))]
[KnownType(typeof(ClientServicePrincipalNotFoundException))]
[KnownType(typeof(CompanyNotFoundException))]
[KnownType(typeof(ContactNotFoundException))]
[KnownType(typeof(ContractNotFoundException))]
[KnownType(typeof(DelegationEntryNotFoundException))]
[KnownType(typeof(DomainNotFoundException))]
[KnownType(typeof(GroupMemberNotFoundException))]
[KnownType(typeof(GroupNotFoundException))]
[KnownType(typeof(InvalidContextException))]
[KnownType(typeof(KeyGroupNotFoundException))]
[KnownType(typeof(KeyNotFoundException))]
[KnownType(typeof(PartnerNotFoundException))]
[KnownType(typeof(PrincipalNotFoundException))]
[KnownType(typeof(ResourceServicePrincipalNotFoundException))]
[KnownType(typeof(RoleMemberNotFoundException))]
[KnownType(typeof(RoleNotFoundException))]
[KnownType(typeof(ServicePrincipalNotFoundException))]
[KnownType(typeof(SubscriptionNotFoundException))]
[KnownType(typeof(UserNotFoundException))]
[KnownType(typeof(UserViewNotFoundException))]
internal class ObjectNotFoundException : DataOperationException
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

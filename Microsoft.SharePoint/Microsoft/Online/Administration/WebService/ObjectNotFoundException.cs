using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000503 RID: 1283
	[KnownType(typeof(UserNotFoundException))]
	[KnownType(typeof(AdministrativeUnitNotFoundException))]
	[KnownType(typeof(RoleMemberNotFoundException))]
	[KnownType(typeof(ContactNotFoundException))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ObjectNotFoundException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[KnownType(typeof(InvalidContextException))]
	[KnownType(typeof(CompanyNotFoundException))]
	[KnownType(typeof(UserViewNotFoundException))]
	[KnownType(typeof(ServicePrincipalNotFoundException))]
	[KnownType(typeof(KeyNotFoundException))]
	[KnownType(typeof(ResourceServicePrincipalNotFoundException))]
	[KnownType(typeof(ClientServicePrincipalNotFoundException))]
	[KnownType(typeof(DelegationEntryNotFoundException))]
	[KnownType(typeof(KeyGroupNotFoundException))]
	[KnownType(typeof(GroupNotFoundException))]
	[KnownType(typeof(GroupMemberNotFoundException))]
	[KnownType(typeof(PrincipalNotFoundException))]
	[KnownType(typeof(RoleNotFoundException))]
	[KnownType(typeof(AdministrativeUnitMemberNotFoundException))]
	[KnownType(typeof(SubscriptionNotFoundException))]
	[KnownType(typeof(ContractNotFoundException))]
	[KnownType(typeof(DomainNotFoundException))]
	[KnownType(typeof(PartnerNotFoundException))]
	internal class ObjectNotFoundException : DataOperationException
	{
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x001F71CD File Offset: 0x001F53CD
		// (set) Token: 0x060032D6 RID: 13014 RVA: 0x001F71D5 File Offset: 0x001F53D5
		[DataMember]
		public string ObjectKey
		{
			get
			{
				return this.ObjectKeyField;
			}
			set
			{
				this.ObjectKeyField = value;
			}
		}

		// Token: 0x040022E1 RID: 8929
		private string ObjectKeyField;
	}
}

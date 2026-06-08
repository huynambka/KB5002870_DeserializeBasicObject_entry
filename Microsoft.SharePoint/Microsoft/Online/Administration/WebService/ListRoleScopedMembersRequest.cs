using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000404 RID: 1028
	[DebuggerStepThrough]
	[DataContract(Name = "ListRoleScopedMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListRoleScopedMembersRequest : Request
	{
		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x001F50AA File Offset: 0x001F32AA
		// (set) Token: 0x06002EE1 RID: 12001 RVA: 0x001F50B2 File Offset: 0x001F32B2
		[DataMember]
		public RoleScopedMemberSearchDefinition RoleMemberSearchDefinition
		{
			get
			{
				return this.RoleMemberSearchDefinitionField;
			}
			set
			{
				this.RoleMemberSearchDefinitionField = value;
			}
		}

		// Token: 0x04002166 RID: 8550
		private RoleScopedMemberSearchDefinition RoleMemberSearchDefinitionField;
	}
}

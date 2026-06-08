using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003FE RID: 1022
	[DataContract(Name = "ListRoleMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListRoleMembersRequest : Request
	{
		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x001F4F7B File Offset: 0x001F317B
		// (set) Token: 0x06002EBD RID: 11965 RVA: 0x001F4F83 File Offset: 0x001F3183
		[DataMember]
		public RoleMemberSearchDefinition RoleMemberSearchDefinition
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

		// Token: 0x04002157 RID: 8535
		private RoleMemberSearchDefinition RoleMemberSearchDefinitionField;
	}
}

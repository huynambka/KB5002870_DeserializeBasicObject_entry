using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003FD RID: 1021
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveRoleMembersByRoleNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class RemoveRoleMembersByRoleNameRequest : Request
	{
		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x001F4F51 File Offset: 0x001F3151
		// (set) Token: 0x06002EB8 RID: 11960 RVA: 0x001F4F59 File Offset: 0x001F3159
		[DataMember]
		public RoleMember[] RoleMembers
		{
			get
			{
				return this.RoleMembersField;
			}
			set
			{
				this.RoleMembersField = value;
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x001F4F62 File Offset: 0x001F3162
		// (set) Token: 0x06002EBA RID: 11962 RVA: 0x001F4F6A File Offset: 0x001F316A
		[DataMember]
		public string RoleName
		{
			get
			{
				return this.RoleNameField;
			}
			set
			{
				this.RoleNameField = value;
			}
		}

		// Token: 0x04002155 RID: 8533
		private RoleMember[] RoleMembersField;

		// Token: 0x04002156 RID: 8534
		private string RoleNameField;
	}
}

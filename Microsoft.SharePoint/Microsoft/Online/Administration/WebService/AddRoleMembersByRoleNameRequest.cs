using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003FB RID: 1019
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "AddRoleMembersByRoleNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class AddRoleMembersByRoleNameRequest : Request
	{
		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06002EAD RID: 11949 RVA: 0x001F4EFD File Offset: 0x001F30FD
		// (set) Token: 0x06002EAE RID: 11950 RVA: 0x001F4F05 File Offset: 0x001F3105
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

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x001F4F0E File Offset: 0x001F310E
		// (set) Token: 0x06002EB0 RID: 11952 RVA: 0x001F4F16 File Offset: 0x001F3116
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

		// Token: 0x04002151 RID: 8529
		private RoleMember[] RoleMembersField;

		// Token: 0x04002152 RID: 8530
		private string RoleNameField;
	}
}

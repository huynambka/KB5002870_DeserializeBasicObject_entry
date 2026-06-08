using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003FC RID: 1020
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveRoleMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveRoleMembersRequest : Request
	{
		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x001F4F27 File Offset: 0x001F3127
		// (set) Token: 0x06002EB3 RID: 11955 RVA: 0x001F4F2F File Offset: 0x001F312F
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

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x001F4F38 File Offset: 0x001F3138
		// (set) Token: 0x06002EB5 RID: 11957 RVA: 0x001F4F40 File Offset: 0x001F3140
		[DataMember]
		public Guid RoleObjectId
		{
			get
			{
				return this.RoleObjectIdField;
			}
			set
			{
				this.RoleObjectIdField = value;
			}
		}

		// Token: 0x04002153 RID: 8531
		private RoleMember[] RoleMembersField;

		// Token: 0x04002154 RID: 8532
		private Guid RoleObjectIdField;
	}
}

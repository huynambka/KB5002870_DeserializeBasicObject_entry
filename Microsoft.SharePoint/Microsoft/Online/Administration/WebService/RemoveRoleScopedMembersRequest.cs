using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000403 RID: 1027
	[DataContract(Name = "RemoveRoleScopedMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveRoleScopedMembersRequest : Request
	{
		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x001F506F File Offset: 0x001F326F
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x001F5077 File Offset: 0x001F3277
		[DataMember]
		public Guid AdministrativeUnitObjectId
		{
			get
			{
				return this.AdministrativeUnitObjectIdField;
			}
			set
			{
				this.AdministrativeUnitObjectIdField = value;
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06002EDB RID: 11995 RVA: 0x001F5080 File Offset: 0x001F3280
		// (set) Token: 0x06002EDC RID: 11996 RVA: 0x001F5088 File Offset: 0x001F3288
		[DataMember]
		public RoleScopedMember[] RoleMembers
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

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x001F5091 File Offset: 0x001F3291
		// (set) Token: 0x06002EDE RID: 11998 RVA: 0x001F5099 File Offset: 0x001F3299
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

		// Token: 0x04002163 RID: 8547
		private Guid AdministrativeUnitObjectIdField;

		// Token: 0x04002164 RID: 8548
		private RoleScopedMember[] RoleMembersField;

		// Token: 0x04002165 RID: 8549
		private Guid RoleObjectIdField;
	}
}

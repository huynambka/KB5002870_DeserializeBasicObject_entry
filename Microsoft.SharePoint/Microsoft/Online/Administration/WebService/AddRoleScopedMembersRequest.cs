using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000402 RID: 1026
	[DataContract(Name = "AddRoleScopedMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class AddRoleScopedMembersRequest : Request
	{
		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x001F5034 File Offset: 0x001F3234
		// (set) Token: 0x06002ED3 RID: 11987 RVA: 0x001F503C File Offset: 0x001F323C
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

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06002ED4 RID: 11988 RVA: 0x001F5045 File Offset: 0x001F3245
		// (set) Token: 0x06002ED5 RID: 11989 RVA: 0x001F504D File Offset: 0x001F324D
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

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002ED6 RID: 11990 RVA: 0x001F5056 File Offset: 0x001F3256
		// (set) Token: 0x06002ED7 RID: 11991 RVA: 0x001F505E File Offset: 0x001F325E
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

		// Token: 0x04002160 RID: 8544
		private Guid AdministrativeUnitObjectIdField;

		// Token: 0x04002161 RID: 8545
		private RoleScopedMember[] RoleMembersField;

		// Token: 0x04002162 RID: 8546
		private Guid RoleObjectIdField;
	}
}

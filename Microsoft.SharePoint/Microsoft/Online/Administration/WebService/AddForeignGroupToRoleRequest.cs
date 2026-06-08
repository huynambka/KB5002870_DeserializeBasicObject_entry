using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000400 RID: 1024
	[DebuggerStepThrough]
	[DataContract(Name = "AddForeignGroupToRoleRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddForeignGroupToRoleRequest : Request
	{
		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002EC4 RID: 11972 RVA: 0x001F4FBE File Offset: 0x001F31BE
		// (set) Token: 0x06002EC5 RID: 11973 RVA: 0x001F4FC6 File Offset: 0x001F31C6
		[DataMember]
		public Guid ForeignCompanyObjectId
		{
			get
			{
				return this.ForeignCompanyObjectIdField;
			}
			set
			{
				this.ForeignCompanyObjectIdField = value;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x001F4FCF File Offset: 0x001F31CF
		// (set) Token: 0x06002EC7 RID: 11975 RVA: 0x001F4FD7 File Offset: 0x001F31D7
		[DataMember]
		public Guid ForeignGroupObjectId
		{
			get
			{
				return this.ForeignGroupObjectIdField;
			}
			set
			{
				this.ForeignGroupObjectIdField = value;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x001F4FE0 File Offset: 0x001F31E0
		// (set) Token: 0x06002EC9 RID: 11977 RVA: 0x001F4FE8 File Offset: 0x001F31E8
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

		// Token: 0x0400215A RID: 8538
		private Guid ForeignCompanyObjectIdField;

		// Token: 0x0400215B RID: 8539
		private Guid ForeignGroupObjectIdField;

		// Token: 0x0400215C RID: 8540
		private Guid RoleObjectIdField;
	}
}

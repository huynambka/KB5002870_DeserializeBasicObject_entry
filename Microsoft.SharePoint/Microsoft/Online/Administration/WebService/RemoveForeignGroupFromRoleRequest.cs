using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000401 RID: 1025
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveForeignGroupFromRoleRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveForeignGroupFromRoleRequest : Request
	{
		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x001F4FF9 File Offset: 0x001F31F9
		// (set) Token: 0x06002ECC RID: 11980 RVA: 0x001F5001 File Offset: 0x001F3201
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

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x001F500A File Offset: 0x001F320A
		// (set) Token: 0x06002ECE RID: 11982 RVA: 0x001F5012 File Offset: 0x001F3212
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

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x001F501B File Offset: 0x001F321B
		// (set) Token: 0x06002ED0 RID: 11984 RVA: 0x001F5023 File Offset: 0x001F3223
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

		// Token: 0x0400215D RID: 8541
		private Guid ForeignCompanyObjectIdField;

		// Token: 0x0400215E RID: 8542
		private Guid ForeignGroupObjectIdField;

		// Token: 0x0400215F RID: 8543
		private Guid RoleObjectIdField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200043C RID: 1084
	[DataContract(Name = "RemoveAdministrativeUnitMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveAdministrativeUnitMembersRequest : Request
	{
		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x001F5A62 File Offset: 0x001F3C62
		// (set) Token: 0x06003009 RID: 12297 RVA: 0x001F5A6A File Offset: 0x001F3C6A
		[DataMember]
		public AdministrativeUnitMember[] AdministrativeUnitMembers
		{
			get
			{
				return this.AdministrativeUnitMembersField;
			}
			set
			{
				this.AdministrativeUnitMembersField = value;
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x0600300A RID: 12298 RVA: 0x001F5A73 File Offset: 0x001F3C73
		// (set) Token: 0x0600300B RID: 12299 RVA: 0x001F5A7B File Offset: 0x001F3C7B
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

		// Token: 0x040021DE RID: 8670
		private AdministrativeUnitMember[] AdministrativeUnitMembersField;

		// Token: 0x040021DF RID: 8671
		private Guid AdministrativeUnitObjectIdField;
	}
}

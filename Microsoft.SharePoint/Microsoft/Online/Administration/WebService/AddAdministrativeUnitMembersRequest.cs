using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200043B RID: 1083
	[DataContract(Name = "AddAdministrativeUnitMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class AddAdministrativeUnitMembersRequest : Request
	{
		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06003003 RID: 12291 RVA: 0x001F5A38 File Offset: 0x001F3C38
		// (set) Token: 0x06003004 RID: 12292 RVA: 0x001F5A40 File Offset: 0x001F3C40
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

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06003005 RID: 12293 RVA: 0x001F5A49 File Offset: 0x001F3C49
		// (set) Token: 0x06003006 RID: 12294 RVA: 0x001F5A51 File Offset: 0x001F3C51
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

		// Token: 0x040021DC RID: 8668
		private AdministrativeUnitMember[] AdministrativeUnitMembersField;

		// Token: 0x040021DD RID: 8669
		private Guid AdministrativeUnitObjectIdField;
	}
}

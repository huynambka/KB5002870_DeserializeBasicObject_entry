using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200043D RID: 1085
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListAdministrativeUnitMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListAdministrativeUnitMembersRequest : Request
	{
		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x001F5A8C File Offset: 0x001F3C8C
		// (set) Token: 0x0600300E RID: 12302 RVA: 0x001F5A94 File Offset: 0x001F3C94
		[DataMember]
		public AdministrativeUnitMemberSearchDefinition AdministrativeUnitMemberSearchDefinition
		{
			get
			{
				return this.AdministrativeUnitMemberSearchDefinitionField;
			}
			set
			{
				this.AdministrativeUnitMemberSearchDefinitionField = value;
			}
		}

		// Token: 0x040021E0 RID: 8672
		private AdministrativeUnitMemberSearchDefinition AdministrativeUnitMemberSearchDefinitionField;
	}
}

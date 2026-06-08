using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000437 RID: 1079
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetAdministrativeUnitRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetAdministrativeUnitRequest : Request
	{
		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06002FF5 RID: 12277 RVA: 0x001F59C3 File Offset: 0x001F3BC3
		// (set) Token: 0x06002FF6 RID: 12278 RVA: 0x001F59CB File Offset: 0x001F3BCB
		[DataMember]
		public AdministrativeUnit AdministrativeUnit
		{
			get
			{
				return this.AdministrativeUnitField;
			}
			set
			{
				this.AdministrativeUnitField = value;
			}
		}

		// Token: 0x040021D7 RID: 8663
		private AdministrativeUnit AdministrativeUnitField;
	}
}

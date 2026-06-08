using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000435 RID: 1077
	[DataContract(Name = "AddAdministrativeUnitRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddAdministrativeUnitRequest : Request
	{
		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06002FEF RID: 12271 RVA: 0x001F5991 File Offset: 0x001F3B91
		// (set) Token: 0x06002FF0 RID: 12272 RVA: 0x001F5999 File Offset: 0x001F3B99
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

		// Token: 0x040021D5 RID: 8661
		private AdministrativeUnit AdministrativeUnitField;
	}
}

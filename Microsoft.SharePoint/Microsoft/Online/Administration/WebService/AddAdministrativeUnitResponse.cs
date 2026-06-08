using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004CC RID: 1228
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddAdministrativeUnitResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class AddAdministrativeUnitResponse : Response
	{
		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x001F6BB3 File Offset: 0x001F4DB3
		// (set) Token: 0x0600321B RID: 12827 RVA: 0x001F6BBB File Offset: 0x001F4DBB
		[DataMember]
		public AdministrativeUnit ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x0400229F RID: 8863
		private AdministrativeUnit ReturnValueField;
	}
}

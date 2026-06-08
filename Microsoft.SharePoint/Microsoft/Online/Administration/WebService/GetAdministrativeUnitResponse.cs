using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004CD RID: 1229
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetAdministrativeUnitResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetAdministrativeUnitResponse : Response
	{
		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x001F6BCC File Offset: 0x001F4DCC
		// (set) Token: 0x0600321E RID: 12830 RVA: 0x001F6BD4 File Offset: 0x001F4DD4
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

		// Token: 0x040022A0 RID: 8864
		private AdministrativeUnit ReturnValueField;
	}
}

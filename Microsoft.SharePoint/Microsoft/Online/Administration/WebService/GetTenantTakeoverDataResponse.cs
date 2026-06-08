using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E4 RID: 1252
	[DataContract(Name = "GetTenantTakeoverDataResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetTenantTakeoverDataResponse : Response
	{
		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x001F6E0B File Offset: 0x001F500B
		// (set) Token: 0x06003263 RID: 12899 RVA: 0x001F6E13 File Offset: 0x001F5013
		[DataMember]
		public TenantTakeoverData ReturnValue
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

		// Token: 0x040022B7 RID: 8887
		private TenantTakeoverData ReturnValueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E3 RID: 1251
	[DataContract(Name = "GetTenantCustomizationDataResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetTenantCustomizationDataResponse : Response
	{
		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x0600325F RID: 12895 RVA: 0x001F6DF2 File Offset: 0x001F4FF2
		// (set) Token: 0x06003260 RID: 12896 RVA: 0x001F6DFA File Offset: 0x001F4FFA
		[DataMember]
		public TenantCustomizationData ReturnValue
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

		// Token: 0x040022B6 RID: 8886
		private TenantCustomizationData ReturnValueField;
	}
}

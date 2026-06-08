using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D5 RID: 1237
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetCompanyInformationResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetCompanyInformationResponse : Response
	{
		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x001F6C94 File Offset: 0x001F4E94
		// (set) Token: 0x06003236 RID: 12854 RVA: 0x001F6C9C File Offset: 0x001F4E9C
		[DataMember]
		public CompanyInformation ReturnValue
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

		// Token: 0x040022A8 RID: 8872
		private CompanyInformation ReturnValueField;
	}
}

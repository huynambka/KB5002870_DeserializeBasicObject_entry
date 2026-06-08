using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004DA RID: 1242
	[DataContract(Name = "GetCompanyStrongAuthenticationPolicyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetCompanyStrongAuthenticationPolicyResponse : Response
	{
		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x001F6D11 File Offset: 0x001F4F11
		// (set) Token: 0x06003245 RID: 12869 RVA: 0x001F6D19 File Offset: 0x001F4F19
		[DataMember]
		public StrongAuthenticationPolicy ReturnValue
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

		// Token: 0x040022AD RID: 8877
		private StrongAuthenticationPolicy ReturnValueField;
	}
}

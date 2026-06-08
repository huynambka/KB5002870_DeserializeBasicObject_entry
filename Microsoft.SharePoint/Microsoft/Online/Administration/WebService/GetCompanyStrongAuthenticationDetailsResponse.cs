using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D9 RID: 1241
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetCompanyStrongAuthenticationDetailsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetCompanyStrongAuthenticationDetailsResponse : Response
	{
		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06003241 RID: 12865 RVA: 0x001F6CF8 File Offset: 0x001F4EF8
		// (set) Token: 0x06003242 RID: 12866 RVA: 0x001F6D00 File Offset: 0x001F4F00
		[DataMember]
		public StrongAuthenticationDetails ReturnValue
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

		// Token: 0x040022AC RID: 8876
		private StrongAuthenticationDetails ReturnValueField;
	}
}

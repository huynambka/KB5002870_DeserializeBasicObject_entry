using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E2 RID: 1250
	[DataContract(Name = "GetTenantsByAlternativeSecurityIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetTenantsByAlternativeSecurityIdResponse : Response
	{
		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x001F6DD9 File Offset: 0x001F4FD9
		// (set) Token: 0x0600325D RID: 12893 RVA: 0x001F6DE1 File Offset: 0x001F4FE1
		[DataMember]
		public CompanyInformation[] ReturnValue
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

		// Token: 0x040022B5 RID: 8885
		private CompanyInformation[] ReturnValueField;
	}
}

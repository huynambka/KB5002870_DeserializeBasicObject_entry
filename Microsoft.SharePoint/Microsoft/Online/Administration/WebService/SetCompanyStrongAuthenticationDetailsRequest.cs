using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000447 RID: 1095
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetCompanyStrongAuthenticationDetailsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetCompanyStrongAuthenticationDetailsRequest : Request
	{
		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003033 RID: 12339 RVA: 0x001F5BCA File Offset: 0x001F3DCA
		// (set) Token: 0x06003034 RID: 12340 RVA: 0x001F5BD2 File Offset: 0x001F3DD2
		[DataMember]
		public StrongAuthenticationDetails StrongAuthenticationDetails
		{
			get
			{
				return this.StrongAuthenticationDetailsField;
			}
			set
			{
				this.StrongAuthenticationDetailsField = value;
			}
		}

		// Token: 0x040021EE RID: 8686
		private StrongAuthenticationDetails StrongAuthenticationDetailsField;
	}
}

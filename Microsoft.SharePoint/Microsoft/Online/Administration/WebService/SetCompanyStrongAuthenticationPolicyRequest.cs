using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000448 RID: 1096
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "SetCompanyStrongAuthenticationPolicyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class SetCompanyStrongAuthenticationPolicyRequest : Request
	{
		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06003036 RID: 12342 RVA: 0x001F5BE3 File Offset: 0x001F3DE3
		// (set) Token: 0x06003037 RID: 12343 RVA: 0x001F5BEB File Offset: 0x001F3DEB
		[DataMember]
		public StrongAuthenticationPolicy StrongAuthenticationPolicy
		{
			get
			{
				return this.StrongAuthenticationPolicyField;
			}
			set
			{
				this.StrongAuthenticationPolicyField = value;
			}
		}

		// Token: 0x040021EF RID: 8687
		private StrongAuthenticationPolicy StrongAuthenticationPolicyField;
	}
}

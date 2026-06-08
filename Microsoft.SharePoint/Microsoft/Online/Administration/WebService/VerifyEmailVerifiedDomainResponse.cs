using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004EF RID: 1263
	[DataContract(Name = "VerifyEmailVerifiedDomainResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class VerifyEmailVerifiedDomainResponse : Response
	{
		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06003283 RID: 12931 RVA: 0x001F6F1E File Offset: 0x001F511E
		// (set) Token: 0x06003284 RID: 12932 RVA: 0x001F6F26 File Offset: 0x001F5126
		[DataMember]
		public EmailVerifiedDomainVerificationResult ReturnValue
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

		// Token: 0x040022C2 RID: 8898
		private EmailVerifiedDomainVerificationResult ReturnValueField;
	}
}

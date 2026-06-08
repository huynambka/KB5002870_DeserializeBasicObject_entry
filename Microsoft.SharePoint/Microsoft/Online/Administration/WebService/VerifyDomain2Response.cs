using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004EE RID: 1262
	[DataContract(Name = "VerifyDomain2Response", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class VerifyDomain2Response : Response
	{
		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x001F6F05 File Offset: 0x001F5105
		// (set) Token: 0x06003281 RID: 12929 RVA: 0x001F6F0D File Offset: 0x001F510D
		[DataMember]
		public DomainVerificationResult ReturnValue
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

		// Token: 0x040022C1 RID: 8897
		private DomainVerificationResult ReturnValueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000457 RID: 1111
	[DataContract(Name = "GetPasswordPolicyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class GetPasswordPolicyRequest : Request
	{
		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x001F5DF3 File Offset: 0x001F3FF3
		// (set) Token: 0x06003076 RID: 12406 RVA: 0x001F5DFB File Offset: 0x001F3FFB
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x04002207 RID: 8711
		private string DomainNameField;
	}
}

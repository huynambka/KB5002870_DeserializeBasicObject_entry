using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000469 RID: 1129
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "VerifyEmailVerifiedDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class VerifyEmailVerifiedDomainRequest : Request
	{
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x001F602C File Offset: 0x001F422C
		// (set) Token: 0x060030BA RID: 12474 RVA: 0x001F6034 File Offset: 0x001F4234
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

		// Token: 0x04002220 RID: 8736
		private string DomainNameField;
	}
}

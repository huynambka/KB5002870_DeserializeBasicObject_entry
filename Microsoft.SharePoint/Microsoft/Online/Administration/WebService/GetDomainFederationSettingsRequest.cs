using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200046D RID: 1133
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetDomainFederationSettingsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetDomainFederationSettingsRequest : Request
	{
		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x060030C9 RID: 12489 RVA: 0x001F60B2 File Offset: 0x001F42B2
		// (set) Token: 0x060030CA RID: 12490 RVA: 0x001F60BA File Offset: 0x001F42BA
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

		// Token: 0x04002226 RID: 8742
		private string DomainNameField;
	}
}

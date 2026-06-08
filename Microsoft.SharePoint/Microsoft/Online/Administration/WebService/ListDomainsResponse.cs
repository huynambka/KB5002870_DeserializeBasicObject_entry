using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F2 RID: 1266
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListDomainsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListDomainsResponse : Response
	{
		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x001F6F69 File Offset: 0x001F5169
		// (set) Token: 0x0600328D RID: 12941 RVA: 0x001F6F71 File Offset: 0x001F5171
		[DataMember]
		public Domain[] ReturnValue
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

		// Token: 0x040022C5 RID: 8901
		private Domain[] ReturnValueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F1 RID: 1265
	[DebuggerStepThrough]
	[DataContract(Name = "GetDomainResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetDomainResponse : Response
	{
		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x06003289 RID: 12937 RVA: 0x001F6F50 File Offset: 0x001F5150
		// (set) Token: 0x0600328A RID: 12938 RVA: 0x001F6F58 File Offset: 0x001F5158
		[DataMember]
		public Domain ReturnValue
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

		// Token: 0x040022C4 RID: 8900
		private Domain ReturnValueField;
	}
}

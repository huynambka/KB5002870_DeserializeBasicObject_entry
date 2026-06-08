using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F6 RID: 1270
	[DataContract(Name = "AddVerifiedDomainResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddVerifiedDomainResponse : Response
	{
		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x001F6FCD File Offset: 0x001F51CD
		// (set) Token: 0x06003299 RID: 12953 RVA: 0x001F6FD5 File Offset: 0x001F51D5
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

		// Token: 0x040022C9 RID: 8905
		private Domain ReturnValueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000456 RID: 1110
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetApplicationDataRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetApplicationDataRequest : Request
	{
		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x001F5DDA File Offset: 0x001F3FDA
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x001F5DE2 File Offset: 0x001F3FE2
		[DataMember]
		public string ApplicationKey
		{
			get
			{
				return this.ApplicationKeyField;
			}
			set
			{
				this.ApplicationKeyField = value;
			}
		}

		// Token: 0x04002206 RID: 8710
		private string ApplicationKeyField;
	}
}

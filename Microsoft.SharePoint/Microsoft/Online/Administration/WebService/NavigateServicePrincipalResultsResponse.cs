using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000484 RID: 1156
	[DataContract(Name = "NavigateServicePrincipalResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateServicePrincipalResultsResponse : Response
	{
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x001F638A File Offset: 0x001F458A
		// (set) Token: 0x06003121 RID: 12577 RVA: 0x001F6392 File Offset: 0x001F4592
		[DataMember]
		public ListServicePrincipalResults ReturnValue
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

		// Token: 0x04002246 RID: 8774
		private ListServicePrincipalResults ReturnValueField;
	}
}

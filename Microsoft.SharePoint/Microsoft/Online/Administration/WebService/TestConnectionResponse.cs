using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C7 RID: 1223
	[DebuggerStepThrough]
	[DataContract(Name = "TestConnectionResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class TestConnectionResponse : Response
	{
		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x001F6A15 File Offset: 0x001F4C15
		// (set) Token: 0x060031EA RID: 12778 RVA: 0x001F6A1D File Offset: 0x001F4C1D
		[DataMember]
		public DateTime ServerTime
		{
			get
			{
				return this.ServerTimeField;
			}
			set
			{
				this.ServerTimeField = value;
			}
		}

		// Token: 0x04002289 RID: 8841
		private DateTime ServerTimeField;
	}
}

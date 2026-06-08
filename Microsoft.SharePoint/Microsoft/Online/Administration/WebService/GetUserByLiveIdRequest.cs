using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000414 RID: 1044
	[DataContract(Name = "GetUserByLiveIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserByLiveIdRequest : Request
	{
		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06002F52 RID: 12114 RVA: 0x001F546B File Offset: 0x001F366B
		// (set) Token: 0x06002F53 RID: 12115 RVA: 0x001F5473 File Offset: 0x001F3673
		[DataMember]
		public string LiveId
		{
			get
			{
				return this.LiveIdField;
			}
			set
			{
				this.LiveIdField = value;
			}
		}

		// Token: 0x04002197 RID: 8599
		private string LiveIdField;
	}
}

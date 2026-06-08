using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200043F RID: 1087
	[DebuggerStepThrough]
	[DataContract(Name = "GetApplicationInfoByAppIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetApplicationInfoByAppIdRequest : Request
	{
		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x001F5ACF File Offset: 0x001F3CCF
		// (set) Token: 0x06003016 RID: 12310 RVA: 0x001F5AD7 File Offset: 0x001F3CD7
		[DataMember]
		public Guid AppId
		{
			get
			{
				return this.AppIdField;
			}
			set
			{
				this.AppIdField = value;
			}
		}

		// Token: 0x040021E3 RID: 8675
		private Guid AppIdField;
	}
}

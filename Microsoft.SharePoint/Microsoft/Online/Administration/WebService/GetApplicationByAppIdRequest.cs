using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000440 RID: 1088
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetApplicationByAppIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetApplicationByAppIdRequest : Request
	{
		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x001F5AE8 File Offset: 0x001F3CE8
		// (set) Token: 0x06003019 RID: 12313 RVA: 0x001F5AF0 File Offset: 0x001F3CF0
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

		// Token: 0x040021E4 RID: 8676
		private Guid AppIdField;
	}
}

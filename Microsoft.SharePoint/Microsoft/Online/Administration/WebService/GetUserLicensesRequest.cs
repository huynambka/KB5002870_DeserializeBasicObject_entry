using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200041D RID: 1053
	[DataContract(Name = "GetUserLicensesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserLicensesRequest : Request
	{
		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x001F5607 File Offset: 0x001F3807
		// (set) Token: 0x06002F84 RID: 12164 RVA: 0x001F560F File Offset: 0x001F380F
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x040021AB RID: 8619
		private Guid ObjectIdField;
	}
}

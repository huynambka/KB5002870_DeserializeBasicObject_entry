using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C3 RID: 963
	[DebuggerStepThrough]
	[DataContract(Name = "GetUserViewByNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserViewByNameRequest : Request
	{
		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x001F4776 File Offset: 0x001F2976
		// (set) Token: 0x06002DC8 RID: 11720 RVA: 0x001F477E File Offset: 0x001F297E
		[DataMember]
		public string ViewName
		{
			get
			{
				return this.ViewNameField;
			}
			set
			{
				this.ViewNameField = value;
			}
		}

		// Token: 0x040020FA RID: 8442
		private string ViewNameField;
	}
}

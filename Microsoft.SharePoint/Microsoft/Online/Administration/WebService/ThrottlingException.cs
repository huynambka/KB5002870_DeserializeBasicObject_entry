using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000555 RID: 1365
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ThrottlingException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ThrottlingException : MsolAdministrationException
	{
		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003349 RID: 13129 RVA: 0x001F757E File Offset: 0x001F577E
		// (set) Token: 0x0600334A RID: 13130 RVA: 0x001F7586 File Offset: 0x001F5786
		[DataMember]
		public int RetryWaitPeriod
		{
			get
			{
				return this.RetryWaitPeriodField;
			}
			set
			{
				this.RetryWaitPeriodField = value;
			}
		}

		// Token: 0x040022F2 RID: 8946
		private int RetryWaitPeriodField;
	}
}

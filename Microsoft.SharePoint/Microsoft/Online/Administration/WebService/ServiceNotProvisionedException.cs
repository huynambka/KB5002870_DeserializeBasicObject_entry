using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000552 RID: 1362
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServiceNotProvisionedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ServiceNotProvisionedException : DataOperationException
	{
		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x001F7544 File Offset: 0x001F5744
		// (set) Token: 0x06003343 RID: 13123 RVA: 0x001F754C File Offset: 0x001F574C
		[DataMember]
		public string ServiceName
		{
			get
			{
				return this.ServiceNameField;
			}
			set
			{
				this.ServiceNameField = value;
			}
		}

		// Token: 0x040022F0 RID: 8944
		private string ServiceNameField;
	}
}

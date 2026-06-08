using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003CE RID: 974
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveServicePrincipalByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveServicePrincipalByAppPrincipalIdRequest : Request
	{
		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x001F4955 File Offset: 0x001F2B55
		// (set) Token: 0x06002E01 RID: 11777 RVA: 0x001F495D File Offset: 0x001F2B5D
		[DataMember]
		public Guid AppPrincipalId
		{
			get
			{
				return this.AppPrincipalIdField;
			}
			set
			{
				this.AppPrincipalIdField = value;
			}
		}

		// Token: 0x04002111 RID: 8465
		private Guid AppPrincipalIdField;
	}
}

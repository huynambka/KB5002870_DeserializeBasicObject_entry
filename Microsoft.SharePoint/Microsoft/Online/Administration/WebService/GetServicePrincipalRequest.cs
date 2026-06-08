using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D0 RID: 976
	[DataContract(Name = "GetServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetServicePrincipalRequest : Request
	{
		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x001F4987 File Offset: 0x001F2B87
		// (set) Token: 0x06002E07 RID: 11783 RVA: 0x001F498F File Offset: 0x001F2B8F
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

		// Token: 0x04002113 RID: 8467
		private Guid ObjectIdField;
	}
}

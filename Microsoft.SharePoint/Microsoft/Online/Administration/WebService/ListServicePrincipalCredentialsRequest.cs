using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D9 RID: 985
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListServicePrincipalCredentialsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListServicePrincipalCredentialsRequest : Request
	{
		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06002E2F RID: 11823 RVA: 0x001F4ADF File Offset: 0x001F2CDF
		// (set) Token: 0x06002E30 RID: 11824 RVA: 0x001F4AE7 File Offset: 0x001F2CE7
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

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06002E31 RID: 11825 RVA: 0x001F4AF0 File Offset: 0x001F2CF0
		// (set) Token: 0x06002E32 RID: 11826 RVA: 0x001F4AF8 File Offset: 0x001F2CF8
		[DataMember]
		public bool? ReturnKeyValues
		{
			get
			{
				return this.ReturnKeyValuesField;
			}
			set
			{
				this.ReturnKeyValuesField = value;
			}
		}

		// Token: 0x04002123 RID: 8483
		private Guid ObjectIdField;

		// Token: 0x04002124 RID: 8484
		private bool? ReturnKeyValuesField;
	}
}

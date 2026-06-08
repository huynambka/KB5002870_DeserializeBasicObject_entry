using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003CD RID: 973
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveServicePrincipalRequest : Request
	{
		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x001F493C File Offset: 0x001F2B3C
		// (set) Token: 0x06002DFE RID: 11774 RVA: 0x001F4944 File Offset: 0x001F2B44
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

		// Token: 0x04002110 RID: 8464
		private Guid ObjectIdField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000483 RID: 1155
	[DataContract(Name = "ListServicePrincipalsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class ListServicePrincipalsResponse : Response
	{
		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x0600311D RID: 12573 RVA: 0x001F6371 File Offset: 0x001F4571
		// (set) Token: 0x0600311E RID: 12574 RVA: 0x001F6379 File Offset: 0x001F4579
		[DataMember]
		public ListServicePrincipalResults ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x04002245 RID: 8773
		private ListServicePrincipalResults ReturnValueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000478 RID: 1144
	[DataContract(Name = "ReadApplicationPasswordsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ReadApplicationPasswordsRequest : Request
	{
		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x060030FC RID: 12540 RVA: 0x001F625E File Offset: 0x001F445E
		// (set) Token: 0x060030FD RID: 12541 RVA: 0x001F6266 File Offset: 0x001F4466
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x0400223A RID: 8762
		private string UserPrincipalNameField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004BA RID: 1210
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ConvertFederatedUserToManagedResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ConvertFederatedUserToManagedResponse : Response
	{
		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060031C2 RID: 12738 RVA: 0x001F68D0 File Offset: 0x001F4AD0
		// (set) Token: 0x060031C3 RID: 12739 RVA: 0x001F68D8 File Offset: 0x001F4AD8
		[DataMember]
		public string ReturnValue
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

		// Token: 0x0400227C RID: 8828
		private string ReturnValueField;
	}
}

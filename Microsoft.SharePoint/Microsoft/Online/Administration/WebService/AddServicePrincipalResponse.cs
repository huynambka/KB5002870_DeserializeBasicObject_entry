using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200047E RID: 1150
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddServicePrincipalResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddServicePrincipalResponse : Response
	{
		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x001F62F4 File Offset: 0x001F44F4
		// (set) Token: 0x0600310F RID: 12559 RVA: 0x001F62FC File Offset: 0x001F44FC
		[DataMember]
		public ServicePrincipalExtended ReturnValue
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

		// Token: 0x04002240 RID: 8768
		private ServicePrincipalExtended ReturnValueField;
	}
}

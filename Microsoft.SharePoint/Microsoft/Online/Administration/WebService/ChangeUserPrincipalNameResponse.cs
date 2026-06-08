using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A8 RID: 1192
	[DataContract(Name = "ChangeUserPrincipalNameResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ChangeUserPrincipalNameResponse : Response
	{
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x001F670E File Offset: 0x001F490E
		// (set) Token: 0x0600318D RID: 12685 RVA: 0x001F6716 File Offset: 0x001F4916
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

		// Token: 0x0400226A RID: 8810
		private string ReturnValueField;
	}
}

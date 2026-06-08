using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C2 RID: 1218
	[DataContract(Name = "GetRightsManagementUserKeyResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetRightsManagementUserKeyResponse : Response
	{
		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060031DA RID: 12762 RVA: 0x001F6998 File Offset: 0x001F4B98
		// (set) Token: 0x060031DB RID: 12763 RVA: 0x001F69A0 File Offset: 0x001F4BA0
		[DataMember]
		public RightsManagementUserKey ReturnValue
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

		// Token: 0x04002284 RID: 8836
		private RightsManagementUserKey ReturnValueField;
	}
}

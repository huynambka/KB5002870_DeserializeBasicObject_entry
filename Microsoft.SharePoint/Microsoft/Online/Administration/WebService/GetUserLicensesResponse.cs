using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B7 RID: 1207
	[DataContract(Name = "GetUserLicensesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserLicensesResponse : Response
	{
		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060031B9 RID: 12729 RVA: 0x001F6885 File Offset: 0x001F4A85
		// (set) Token: 0x060031BA RID: 12730 RVA: 0x001F688D File Offset: 0x001F4A8D
		[DataMember]
		public UserLicense[] ReturnValue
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

		// Token: 0x04002279 RID: 8825
		private UserLicense[] ReturnValueField;
	}
}

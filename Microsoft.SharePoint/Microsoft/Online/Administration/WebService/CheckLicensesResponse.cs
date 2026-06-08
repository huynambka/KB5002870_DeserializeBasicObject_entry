using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B6 RID: 1206
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "CheckLicensesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class CheckLicensesResponse : Response
	{
		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060031B6 RID: 12726 RVA: 0x001F686C File Offset: 0x001F4A6C
		// (set) Token: 0x060031B7 RID: 12727 RVA: 0x001F6874 File Offset: 0x001F4A74
		[DataMember]
		public LicenseErrorDetail[] ReturnValue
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

		// Token: 0x04002278 RID: 8824
		private LicenseErrorDetail[] ReturnValueField;
	}
}

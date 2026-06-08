using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B8 RID: 1208
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserLicensesByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetUserLicensesByUpnResponse : Response
	{
		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x001F689E File Offset: 0x001F4A9E
		// (set) Token: 0x060031BD RID: 12733 RVA: 0x001F68A6 File Offset: 0x001F4AA6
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

		// Token: 0x0400227A RID: 8826
		private UserLicense[] ReturnValueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200041E RID: 1054
	[DataContract(Name = "GetUserLicensesByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserLicensesByUpnRequest : Request
	{
		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x001F5620 File Offset: 0x001F3820
		// (set) Token: 0x06002F87 RID: 12167 RVA: 0x001F5628 File Offset: 0x001F3828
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

		// Token: 0x040021AC RID: 8620
		private string UserPrincipalNameField;
	}
}

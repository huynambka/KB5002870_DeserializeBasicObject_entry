using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200046F RID: 1135
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetDomainRequest : Request
	{
		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x060030D1 RID: 12497 RVA: 0x001F60F5 File Offset: 0x001F42F5
		// (set) Token: 0x060030D2 RID: 12498 RVA: 0x001F60FD File Offset: 0x001F42FD
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x04002229 RID: 8745
		private string DomainNameField;
	}
}

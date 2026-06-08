using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200046A RID: 1130
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveDomainRequest : Request
	{
		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x060030BC RID: 12476 RVA: 0x001F6045 File Offset: 0x001F4245
		// (set) Token: 0x060030BD RID: 12477 RVA: 0x001F604D File Offset: 0x001F424D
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

		// Token: 0x04002221 RID: 8737
		private string DomainNameField;
	}
}

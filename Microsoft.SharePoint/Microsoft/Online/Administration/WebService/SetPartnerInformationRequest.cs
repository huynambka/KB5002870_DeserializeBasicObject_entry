using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000446 RID: 1094
	[DataContract(Name = "SetPartnerInformationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetPartnerInformationRequest : Request
	{
		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003030 RID: 12336 RVA: 0x001F5BB1 File Offset: 0x001F3DB1
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x001F5BB9 File Offset: 0x001F3DB9
		[DataMember]
		public PartnerInformation PartnerInformation
		{
			get
			{
				return this.PartnerInformationField;
			}
			set
			{
				this.PartnerInformationField = value;
			}
		}

		// Token: 0x040021ED RID: 8685
		private PartnerInformation PartnerInformationField;
	}
}

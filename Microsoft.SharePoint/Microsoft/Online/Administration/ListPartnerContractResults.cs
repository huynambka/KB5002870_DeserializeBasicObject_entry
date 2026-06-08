using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005ED RID: 1517
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListPartnerContractResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ListPartnerContractResults : ListResults
	{
		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06003767 RID: 14183 RVA: 0x001F9840 File Offset: 0x001F7A40
		// (set) Token: 0x06003768 RID: 14184 RVA: 0x001F9848 File Offset: 0x001F7A48
		[DataMember]
		public PartnerContract[] Results
		{
			get
			{
				return this.ResultsField;
			}
			set
			{
				this.ResultsField = value;
			}
		}

		// Token: 0x040025E3 RID: 9699
		private PartnerContract[] ResultsField;
	}
}

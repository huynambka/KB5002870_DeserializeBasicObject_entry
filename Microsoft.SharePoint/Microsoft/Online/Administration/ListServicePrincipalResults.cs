using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E4 RID: 1508
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListServicePrincipalResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ListServicePrincipalResults : ListResults
	{
		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x001F975F File Offset: 0x001F795F
		// (set) Token: 0x0600374D RID: 14157 RVA: 0x001F9767 File Offset: 0x001F7967
		[DataMember]
		public ServicePrincipal[] Results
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

		// Token: 0x040025DA RID: 9690
		private ServicePrincipal[] ResultsField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005EC RID: 1516
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListAdministrativeUnitMemberResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ListAdministrativeUnitMemberResults : ListResults
	{
		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06003764 RID: 14180 RVA: 0x001F9827 File Offset: 0x001F7A27
		// (set) Token: 0x06003765 RID: 14181 RVA: 0x001F982F File Offset: 0x001F7A2F
		[DataMember]
		public AdministrativeUnitMember[] Results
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

		// Token: 0x040025E2 RID: 9698
		private AdministrativeUnitMember[] ResultsField;
	}
}

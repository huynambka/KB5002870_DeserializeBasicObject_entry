using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005EB RID: 1515
	[DataContract(Name = "ListAdministrativeUnitResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListAdministrativeUnitResults : ListResults
	{
		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06003761 RID: 14177 RVA: 0x001F980E File Offset: 0x001F7A0E
		// (set) Token: 0x06003762 RID: 14178 RVA: 0x001F9816 File Offset: 0x001F7A16
		[DataMember]
		public AdministrativeUnit[] Results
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

		// Token: 0x040025E1 RID: 9697
		private AdministrativeUnit[] ResultsField;
	}
}

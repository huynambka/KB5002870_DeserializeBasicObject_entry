using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004CF RID: 1231
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateAdministrativeUnitResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateAdministrativeUnitResultsResponse : Response
	{
		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x001F6BFE File Offset: 0x001F4DFE
		// (set) Token: 0x06003224 RID: 12836 RVA: 0x001F6C06 File Offset: 0x001F4E06
		[DataMember]
		public ListAdministrativeUnitResults ReturnValue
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

		// Token: 0x040022A2 RID: 8866
		private ListAdministrativeUnitResults ReturnValueField;
	}
}

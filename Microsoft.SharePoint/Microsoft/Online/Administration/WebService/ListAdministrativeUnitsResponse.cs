using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004CE RID: 1230
	[DebuggerStepThrough]
	[DataContract(Name = "ListAdministrativeUnitsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListAdministrativeUnitsResponse : Response
	{
		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06003220 RID: 12832 RVA: 0x001F6BE5 File Offset: 0x001F4DE5
		// (set) Token: 0x06003221 RID: 12833 RVA: 0x001F6BED File Offset: 0x001F4DED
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

		// Token: 0x040022A1 RID: 8865
		private ListAdministrativeUnitResults ReturnValueField;
	}
}

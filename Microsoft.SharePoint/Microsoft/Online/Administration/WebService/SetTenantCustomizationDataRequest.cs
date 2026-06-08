using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200045B RID: 1115
	[DebuggerStepThrough]
	[DataContract(Name = "SetTenantCustomizationDataRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetTenantCustomizationDataRequest : Request
	{
		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x001F5E79 File Offset: 0x001F4079
		// (set) Token: 0x06003086 RID: 12422 RVA: 0x001F5E81 File Offset: 0x001F4081
		[DataMember]
		public TenantCustomizationData Properties
		{
			get
			{
				return this.PropertiesField;
			}
			set
			{
				this.PropertiesField = value;
			}
		}

		// Token: 0x0400220D RID: 8717
		private TenantCustomizationData PropertiesField;
	}
}

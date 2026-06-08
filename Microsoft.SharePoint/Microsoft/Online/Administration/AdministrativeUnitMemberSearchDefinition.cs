using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200058F RID: 1423
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AdministrativeUnitMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class AdministrativeUnitMemberSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x0600342D RID: 13357 RVA: 0x001F7CF4 File Offset: 0x001F5EF4
		// (set) Token: 0x0600342E RID: 13358 RVA: 0x001F7CFC File Offset: 0x001F5EFC
		[DataMember]
		public Guid AdministrativeUnitObjectId
		{
			get
			{
				return this.AdministrativeUnitObjectIdField;
			}
			set
			{
				this.AdministrativeUnitObjectIdField = value;
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x0600342F RID: 13359 RVA: 0x001F7D05 File Offset: 0x001F5F05
		// (set) Token: 0x06003430 RID: 13360 RVA: 0x001F7D0D File Offset: 0x001F5F0D
		[DataMember]
		public string[] IncludedProperties
		{
			get
			{
				return this.IncludedPropertiesField;
			}
			set
			{
				this.IncludedPropertiesField = value;
			}
		}

		// Token: 0x0400236B RID: 9067
		private Guid AdministrativeUnitObjectIdField;

		// Token: 0x0400236C RID: 9068
		private string[] IncludedPropertiesField;
	}
}

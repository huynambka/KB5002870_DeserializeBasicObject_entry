using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000439 RID: 1081
	[DataContract(Name = "ListAdministrativeUnitsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListAdministrativeUnitsRequest : Request
	{
		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06002FFB RID: 12283 RVA: 0x001F59F5 File Offset: 0x001F3BF5
		// (set) Token: 0x06002FFC RID: 12284 RVA: 0x001F59FD File Offset: 0x001F3BFD
		[DataMember]
		public AdministrativeUnitSearchDefinition AdministrativeUnitSearchDefinition
		{
			get
			{
				return this.AdministrativeUnitSearchDefinitionField;
			}
			set
			{
				this.AdministrativeUnitSearchDefinitionField = value;
			}
		}

		// Token: 0x040021D9 RID: 8665
		private AdministrativeUnitSearchDefinition AdministrativeUnitSearchDefinitionField;
	}
}

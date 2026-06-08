using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D7 RID: 983
	[DebuggerStepThrough]
	[DataContract(Name = "ListServicePrincipalsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListServicePrincipalsRequest : Request
	{
		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x001F4A9C File Offset: 0x001F2C9C
		// (set) Token: 0x06002E28 RID: 11816 RVA: 0x001F4AA4 File Offset: 0x001F2CA4
		[DataMember]
		public ServicePrincipalSearchDefinition ServicePrincipalSearchDefinition
		{
			get
			{
				return this.ServicePrincipalSearchDefinitionField;
			}
			set
			{
				this.ServicePrincipalSearchDefinitionField = value;
			}
		}

		// Token: 0x04002120 RID: 8480
		private ServicePrincipalSearchDefinition ServicePrincipalSearchDefinitionField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000459 RID: 1113
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetRightsManagementCompanyPropertiesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetRightsManagementCompanyPropertiesRequest : Request
	{
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x001F5E36 File Offset: 0x001F4036
		// (set) Token: 0x0600307E RID: 12414 RVA: 0x001F5E3E File Offset: 0x001F403E
		[DataMember]
		public RightsManagementCompanyProperties Properties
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

		// Token: 0x0400220A RID: 8714
		private RightsManagementCompanyProperties PropertiesField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E1 RID: 1249
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetRightsManagementCompanyPropertiesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetRightsManagementCompanyPropertiesResponse : Response
	{
		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x001F6DC0 File Offset: 0x001F4FC0
		// (set) Token: 0x0600325A RID: 12890 RVA: 0x001F6DC8 File Offset: 0x001F4FC8
		[DataMember]
		public RightsManagementCompanyProperties ReturnValue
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

		// Token: 0x040022B4 RID: 8884
		private RightsManagementCompanyProperties ReturnValueField;
	}
}

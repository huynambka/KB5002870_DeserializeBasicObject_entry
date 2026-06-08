using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F0 RID: 1264
	[DataContract(Name = "GetDomainFederationSettingsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetDomainFederationSettingsResponse : Response
	{
		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x001F6F37 File Offset: 0x001F5137
		// (set) Token: 0x06003287 RID: 12935 RVA: 0x001F6F3F File Offset: 0x001F513F
		[DataMember]
		public DomainFederationSettings ReturnValue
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

		// Token: 0x040022C3 RID: 8899
		private DomainFederationSettings ReturnValueField;
	}
}

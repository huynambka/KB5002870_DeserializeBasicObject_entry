using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200046E RID: 1134
	[DebuggerStepThrough]
	[DataContract(Name = "SetDomainFederationSettingsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetDomainFederationSettingsRequest : Request
	{
		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x060030CC RID: 12492 RVA: 0x001F60CB File Offset: 0x001F42CB
		// (set) Token: 0x060030CD RID: 12493 RVA: 0x001F60D3 File Offset: 0x001F42D3
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x060030CE RID: 12494 RVA: 0x001F60DC File Offset: 0x001F42DC
		// (set) Token: 0x060030CF RID: 12495 RVA: 0x001F60E4 File Offset: 0x001F42E4
		[DataMember]
		public DomainFederationSettings FederationSettings
		{
			get
			{
				return this.FederationSettingsField;
			}
			set
			{
				this.FederationSettingsField = value;
			}
		}

		// Token: 0x04002227 RID: 8743
		private string DomainNameField;

		// Token: 0x04002228 RID: 8744
		private DomainFederationSettings FederationSettingsField;
	}
}

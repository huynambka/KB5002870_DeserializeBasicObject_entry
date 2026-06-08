using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000475 RID: 1141
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "UpdateDomainPropertiesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class UpdateDomainPropertiesRequest : Request
	{
		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x060030EB RID: 12523 RVA: 0x001F61CF File Offset: 0x001F43CF
		// (set) Token: 0x060030EC RID: 12524 RVA: 0x001F61D7 File Offset: 0x001F43D7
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

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060030ED RID: 12525 RVA: 0x001F61E0 File Offset: 0x001F43E0
		// (set) Token: 0x060030EE RID: 12526 RVA: 0x001F61E8 File Offset: 0x001F43E8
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

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x001F61F1 File Offset: 0x001F43F1
		// (set) Token: 0x060030F0 RID: 12528 RVA: 0x001F61F9 File Offset: 0x001F43F9
		[DataMember]
		public PasswordPolicy PasswordPolicy
		{
			get
			{
				return this.PasswordPolicyField;
			}
			set
			{
				this.PasswordPolicyField = value;
			}
		}

		// Token: 0x04002233 RID: 8755
		private string DomainNameField;

		// Token: 0x04002234 RID: 8756
		private DomainFederationSettings FederationSettingsField;

		// Token: 0x04002235 RID: 8757
		private PasswordPolicy PasswordPolicyField;
	}
}

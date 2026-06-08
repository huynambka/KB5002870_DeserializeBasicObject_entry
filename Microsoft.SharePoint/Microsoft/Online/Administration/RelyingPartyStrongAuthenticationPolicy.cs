using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D4 RID: 1492
	[DataContract(Name = "RelyingPartyStrongAuthenticationPolicy", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class RelyingPartyStrongAuthenticationPolicy : IExtensibleDataObject
	{
		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x060036B8 RID: 14008 RVA: 0x001F927B File Offset: 0x001F747B
		// (set) Token: 0x060036B9 RID: 14009 RVA: 0x001F9283 File Offset: 0x001F7483
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x060036BA RID: 14010 RVA: 0x001F928C File Offset: 0x001F748C
		// (set) Token: 0x060036BB RID: 14011 RVA: 0x001F9294 File Offset: 0x001F7494
		[DataMember]
		public TokenClaim[] ClaimWhitelist
		{
			get
			{
				return this.ClaimWhitelistField;
			}
			set
			{
				this.ClaimWhitelistField = value;
			}
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x060036BC RID: 14012 RVA: 0x001F929D File Offset: 0x001F749D
		// (set) Token: 0x060036BD RID: 14013 RVA: 0x001F92A5 File Offset: 0x001F74A5
		[DataMember]
		public string[] IPWhitelist
		{
			get
			{
				return this.IPWhitelistField;
			}
			set
			{
				this.IPWhitelistField = value;
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x060036BE RID: 14014 RVA: 0x001F92AE File Offset: 0x001F74AE
		// (set) Token: 0x060036BF RID: 14015 RVA: 0x001F92B6 File Offset: 0x001F74B6
		[DataMember]
		public string[] RelyingParties
		{
			get
			{
				return this.RelyingPartiesField;
			}
			set
			{
				this.RelyingPartiesField = value;
			}
		}

		// Token: 0x04002588 RID: 9608
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002589 RID: 9609
		private TokenClaim[] ClaimWhitelistField;

		// Token: 0x0400258A RID: 9610
		private string[] IPWhitelistField;

		// Token: 0x0400258B RID: 9611
		private string[] RelyingPartiesField;
	}
}

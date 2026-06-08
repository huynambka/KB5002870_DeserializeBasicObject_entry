using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000604 RID: 1540
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ApplicationInfo", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ApplicationInfo : IExtensibleDataObject
	{
		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x001FA28A File Offset: 0x001F848A
		// (set) Token: 0x0600389F RID: 14495 RVA: 0x001FA292 File Offset: 0x001F8492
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

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x060038A0 RID: 14496 RVA: 0x001FA29B File Offset: 0x001F849B
		// (set) Token: 0x060038A1 RID: 14497 RVA: 0x001FA2A3 File Offset: 0x001F84A3
		[DataMember]
		public Guid ApplicationId
		{
			get
			{
				return this.ApplicationIdField;
			}
			set
			{
				this.ApplicationIdField = value;
			}
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x060038A2 RID: 14498 RVA: 0x001FA2AC File Offset: 0x001F84AC
		// (set) Token: 0x060038A3 RID: 14499 RVA: 0x001FA2B4 File Offset: 0x001F84B4
		[DataMember]
		public bool AvailableToOtherTenants
		{
			get
			{
				return this.AvailableToOtherTenantsField;
			}
			set
			{
				this.AvailableToOtherTenantsField = value;
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x060038A4 RID: 14500 RVA: 0x001FA2BD File Offset: 0x001F84BD
		// (set) Token: 0x060038A5 RID: 14501 RVA: 0x001FA2C5 File Offset: 0x001F84C5
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x060038A6 RID: 14502 RVA: 0x001FA2CE File Offset: 0x001F84CE
		// (set) Token: 0x060038A7 RID: 14503 RVA: 0x001FA2D6 File Offset: 0x001F84D6
		[DataMember]
		public string Homepage
		{
			get
			{
				return this.HomepageField;
			}
			set
			{
				this.HomepageField = value;
			}
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060038A8 RID: 14504 RVA: 0x001FA2DF File Offset: 0x001F84DF
		// (set) Token: 0x060038A9 RID: 14505 RVA: 0x001FA2E7 File Offset: 0x001F84E7
		[DataMember]
		public string[] IdentifierUris
		{
			get
			{
				return this.IdentifierUrisField;
			}
			set
			{
				this.IdentifierUrisField = value;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060038AA RID: 14506 RVA: 0x001FA2F0 File Offset: 0x001F84F0
		// (set) Token: 0x060038AB RID: 14507 RVA: 0x001FA2F8 File Offset: 0x001F84F8
		[DataMember]
		public byte[] MainLogo
		{
			get
			{
				return this.MainLogoField;
			}
			set
			{
				this.MainLogoField = value;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060038AC RID: 14508 RVA: 0x001FA301 File Offset: 0x001F8501
		// (set) Token: 0x060038AD RID: 14509 RVA: 0x001FA309 File Offset: 0x001F8509
		[DataMember]
		public string PublisherName
		{
			get
			{
				return this.PublisherNameField;
			}
			set
			{
				this.PublisherNameField = value;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060038AE RID: 14510 RVA: 0x001FA312 File Offset: 0x001F8512
		// (set) Token: 0x060038AF RID: 14511 RVA: 0x001FA31A File Offset: 0x001F851A
		[DataMember]
		public string[] ReplyUrls
		{
			get
			{
				return this.ReplyUrlsField;
			}
			set
			{
				this.ReplyUrlsField = value;
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060038B0 RID: 14512 RVA: 0x001FA323 File Offset: 0x001F8523
		// (set) Token: 0x060038B1 RID: 14513 RVA: 0x001FA32B File Offset: 0x001F852B
		[DataMember]
		public Guid TenantId
		{
			get
			{
				return this.TenantIdField;
			}
			set
			{
				this.TenantIdField = value;
			}
		}

		// Token: 0x0400268A RID: 9866
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400268B RID: 9867
		private Guid ApplicationIdField;

		// Token: 0x0400268C RID: 9868
		private bool AvailableToOtherTenantsField;

		// Token: 0x0400268D RID: 9869
		private string DisplayNameField;

		// Token: 0x0400268E RID: 9870
		private string HomepageField;

		// Token: 0x0400268F RID: 9871
		private string[] IdentifierUrisField;

		// Token: 0x04002690 RID: 9872
		private byte[] MainLogoField;

		// Token: 0x04002691 RID: 9873
		private string PublisherNameField;

		// Token: 0x04002692 RID: 9874
		private string[] ReplyUrlsField;

		// Token: 0x04002693 RID: 9875
		private Guid TenantIdField;
	}
}

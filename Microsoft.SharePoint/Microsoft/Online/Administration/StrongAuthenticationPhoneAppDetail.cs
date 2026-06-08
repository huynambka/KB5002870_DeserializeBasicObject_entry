using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005BC RID: 1468
	[DebuggerStepThrough]
	[DataContract(Name = "StrongAuthenticationPhoneAppDetail", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class StrongAuthenticationPhoneAppDetail : IExtensibleDataObject
	{
		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x001F8B81 File Offset: 0x001F6D81
		// (set) Token: 0x060035E6 RID: 13798 RVA: 0x001F8B89 File Offset: 0x001F6D89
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

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x060035E7 RID: 13799 RVA: 0x001F8B92 File Offset: 0x001F6D92
		// (set) Token: 0x060035E8 RID: 13800 RVA: 0x001F8B9A File Offset: 0x001F6D9A
		[DataMember]
		public StrongAuthenticationPhoneAppAuthType AuthenticationType
		{
			get
			{
				return this.AuthenticationTypeField;
			}
			set
			{
				this.AuthenticationTypeField = value;
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x060035E9 RID: 13801 RVA: 0x001F8BA3 File Offset: 0x001F6DA3
		// (set) Token: 0x060035EA RID: 13802 RVA: 0x001F8BAB File Offset: 0x001F6DAB
		[DataMember]
		public string DeviceName
		{
			get
			{
				return this.DeviceNameField;
			}
			set
			{
				this.DeviceNameField = value;
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x060035EB RID: 13803 RVA: 0x001F8BB4 File Offset: 0x001F6DB4
		// (set) Token: 0x060035EC RID: 13804 RVA: 0x001F8BBC File Offset: 0x001F6DBC
		[DataMember]
		public string DeviceTag
		{
			get
			{
				return this.DeviceTagField;
			}
			set
			{
				this.DeviceTagField = value;
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x001F8BC5 File Offset: 0x001F6DC5
		// (set) Token: 0x060035EE RID: 13806 RVA: 0x001F8BCD File Offset: 0x001F6DCD
		[DataMember]
		public string DeviceToken
		{
			get
			{
				return this.DeviceTokenField;
			}
			set
			{
				this.DeviceTokenField = value;
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x060035EF RID: 13807 RVA: 0x001F8BD6 File Offset: 0x001F6DD6
		// (set) Token: 0x060035F0 RID: 13808 RVA: 0x001F8BDE File Offset: 0x001F6DDE
		[DataMember]
		public StrongAuthenticationPhoneAppNotificationType NotificationType
		{
			get
			{
				return this.NotificationTypeField;
			}
			set
			{
				this.NotificationTypeField = value;
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x060035F1 RID: 13809 RVA: 0x001F8BE7 File Offset: 0x001F6DE7
		// (set) Token: 0x060035F2 RID: 13810 RVA: 0x001F8BEF File Offset: 0x001F6DEF
		[DataMember]
		public string OathSecretKey
		{
			get
			{
				return this.OathSecretKeyField;
			}
			set
			{
				this.OathSecretKeyField = value;
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x001F8BF8 File Offset: 0x001F6DF8
		// (set) Token: 0x060035F4 RID: 13812 RVA: 0x001F8C00 File Offset: 0x001F6E00
		[DataMember]
		public int OathTokenTimeDrift
		{
			get
			{
				return this.OathTokenTimeDriftField;
			}
			set
			{
				this.OathTokenTimeDriftField = value;
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x060035F5 RID: 13813 RVA: 0x001F8C09 File Offset: 0x001F6E09
		// (set) Token: 0x060035F6 RID: 13814 RVA: 0x001F8C11 File Offset: 0x001F6E11
		[DataMember]
		public string PhoneAppVersion
		{
			get
			{
				return this.PhoneAppVersionField;
			}
			set
			{
				this.PhoneAppVersionField = value;
			}
		}

		// Token: 0x040024F4 RID: 9460
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024F5 RID: 9461
		private StrongAuthenticationPhoneAppAuthType AuthenticationTypeField;

		// Token: 0x040024F6 RID: 9462
		private string DeviceNameField;

		// Token: 0x040024F7 RID: 9463
		private string DeviceTagField;

		// Token: 0x040024F8 RID: 9464
		private string DeviceTokenField;

		// Token: 0x040024F9 RID: 9465
		private StrongAuthenticationPhoneAppNotificationType NotificationTypeField;

		// Token: 0x040024FA RID: 9466
		private string OathSecretKeyField;

		// Token: 0x040024FB RID: 9467
		private int OathTokenTimeDriftField;

		// Token: 0x040024FC RID: 9468
		private string PhoneAppVersionField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D6 RID: 1494
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "CompanySettings", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class CompanySettings : IExtensibleDataObject
	{
		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x060036C8 RID: 14024 RVA: 0x001F9302 File Offset: 0x001F7502
		// (set) Token: 0x060036C9 RID: 14025 RVA: 0x001F930A File Offset: 0x001F750A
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

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x060036CA RID: 14026 RVA: 0x001F9313 File Offset: 0x001F7513
		// (set) Token: 0x060036CB RID: 14027 RVA: 0x001F931B File Offset: 0x001F751B
		[DataMember]
		public bool? AllowAdHocSubscriptions
		{
			get
			{
				return this.AllowAdHocSubscriptionsField;
			}
			set
			{
				this.AllowAdHocSubscriptionsField = value;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x060036CC RID: 14028 RVA: 0x001F9324 File Offset: 0x001F7524
		// (set) Token: 0x060036CD RID: 14029 RVA: 0x001F932C File Offset: 0x001F752C
		[DataMember]
		public bool? AllowEmailVerifiedUsers
		{
			get
			{
				return this.AllowEmailVerifiedUsersField;
			}
			set
			{
				this.AllowEmailVerifiedUsersField = value;
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x060036CE RID: 14030 RVA: 0x001F9335 File Offset: 0x001F7535
		// (set) Token: 0x060036CF RID: 14031 RVA: 0x001F933D File Offset: 0x001F753D
		[DataMember]
		public string DefaultUsageLocation
		{
			get
			{
				return this.DefaultUsageLocationField;
			}
			set
			{
				this.DefaultUsageLocationField = value;
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x001F9346 File Offset: 0x001F7546
		// (set) Token: 0x060036D1 RID: 14033 RVA: 0x001F934E File Offset: 0x001F754E
		[DataMember]
		public bool? RmsViralSignUpEnabled
		{
			get
			{
				return this.RmsViralSignUpEnabledField;
			}
			set
			{
				this.RmsViralSignUpEnabledField = value;
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060036D2 RID: 14034 RVA: 0x001F9357 File Offset: 0x001F7557
		// (set) Token: 0x060036D3 RID: 14035 RVA: 0x001F935F File Offset: 0x001F755F
		[DataMember]
		public bool? SelfServePasswordResetEnabled
		{
			get
			{
				return this.SelfServePasswordResetEnabledField;
			}
			set
			{
				this.SelfServePasswordResetEnabledField = value;
			}
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060036D4 RID: 14036 RVA: 0x001F9368 File Offset: 0x001F7568
		// (set) Token: 0x060036D5 RID: 14037 RVA: 0x001F9370 File Offset: 0x001F7570
		[DataMember]
		public bool? UsersPermissionToCreateGroupsEnabled
		{
			get
			{
				return this.UsersPermissionToCreateGroupsEnabledField;
			}
			set
			{
				this.UsersPermissionToCreateGroupsEnabledField = value;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x001F9379 File Offset: 0x001F7579
		// (set) Token: 0x060036D7 RID: 14039 RVA: 0x001F9381 File Offset: 0x001F7581
		[DataMember]
		public bool? UsersPermissionToCreateLOBAppsEnabled
		{
			get
			{
				return this.UsersPermissionToCreateLOBAppsEnabledField;
			}
			set
			{
				this.UsersPermissionToCreateLOBAppsEnabledField = value;
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x001F938A File Offset: 0x001F758A
		// (set) Token: 0x060036D9 RID: 14041 RVA: 0x001F9392 File Offset: 0x001F7592
		[DataMember]
		public bool? UsersPermissionToReadOtherUsersEnabled
		{
			get
			{
				return this.UsersPermissionToReadOtherUsersEnabledField;
			}
			set
			{
				this.UsersPermissionToReadOtherUsersEnabledField = value;
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x001F939B File Offset: 0x001F759B
		// (set) Token: 0x060036DB RID: 14043 RVA: 0x001F93A3 File Offset: 0x001F75A3
		[DataMember]
		public bool? UsersPermissionToUserConsentToAppEnabled
		{
			get
			{
				return this.UsersPermissionToUserConsentToAppEnabledField;
			}
			set
			{
				this.UsersPermissionToUserConsentToAppEnabledField = value;
			}
		}

		// Token: 0x0400258F RID: 9615
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002590 RID: 9616
		private bool? AllowAdHocSubscriptionsField;

		// Token: 0x04002591 RID: 9617
		private bool? AllowEmailVerifiedUsersField;

		// Token: 0x04002592 RID: 9618
		private string DefaultUsageLocationField;

		// Token: 0x04002593 RID: 9619
		private bool? RmsViralSignUpEnabledField;

		// Token: 0x04002594 RID: 9620
		private bool? SelfServePasswordResetEnabledField;

		// Token: 0x04002595 RID: 9621
		private bool? UsersPermissionToCreateGroupsEnabledField;

		// Token: 0x04002596 RID: 9622
		private bool? UsersPermissionToCreateLOBAppsEnabledField;

		// Token: 0x04002597 RID: 9623
		private bool? UsersPermissionToReadOtherUsersEnabledField;

		// Token: 0x04002598 RID: 9624
		private bool? UsersPermissionToUserConsentToAppEnabledField;
	}
}

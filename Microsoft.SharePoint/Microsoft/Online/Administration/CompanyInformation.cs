using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005FE RID: 1534
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "CompanyInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class CompanyInformation : IExtensibleDataObject
	{
		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x0600381A RID: 14362 RVA: 0x001F9E2A File Offset: 0x001F802A
		// (set) Token: 0x0600381B RID: 14363 RVA: 0x001F9E32 File Offset: 0x001F8032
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

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x0600381C RID: 14364 RVA: 0x001F9E3B File Offset: 0x001F803B
		// (set) Token: 0x0600381D RID: 14365 RVA: 0x001F9E43 File Offset: 0x001F8043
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

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x0600381E RID: 14366 RVA: 0x001F9E4C File Offset: 0x001F804C
		// (set) Token: 0x0600381F RID: 14367 RVA: 0x001F9E54 File Offset: 0x001F8054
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

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06003820 RID: 14368 RVA: 0x001F9E5D File Offset: 0x001F805D
		// (set) Token: 0x06003821 RID: 14369 RVA: 0x001F9E65 File Offset: 0x001F8065
		[DataMember]
		public string[] AuthorizedServiceInstances
		{
			get
			{
				return this.AuthorizedServiceInstancesField;
			}
			set
			{
				this.AuthorizedServiceInstancesField = value;
			}
		}

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06003822 RID: 14370 RVA: 0x001F9E6E File Offset: 0x001F806E
		// (set) Token: 0x06003823 RID: 14371 RVA: 0x001F9E76 File Offset: 0x001F8076
		[DataMember]
		public AuthorizedService[] AuthorizedServices
		{
			get
			{
				return this.AuthorizedServicesField;
			}
			set
			{
				this.AuthorizedServicesField = value;
			}
		}

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x06003824 RID: 14372 RVA: 0x001F9E7F File Offset: 0x001F807F
		// (set) Token: 0x06003825 RID: 14373 RVA: 0x001F9E87 File Offset: 0x001F8087
		[DataMember]
		public string City
		{
			get
			{
				return this.CityField;
			}
			set
			{
				this.CityField = value;
			}
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06003826 RID: 14374 RVA: 0x001F9E90 File Offset: 0x001F8090
		// (set) Token: 0x06003827 RID: 14375 RVA: 0x001F9E98 File Offset: 0x001F8098
		[DataMember]
		public DateTime? CompanyDeletionStartTime
		{
			get
			{
				return this.CompanyDeletionStartTimeField;
			}
			set
			{
				this.CompanyDeletionStartTimeField = value;
			}
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06003828 RID: 14376 RVA: 0x001F9EA1 File Offset: 0x001F80A1
		// (set) Token: 0x06003829 RID: 14377 RVA: 0x001F9EA9 File Offset: 0x001F80A9
		[DataMember]
		public string[] CompanyTags
		{
			get
			{
				return this.CompanyTagsField;
			}
			set
			{
				this.CompanyTagsField = value;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x0600382A RID: 14378 RVA: 0x001F9EB2 File Offset: 0x001F80B2
		// (set) Token: 0x0600382B RID: 14379 RVA: 0x001F9EBA File Offset: 0x001F80BA
		[DataMember]
		public CompanyType CompanyType
		{
			get
			{
				return this.CompanyTypeField;
			}
			set
			{
				this.CompanyTypeField = value;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x0600382C RID: 14380 RVA: 0x001F9EC3 File Offset: 0x001F80C3
		// (set) Token: 0x0600382D RID: 14381 RVA: 0x001F9ECB File Offset: 0x001F80CB
		[DataMember]
		public bool? CompassEnabled
		{
			get
			{
				return this.CompassEnabledField;
			}
			set
			{
				this.CompassEnabledField = value;
			}
		}

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x001F9ED4 File Offset: 0x001F80D4
		// (set) Token: 0x0600382F RID: 14383 RVA: 0x001F9EDC File Offset: 0x001F80DC
		[DataMember]
		public string Country
		{
			get
			{
				return this.CountryField;
			}
			set
			{
				this.CountryField = value;
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06003830 RID: 14384 RVA: 0x001F9EE5 File Offset: 0x001F80E5
		// (set) Token: 0x06003831 RID: 14385 RVA: 0x001F9EED File Offset: 0x001F80ED
		[DataMember]
		public string CountryLetterCode
		{
			get
			{
				return this.CountryLetterCodeField;
			}
			set
			{
				this.CountryLetterCodeField = value;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06003832 RID: 14386 RVA: 0x001F9EF6 File Offset: 0x001F80F6
		// (set) Token: 0x06003833 RID: 14387 RVA: 0x001F9EFE File Offset: 0x001F80FE
		[DataMember]
		public bool? DapEnabled
		{
			get
			{
				return this.DapEnabledField;
			}
			set
			{
				this.DapEnabledField = value;
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06003834 RID: 14388 RVA: 0x001F9F07 File Offset: 0x001F8107
		// (set) Token: 0x06003835 RID: 14389 RVA: 0x001F9F0F File Offset: 0x001F810F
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

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06003836 RID: 14390 RVA: 0x001F9F18 File Offset: 0x001F8118
		// (set) Token: 0x06003837 RID: 14391 RVA: 0x001F9F20 File Offset: 0x001F8120
		[DataMember]
		public string DirSyncServiceAccount
		{
			get
			{
				return this.DirSyncServiceAccountField;
			}
			set
			{
				this.DirSyncServiceAccountField = value;
			}
		}

		// Token: 0x170010BC RID: 4284
		// (get) Token: 0x06003838 RID: 14392 RVA: 0x001F9F29 File Offset: 0x001F8129
		// (set) Token: 0x06003839 RID: 14393 RVA: 0x001F9F31 File Offset: 0x001F8131
		[DataMember]
		public bool? DirectorySynchronizationEnabled
		{
			get
			{
				return this.DirectorySynchronizationEnabledField;
			}
			set
			{
				this.DirectorySynchronizationEnabledField = value;
			}
		}

		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600383A RID: 14394 RVA: 0x001F9F3A File Offset: 0x001F813A
		// (set) Token: 0x0600383B RID: 14395 RVA: 0x001F9F42 File Offset: 0x001F8142
		[DataMember]
		public DirSyncStatus DirectorySynchronizationStatus
		{
			get
			{
				return this.DirectorySynchronizationStatusField;
			}
			set
			{
				this.DirectorySynchronizationStatusField = value;
			}
		}

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x0600383C RID: 14396 RVA: 0x001F9F4B File Offset: 0x001F814B
		// (set) Token: 0x0600383D RID: 14397 RVA: 0x001F9F53 File Offset: 0x001F8153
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

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x0600383E RID: 14398 RVA: 0x001F9F5C File Offset: 0x001F815C
		// (set) Token: 0x0600383F RID: 14399 RVA: 0x001F9F64 File Offset: 0x001F8164
		[DataMember]
		public string InitialDomain
		{
			get
			{
				return this.InitialDomainField;
			}
			set
			{
				this.InitialDomainField = value;
			}
		}

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06003840 RID: 14400 RVA: 0x001F9F6D File Offset: 0x001F816D
		// (set) Token: 0x06003841 RID: 14401 RVA: 0x001F9F75 File Offset: 0x001F8175
		[DataMember]
		public DateTime? LastDirSyncTime
		{
			get
			{
				return this.LastDirSyncTimeField;
			}
			set
			{
				this.LastDirSyncTimeField = value;
			}
		}

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x06003842 RID: 14402 RVA: 0x001F9F7E File Offset: 0x001F817E
		// (set) Token: 0x06003843 RID: 14403 RVA: 0x001F9F86 File Offset: 0x001F8186
		[DataMember]
		public DateTime? LastPasswordSyncTime
		{
			get
			{
				return this.LastPasswordSyncTimeField;
			}
			set
			{
				this.LastPasswordSyncTimeField = value;
			}
		}

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06003844 RID: 14404 RVA: 0x001F9F8F File Offset: 0x001F818F
		// (set) Token: 0x06003845 RID: 14405 RVA: 0x001F9F97 File Offset: 0x001F8197
		[DataMember]
		public string[] MarketingNotificationEmails
		{
			get
			{
				return this.MarketingNotificationEmailsField;
			}
			set
			{
				this.MarketingNotificationEmailsField = value;
			}
		}

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06003846 RID: 14406 RVA: 0x001F9FA0 File Offset: 0x001F81A0
		// (set) Token: 0x06003847 RID: 14407 RVA: 0x001F9FA8 File Offset: 0x001F81A8
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06003848 RID: 14408 RVA: 0x001F9FB1 File Offset: 0x001F81B1
		// (set) Token: 0x06003849 RID: 14409 RVA: 0x001F9FB9 File Offset: 0x001F81B9
		[DataMember]
		public bool? PasswordSynchronizationEnabled
		{
			get
			{
				return this.PasswordSynchronizationEnabledField;
			}
			set
			{
				this.PasswordSynchronizationEnabledField = value;
			}
		}

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x0600384A RID: 14410 RVA: 0x001F9FC2 File Offset: 0x001F81C2
		// (set) Token: 0x0600384B RID: 14411 RVA: 0x001F9FCA File Offset: 0x001F81CA
		[DataMember]
		public XmlElement PortalSettings
		{
			get
			{
				return this.PortalSettingsField;
			}
			set
			{
				this.PortalSettingsField = value;
			}
		}

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x0600384C RID: 14412 RVA: 0x001F9FD3 File Offset: 0x001F81D3
		// (set) Token: 0x0600384D RID: 14413 RVA: 0x001F9FDB File Offset: 0x001F81DB
		[DataMember]
		public string PostalCode
		{
			get
			{
				return this.PostalCodeField;
			}
			set
			{
				this.PostalCodeField = value;
			}
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x0600384E RID: 14414 RVA: 0x001F9FE4 File Offset: 0x001F81E4
		// (set) Token: 0x0600384F RID: 14415 RVA: 0x001F9FEC File Offset: 0x001F81EC
		[DataMember]
		public string PreferredLanguage
		{
			get
			{
				return this.PreferredLanguageField;
			}
			set
			{
				this.PreferredLanguageField = value;
			}
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06003850 RID: 14416 RVA: 0x001F9FF5 File Offset: 0x001F81F5
		// (set) Token: 0x06003851 RID: 14417 RVA: 0x001F9FFD File Offset: 0x001F81FD
		[DataMember]
		public O365TenantReleaseTrack? ReleaseTrack
		{
			get
			{
				return this.ReleaseTrackField;
			}
			set
			{
				this.ReleaseTrackField = value;
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06003852 RID: 14418 RVA: 0x001FA006 File Offset: 0x001F8206
		// (set) Token: 0x06003853 RID: 14419 RVA: 0x001FA00E File Offset: 0x001F820E
		[DataMember]
		public string ReplicationScope
		{
			get
			{
				return this.ReplicationScopeField;
			}
			set
			{
				this.ReplicationScopeField = value;
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06003854 RID: 14420 RVA: 0x001FA017 File Offset: 0x001F8217
		// (set) Token: 0x06003855 RID: 14421 RVA: 0x001FA01F File Offset: 0x001F821F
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

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06003856 RID: 14422 RVA: 0x001FA028 File Offset: 0x001F8228
		// (set) Token: 0x06003857 RID: 14423 RVA: 0x001FA030 File Offset: 0x001F8230
		[DataMember]
		public string[] SecurityComplianceNotificationEmails
		{
			get
			{
				return this.SecurityComplianceNotificationEmailsField;
			}
			set
			{
				this.SecurityComplianceNotificationEmailsField = value;
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06003858 RID: 14424 RVA: 0x001FA039 File Offset: 0x001F8239
		// (set) Token: 0x06003859 RID: 14425 RVA: 0x001FA041 File Offset: 0x001F8241
		[DataMember]
		public string[] SecurityComplianceNotificationPhones
		{
			get
			{
				return this.SecurityComplianceNotificationPhonesField;
			}
			set
			{
				this.SecurityComplianceNotificationPhonesField = value;
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x0600385A RID: 14426 RVA: 0x001FA04A File Offset: 0x001F824A
		// (set) Token: 0x0600385B RID: 14427 RVA: 0x001FA052 File Offset: 0x001F8252
		[DataMember]
		public bool SelfServePasswordResetEnabled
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

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x0600385C RID: 14428 RVA: 0x001FA05B File Offset: 0x001F825B
		// (set) Token: 0x0600385D RID: 14429 RVA: 0x001FA063 File Offset: 0x001F8263
		[DataMember]
		public ServiceInformation[] ServiceInformation
		{
			get
			{
				return this.ServiceInformationField;
			}
			set
			{
				this.ServiceInformationField = value;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x0600385E RID: 14430 RVA: 0x001FA06C File Offset: 0x001F826C
		// (set) Token: 0x0600385F RID: 14431 RVA: 0x001FA074 File Offset: 0x001F8274
		[DataMember]
		public ServiceInstanceInformation[] ServiceInstanceInformation
		{
			get
			{
				return this.ServiceInstanceInformationField;
			}
			set
			{
				this.ServiceInstanceInformationField = value;
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06003860 RID: 14432 RVA: 0x001FA07D File Offset: 0x001F827D
		// (set) Token: 0x06003861 RID: 14433 RVA: 0x001FA085 File Offset: 0x001F8285
		[DataMember]
		public string State
		{
			get
			{
				return this.StateField;
			}
			set
			{
				this.StateField = value;
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06003862 RID: 14434 RVA: 0x001FA08E File Offset: 0x001F828E
		// (set) Token: 0x06003863 RID: 14435 RVA: 0x001FA096 File Offset: 0x001F8296
		[DataMember]
		public string Street
		{
			get
			{
				return this.StreetField;
			}
			set
			{
				this.StreetField = value;
			}
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06003864 RID: 14436 RVA: 0x001FA09F File Offset: 0x001F829F
		// (set) Token: 0x06003865 RID: 14437 RVA: 0x001FA0A7 File Offset: 0x001F82A7
		[DataMember]
		public string[] TechnicalNotificationEmails
		{
			get
			{
				return this.TechnicalNotificationEmailsField;
			}
			set
			{
				this.TechnicalNotificationEmailsField = value;
			}
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06003866 RID: 14438 RVA: 0x001FA0B0 File Offset: 0x001F82B0
		// (set) Token: 0x06003867 RID: 14439 RVA: 0x001FA0B8 File Offset: 0x001F82B8
		[DataMember]
		public string TelephoneNumber
		{
			get
			{
				return this.TelephoneNumberField;
			}
			set
			{
				this.TelephoneNumberField = value;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06003868 RID: 14440 RVA: 0x001FA0C1 File Offset: 0x001F82C1
		// (set) Token: 0x06003869 RID: 14441 RVA: 0x001FA0C9 File Offset: 0x001F82C9
		[DataMember]
		public Dictionary<string, string> UIExtensibilityUris
		{
			get
			{
				return this.UIExtensibilityUrisField;
			}
			set
			{
				this.UIExtensibilityUrisField = value;
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x0600386A RID: 14442 RVA: 0x001FA0D2 File Offset: 0x001F82D2
		// (set) Token: 0x0600386B RID: 14443 RVA: 0x001FA0DA File Offset: 0x001F82DA
		[DataMember]
		public bool UsersPermissionToCreateGroupsEnabled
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

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x0600386C RID: 14444 RVA: 0x001FA0E3 File Offset: 0x001F82E3
		// (set) Token: 0x0600386D RID: 14445 RVA: 0x001FA0EB File Offset: 0x001F82EB
		[DataMember]
		public bool UsersPermissionToCreateLOBAppsEnabled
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

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x001FA0F4 File Offset: 0x001F82F4
		// (set) Token: 0x0600386F RID: 14447 RVA: 0x001FA0FC File Offset: 0x001F82FC
		[DataMember]
		public bool UsersPermissionToReadOtherUsersEnabled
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

		// Token: 0x170010D8 RID: 4312
		// (get) Token: 0x06003870 RID: 14448 RVA: 0x001FA105 File Offset: 0x001F8305
		// (set) Token: 0x06003871 RID: 14449 RVA: 0x001FA10D File Offset: 0x001F830D
		[DataMember]
		public bool UsersPermissionToUserConsentToAppEnabled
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

		// Token: 0x04002640 RID: 9792
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002641 RID: 9793
		private bool? AllowAdHocSubscriptionsField;

		// Token: 0x04002642 RID: 9794
		private bool? AllowEmailVerifiedUsersField;

		// Token: 0x04002643 RID: 9795
		private string[] AuthorizedServiceInstancesField;

		// Token: 0x04002644 RID: 9796
		private AuthorizedService[] AuthorizedServicesField;

		// Token: 0x04002645 RID: 9797
		private string CityField;

		// Token: 0x04002646 RID: 9798
		private DateTime? CompanyDeletionStartTimeField;

		// Token: 0x04002647 RID: 9799
		private string[] CompanyTagsField;

		// Token: 0x04002648 RID: 9800
		private CompanyType CompanyTypeField;

		// Token: 0x04002649 RID: 9801
		private bool? CompassEnabledField;

		// Token: 0x0400264A RID: 9802
		private string CountryField;

		// Token: 0x0400264B RID: 9803
		private string CountryLetterCodeField;

		// Token: 0x0400264C RID: 9804
		private bool? DapEnabledField;

		// Token: 0x0400264D RID: 9805
		private string DefaultUsageLocationField;

		// Token: 0x0400264E RID: 9806
		private string DirSyncServiceAccountField;

		// Token: 0x0400264F RID: 9807
		private bool? DirectorySynchronizationEnabledField;

		// Token: 0x04002650 RID: 9808
		private DirSyncStatus DirectorySynchronizationStatusField;

		// Token: 0x04002651 RID: 9809
		private string DisplayNameField;

		// Token: 0x04002652 RID: 9810
		private string InitialDomainField;

		// Token: 0x04002653 RID: 9811
		private DateTime? LastDirSyncTimeField;

		// Token: 0x04002654 RID: 9812
		private DateTime? LastPasswordSyncTimeField;

		// Token: 0x04002655 RID: 9813
		private string[] MarketingNotificationEmailsField;

		// Token: 0x04002656 RID: 9814
		private Guid? ObjectIdField;

		// Token: 0x04002657 RID: 9815
		private bool? PasswordSynchronizationEnabledField;

		// Token: 0x04002658 RID: 9816
		private XmlElement PortalSettingsField;

		// Token: 0x04002659 RID: 9817
		private string PostalCodeField;

		// Token: 0x0400265A RID: 9818
		private string PreferredLanguageField;

		// Token: 0x0400265B RID: 9819
		private O365TenantReleaseTrack? ReleaseTrackField;

		// Token: 0x0400265C RID: 9820
		private string ReplicationScopeField;

		// Token: 0x0400265D RID: 9821
		private bool? RmsViralSignUpEnabledField;

		// Token: 0x0400265E RID: 9822
		private string[] SecurityComplianceNotificationEmailsField;

		// Token: 0x0400265F RID: 9823
		private string[] SecurityComplianceNotificationPhonesField;

		// Token: 0x04002660 RID: 9824
		private bool SelfServePasswordResetEnabledField;

		// Token: 0x04002661 RID: 9825
		private ServiceInformation[] ServiceInformationField;

		// Token: 0x04002662 RID: 9826
		private ServiceInstanceInformation[] ServiceInstanceInformationField;

		// Token: 0x04002663 RID: 9827
		private string StateField;

		// Token: 0x04002664 RID: 9828
		private string StreetField;

		// Token: 0x04002665 RID: 9829
		private string[] TechnicalNotificationEmailsField;

		// Token: 0x04002666 RID: 9830
		private string TelephoneNumberField;

		// Token: 0x04002667 RID: 9831
		private Dictionary<string, string> UIExtensibilityUrisField;

		// Token: 0x04002668 RID: 9832
		private bool UsersPermissionToCreateGroupsEnabledField;

		// Token: 0x04002669 RID: 9833
		private bool UsersPermissionToCreateLOBAppsEnabledField;

		// Token: 0x0400266A RID: 9834
		private bool UsersPermissionToReadOtherUsersEnabledField;

		// Token: 0x0400266B RID: 9835
		private bool UsersPermissionToUserConsentToAppEnabledField;
	}
}

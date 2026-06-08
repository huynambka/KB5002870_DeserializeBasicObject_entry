using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B2 RID: 1458
	[DebuggerStepThrough]
	[KnownType(typeof(UserExtended))]
	[DataContract(Name = "User", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class User : IExtensibleDataObject
	{
		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06003530 RID: 13616 RVA: 0x001F8583 File Offset: 0x001F6783
		// (set) Token: 0x06003531 RID: 13617 RVA: 0x001F858B File Offset: 0x001F678B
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

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06003532 RID: 13618 RVA: 0x001F8594 File Offset: 0x001F6794
		// (set) Token: 0x06003533 RID: 13619 RVA: 0x001F859C File Offset: 0x001F679C
		[DataMember]
		public string[] AlternateEmailAddresses
		{
			get
			{
				return this.AlternateEmailAddressesField;
			}
			set
			{
				this.AlternateEmailAddressesField = value;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06003534 RID: 13620 RVA: 0x001F85A5 File Offset: 0x001F67A5
		// (set) Token: 0x06003535 RID: 13621 RVA: 0x001F85AD File Offset: 0x001F67AD
		[DataMember]
		public string[] AlternateMobilePhones
		{
			get
			{
				return this.AlternateMobilePhonesField;
			}
			set
			{
				this.AlternateMobilePhonesField = value;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06003536 RID: 13622 RVA: 0x001F85B6 File Offset: 0x001F67B6
		// (set) Token: 0x06003537 RID: 13623 RVA: 0x001F85BE File Offset: 0x001F67BE
		[DataMember]
		public AlternativeSecurityId[] AlternativeSecurityIds
		{
			get
			{
				return this.AlternativeSecurityIdsField;
			}
			set
			{
				this.AlternativeSecurityIdsField = value;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06003538 RID: 13624 RVA: 0x001F85C7 File Offset: 0x001F67C7
		// (set) Token: 0x06003539 RID: 13625 RVA: 0x001F85CF File Offset: 0x001F67CF
		[DataMember]
		public bool? BlockCredential
		{
			get
			{
				return this.BlockCredentialField;
			}
			set
			{
				this.BlockCredentialField = value;
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x0600353A RID: 13626 RVA: 0x001F85D8 File Offset: 0x001F67D8
		// (set) Token: 0x0600353B RID: 13627 RVA: 0x001F85E0 File Offset: 0x001F67E0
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

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x0600353C RID: 13628 RVA: 0x001F85E9 File Offset: 0x001F67E9
		// (set) Token: 0x0600353D RID: 13629 RVA: 0x001F85F1 File Offset: 0x001F67F1
		[DataMember]
		public int? CloudExchangeRecipientDisplayType
		{
			get
			{
				return this.CloudExchangeRecipientDisplayTypeField;
			}
			set
			{
				this.CloudExchangeRecipientDisplayTypeField = value;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x0600353E RID: 13630 RVA: 0x001F85FA File Offset: 0x001F67FA
		// (set) Token: 0x0600353F RID: 13631 RVA: 0x001F8602 File Offset: 0x001F6802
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

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06003540 RID: 13632 RVA: 0x001F860B File Offset: 0x001F680B
		// (set) Token: 0x06003541 RID: 13633 RVA: 0x001F8613 File Offset: 0x001F6813
		[DataMember]
		public string Department
		{
			get
			{
				return this.DepartmentField;
			}
			set
			{
				this.DepartmentField = value;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06003542 RID: 13634 RVA: 0x001F861C File Offset: 0x001F681C
		// (set) Token: 0x06003543 RID: 13635 RVA: 0x001F8624 File Offset: 0x001F6824
		[DataMember]
		public DirSyncProvisioningError[] DirSyncProvisioningErrors
		{
			get
			{
				return this.DirSyncProvisioningErrorsField;
			}
			set
			{
				this.DirSyncProvisioningErrorsField = value;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06003544 RID: 13636 RVA: 0x001F862D File Offset: 0x001F682D
		// (set) Token: 0x06003545 RID: 13637 RVA: 0x001F8635 File Offset: 0x001F6835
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

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x001F863E File Offset: 0x001F683E
		// (set) Token: 0x06003547 RID: 13639 RVA: 0x001F8646 File Offset: 0x001F6846
		[DataMember]
		public ValidationError[] Errors
		{
			get
			{
				return this.ErrorsField;
			}
			set
			{
				this.ErrorsField = value;
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06003548 RID: 13640 RVA: 0x001F864F File Offset: 0x001F684F
		// (set) Token: 0x06003549 RID: 13641 RVA: 0x001F8657 File Offset: 0x001F6857
		[DataMember]
		public string Fax
		{
			get
			{
				return this.FaxField;
			}
			set
			{
				this.FaxField = value;
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x0600354A RID: 13642 RVA: 0x001F8660 File Offset: 0x001F6860
		// (set) Token: 0x0600354B RID: 13643 RVA: 0x001F8668 File Offset: 0x001F6868
		[DataMember]
		public string FirstName
		{
			get
			{
				return this.FirstNameField;
			}
			set
			{
				this.FirstNameField = value;
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x0600354C RID: 13644 RVA: 0x001F8671 File Offset: 0x001F6871
		// (set) Token: 0x0600354D RID: 13645 RVA: 0x001F8679 File Offset: 0x001F6879
		[DataMember]
		public string ImmutableId
		{
			get
			{
				return this.ImmutableIdField;
			}
			set
			{
				this.ImmutableIdField = value;
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x0600354E RID: 13646 RVA: 0x001F8682 File Offset: 0x001F6882
		// (set) Token: 0x0600354F RID: 13647 RVA: 0x001F868A File Offset: 0x001F688A
		[DataMember]
		public IndirectLicenseError[] IndirectLicenseErrors
		{
			get
			{
				return this.IndirectLicenseErrorsField;
			}
			set
			{
				this.IndirectLicenseErrorsField = value;
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06003550 RID: 13648 RVA: 0x001F8693 File Offset: 0x001F6893
		// (set) Token: 0x06003551 RID: 13649 RVA: 0x001F869B File Offset: 0x001F689B
		[DataMember]
		public bool? IsBlackberryUser
		{
			get
			{
				return this.IsBlackberryUserField;
			}
			set
			{
				this.IsBlackberryUserField = value;
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06003552 RID: 13650 RVA: 0x001F86A4 File Offset: 0x001F68A4
		// (set) Token: 0x06003553 RID: 13651 RVA: 0x001F86AC File Offset: 0x001F68AC
		[DataMember]
		public bool? IsLicensed
		{
			get
			{
				return this.IsLicensedField;
			}
			set
			{
				this.IsLicensedField = value;
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06003554 RID: 13652 RVA: 0x001F86B5 File Offset: 0x001F68B5
		// (set) Token: 0x06003555 RID: 13653 RVA: 0x001F86BD File Offset: 0x001F68BD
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

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06003556 RID: 13654 RVA: 0x001F86C6 File Offset: 0x001F68C6
		// (set) Token: 0x06003557 RID: 13655 RVA: 0x001F86CE File Offset: 0x001F68CE
		[DataMember]
		public string LastName
		{
			get
			{
				return this.LastNameField;
			}
			set
			{
				this.LastNameField = value;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06003558 RID: 13656 RVA: 0x001F86D7 File Offset: 0x001F68D7
		// (set) Token: 0x06003559 RID: 13657 RVA: 0x001F86DF File Offset: 0x001F68DF
		[DataMember]
		public DateTime? LastPasswordChangeTimestamp
		{
			get
			{
				return this.LastPasswordChangeTimestampField;
			}
			set
			{
				this.LastPasswordChangeTimestampField = value;
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x0600355A RID: 13658 RVA: 0x001F86E8 File Offset: 0x001F68E8
		// (set) Token: 0x0600355B RID: 13659 RVA: 0x001F86F0 File Offset: 0x001F68F0
		[DataMember]
		public bool? LicenseReconciliationNeeded
		{
			get
			{
				return this.LicenseReconciliationNeededField;
			}
			set
			{
				this.LicenseReconciliationNeededField = value;
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x0600355C RID: 13660 RVA: 0x001F86F9 File Offset: 0x001F68F9
		// (set) Token: 0x0600355D RID: 13661 RVA: 0x001F8701 File Offset: 0x001F6901
		[DataMember]
		public UserLicense[] Licenses
		{
			get
			{
				return this.LicensesField;
			}
			set
			{
				this.LicensesField = value;
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x0600355E RID: 13662 RVA: 0x001F870A File Offset: 0x001F690A
		// (set) Token: 0x0600355F RID: 13663 RVA: 0x001F8712 File Offset: 0x001F6912
		[DataMember]
		public string LiveId
		{
			get
			{
				return this.LiveIdField;
			}
			set
			{
				this.LiveIdField = value;
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06003560 RID: 13664 RVA: 0x001F871B File Offset: 0x001F691B
		// (set) Token: 0x06003561 RID: 13665 RVA: 0x001F8723 File Offset: 0x001F6923
		[DataMember]
		public long? MSExchRecipientTypeDetails
		{
			get
			{
				return this.MSExchRecipientTypeDetailsField;
			}
			set
			{
				this.MSExchRecipientTypeDetailsField = value;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06003562 RID: 13666 RVA: 0x001F872C File Offset: 0x001F692C
		// (set) Token: 0x06003563 RID: 13667 RVA: 0x001F8734 File Offset: 0x001F6934
		[DataMember]
		public string MobilePhone
		{
			get
			{
				return this.MobilePhoneField;
			}
			set
			{
				this.MobilePhoneField = value;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06003564 RID: 13668 RVA: 0x001F873D File Offset: 0x001F693D
		// (set) Token: 0x06003565 RID: 13669 RVA: 0x001F8745 File Offset: 0x001F6945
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

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06003566 RID: 13670 RVA: 0x001F874E File Offset: 0x001F694E
		// (set) Token: 0x06003567 RID: 13671 RVA: 0x001F8756 File Offset: 0x001F6956
		[DataMember]
		public string Office
		{
			get
			{
				return this.OfficeField;
			}
			set
			{
				this.OfficeField = value;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06003568 RID: 13672 RVA: 0x001F875F File Offset: 0x001F695F
		// (set) Token: 0x06003569 RID: 13673 RVA: 0x001F8767 File Offset: 0x001F6967
		[DataMember]
		public ProvisioningStatus OverallProvisioningStatus
		{
			get
			{
				return this.OverallProvisioningStatusField;
			}
			set
			{
				this.OverallProvisioningStatusField = value;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x0600356A RID: 13674 RVA: 0x001F8770 File Offset: 0x001F6970
		// (set) Token: 0x0600356B RID: 13675 RVA: 0x001F8778 File Offset: 0x001F6978
		[DataMember]
		public bool? PasswordNeverExpires
		{
			get
			{
				return this.PasswordNeverExpiresField;
			}
			set
			{
				this.PasswordNeverExpiresField = value;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x0600356C RID: 13676 RVA: 0x001F8781 File Offset: 0x001F6981
		// (set) Token: 0x0600356D RID: 13677 RVA: 0x001F8789 File Offset: 0x001F6989
		[DataMember]
		public bool? PasswordResetNotRequiredDuringActivate
		{
			get
			{
				return this.PasswordResetNotRequiredDuringActivateField;
			}
			set
			{
				this.PasswordResetNotRequiredDuringActivateField = value;
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x001F8792 File Offset: 0x001F6992
		// (set) Token: 0x0600356F RID: 13679 RVA: 0x001F879A File Offset: 0x001F699A
		[DataMember]
		public string PhoneNumber
		{
			get
			{
				return this.PhoneNumberField;
			}
			set
			{
				this.PhoneNumberField = value;
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x001F87A3 File Offset: 0x001F69A3
		// (set) Token: 0x06003571 RID: 13681 RVA: 0x001F87AB File Offset: 0x001F69AB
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

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06003572 RID: 13682 RVA: 0x001F87B4 File Offset: 0x001F69B4
		// (set) Token: 0x06003573 RID: 13683 RVA: 0x001F87BC File Offset: 0x001F69BC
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

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06003574 RID: 13684 RVA: 0x001F87C5 File Offset: 0x001F69C5
		// (set) Token: 0x06003575 RID: 13685 RVA: 0x001F87CD File Offset: 0x001F69CD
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

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06003576 RID: 13686 RVA: 0x001F87D6 File Offset: 0x001F69D6
		// (set) Token: 0x06003577 RID: 13687 RVA: 0x001F87DE File Offset: 0x001F69DE
		[DataMember]
		public string[] ProxyAddresses
		{
			get
			{
				return this.ProxyAddressesField;
			}
			set
			{
				this.ProxyAddressesField = value;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06003578 RID: 13688 RVA: 0x001F87E7 File Offset: 0x001F69E7
		// (set) Token: 0x06003579 RID: 13689 RVA: 0x001F87EF File Offset: 0x001F69EF
		[DataMember]
		public O365UserReleaseTrack? ReleaseTrack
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

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x0600357A RID: 13690 RVA: 0x001F87F8 File Offset: 0x001F69F8
		// (set) Token: 0x0600357B RID: 13691 RVA: 0x001F8800 File Offset: 0x001F6A00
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

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x0600357C RID: 13692 RVA: 0x001F8809 File Offset: 0x001F6A09
		// (set) Token: 0x0600357D RID: 13693 RVA: 0x001F8811 File Offset: 0x001F6A11
		[DataMember]
		public string SignInName
		{
			get
			{
				return this.SignInNameField;
			}
			set
			{
				this.SignInNameField = value;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x0600357E RID: 13694 RVA: 0x001F881A File Offset: 0x001F6A1A
		// (set) Token: 0x0600357F RID: 13695 RVA: 0x001F8822 File Offset: 0x001F6A22
		[DataMember]
		public DateTime? SoftDeletionTimestamp
		{
			get
			{
				return this.SoftDeletionTimestampField;
			}
			set
			{
				this.SoftDeletionTimestampField = value;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06003580 RID: 13696 RVA: 0x001F882B File Offset: 0x001F6A2B
		// (set) Token: 0x06003581 RID: 13697 RVA: 0x001F8833 File Offset: 0x001F6A33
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

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06003582 RID: 13698 RVA: 0x001F883C File Offset: 0x001F6A3C
		// (set) Token: 0x06003583 RID: 13699 RVA: 0x001F8844 File Offset: 0x001F6A44
		[DataMember]
		public string StreetAddress
		{
			get
			{
				return this.StreetAddressField;
			}
			set
			{
				this.StreetAddressField = value;
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06003584 RID: 13700 RVA: 0x001F884D File Offset: 0x001F6A4D
		// (set) Token: 0x06003585 RID: 13701 RVA: 0x001F8855 File Offset: 0x001F6A55
		[DataMember]
		public StrongAuthenticationMethod[] StrongAuthenticationMethods
		{
			get
			{
				return this.StrongAuthenticationMethodsField;
			}
			set
			{
				this.StrongAuthenticationMethodsField = value;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x001F885E File Offset: 0x001F6A5E
		// (set) Token: 0x06003587 RID: 13703 RVA: 0x001F8866 File Offset: 0x001F6A66
		[DataMember]
		public StrongAuthenticationPhoneAppDetail[] StrongAuthenticationPhoneAppDetails
		{
			get
			{
				return this.StrongAuthenticationPhoneAppDetailsField;
			}
			set
			{
				this.StrongAuthenticationPhoneAppDetailsField = value;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06003588 RID: 13704 RVA: 0x001F886F File Offset: 0x001F6A6F
		// (set) Token: 0x06003589 RID: 13705 RVA: 0x001F8877 File Offset: 0x001F6A77
		[DataMember]
		public long? StrongAuthenticationProofupTime
		{
			get
			{
				return this.StrongAuthenticationProofupTimeField;
			}
			set
			{
				this.StrongAuthenticationProofupTimeField = value;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x0600358A RID: 13706 RVA: 0x001F8880 File Offset: 0x001F6A80
		// (set) Token: 0x0600358B RID: 13707 RVA: 0x001F8888 File Offset: 0x001F6A88
		[DataMember]
		public StrongAuthenticationRequirement[] StrongAuthenticationRequirements
		{
			get
			{
				return this.StrongAuthenticationRequirementsField;
			}
			set
			{
				this.StrongAuthenticationRequirementsField = value;
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x0600358C RID: 13708 RVA: 0x001F8891 File Offset: 0x001F6A91
		// (set) Token: 0x0600358D RID: 13709 RVA: 0x001F8899 File Offset: 0x001F6A99
		[DataMember]
		public StrongAuthenticationUserDetails StrongAuthenticationUserDetails
		{
			get
			{
				return this.StrongAuthenticationUserDetailsField;
			}
			set
			{
				this.StrongAuthenticationUserDetailsField = value;
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x0600358E RID: 13710 RVA: 0x001F88A2 File Offset: 0x001F6AA2
		// (set) Token: 0x0600358F RID: 13711 RVA: 0x001F88AA File Offset: 0x001F6AAA
		[DataMember]
		public bool? StrongPasswordRequired
		{
			get
			{
				return this.StrongPasswordRequiredField;
			}
			set
			{
				this.StrongPasswordRequiredField = value;
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06003590 RID: 13712 RVA: 0x001F88B3 File Offset: 0x001F6AB3
		// (set) Token: 0x06003591 RID: 13713 RVA: 0x001F88BB File Offset: 0x001F6ABB
		[DataMember]
		public DateTime? StsRefreshTokensValidFrom
		{
			get
			{
				return this.StsRefreshTokensValidFromField;
			}
			set
			{
				this.StsRefreshTokensValidFromField = value;
			}
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06003592 RID: 13714 RVA: 0x001F88C4 File Offset: 0x001F6AC4
		// (set) Token: 0x06003593 RID: 13715 RVA: 0x001F88CC File Offset: 0x001F6ACC
		[DataMember]
		public string Title
		{
			get
			{
				return this.TitleField;
			}
			set
			{
				this.TitleField = value;
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06003594 RID: 13716 RVA: 0x001F88D5 File Offset: 0x001F6AD5
		// (set) Token: 0x06003595 RID: 13717 RVA: 0x001F88DD File Offset: 0x001F6ADD
		[DataMember]
		public string UsageLocation
		{
			get
			{
				return this.UsageLocationField;
			}
			set
			{
				this.UsageLocationField = value;
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06003596 RID: 13718 RVA: 0x001F88E6 File Offset: 0x001F6AE6
		// (set) Token: 0x06003597 RID: 13719 RVA: 0x001F88EE File Offset: 0x001F6AEE
		[DataMember]
		public string UserLandingPageIdentifierForO365Shell
		{
			get
			{
				return this.UserLandingPageIdentifierForO365ShellField;
			}
			set
			{
				this.UserLandingPageIdentifierForO365ShellField = value;
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06003598 RID: 13720 RVA: 0x001F88F7 File Offset: 0x001F6AF7
		// (set) Token: 0x06003599 RID: 13721 RVA: 0x001F88FF File Offset: 0x001F6AFF
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x0600359A RID: 13722 RVA: 0x001F8908 File Offset: 0x001F6B08
		// (set) Token: 0x0600359B RID: 13723 RVA: 0x001F8910 File Offset: 0x001F6B10
		[DataMember]
		public string UserThemeIdentifierForO365Shell
		{
			get
			{
				return this.UserThemeIdentifierForO365ShellField;
			}
			set
			{
				this.UserThemeIdentifierForO365ShellField = value;
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x0600359C RID: 13724 RVA: 0x001F8919 File Offset: 0x001F6B19
		// (set) Token: 0x0600359D RID: 13725 RVA: 0x001F8921 File Offset: 0x001F6B21
		[DataMember]
		public UserType? UserType
		{
			get
			{
				return this.UserTypeField;
			}
			set
			{
				this.UserTypeField = value;
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x0600359E RID: 13726 RVA: 0x001F892A File Offset: 0x001F6B2A
		// (set) Token: 0x0600359F RID: 13727 RVA: 0x001F8932 File Offset: 0x001F6B32
		[DataMember]
		public ValidationStatus? ValidationStatus
		{
			get
			{
				return this.ValidationStatusField;
			}
			set
			{
				this.ValidationStatusField = value;
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x060035A0 RID: 13728 RVA: 0x001F893B File Offset: 0x001F6B3B
		// (set) Token: 0x060035A1 RID: 13729 RVA: 0x001F8943 File Offset: 0x001F6B43
		[DataMember]
		public DateTime? WhenCreated
		{
			get
			{
				return this.WhenCreatedField;
			}
			set
			{
				this.WhenCreatedField = value;
			}
		}

		// Token: 0x04002499 RID: 9369
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400249A RID: 9370
		private string[] AlternateEmailAddressesField;

		// Token: 0x0400249B RID: 9371
		private string[] AlternateMobilePhonesField;

		// Token: 0x0400249C RID: 9372
		private AlternativeSecurityId[] AlternativeSecurityIdsField;

		// Token: 0x0400249D RID: 9373
		private bool? BlockCredentialField;

		// Token: 0x0400249E RID: 9374
		private string CityField;

		// Token: 0x0400249F RID: 9375
		private int? CloudExchangeRecipientDisplayTypeField;

		// Token: 0x040024A0 RID: 9376
		private string CountryField;

		// Token: 0x040024A1 RID: 9377
		private string DepartmentField;

		// Token: 0x040024A2 RID: 9378
		private DirSyncProvisioningError[] DirSyncProvisioningErrorsField;

		// Token: 0x040024A3 RID: 9379
		private string DisplayNameField;

		// Token: 0x040024A4 RID: 9380
		private ValidationError[] ErrorsField;

		// Token: 0x040024A5 RID: 9381
		private string FaxField;

		// Token: 0x040024A6 RID: 9382
		private string FirstNameField;

		// Token: 0x040024A7 RID: 9383
		private string ImmutableIdField;

		// Token: 0x040024A8 RID: 9384
		private IndirectLicenseError[] IndirectLicenseErrorsField;

		// Token: 0x040024A9 RID: 9385
		private bool? IsBlackberryUserField;

		// Token: 0x040024AA RID: 9386
		private bool? IsLicensedField;

		// Token: 0x040024AB RID: 9387
		private DateTime? LastDirSyncTimeField;

		// Token: 0x040024AC RID: 9388
		private string LastNameField;

		// Token: 0x040024AD RID: 9389
		private DateTime? LastPasswordChangeTimestampField;

		// Token: 0x040024AE RID: 9390
		private bool? LicenseReconciliationNeededField;

		// Token: 0x040024AF RID: 9391
		private UserLicense[] LicensesField;

		// Token: 0x040024B0 RID: 9392
		private string LiveIdField;

		// Token: 0x040024B1 RID: 9393
		private long? MSExchRecipientTypeDetailsField;

		// Token: 0x040024B2 RID: 9394
		private string MobilePhoneField;

		// Token: 0x040024B3 RID: 9395
		private Guid? ObjectIdField;

		// Token: 0x040024B4 RID: 9396
		private string OfficeField;

		// Token: 0x040024B5 RID: 9397
		private ProvisioningStatus OverallProvisioningStatusField;

		// Token: 0x040024B6 RID: 9398
		private bool? PasswordNeverExpiresField;

		// Token: 0x040024B7 RID: 9399
		private bool? PasswordResetNotRequiredDuringActivateField;

		// Token: 0x040024B8 RID: 9400
		private string PhoneNumberField;

		// Token: 0x040024B9 RID: 9401
		private XmlElement PortalSettingsField;

		// Token: 0x040024BA RID: 9402
		private string PostalCodeField;

		// Token: 0x040024BB RID: 9403
		private string PreferredLanguageField;

		// Token: 0x040024BC RID: 9404
		private string[] ProxyAddressesField;

		// Token: 0x040024BD RID: 9405
		private O365UserReleaseTrack? ReleaseTrackField;

		// Token: 0x040024BE RID: 9406
		private ServiceInformation[] ServiceInformationField;

		// Token: 0x040024BF RID: 9407
		private string SignInNameField;

		// Token: 0x040024C0 RID: 9408
		private DateTime? SoftDeletionTimestampField;

		// Token: 0x040024C1 RID: 9409
		private string StateField;

		// Token: 0x040024C2 RID: 9410
		private string StreetAddressField;

		// Token: 0x040024C3 RID: 9411
		private StrongAuthenticationMethod[] StrongAuthenticationMethodsField;

		// Token: 0x040024C4 RID: 9412
		private StrongAuthenticationPhoneAppDetail[] StrongAuthenticationPhoneAppDetailsField;

		// Token: 0x040024C5 RID: 9413
		private long? StrongAuthenticationProofupTimeField;

		// Token: 0x040024C6 RID: 9414
		private StrongAuthenticationRequirement[] StrongAuthenticationRequirementsField;

		// Token: 0x040024C7 RID: 9415
		private StrongAuthenticationUserDetails StrongAuthenticationUserDetailsField;

		// Token: 0x040024C8 RID: 9416
		private bool? StrongPasswordRequiredField;

		// Token: 0x040024C9 RID: 9417
		private DateTime? StsRefreshTokensValidFromField;

		// Token: 0x040024CA RID: 9418
		private string TitleField;

		// Token: 0x040024CB RID: 9419
		private string UsageLocationField;

		// Token: 0x040024CC RID: 9420
		private string UserLandingPageIdentifierForO365ShellField;

		// Token: 0x040024CD RID: 9421
		private string UserPrincipalNameField;

		// Token: 0x040024CE RID: 9422
		private string UserThemeIdentifierForO365ShellField;

		// Token: 0x040024CF RID: 9423
		private UserType? UserTypeField;

		// Token: 0x040024D0 RID: 9424
		private ValidationStatus? ValidationStatusField;

		// Token: 0x040024D1 RID: 9425
		private DateTime? WhenCreatedField;
	}
}

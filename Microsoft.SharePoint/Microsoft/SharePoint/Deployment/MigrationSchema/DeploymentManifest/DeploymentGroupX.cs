using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001959 RID: 6489
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeploymentGroupX
	{
		// Token: 0x170050A5 RID: 20645
		// (get) Token: 0x0601054A RID: 66890 RVA: 0x0065603C File Offset: 0x0065423C
		// (set) Token: 0x0601054B RID: 66891 RVA: 0x00656044 File Offset: 0x00654244
		[XmlAttribute]
		public SecurityModificationType Operation
		{
			get
			{
				return this.operationField;
			}
			set
			{
				this.operationField = value;
			}
		}

		// Token: 0x170050A6 RID: 20646
		// (get) Token: 0x0601054C RID: 66892 RVA: 0x0065604D File Offset: 0x0065424D
		// (set) Token: 0x0601054D RID: 66893 RVA: 0x00656055 File Offset: 0x00654255
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170050A7 RID: 20647
		// (get) Token: 0x0601054E RID: 66894 RVA: 0x0065605E File Offset: 0x0065425E
		// (set) Token: 0x0601054F RID: 66895 RVA: 0x00656066 File Offset: 0x00654266
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170050A8 RID: 20648
		// (get) Token: 0x06010550 RID: 66896 RVA: 0x0065606F File Offset: 0x0065426F
		// (set) Token: 0x06010551 RID: 66897 RVA: 0x00656077 File Offset: 0x00654277
		[XmlAttribute]
		public string OwnerLogin
		{
			get
			{
				return this.ownerLoginField;
			}
			set
			{
				this.ownerLoginField = value;
			}
		}

		// Token: 0x170050A9 RID: 20649
		// (get) Token: 0x06010552 RID: 66898 RVA: 0x00656080 File Offset: 0x00654280
		// (set) Token: 0x06010553 RID: 66899 RVA: 0x00656088 File Offset: 0x00654288
		[XmlAttribute]
		public bool OwnerIsUser
		{
			get
			{
				return this.ownerIsUserField;
			}
			set
			{
				this.ownerIsUserField = value;
			}
		}

		// Token: 0x170050AA RID: 20650
		// (get) Token: 0x06010554 RID: 66900 RVA: 0x00656091 File Offset: 0x00654291
		// (set) Token: 0x06010555 RID: 66901 RVA: 0x00656099 File Offset: 0x00654299
		[XmlIgnore]
		public bool OwnerIsUserSpecified
		{
			get
			{
				return this.ownerIsUserFieldSpecified;
			}
			set
			{
				this.ownerIsUserFieldSpecified = value;
			}
		}

		// Token: 0x170050AB RID: 20651
		// (get) Token: 0x06010556 RID: 66902 RVA: 0x006560A2 File Offset: 0x006542A2
		// (set) Token: 0x06010557 RID: 66903 RVA: 0x006560AA File Offset: 0x006542AA
		[XmlAttribute]
		public string Description
		{
			get
			{
				return this.descriptionField;
			}
			set
			{
				this.descriptionField = value;
			}
		}

		// Token: 0x170050AC RID: 20652
		// (get) Token: 0x06010558 RID: 66904 RVA: 0x006560B3 File Offset: 0x006542B3
		// (set) Token: 0x06010559 RID: 66905 RVA: 0x006560BB File Offset: 0x006542BB
		[XmlAttribute]
		public string UserId
		{
			get
			{
				return this.userIdField;
			}
			set
			{
				this.userIdField = value;
			}
		}

		// Token: 0x170050AD RID: 20653
		// (get) Token: 0x0601055A RID: 66906 RVA: 0x006560C4 File Offset: 0x006542C4
		// (set) Token: 0x0601055B RID: 66907 RVA: 0x006560CC File Offset: 0x006542CC
		[XmlAttribute]
		public string UserLogin
		{
			get
			{
				return this.userLoginField;
			}
			set
			{
				this.userLoginField = value;
			}
		}

		// Token: 0x170050AE RID: 20654
		// (get) Token: 0x0601055C RID: 66908 RVA: 0x006560D5 File Offset: 0x006542D5
		// (set) Token: 0x0601055D RID: 66909 RVA: 0x006560DD File Offset: 0x006542DD
		[XmlAttribute]
		public bool OnlyAllowMembersViewMembership
		{
			get
			{
				return this.onlyAllowMembersViewMembershipField;
			}
			set
			{
				this.onlyAllowMembersViewMembershipField = value;
			}
		}

		// Token: 0x170050AF RID: 20655
		// (get) Token: 0x0601055E RID: 66910 RVA: 0x006560E6 File Offset: 0x006542E6
		// (set) Token: 0x0601055F RID: 66911 RVA: 0x006560EE File Offset: 0x006542EE
		[XmlIgnore]
		public bool OnlyAllowMembersViewMembershipSpecified
		{
			get
			{
				return this.onlyAllowMembersViewMembershipFieldSpecified;
			}
			set
			{
				this.onlyAllowMembersViewMembershipFieldSpecified = value;
			}
		}

		// Token: 0x170050B0 RID: 20656
		// (get) Token: 0x06010560 RID: 66912 RVA: 0x006560F7 File Offset: 0x006542F7
		// (set) Token: 0x06010561 RID: 66913 RVA: 0x006560FF File Offset: 0x006542FF
		[XmlAttribute]
		public bool AllowMembersEditMembership
		{
			get
			{
				return this.allowMembersEditMembershipField;
			}
			set
			{
				this.allowMembersEditMembershipField = value;
			}
		}

		// Token: 0x170050B1 RID: 20657
		// (get) Token: 0x06010562 RID: 66914 RVA: 0x00656108 File Offset: 0x00654308
		// (set) Token: 0x06010563 RID: 66915 RVA: 0x00656110 File Offset: 0x00654310
		[XmlIgnore]
		public bool AllowMembersEditMembershipSpecified
		{
			get
			{
				return this.allowMembersEditMembershipFieldSpecified;
			}
			set
			{
				this.allowMembersEditMembershipFieldSpecified = value;
			}
		}

		// Token: 0x170050B2 RID: 20658
		// (get) Token: 0x06010564 RID: 66916 RVA: 0x00656119 File Offset: 0x00654319
		// (set) Token: 0x06010565 RID: 66917 RVA: 0x00656121 File Offset: 0x00654321
		[XmlAttribute]
		public bool AllowRequestToJoinLeave
		{
			get
			{
				return this.allowRequestToJoinLeaveField;
			}
			set
			{
				this.allowRequestToJoinLeaveField = value;
			}
		}

		// Token: 0x170050B3 RID: 20659
		// (get) Token: 0x06010566 RID: 66918 RVA: 0x0065612A File Offset: 0x0065432A
		// (set) Token: 0x06010567 RID: 66919 RVA: 0x00656132 File Offset: 0x00654332
		[XmlIgnore]
		public bool AllowRequestToJoinLeaveSpecified
		{
			get
			{
				return this.allowRequestToJoinLeaveFieldSpecified;
			}
			set
			{
				this.allowRequestToJoinLeaveFieldSpecified = value;
			}
		}

		// Token: 0x170050B4 RID: 20660
		// (get) Token: 0x06010568 RID: 66920 RVA: 0x0065613B File Offset: 0x0065433B
		// (set) Token: 0x06010569 RID: 66921 RVA: 0x00656143 File Offset: 0x00654343
		[XmlAttribute]
		public bool AutoAcceptRequestToJoinLeave
		{
			get
			{
				return this.autoAcceptRequestToJoinLeaveField;
			}
			set
			{
				this.autoAcceptRequestToJoinLeaveField = value;
			}
		}

		// Token: 0x170050B5 RID: 20661
		// (get) Token: 0x0601056A RID: 66922 RVA: 0x0065614C File Offset: 0x0065434C
		// (set) Token: 0x0601056B RID: 66923 RVA: 0x00656154 File Offset: 0x00654354
		[XmlIgnore]
		public bool AutoAcceptRequestToJoinLeaveSpecified
		{
			get
			{
				return this.autoAcceptRequestToJoinLeaveFieldSpecified;
			}
			set
			{
				this.autoAcceptRequestToJoinLeaveFieldSpecified = value;
			}
		}

		// Token: 0x170050B6 RID: 20662
		// (get) Token: 0x0601056C RID: 66924 RVA: 0x0065615D File Offset: 0x0065435D
		// (set) Token: 0x0601056D RID: 66925 RVA: 0x00656165 File Offset: 0x00654365
		[XmlAttribute]
		public string RequestToJoinLeaveEmailSetting
		{
			get
			{
				return this.requestToJoinLeaveEmailSettingField;
			}
			set
			{
				this.requestToJoinLeaveEmailSettingField = value;
			}
		}

		// Token: 0x0400A71B RID: 42779
		private SecurityModificationType operationField;

		// Token: 0x0400A71C RID: 42780
		private string idField;

		// Token: 0x0400A71D RID: 42781
		private string nameField;

		// Token: 0x0400A71E RID: 42782
		private string ownerLoginField;

		// Token: 0x0400A71F RID: 42783
		private bool ownerIsUserField;

		// Token: 0x0400A720 RID: 42784
		private bool ownerIsUserFieldSpecified;

		// Token: 0x0400A721 RID: 42785
		private string descriptionField;

		// Token: 0x0400A722 RID: 42786
		private string userIdField;

		// Token: 0x0400A723 RID: 42787
		private string userLoginField;

		// Token: 0x0400A724 RID: 42788
		private bool onlyAllowMembersViewMembershipField;

		// Token: 0x0400A725 RID: 42789
		private bool onlyAllowMembersViewMembershipFieldSpecified;

		// Token: 0x0400A726 RID: 42790
		private bool allowMembersEditMembershipField;

		// Token: 0x0400A727 RID: 42791
		private bool allowMembersEditMembershipFieldSpecified;

		// Token: 0x0400A728 RID: 42792
		private bool allowRequestToJoinLeaveField;

		// Token: 0x0400A729 RID: 42793
		private bool allowRequestToJoinLeaveFieldSpecified;

		// Token: 0x0400A72A RID: 42794
		private bool autoAcceptRequestToJoinLeaveField;

		// Token: 0x0400A72B RID: 42795
		private bool autoAcceptRequestToJoinLeaveFieldSpecified;

		// Token: 0x0400A72C RID: 42796
		private string requestToJoinLeaveEmailSettingField;
	}
}

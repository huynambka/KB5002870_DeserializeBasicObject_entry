using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentUserGroupMap
{
	// Token: 0x02001984 RID: 6532
	[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeploymentGroup
	{
		// Token: 0x17005215 RID: 21013
		// (get) Token: 0x06010846 RID: 67654 RVA: 0x0065798C File Offset: 0x00655B8C
		// (set) Token: 0x06010847 RID: 67655 RVA: 0x00657994 File Offset: 0x00655B94
		[XmlElement("Member")]
		public DeploymentGroupMember[] Member
		{
			get
			{
				return this.memberField;
			}
			set
			{
				this.memberField = value;
			}
		}

		// Token: 0x17005216 RID: 21014
		// (get) Token: 0x06010848 RID: 67656 RVA: 0x0065799D File Offset: 0x00655B9D
		// (set) Token: 0x06010849 RID: 67657 RVA: 0x006579A5 File Offset: 0x00655BA5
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

		// Token: 0x17005217 RID: 21015
		// (get) Token: 0x0601084A RID: 67658 RVA: 0x006579AE File Offset: 0x00655BAE
		// (set) Token: 0x0601084B RID: 67659 RVA: 0x006579B6 File Offset: 0x00655BB6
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

		// Token: 0x17005218 RID: 21016
		// (get) Token: 0x0601084C RID: 67660 RVA: 0x006579BF File Offset: 0x00655BBF
		// (set) Token: 0x0601084D RID: 67661 RVA: 0x006579C7 File Offset: 0x00655BC7
		[XmlAttribute]
		public string Owner
		{
			get
			{
				return this.ownerField;
			}
			set
			{
				this.ownerField = value;
			}
		}

		// Token: 0x17005219 RID: 21017
		// (get) Token: 0x0601084E RID: 67662 RVA: 0x006579D0 File Offset: 0x00655BD0
		// (set) Token: 0x0601084F RID: 67663 RVA: 0x006579D8 File Offset: 0x00655BD8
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

		// Token: 0x1700521A RID: 21018
		// (get) Token: 0x06010850 RID: 67664 RVA: 0x006579E1 File Offset: 0x00655BE1
		// (set) Token: 0x06010851 RID: 67665 RVA: 0x006579E9 File Offset: 0x00655BE9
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

		// Token: 0x1700521B RID: 21019
		// (get) Token: 0x06010852 RID: 67666 RVA: 0x006579F2 File Offset: 0x00655BF2
		// (set) Token: 0x06010853 RID: 67667 RVA: 0x006579FA File Offset: 0x00655BFA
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

		// Token: 0x1700521C RID: 21020
		// (get) Token: 0x06010854 RID: 67668 RVA: 0x00657A03 File Offset: 0x00655C03
		// (set) Token: 0x06010855 RID: 67669 RVA: 0x00657A0B File Offset: 0x00655C0B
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

		// Token: 0x1700521D RID: 21021
		// (get) Token: 0x06010856 RID: 67670 RVA: 0x00657A14 File Offset: 0x00655C14
		// (set) Token: 0x06010857 RID: 67671 RVA: 0x00657A1C File Offset: 0x00655C1C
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

		// Token: 0x1700521E RID: 21022
		// (get) Token: 0x06010858 RID: 67672 RVA: 0x00657A25 File Offset: 0x00655C25
		// (set) Token: 0x06010859 RID: 67673 RVA: 0x00657A2D File Offset: 0x00655C2D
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

		// Token: 0x1700521F RID: 21023
		// (get) Token: 0x0601085A RID: 67674 RVA: 0x00657A36 File Offset: 0x00655C36
		// (set) Token: 0x0601085B RID: 67675 RVA: 0x00657A3E File Offset: 0x00655C3E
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

		// Token: 0x17005220 RID: 21024
		// (get) Token: 0x0601085C RID: 67676 RVA: 0x00657A47 File Offset: 0x00655C47
		// (set) Token: 0x0601085D RID: 67677 RVA: 0x00657A4F File Offset: 0x00655C4F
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

		// Token: 0x17005221 RID: 21025
		// (get) Token: 0x0601085E RID: 67678 RVA: 0x00657A58 File Offset: 0x00655C58
		// (set) Token: 0x0601085F RID: 67679 RVA: 0x00657A60 File Offset: 0x00655C60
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

		// Token: 0x17005222 RID: 21026
		// (get) Token: 0x06010860 RID: 67680 RVA: 0x00657A69 File Offset: 0x00655C69
		// (set) Token: 0x06010861 RID: 67681 RVA: 0x00657A71 File Offset: 0x00655C71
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

		// Token: 0x17005223 RID: 21027
		// (get) Token: 0x06010862 RID: 67682 RVA: 0x00657A7A File Offset: 0x00655C7A
		// (set) Token: 0x06010863 RID: 67683 RVA: 0x00657A82 File Offset: 0x00655C82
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

		// Token: 0x0400A8E6 RID: 43238
		private DeploymentGroupMember[] memberField;

		// Token: 0x0400A8E7 RID: 43239
		private string idField;

		// Token: 0x0400A8E8 RID: 43240
		private string nameField;

		// Token: 0x0400A8E9 RID: 43241
		private string ownerField;

		// Token: 0x0400A8EA RID: 43242
		private bool ownerIsUserField;

		// Token: 0x0400A8EB RID: 43243
		private string descriptionField;

		// Token: 0x0400A8EC RID: 43244
		private bool onlyAllowMembersViewMembershipField;

		// Token: 0x0400A8ED RID: 43245
		private bool onlyAllowMembersViewMembershipFieldSpecified;

		// Token: 0x0400A8EE RID: 43246
		private bool allowMembersEditMembershipField;

		// Token: 0x0400A8EF RID: 43247
		private bool allowMembersEditMembershipFieldSpecified;

		// Token: 0x0400A8F0 RID: 43248
		private bool allowRequestToJoinLeaveField;

		// Token: 0x0400A8F1 RID: 43249
		private bool allowRequestToJoinLeaveFieldSpecified;

		// Token: 0x0400A8F2 RID: 43250
		private bool autoAcceptRequestToJoinLeaveField;

		// Token: 0x0400A8F3 RID: 43251
		private bool autoAcceptRequestToJoinLeaveFieldSpecified;

		// Token: 0x0400A8F4 RID: 43252
		private string requestToJoinLeaveEmailSettingField;
	}
}

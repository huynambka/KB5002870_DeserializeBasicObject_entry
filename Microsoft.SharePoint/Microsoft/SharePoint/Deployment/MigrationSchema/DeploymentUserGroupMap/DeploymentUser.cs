using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentUserGroupMap
{
	// Token: 0x02001982 RID: 6530
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-usergroupmap-schema")]
	[Serializable]
	public class DeploymentUser
	{
		// Token: 0x17005207 RID: 20999
		// (get) Token: 0x06010828 RID: 67624 RVA: 0x0065788E File Offset: 0x00655A8E
		// (set) Token: 0x06010829 RID: 67625 RVA: 0x00657896 File Offset: 0x00655A96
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

		// Token: 0x17005208 RID: 21000
		// (get) Token: 0x0601082A RID: 67626 RVA: 0x0065789F File Offset: 0x00655A9F
		// (set) Token: 0x0601082B RID: 67627 RVA: 0x006578A7 File Offset: 0x00655AA7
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

		// Token: 0x17005209 RID: 21001
		// (get) Token: 0x0601082C RID: 67628 RVA: 0x006578B0 File Offset: 0x00655AB0
		// (set) Token: 0x0601082D RID: 67629 RVA: 0x006578B8 File Offset: 0x00655AB8
		[XmlAttribute]
		public string Login
		{
			get
			{
				return this.loginField;
			}
			set
			{
				this.loginField = value;
			}
		}

		// Token: 0x1700520A RID: 21002
		// (get) Token: 0x0601082E RID: 67630 RVA: 0x006578C1 File Offset: 0x00655AC1
		// (set) Token: 0x0601082F RID: 67631 RVA: 0x006578C9 File Offset: 0x00655AC9
		[XmlAttribute]
		public string Email
		{
			get
			{
				return this.emailField;
			}
			set
			{
				this.emailField = value;
			}
		}

		// Token: 0x1700520B RID: 21003
		// (get) Token: 0x06010830 RID: 67632 RVA: 0x006578D2 File Offset: 0x00655AD2
		// (set) Token: 0x06010831 RID: 67633 RVA: 0x006578DA File Offset: 0x00655ADA
		[XmlAttribute]
		public bool IsDomainGroup
		{
			get
			{
				return this.isDomainGroupField;
			}
			set
			{
				this.isDomainGroupField = value;
			}
		}

		// Token: 0x1700520C RID: 21004
		// (get) Token: 0x06010832 RID: 67634 RVA: 0x006578E3 File Offset: 0x00655AE3
		// (set) Token: 0x06010833 RID: 67635 RVA: 0x006578EB File Offset: 0x00655AEB
		[XmlIgnore]
		public bool IsDomainGroupSpecified
		{
			get
			{
				return this.isDomainGroupFieldSpecified;
			}
			set
			{
				this.isDomainGroupFieldSpecified = value;
			}
		}

		// Token: 0x1700520D RID: 21005
		// (get) Token: 0x06010834 RID: 67636 RVA: 0x006578F4 File Offset: 0x00655AF4
		// (set) Token: 0x06010835 RID: 67637 RVA: 0x006578FC File Offset: 0x00655AFC
		[XmlAttribute]
		public bool IsSiteAdmin
		{
			get
			{
				return this.isSiteAdminField;
			}
			set
			{
				this.isSiteAdminField = value;
			}
		}

		// Token: 0x1700520E RID: 21006
		// (get) Token: 0x06010836 RID: 67638 RVA: 0x00657905 File Offset: 0x00655B05
		// (set) Token: 0x06010837 RID: 67639 RVA: 0x0065790D File Offset: 0x00655B0D
		[XmlIgnore]
		public bool IsSiteAdminSpecified
		{
			get
			{
				return this.isSiteAdminFieldSpecified;
			}
			set
			{
				this.isSiteAdminFieldSpecified = value;
			}
		}

		// Token: 0x1700520F RID: 21007
		// (get) Token: 0x06010838 RID: 67640 RVA: 0x00657916 File Offset: 0x00655B16
		// (set) Token: 0x06010839 RID: 67641 RVA: 0x0065791E File Offset: 0x00655B1E
		[XmlAttribute]
		public string SystemId
		{
			get
			{
				return this.systemIdField;
			}
			set
			{
				this.systemIdField = value;
			}
		}

		// Token: 0x17005210 RID: 21008
		// (get) Token: 0x0601083A RID: 67642 RVA: 0x00657927 File Offset: 0x00655B27
		// (set) Token: 0x0601083B RID: 67643 RVA: 0x0065792F File Offset: 0x00655B2F
		[XmlAttribute]
		public bool IsDeleted
		{
			get
			{
				return this.isDeletedField;
			}
			set
			{
				this.isDeletedField = value;
			}
		}

		// Token: 0x17005211 RID: 21009
		// (get) Token: 0x0601083C RID: 67644 RVA: 0x00657938 File Offset: 0x00655B38
		// (set) Token: 0x0601083D RID: 67645 RVA: 0x00657940 File Offset: 0x00655B40
		[XmlAttribute]
		public string MobilePhone
		{
			get
			{
				return this.mobilePhoneField;
			}
			set
			{
				this.mobilePhoneField = value;
			}
		}

		// Token: 0x17005212 RID: 21010
		// (get) Token: 0x0601083E RID: 67646 RVA: 0x00657949 File Offset: 0x00655B49
		// (set) Token: 0x0601083F RID: 67647 RVA: 0x00657951 File Offset: 0x00655B51
		[XmlAttribute]
		public int Flags
		{
			get
			{
				return this.flagsField;
			}
			set
			{
				this.flagsField = value;
			}
		}

		// Token: 0x17005213 RID: 21011
		// (get) Token: 0x06010840 RID: 67648 RVA: 0x0065795A File Offset: 0x00655B5A
		// (set) Token: 0x06010841 RID: 67649 RVA: 0x00657962 File Offset: 0x00655B62
		[XmlIgnore]
		public bool FlagsSpecified
		{
			get
			{
				return this.flagsFieldSpecified;
			}
			set
			{
				this.flagsFieldSpecified = value;
			}
		}

		// Token: 0x0400A8D8 RID: 43224
		private string idField;

		// Token: 0x0400A8D9 RID: 43225
		private string nameField;

		// Token: 0x0400A8DA RID: 43226
		private string loginField;

		// Token: 0x0400A8DB RID: 43227
		private string emailField;

		// Token: 0x0400A8DC RID: 43228
		private bool isDomainGroupField;

		// Token: 0x0400A8DD RID: 43229
		private bool isDomainGroupFieldSpecified;

		// Token: 0x0400A8DE RID: 43230
		private bool isSiteAdminField;

		// Token: 0x0400A8DF RID: 43231
		private bool isSiteAdminFieldSpecified;

		// Token: 0x0400A8E0 RID: 43232
		private string systemIdField;

		// Token: 0x0400A8E1 RID: 43233
		private bool isDeletedField;

		// Token: 0x0400A8E2 RID: 43234
		private string mobilePhoneField;

		// Token: 0x0400A8E3 RID: 43235
		private int flagsField;

		// Token: 0x0400A8E4 RID: 43236
		private bool flagsFieldSpecified;
	}
}

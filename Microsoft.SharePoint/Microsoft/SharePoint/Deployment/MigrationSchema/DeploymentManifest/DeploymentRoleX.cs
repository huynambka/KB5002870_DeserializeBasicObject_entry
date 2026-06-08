using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001958 RID: 6488
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[Serializable]
	public class DeploymentRoleX
	{
		// Token: 0x17005097 RID: 20631
		// (get) Token: 0x0601052D RID: 66861 RVA: 0x00655F46 File Offset: 0x00654146
		// (set) Token: 0x0601052E RID: 66862 RVA: 0x00655F4E File Offset: 0x0065414E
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

		// Token: 0x17005098 RID: 20632
		// (get) Token: 0x0601052F RID: 66863 RVA: 0x00655F57 File Offset: 0x00654157
		// (set) Token: 0x06010530 RID: 66864 RVA: 0x00655F5F File Offset: 0x0065415F
		[XmlAttribute]
		public string OperationCode
		{
			get
			{
				return this.operationCodeField;
			}
			set
			{
				this.operationCodeField = value;
			}
		}

		// Token: 0x17005099 RID: 20633
		// (get) Token: 0x06010531 RID: 66865 RVA: 0x00655F68 File Offset: 0x00654168
		// (set) Token: 0x06010532 RID: 66866 RVA: 0x00655F70 File Offset: 0x00654170
		[XmlAttribute]
		public string WebId
		{
			get
			{
				return this.webIdField;
			}
			set
			{
				this.webIdField = value;
			}
		}

		// Token: 0x1700509A RID: 20634
		// (get) Token: 0x06010533 RID: 66867 RVA: 0x00655F79 File Offset: 0x00654179
		// (set) Token: 0x06010534 RID: 66868 RVA: 0x00655F81 File Offset: 0x00654181
		[XmlAttribute]
		public string WebUrl
		{
			get
			{
				return this.webUrlField;
			}
			set
			{
				this.webUrlField = value;
			}
		}

		// Token: 0x1700509B RID: 20635
		// (get) Token: 0x06010535 RID: 66869 RVA: 0x00655F8A File Offset: 0x0065418A
		// (set) Token: 0x06010536 RID: 66870 RVA: 0x00655F92 File Offset: 0x00654192
		[XmlAttribute]
		public string RoleId
		{
			get
			{
				return this.roleIdField;
			}
			set
			{
				this.roleIdField = value;
			}
		}

		// Token: 0x1700509C RID: 20636
		// (get) Token: 0x06010537 RID: 66871 RVA: 0x00655F9B File Offset: 0x0065419B
		// (set) Token: 0x06010538 RID: 66872 RVA: 0x00655FA3 File Offset: 0x006541A3
		[XmlAttribute]
		public string Title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x1700509D RID: 20637
		// (get) Token: 0x06010539 RID: 66873 RVA: 0x00655FAC File Offset: 0x006541AC
		// (set) Token: 0x0601053A RID: 66874 RVA: 0x00655FB4 File Offset: 0x006541B4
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

		// Token: 0x1700509E RID: 20638
		// (get) Token: 0x0601053B RID: 66875 RVA: 0x00655FBD File Offset: 0x006541BD
		// (set) Token: 0x0601053C RID: 66876 RVA: 0x00655FC5 File Offset: 0x006541C5
		[XmlAttribute]
		public string PermMask
		{
			get
			{
				return this.permMaskField;
			}
			set
			{
				this.permMaskField = value;
			}
		}

		// Token: 0x1700509F RID: 20639
		// (get) Token: 0x0601053D RID: 66877 RVA: 0x00655FCE File Offset: 0x006541CE
		// (set) Token: 0x0601053E RID: 66878 RVA: 0x00655FD6 File Offset: 0x006541D6
		[XmlAttribute]
		public bool Hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x170050A0 RID: 20640
		// (get) Token: 0x0601053F RID: 66879 RVA: 0x00655FDF File Offset: 0x006541DF
		// (set) Token: 0x06010540 RID: 66880 RVA: 0x00655FE7 File Offset: 0x006541E7
		[XmlIgnore]
		public bool HiddenSpecified
		{
			get
			{
				return this.hiddenFieldSpecified;
			}
			set
			{
				this.hiddenFieldSpecified = value;
			}
		}

		// Token: 0x170050A1 RID: 20641
		// (get) Token: 0x06010541 RID: 66881 RVA: 0x00655FF0 File Offset: 0x006541F0
		// (set) Token: 0x06010542 RID: 66882 RVA: 0x00655FF8 File Offset: 0x006541F8
		[XmlAttribute]
		public string RoleOrder
		{
			get
			{
				return this.roleOrderField;
			}
			set
			{
				this.roleOrderField = value;
			}
		}

		// Token: 0x170050A2 RID: 20642
		// (get) Token: 0x06010543 RID: 66883 RVA: 0x00656001 File Offset: 0x00654201
		// (set) Token: 0x06010544 RID: 66884 RVA: 0x00656009 File Offset: 0x00654209
		[XmlAttribute]
		public string Type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170050A3 RID: 20643
		// (get) Token: 0x06010545 RID: 66885 RVA: 0x00656012 File Offset: 0x00654212
		// (set) Token: 0x06010546 RID: 66886 RVA: 0x0065601A File Offset: 0x0065421A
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

		// Token: 0x170050A4 RID: 20644
		// (get) Token: 0x06010547 RID: 66887 RVA: 0x00656023 File Offset: 0x00654223
		// (set) Token: 0x06010548 RID: 66888 RVA: 0x0065602B File Offset: 0x0065422B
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

		// Token: 0x0400A70D RID: 42765
		private SecurityModificationType operationField;

		// Token: 0x0400A70E RID: 42766
		private string operationCodeField;

		// Token: 0x0400A70F RID: 42767
		private string webIdField;

		// Token: 0x0400A710 RID: 42768
		private string webUrlField;

		// Token: 0x0400A711 RID: 42769
		private string roleIdField;

		// Token: 0x0400A712 RID: 42770
		private string titleField;

		// Token: 0x0400A713 RID: 42771
		private string descriptionField;

		// Token: 0x0400A714 RID: 42772
		private string permMaskField;

		// Token: 0x0400A715 RID: 42773
		private bool hiddenField;

		// Token: 0x0400A716 RID: 42774
		private bool hiddenFieldSpecified;

		// Token: 0x0400A717 RID: 42775
		private string roleOrderField;

		// Token: 0x0400A718 RID: 42776
		private string typeField;

		// Token: 0x0400A719 RID: 42777
		private string userIdField;

		// Token: 0x0400A71A RID: 42778
		private string userLoginField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001957 RID: 6487
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeploymentRole
	{
		// Token: 0x17005090 RID: 20624
		// (get) Token: 0x0601051E RID: 66846 RVA: 0x00655EC7 File Offset: 0x006540C7
		// (set) Token: 0x0601051F RID: 66847 RVA: 0x00655ECF File Offset: 0x006540CF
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

		// Token: 0x17005091 RID: 20625
		// (get) Token: 0x06010520 RID: 66848 RVA: 0x00655ED8 File Offset: 0x006540D8
		// (set) Token: 0x06010521 RID: 66849 RVA: 0x00655EE0 File Offset: 0x006540E0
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

		// Token: 0x17005092 RID: 20626
		// (get) Token: 0x06010522 RID: 66850 RVA: 0x00655EE9 File Offset: 0x006540E9
		// (set) Token: 0x06010523 RID: 66851 RVA: 0x00655EF1 File Offset: 0x006540F1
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

		// Token: 0x17005093 RID: 20627
		// (get) Token: 0x06010524 RID: 66852 RVA: 0x00655EFA File Offset: 0x006540FA
		// (set) Token: 0x06010525 RID: 66853 RVA: 0x00655F02 File Offset: 0x00654102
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

		// Token: 0x17005094 RID: 20628
		// (get) Token: 0x06010526 RID: 66854 RVA: 0x00655F0B File Offset: 0x0065410B
		// (set) Token: 0x06010527 RID: 66855 RVA: 0x00655F13 File Offset: 0x00654113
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

		// Token: 0x17005095 RID: 20629
		// (get) Token: 0x06010528 RID: 66856 RVA: 0x00655F1C File Offset: 0x0065411C
		// (set) Token: 0x06010529 RID: 66857 RVA: 0x00655F24 File Offset: 0x00654124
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

		// Token: 0x17005096 RID: 20630
		// (get) Token: 0x0601052A RID: 66858 RVA: 0x00655F2D File Offset: 0x0065412D
		// (set) Token: 0x0601052B RID: 66859 RVA: 0x00655F35 File Offset: 0x00654135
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

		// Token: 0x0400A706 RID: 42758
		private string roleIdField;

		// Token: 0x0400A707 RID: 42759
		private string titleField;

		// Token: 0x0400A708 RID: 42760
		private string descriptionField;

		// Token: 0x0400A709 RID: 42761
		private string permMaskField;

		// Token: 0x0400A70A RID: 42762
		private bool hiddenField;

		// Token: 0x0400A70B RID: 42763
		private string roleOrderField;

		// Token: 0x0400A70C RID: 42764
		private string typeField;
	}
}

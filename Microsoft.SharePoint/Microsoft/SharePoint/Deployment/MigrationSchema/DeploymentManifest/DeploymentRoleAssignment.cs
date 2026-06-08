using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001952 RID: 6482
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class DeploymentRoleAssignment
	{
		// Token: 0x17005078 RID: 20600
		// (get) Token: 0x060104EA RID: 66794 RVA: 0x00655D0F File Offset: 0x00653F0F
		// (set) Token: 0x060104EB RID: 66795 RVA: 0x00655D17 File Offset: 0x00653F17
		[XmlElement("Assignment")]
		public DeploymentAssignment[] Assignment
		{
			get
			{
				return this.assignmentField;
			}
			set
			{
				this.assignmentField = value;
			}
		}

		// Token: 0x17005079 RID: 20601
		// (get) Token: 0x060104EC RID: 66796 RVA: 0x00655D20 File Offset: 0x00653F20
		// (set) Token: 0x060104ED RID: 66797 RVA: 0x00655D28 File Offset: 0x00653F28
		[XmlAttribute]
		public string ScopeId
		{
			get
			{
				return this.scopeIdField;
			}
			set
			{
				this.scopeIdField = value;
			}
		}

		// Token: 0x1700507A RID: 20602
		// (get) Token: 0x060104EE RID: 66798 RVA: 0x00655D31 File Offset: 0x00653F31
		// (set) Token: 0x060104EF RID: 66799 RVA: 0x00655D39 File Offset: 0x00653F39
		[XmlAttribute]
		public string RoleDefWebId
		{
			get
			{
				return this.roleDefWebIdField;
			}
			set
			{
				this.roleDefWebIdField = value;
			}
		}

		// Token: 0x1700507B RID: 20603
		// (get) Token: 0x060104F0 RID: 66800 RVA: 0x00655D42 File Offset: 0x00653F42
		// (set) Token: 0x060104F1 RID: 66801 RVA: 0x00655D4A File Offset: 0x00653F4A
		[XmlAttribute]
		public string RoleDefWebUrl
		{
			get
			{
				return this.roleDefWebUrlField;
			}
			set
			{
				this.roleDefWebUrlField = value;
			}
		}

		// Token: 0x1700507C RID: 20604
		// (get) Token: 0x060104F2 RID: 66802 RVA: 0x00655D53 File Offset: 0x00653F53
		// (set) Token: 0x060104F3 RID: 66803 RVA: 0x00655D5B File Offset: 0x00653F5B
		[XmlAttribute]
		public string ObjectId
		{
			get
			{
				return this.objectIdField;
			}
			set
			{
				this.objectIdField = value;
			}
		}

		// Token: 0x1700507D RID: 20605
		// (get) Token: 0x060104F4 RID: 66804 RVA: 0x00655D64 File Offset: 0x00653F64
		// (set) Token: 0x060104F5 RID: 66805 RVA: 0x00655D6C File Offset: 0x00653F6C
		[XmlAttribute]
		public string ObjectType
		{
			get
			{
				return this.objectTypeField;
			}
			set
			{
				this.objectTypeField = value;
			}
		}

		// Token: 0x1700507E RID: 20606
		// (get) Token: 0x060104F6 RID: 66806 RVA: 0x00655D75 File Offset: 0x00653F75
		// (set) Token: 0x060104F7 RID: 66807 RVA: 0x00655D7D File Offset: 0x00653F7D
		[XmlAttribute]
		public string ObjectUrl
		{
			get
			{
				return this.objectUrlField;
			}
			set
			{
				this.objectUrlField = value;
			}
		}

		// Token: 0x1700507F RID: 20607
		// (get) Token: 0x060104F8 RID: 66808 RVA: 0x00655D86 File Offset: 0x00653F86
		// (set) Token: 0x060104F9 RID: 66809 RVA: 0x00655D8E File Offset: 0x00653F8E
		[XmlAttribute]
		public string AnonymousPermMask
		{
			get
			{
				return this.anonymousPermMaskField;
			}
			set
			{
				this.anonymousPermMaskField = value;
			}
		}

		// Token: 0x0400A6E1 RID: 42721
		private DeploymentAssignment[] assignmentField;

		// Token: 0x0400A6E2 RID: 42722
		private string scopeIdField;

		// Token: 0x0400A6E3 RID: 42723
		private string roleDefWebIdField;

		// Token: 0x0400A6E4 RID: 42724
		private string roleDefWebUrlField;

		// Token: 0x0400A6E5 RID: 42725
		private string objectIdField;

		// Token: 0x0400A6E6 RID: 42726
		private string objectTypeField;

		// Token: 0x0400A6E7 RID: 42727
		private string objectUrlField;

		// Token: 0x0400A6E8 RID: 42728
		private string anonymousPermMaskField;
	}
}

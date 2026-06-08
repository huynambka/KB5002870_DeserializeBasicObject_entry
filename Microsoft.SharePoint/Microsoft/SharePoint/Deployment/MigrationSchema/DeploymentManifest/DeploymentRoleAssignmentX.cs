using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001954 RID: 6484
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeploymentRoleAssignmentX
	{
		// Token: 0x17005082 RID: 20610
		// (get) Token: 0x06010500 RID: 66816 RVA: 0x00655DC9 File Offset: 0x00653FC9
		// (set) Token: 0x06010501 RID: 66817 RVA: 0x00655DD1 File Offset: 0x00653FD1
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

		// Token: 0x17005083 RID: 20611
		// (get) Token: 0x06010502 RID: 66818 RVA: 0x00655DDA File Offset: 0x00653FDA
		// (set) Token: 0x06010503 RID: 66819 RVA: 0x00655DE2 File Offset: 0x00653FE2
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

		// Token: 0x17005084 RID: 20612
		// (get) Token: 0x06010504 RID: 66820 RVA: 0x00655DEB File Offset: 0x00653FEB
		// (set) Token: 0x06010505 RID: 66821 RVA: 0x00655DF3 File Offset: 0x00653FF3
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

		// Token: 0x17005085 RID: 20613
		// (get) Token: 0x06010506 RID: 66822 RVA: 0x00655DFC File Offset: 0x00653FFC
		// (set) Token: 0x06010507 RID: 66823 RVA: 0x00655E04 File Offset: 0x00654004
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

		// Token: 0x17005086 RID: 20614
		// (get) Token: 0x06010508 RID: 66824 RVA: 0x00655E0D File Offset: 0x0065400D
		// (set) Token: 0x06010509 RID: 66825 RVA: 0x00655E15 File Offset: 0x00654015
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

		// Token: 0x17005087 RID: 20615
		// (get) Token: 0x0601050A RID: 66826 RVA: 0x00655E1E File Offset: 0x0065401E
		// (set) Token: 0x0601050B RID: 66827 RVA: 0x00655E26 File Offset: 0x00654026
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

		// Token: 0x17005088 RID: 20616
		// (get) Token: 0x0601050C RID: 66828 RVA: 0x00655E2F File Offset: 0x0065402F
		// (set) Token: 0x0601050D RID: 66829 RVA: 0x00655E37 File Offset: 0x00654037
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

		// Token: 0x17005089 RID: 20617
		// (get) Token: 0x0601050E RID: 66830 RVA: 0x00655E40 File Offset: 0x00654040
		// (set) Token: 0x0601050F RID: 66831 RVA: 0x00655E48 File Offset: 0x00654048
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

		// Token: 0x1700508A RID: 20618
		// (get) Token: 0x06010510 RID: 66832 RVA: 0x00655E51 File Offset: 0x00654051
		// (set) Token: 0x06010511 RID: 66833 RVA: 0x00655E59 File Offset: 0x00654059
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

		// Token: 0x1700508B RID: 20619
		// (get) Token: 0x06010512 RID: 66834 RVA: 0x00655E62 File Offset: 0x00654062
		// (set) Token: 0x06010513 RID: 66835 RVA: 0x00655E6A File Offset: 0x0065406A
		[XmlAttribute]
		public string RoleName
		{
			get
			{
				return this.roleNameField;
			}
			set
			{
				this.roleNameField = value;
			}
		}

		// Token: 0x1700508C RID: 20620
		// (get) Token: 0x06010514 RID: 66836 RVA: 0x00655E73 File Offset: 0x00654073
		// (set) Token: 0x06010515 RID: 66837 RVA: 0x00655E7B File Offset: 0x0065407B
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

		// Token: 0x1700508D RID: 20621
		// (get) Token: 0x06010516 RID: 66838 RVA: 0x00655E84 File Offset: 0x00654084
		// (set) Token: 0x06010517 RID: 66839 RVA: 0x00655E8C File Offset: 0x0065408C
		[XmlAttribute]
		public string GroupTitle
		{
			get
			{
				return this.groupTitleField;
			}
			set
			{
				this.groupTitleField = value;
			}
		}

		// Token: 0x1700508E RID: 20622
		// (get) Token: 0x06010518 RID: 66840 RVA: 0x00655E95 File Offset: 0x00654095
		// (set) Token: 0x06010519 RID: 66841 RVA: 0x00655E9D File Offset: 0x0065409D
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

		// Token: 0x0400A6EB RID: 42731
		private SecurityModificationType operationField;

		// Token: 0x0400A6EC RID: 42732
		private string operationCodeField;

		// Token: 0x0400A6ED RID: 42733
		private string scopeIdField;

		// Token: 0x0400A6EE RID: 42734
		private string roleDefWebIdField;

		// Token: 0x0400A6EF RID: 42735
		private string roleDefWebUrlField;

		// Token: 0x0400A6F0 RID: 42736
		private string objectIdField;

		// Token: 0x0400A6F1 RID: 42737
		private string objectTypeField;

		// Token: 0x0400A6F2 RID: 42738
		private string objectUrlField;

		// Token: 0x0400A6F3 RID: 42739
		private string anonymousPermMaskField;

		// Token: 0x0400A6F4 RID: 42740
		private string roleNameField;

		// Token: 0x0400A6F5 RID: 42741
		private string roleIdField;

		// Token: 0x0400A6F6 RID: 42742
		private string groupTitleField;

		// Token: 0x0400A6F7 RID: 42743
		private string userLoginField;
	}
}

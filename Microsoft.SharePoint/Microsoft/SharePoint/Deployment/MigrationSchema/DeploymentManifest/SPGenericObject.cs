using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001915 RID: 6421
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPGenericObject
	{
		// Token: 0x17004EA6 RID: 20134
		// (get) Token: 0x06010113 RID: 65811 RVA: 0x00653C48 File Offset: 0x00651E48
		// (set) Token: 0x06010114 RID: 65812 RVA: 0x00653C50 File Offset: 0x00651E50
		[XmlElement("ContentType", typeof(SPContentType))]
		[XmlElement("WebTemplate", typeof(SPWebTemplate))]
		[XmlElement("Module", typeof(SPModule))]
		[XmlElement("Alert", typeof(SPAlert))]
		[XmlElement("DocumentTemplate", typeof(SPDocTemplate))]
		[XmlElement("Feature", typeof(SPFeature))]
		[XmlElement("FieldTemplate", typeof(DeploymentFieldTemplate))]
		[XmlElement("File", typeof(SPFile))]
		[XmlElement("Folder", typeof(SPFolder))]
		[XmlElement("GroupX", typeof(DeploymentGroupX))]
		[XmlElement("List", typeof(SPList))]
		[XmlElement("ListItem", typeof(SPListItem))]
		[XmlElement("ListTemplate", typeof(SPListTemplate))]
		[XmlElement("DocumentLibrary", typeof(SPDocumentLibrary))]
		[XmlElement("PictureLibrary", typeof(SPPictureLibrary))]
		[XmlElement("RoleAssignmentX", typeof(DeploymentRoleAssignmentX))]
		[XmlElement("RoleAssignments", typeof(DeploymentRoleAssignments))]
		[XmlElement("RoleX", typeof(DeploymentRoleX))]
		[XmlElement("Roles", typeof(DeploymentRoles))]
		[XmlElement("SharedWithObject", typeof(DeploymentSharedWithObject))]
		[XmlElement("Site", typeof(SPSite))]
		[XmlElement("UserX", typeof(DeploymentUserX))]
		[XmlElement("Web", typeof(SPWeb))]
		[XmlElement("WebStructure", typeof(DeploymentWebStructure))]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x17004EA7 RID: 20135
		// (get) Token: 0x06010115 RID: 65813 RVA: 0x00653C59 File Offset: 0x00651E59
		// (set) Token: 0x06010116 RID: 65814 RVA: 0x00653C61 File Offset: 0x00651E61
		[XmlAttribute]
		public SPObjectType ObjectType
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

		// Token: 0x17004EA8 RID: 20136
		// (get) Token: 0x06010117 RID: 65815 RVA: 0x00653C6A File Offset: 0x00651E6A
		// (set) Token: 0x06010118 RID: 65816 RVA: 0x00653C72 File Offset: 0x00651E72
		[XmlIgnore]
		public bool ObjectTypeSpecified
		{
			get
			{
				return this.objectTypeFieldSpecified;
			}
			set
			{
				this.objectTypeFieldSpecified = value;
			}
		}

		// Token: 0x17004EA9 RID: 20137
		// (get) Token: 0x06010119 RID: 65817 RVA: 0x00653C7B File Offset: 0x00651E7B
		// (set) Token: 0x0601011A RID: 65818 RVA: 0x00653C83 File Offset: 0x00651E83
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

		// Token: 0x17004EAA RID: 20138
		// (get) Token: 0x0601011B RID: 65819 RVA: 0x00653C8C File Offset: 0x00651E8C
		// (set) Token: 0x0601011C RID: 65820 RVA: 0x00653C94 File Offset: 0x00651E94
		[XmlAttribute]
		public string ParentId
		{
			get
			{
				return this.parentIdField;
			}
			set
			{
				this.parentIdField = value;
			}
		}

		// Token: 0x17004EAB RID: 20139
		// (get) Token: 0x0601011D RID: 65821 RVA: 0x00653C9D File Offset: 0x00651E9D
		// (set) Token: 0x0601011E RID: 65822 RVA: 0x00653CA5 File Offset: 0x00651EA5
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

		// Token: 0x17004EAC RID: 20140
		// (get) Token: 0x0601011F RID: 65823 RVA: 0x00653CAE File Offset: 0x00651EAE
		// (set) Token: 0x06010120 RID: 65824 RVA: 0x00653CB6 File Offset: 0x00651EB6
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

		// Token: 0x17004EAD RID: 20141
		// (get) Token: 0x06010121 RID: 65825 RVA: 0x00653CBF File Offset: 0x00651EBF
		// (set) Token: 0x06010122 RID: 65826 RVA: 0x00653CC7 File Offset: 0x00651EC7
		[XmlIgnore]
		public bool IsDeletedSpecified
		{
			get
			{
				return this.isDeletedFieldSpecified;
			}
			set
			{
				this.isDeletedFieldSpecified = value;
			}
		}

		// Token: 0x17004EAE RID: 20142
		// (get) Token: 0x06010123 RID: 65827 RVA: 0x00653CD0 File Offset: 0x00651ED0
		// (set) Token: 0x06010124 RID: 65828 RVA: 0x00653CD8 File Offset: 0x00651ED8
		[XmlAttribute]
		public bool IsSiteRename
		{
			get
			{
				return this.isSiteRenameField;
			}
			set
			{
				this.isSiteRenameField = value;
			}
		}

		// Token: 0x17004EAF RID: 20143
		// (get) Token: 0x06010125 RID: 65829 RVA: 0x00653CE1 File Offset: 0x00651EE1
		// (set) Token: 0x06010126 RID: 65830 RVA: 0x00653CE9 File Offset: 0x00651EE9
		[XmlIgnore]
		public bool IsSiteRenameSpecified
		{
			get
			{
				return this.isSiteRenameFieldSpecified;
			}
			set
			{
				this.isSiteRenameFieldSpecified = value;
			}
		}

		// Token: 0x17004EB0 RID: 20144
		// (get) Token: 0x06010127 RID: 65831 RVA: 0x00653CF2 File Offset: 0x00651EF2
		// (set) Token: 0x06010128 RID: 65832 RVA: 0x00653CFA File Offset: 0x00651EFA
		[XmlAttribute]
		public string ParentWebId
		{
			get
			{
				return this.parentWebIdField;
			}
			set
			{
				this.parentWebIdField = value;
			}
		}

		// Token: 0x17004EB1 RID: 20145
		// (get) Token: 0x06010129 RID: 65833 RVA: 0x00653D03 File Offset: 0x00651F03
		// (set) Token: 0x0601012A RID: 65834 RVA: 0x00653D0B File Offset: 0x00651F0B
		[XmlAttribute]
		public string ParentWebUrl
		{
			get
			{
				return this.parentWebUrlField;
			}
			set
			{
				this.parentWebUrlField = value;
			}
		}

		// Token: 0x17004EB2 RID: 20146
		// (get) Token: 0x0601012B RID: 65835 RVA: 0x00653D14 File Offset: 0x00651F14
		// (set) Token: 0x0601012C RID: 65836 RVA: 0x00653D1C File Offset: 0x00651F1C
		[XmlAttribute]
		public string ContentTypeId
		{
			get
			{
				return this.contentTypeIdField;
			}
			set
			{
				this.contentTypeIdField = value;
			}
		}

		// Token: 0x17004EB3 RID: 20147
		// (get) Token: 0x0601012D RID: 65837 RVA: 0x00653D25 File Offset: 0x00651F25
		// (set) Token: 0x0601012E RID: 65838 RVA: 0x00653D2D File Offset: 0x00651F2D
		[XmlAttribute]
		public string Url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x0400A44B RID: 42059
		private object itemField;

		// Token: 0x0400A44C RID: 42060
		private SPObjectType objectTypeField;

		// Token: 0x0400A44D RID: 42061
		private bool objectTypeFieldSpecified;

		// Token: 0x0400A44E RID: 42062
		private string idField;

		// Token: 0x0400A44F RID: 42063
		private string parentIdField;

		// Token: 0x0400A450 RID: 42064
		private string nameField;

		// Token: 0x0400A451 RID: 42065
		private bool isDeletedField;

		// Token: 0x0400A452 RID: 42066
		private bool isDeletedFieldSpecified;

		// Token: 0x0400A453 RID: 42067
		private bool isSiteRenameField;

		// Token: 0x0400A454 RID: 42068
		private bool isSiteRenameFieldSpecified;

		// Token: 0x0400A455 RID: 42069
		private string parentWebIdField;

		// Token: 0x0400A456 RID: 42070
		private string parentWebUrlField;

		// Token: 0x0400A457 RID: 42071
		private string contentTypeIdField;

		// Token: 0x0400A458 RID: 42072
		private string urlField;
	}
}

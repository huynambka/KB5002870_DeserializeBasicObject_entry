using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200191A RID: 6426
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DeploymentSharedWithObject
	{
		// Token: 0x17004ED3 RID: 20179
		// (get) Token: 0x06010172 RID: 65906 RVA: 0x00653F6D File Offset: 0x0065216D
		// (set) Token: 0x06010173 RID: 65907 RVA: 0x00653F75 File Offset: 0x00652175
		[XmlArrayItem("SharedWith", IsNullable = false)]
		internal DeploymentSharedWithEvents SharedWithEvents
		{
			get
			{
				return this.sharedWithDataField;
			}
			set
			{
				this.sharedWithDataField = value;
			}
		}

		// Token: 0x17004ED4 RID: 20180
		// (get) Token: 0x06010174 RID: 65908 RVA: 0x00653F7E File Offset: 0x0065217E
		// (set) Token: 0x06010175 RID: 65909 RVA: 0x00653F86 File Offset: 0x00652186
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

		// Token: 0x17004ED5 RID: 20181
		// (get) Token: 0x06010176 RID: 65910 RVA: 0x00653F8F File Offset: 0x0065218F
		// (set) Token: 0x06010177 RID: 65911 RVA: 0x00653F97 File Offset: 0x00652197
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

		// Token: 0x17004ED6 RID: 20182
		// (get) Token: 0x06010178 RID: 65912 RVA: 0x00653FA0 File Offset: 0x006521A0
		// (set) Token: 0x06010179 RID: 65913 RVA: 0x00653FA8 File Offset: 0x006521A8
		[XmlAttribute]
		public string ListId
		{
			get
			{
				return this.listIdField;
			}
			set
			{
				this.listIdField = value;
			}
		}

		// Token: 0x17004ED7 RID: 20183
		// (get) Token: 0x0601017A RID: 65914 RVA: 0x00653FB1 File Offset: 0x006521B1
		// (set) Token: 0x0601017B RID: 65915 RVA: 0x00653FB9 File Offset: 0x006521B9
		[XmlAttribute]
		public string ParentFolderId
		{
			get
			{
				return this.parentFolderIdField;
			}
			set
			{
				this.parentFolderIdField = value;
			}
		}

		// Token: 0x17004ED8 RID: 20184
		// (get) Token: 0x0601017C RID: 65916 RVA: 0x00653FC2 File Offset: 0x006521C2
		// (set) Token: 0x0601017D RID: 65917 RVA: 0x00653FCA File Offset: 0x006521CA
		[XmlAttribute]
		public int ListItemIntId
		{
			get
			{
				return this.listItemIntIdField;
			}
			set
			{
				this.listItemIntIdField = value;
			}
		}

		// Token: 0x17004ED9 RID: 20185
		// (get) Token: 0x0601017E RID: 65918 RVA: 0x00653FD3 File Offset: 0x006521D3
		// (set) Token: 0x0601017F RID: 65919 RVA: 0x00653FDB File Offset: 0x006521DB
		[XmlAttribute]
		public string DocId
		{
			get
			{
				return this.docIdField;
			}
			set
			{
				this.docIdField = value;
			}
		}

		// Token: 0x17004EDA RID: 20186
		// (get) Token: 0x06010180 RID: 65920 RVA: 0x00653FE4 File Offset: 0x006521E4
		// (set) Token: 0x06010181 RID: 65921 RVA: 0x00653FEC File Offset: 0x006521EC
		[XmlAttribute]
		public string ListUrl
		{
			get
			{
				return this.listUrlField;
			}
			set
			{
				this.listUrlField = value;
			}
		}

		// Token: 0x17004EDB RID: 20187
		// (get) Token: 0x06010182 RID: 65922 RVA: 0x00653FF5 File Offset: 0x006521F5
		// (set) Token: 0x06010183 RID: 65923 RVA: 0x00653FFD File Offset: 0x006521FD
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

		// Token: 0x0400A478 RID: 42104
		private DeploymentSharedWithEvents sharedWithDataField;

		// Token: 0x0400A479 RID: 42105
		private string idField;

		// Token: 0x0400A47A RID: 42106
		private string webIdField;

		// Token: 0x0400A47B RID: 42107
		private string listIdField;

		// Token: 0x0400A47C RID: 42108
		private string parentFolderIdField;

		// Token: 0x0400A47D RID: 42109
		private int listItemIntIdField;

		// Token: 0x0400A47E RID: 42110
		private string docIdField;

		// Token: 0x0400A47F RID: 42111
		private string listUrlField;

		// Token: 0x0400A480 RID: 42112
		private string objectUrlField;
	}
}

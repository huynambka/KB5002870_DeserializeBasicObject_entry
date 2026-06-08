using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap
{
	// Token: 0x02001979 RID: 6521
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-rootobjectmap-schema")]
	[Serializable]
	public class SPRootObject
	{
		// Token: 0x170051ED RID: 20973
		// (get) Token: 0x060107ED RID: 67565 RVA: 0x0065769C File Offset: 0x0065589C
		// (set) Token: 0x060107EE RID: 67566 RVA: 0x006576A4 File Offset: 0x006558A4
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

		// Token: 0x170051EE RID: 20974
		// (get) Token: 0x060107EF RID: 67567 RVA: 0x006576AD File Offset: 0x006558AD
		// (set) Token: 0x060107F0 RID: 67568 RVA: 0x006576B5 File Offset: 0x006558B5
		[XmlAttribute]
		public SPDeploymentObjectType Type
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

		// Token: 0x170051EF RID: 20975
		// (get) Token: 0x060107F1 RID: 67569 RVA: 0x006576BE File Offset: 0x006558BE
		// (set) Token: 0x060107F2 RID: 67570 RVA: 0x006576C6 File Offset: 0x006558C6
		[XmlIgnore]
		public bool TypeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x170051F0 RID: 20976
		// (get) Token: 0x060107F3 RID: 67571 RVA: 0x006576CF File Offset: 0x006558CF
		// (set) Token: 0x060107F4 RID: 67572 RVA: 0x006576D7 File Offset: 0x006558D7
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

		// Token: 0x170051F1 RID: 20977
		// (get) Token: 0x060107F5 RID: 67573 RVA: 0x006576E0 File Offset: 0x006558E0
		// (set) Token: 0x060107F6 RID: 67574 RVA: 0x006576E8 File Offset: 0x006558E8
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

		// Token: 0x170051F2 RID: 20978
		// (get) Token: 0x060107F7 RID: 67575 RVA: 0x006576F1 File Offset: 0x006558F1
		// (set) Token: 0x060107F8 RID: 67576 RVA: 0x006576F9 File Offset: 0x006558F9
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

		// Token: 0x170051F3 RID: 20979
		// (get) Token: 0x060107F9 RID: 67577 RVA: 0x00657702 File Offset: 0x00655902
		// (set) Token: 0x060107FA RID: 67578 RVA: 0x0065770A File Offset: 0x0065590A
		[XmlAttribute]
		public bool IsDependency
		{
			get
			{
				return this.isDependencyField;
			}
			set
			{
				this.isDependencyField = value;
			}
		}

		// Token: 0x170051F4 RID: 20980
		// (get) Token: 0x060107FB RID: 67579 RVA: 0x00657713 File Offset: 0x00655913
		// (set) Token: 0x060107FC RID: 67580 RVA: 0x0065771B File Offset: 0x0065591B
		[XmlIgnore]
		public bool IsDependencySpecified
		{
			get
			{
				return this.isDependencyFieldSpecified;
			}
			set
			{
				this.isDependencyFieldSpecified = value;
			}
		}

		// Token: 0x0400A8B0 RID: 43184
		private string idField;

		// Token: 0x0400A8B1 RID: 43185
		private SPDeploymentObjectType typeField;

		// Token: 0x0400A8B2 RID: 43186
		private bool typeFieldSpecified;

		// Token: 0x0400A8B3 RID: 43187
		private string parentIdField;

		// Token: 0x0400A8B4 RID: 43188
		private string webUrlField;

		// Token: 0x0400A8B5 RID: 43189
		private string urlField;

		// Token: 0x0400A8B6 RID: 43190
		private bool isDependencyField;

		// Token: 0x0400A8B7 RID: 43191
		private bool isDependencyFieldSpecified;
	}
}

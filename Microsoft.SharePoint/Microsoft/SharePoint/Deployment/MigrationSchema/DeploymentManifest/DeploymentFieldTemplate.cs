using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001923 RID: 6435
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeploymentFieldTemplate
	{
		// Token: 0x17004F15 RID: 20245
		// (get) Token: 0x060101FC RID: 66044 RVA: 0x006543FF File Offset: 0x006525FF
		// (set) Token: 0x060101FD RID: 66045 RVA: 0x00654407 File Offset: 0x00652607
		public SPField Field
		{
			get
			{
				return this.fieldField;
			}
			set
			{
				this.fieldField = value;
			}
		}

		// Token: 0x17004F16 RID: 20246
		// (get) Token: 0x060101FE RID: 66046 RVA: 0x00654410 File Offset: 0x00652610
		// (set) Token: 0x060101FF RID: 66047 RVA: 0x00654418 File Offset: 0x00652618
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

		// Token: 0x17004F17 RID: 20247
		// (get) Token: 0x06010200 RID: 66048 RVA: 0x00654421 File Offset: 0x00652621
		// (set) Token: 0x06010201 RID: 66049 RVA: 0x00654429 File Offset: 0x00652629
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

		// Token: 0x17004F18 RID: 20248
		// (get) Token: 0x06010202 RID: 66050 RVA: 0x00654432 File Offset: 0x00652632
		// (set) Token: 0x06010203 RID: 66051 RVA: 0x0065443A File Offset: 0x0065263A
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

		// Token: 0x17004F19 RID: 20249
		// (get) Token: 0x06010204 RID: 66052 RVA: 0x00654443 File Offset: 0x00652643
		// (set) Token: 0x06010205 RID: 66053 RVA: 0x0065444B File Offset: 0x0065264B
		[XmlAttribute]
		public string Scope
		{
			get
			{
				return this.scopeField;
			}
			set
			{
				this.scopeField = value;
			}
		}

		// Token: 0x17004F1A RID: 20250
		// (get) Token: 0x06010206 RID: 66054 RVA: 0x00654454 File Offset: 0x00652654
		// (set) Token: 0x06010207 RID: 66055 RVA: 0x0065445C File Offset: 0x0065265C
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

		// Token: 0x17004F1B RID: 20251
		// (get) Token: 0x06010208 RID: 66056 RVA: 0x00654465 File Offset: 0x00652665
		// (set) Token: 0x06010209 RID: 66057 RVA: 0x0065446D File Offset: 0x0065266D
		[XmlAttribute]
		public string Group
		{
			get
			{
				return this.groupField;
			}
			set
			{
				this.groupField = value;
			}
		}

		// Token: 0x17004F1C RID: 20252
		// (get) Token: 0x0601020A RID: 66058 RVA: 0x00654476 File Offset: 0x00652676
		// (set) Token: 0x0601020B RID: 66059 RVA: 0x0065447E File Offset: 0x0065267E
		[XmlAttribute]
		public bool PushChangesToList
		{
			get
			{
				return this.pushChangesToListField;
			}
			set
			{
				this.pushChangesToListField = value;
			}
		}

		// Token: 0x17004F1D RID: 20253
		// (get) Token: 0x0601020C RID: 66060 RVA: 0x00654487 File Offset: 0x00652687
		// (set) Token: 0x0601020D RID: 66061 RVA: 0x0065448F File Offset: 0x0065268F
		[XmlIgnore]
		public bool PushChangesToListSpecified
		{
			get
			{
				return this.pushChangesToListFieldSpecified;
			}
			set
			{
				this.pushChangesToListFieldSpecified = value;
			}
		}

		// Token: 0x0400A4EC RID: 42220
		private SPField fieldField;

		// Token: 0x0400A4ED RID: 42221
		private string idField;

		// Token: 0x0400A4EE RID: 42222
		private string nameField;

		// Token: 0x0400A4EF RID: 42223
		private string parentWebIdField;

		// Token: 0x0400A4F0 RID: 42224
		private string scopeField;

		// Token: 0x0400A4F1 RID: 42225
		private string descriptionField;

		// Token: 0x0400A4F2 RID: 42226
		private string groupField;

		// Token: 0x0400A4F3 RID: 42227
		private bool pushChangesToListField;

		// Token: 0x0400A4F4 RID: 42228
		private bool pushChangesToListFieldSpecified;
	}
}

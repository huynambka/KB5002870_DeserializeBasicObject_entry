using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200192A RID: 6442
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPDocTemplate
	{
		// Token: 0x17004F6A RID: 20330
		// (get) Token: 0x060102AD RID: 66221 RVA: 0x006549DC File Offset: 0x00652BDC
		// (set) Token: 0x060102AE RID: 66222 RVA: 0x006549E4 File Offset: 0x00652BE4
		[XmlAttribute]
		public string DefaultTemplate
		{
			get
			{
				return this.defaultTemplateField;
			}
			set
			{
				this.defaultTemplateField = value;
			}
		}

		// Token: 0x17004F6B RID: 20331
		// (get) Token: 0x060102AF RID: 66223 RVA: 0x006549ED File Offset: 0x00652BED
		// (set) Token: 0x060102B0 RID: 66224 RVA: 0x006549F5 File Offset: 0x00652BF5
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

		// Token: 0x17004F6C RID: 20332
		// (get) Token: 0x060102B1 RID: 66225 RVA: 0x006549FE File Offset: 0x00652BFE
		// (set) Token: 0x060102B2 RID: 66226 RVA: 0x00654A06 File Offset: 0x00652C06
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

		// Token: 0x17004F6D RID: 20333
		// (get) Token: 0x060102B3 RID: 66227 RVA: 0x00654A0F File Offset: 0x00652C0F
		// (set) Token: 0x060102B4 RID: 66228 RVA: 0x00654A17 File Offset: 0x00652C17
		[XmlAttribute]
		public string SchemaXml
		{
			get
			{
				return this.schemaXmlField;
			}
			set
			{
				this.schemaXmlField = value;
			}
		}

		// Token: 0x17004F6E RID: 20334
		// (get) Token: 0x060102B5 RID: 66229 RVA: 0x00654A20 File Offset: 0x00652C20
		// (set) Token: 0x060102B6 RID: 66230 RVA: 0x00654A28 File Offset: 0x00652C28
		[XmlAttribute]
		public int Type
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

		// Token: 0x17004F6F RID: 20335
		// (get) Token: 0x060102B7 RID: 66231 RVA: 0x00654A31 File Offset: 0x00652C31
		// (set) Token: 0x060102B8 RID: 66232 RVA: 0x00654A39 File Offset: 0x00652C39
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

		// Token: 0x0400A541 RID: 42305
		private string defaultTemplateField;

		// Token: 0x0400A542 RID: 42306
		private string descriptionField;

		// Token: 0x0400A543 RID: 42307
		private string nameField;

		// Token: 0x0400A544 RID: 42308
		private string schemaXmlField;

		// Token: 0x0400A545 RID: 42309
		private int typeField;

		// Token: 0x0400A546 RID: 42310
		private bool typeFieldSpecified;
	}
}

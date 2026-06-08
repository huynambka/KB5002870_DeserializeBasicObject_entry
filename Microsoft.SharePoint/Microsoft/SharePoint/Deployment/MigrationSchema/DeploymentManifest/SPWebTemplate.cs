using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001968 RID: 6504
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPWebTemplate
	{
		// Token: 0x17005153 RID: 20819
		// (get) Token: 0x060106B1 RID: 67249 RVA: 0x00656C22 File Offset: 0x00654E22
		// (set) Token: 0x060106B2 RID: 67250 RVA: 0x00656C2A File Offset: 0x00654E2A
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

		// Token: 0x17005154 RID: 20820
		// (get) Token: 0x060106B3 RID: 67251 RVA: 0x00656C33 File Offset: 0x00654E33
		// (set) Token: 0x060106B4 RID: 67252 RVA: 0x00656C3B File Offset: 0x00654E3B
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

		// Token: 0x17005155 RID: 20821
		// (get) Token: 0x060106B5 RID: 67253 RVA: 0x00656C44 File Offset: 0x00654E44
		// (set) Token: 0x060106B6 RID: 67254 RVA: 0x00656C4C File Offset: 0x00654E4C
		[XmlAttribute]
		public string ImageUrl
		{
			get
			{
				return this.imageUrlField;
			}
			set
			{
				this.imageUrlField = value;
			}
		}

		// Token: 0x17005156 RID: 20822
		// (get) Token: 0x060106B7 RID: 67255 RVA: 0x00656C55 File Offset: 0x00654E55
		// (set) Token: 0x060106B8 RID: 67256 RVA: 0x00656C5D File Offset: 0x00654E5D
		[XmlAttribute]
		public bool IsCustomTemplate
		{
			get
			{
				return this.isCustomTemplateField;
			}
			set
			{
				this.isCustomTemplateField = value;
			}
		}

		// Token: 0x17005157 RID: 20823
		// (get) Token: 0x060106B9 RID: 67257 RVA: 0x00656C66 File Offset: 0x00654E66
		// (set) Token: 0x060106BA RID: 67258 RVA: 0x00656C6E File Offset: 0x00654E6E
		[XmlIgnore]
		public bool IsCustomTemplateSpecified
		{
			get
			{
				return this.isCustomTemplateFieldSpecified;
			}
			set
			{
				this.isCustomTemplateFieldSpecified = value;
			}
		}

		// Token: 0x17005158 RID: 20824
		// (get) Token: 0x060106BB RID: 67259 RVA: 0x00656C77 File Offset: 0x00654E77
		// (set) Token: 0x060106BC RID: 67260 RVA: 0x00656C7F File Offset: 0x00654E7F
		[XmlAttribute]
		public bool IsHidden
		{
			get
			{
				return this.isHiddenField;
			}
			set
			{
				this.isHiddenField = value;
			}
		}

		// Token: 0x17005159 RID: 20825
		// (get) Token: 0x060106BD RID: 67261 RVA: 0x00656C88 File Offset: 0x00654E88
		// (set) Token: 0x060106BE RID: 67262 RVA: 0x00656C90 File Offset: 0x00654E90
		[XmlIgnore]
		public bool IsHiddenSpecified
		{
			get
			{
				return this.isHiddenFieldSpecified;
			}
			set
			{
				this.isHiddenFieldSpecified = value;
			}
		}

		// Token: 0x1700515A RID: 20826
		// (get) Token: 0x060106BF RID: 67263 RVA: 0x00656C99 File Offset: 0x00654E99
		// (set) Token: 0x060106C0 RID: 67264 RVA: 0x00656CA1 File Offset: 0x00654EA1
		[XmlAttribute]
		public bool IsUnique
		{
			get
			{
				return this.isUniqueField;
			}
			set
			{
				this.isUniqueField = value;
			}
		}

		// Token: 0x1700515B RID: 20827
		// (get) Token: 0x060106C1 RID: 67265 RVA: 0x00656CAA File Offset: 0x00654EAA
		// (set) Token: 0x060106C2 RID: 67266 RVA: 0x00656CB2 File Offset: 0x00654EB2
		[XmlIgnore]
		public bool IsUniqueSpecified
		{
			get
			{
				return this.isUniqueFieldSpecified;
			}
			set
			{
				this.isUniqueFieldSpecified = value;
			}
		}

		// Token: 0x1700515C RID: 20828
		// (get) Token: 0x060106C3 RID: 67267 RVA: 0x00656CBB File Offset: 0x00654EBB
		// (set) Token: 0x060106C4 RID: 67268 RVA: 0x00656CC3 File Offset: 0x00654EC3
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

		// Token: 0x1700515D RID: 20829
		// (get) Token: 0x060106C5 RID: 67269 RVA: 0x00656CCC File Offset: 0x00654ECC
		// (set) Token: 0x060106C6 RID: 67270 RVA: 0x00656CD4 File Offset: 0x00654ED4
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

		// Token: 0x0400A7DB RID: 42971
		private string descriptionField;

		// Token: 0x0400A7DC RID: 42972
		private string idField;

		// Token: 0x0400A7DD RID: 42973
		private string imageUrlField;

		// Token: 0x0400A7DE RID: 42974
		private bool isCustomTemplateField;

		// Token: 0x0400A7DF RID: 42975
		private bool isCustomTemplateFieldSpecified;

		// Token: 0x0400A7E0 RID: 42976
		private bool isHiddenField;

		// Token: 0x0400A7E1 RID: 42977
		private bool isHiddenFieldSpecified;

		// Token: 0x0400A7E2 RID: 42978
		private bool isUniqueField;

		// Token: 0x0400A7E3 RID: 42979
		private bool isUniqueFieldSpecified;

		// Token: 0x0400A7E4 RID: 42980
		private string nameField;

		// Token: 0x0400A7E5 RID: 42981
		private string titleField;
	}
}

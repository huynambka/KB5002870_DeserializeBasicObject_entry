using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200194F RID: 6479
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPListTemplate
	{
		// Token: 0x17005067 RID: 20583
		// (get) Token: 0x060104C5 RID: 66757 RVA: 0x00655BD6 File Offset: 0x00653DD6
		// (set) Token: 0x060104C6 RID: 66758 RVA: 0x00655BDE File Offset: 0x00653DDE
		[XmlAttribute]
		public string BaseType
		{
			get
			{
				return this.baseTypeField;
			}
			set
			{
				this.baseTypeField = value;
			}
		}

		// Token: 0x17005068 RID: 20584
		// (get) Token: 0x060104C7 RID: 66759 RVA: 0x00655BE7 File Offset: 0x00653DE7
		// (set) Token: 0x060104C8 RID: 66760 RVA: 0x00655BEF File Offset: 0x00653DEF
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

		// Token: 0x17005069 RID: 20585
		// (get) Token: 0x060104C9 RID: 66761 RVA: 0x00655BF8 File Offset: 0x00653DF8
		// (set) Token: 0x060104CA RID: 66762 RVA: 0x00655C00 File Offset: 0x00653E00
		[XmlAttribute]
		public string Hidden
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

		// Token: 0x1700506A RID: 20586
		// (get) Token: 0x060104CB RID: 66763 RVA: 0x00655C09 File Offset: 0x00653E09
		// (set) Token: 0x060104CC RID: 66764 RVA: 0x00655C11 File Offset: 0x00653E11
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

		// Token: 0x1700506B RID: 20587
		// (get) Token: 0x060104CD RID: 66765 RVA: 0x00655C1A File Offset: 0x00653E1A
		// (set) Token: 0x060104CE RID: 66766 RVA: 0x00655C22 File Offset: 0x00653E22
		[XmlAttribute]
		public string InternalName
		{
			get
			{
				return this.internalNameField;
			}
			set
			{
				this.internalNameField = value;
			}
		}

		// Token: 0x1700506C RID: 20588
		// (get) Token: 0x060104CF RID: 66767 RVA: 0x00655C2B File Offset: 0x00653E2B
		// (set) Token: 0x060104D0 RID: 66768 RVA: 0x00655C33 File Offset: 0x00653E33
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

		// Token: 0x1700506D RID: 20589
		// (get) Token: 0x060104D1 RID: 66769 RVA: 0x00655C3C File Offset: 0x00653E3C
		// (set) Token: 0x060104D2 RID: 66770 RVA: 0x00655C44 File Offset: 0x00653E44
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

		// Token: 0x1700506E RID: 20590
		// (get) Token: 0x060104D3 RID: 66771 RVA: 0x00655C4D File Offset: 0x00653E4D
		// (set) Token: 0x060104D4 RID: 66772 RVA: 0x00655C55 File Offset: 0x00653E55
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

		// Token: 0x1700506F RID: 20591
		// (get) Token: 0x060104D5 RID: 66773 RVA: 0x00655C5E File Offset: 0x00653E5E
		// (set) Token: 0x060104D6 RID: 66774 RVA: 0x00655C66 File Offset: 0x00653E66
		[XmlAttribute]
		public string OnQuickLaunch
		{
			get
			{
				return this.onQuickLaunchField;
			}
			set
			{
				this.onQuickLaunchField = value;
			}
		}

		// Token: 0x17005070 RID: 20592
		// (get) Token: 0x060104D7 RID: 66775 RVA: 0x00655C6F File Offset: 0x00653E6F
		// (set) Token: 0x060104D8 RID: 66776 RVA: 0x00655C77 File Offset: 0x00653E77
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

		// Token: 0x17005071 RID: 20593
		// (get) Token: 0x060104D9 RID: 66777 RVA: 0x00655C80 File Offset: 0x00653E80
		// (set) Token: 0x060104DA RID: 66778 RVA: 0x00655C88 File Offset: 0x00653E88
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

		// Token: 0x17005072 RID: 20594
		// (get) Token: 0x060104DB RID: 66779 RVA: 0x00655C91 File Offset: 0x00653E91
		// (set) Token: 0x060104DC RID: 66780 RVA: 0x00655C99 File Offset: 0x00653E99
		[XmlAttribute]
		public bool Unique
		{
			get
			{
				return this.uniqueField;
			}
			set
			{
				this.uniqueField = value;
			}
		}

		// Token: 0x17005073 RID: 20595
		// (get) Token: 0x060104DD RID: 66781 RVA: 0x00655CA2 File Offset: 0x00653EA2
		// (set) Token: 0x060104DE RID: 66782 RVA: 0x00655CAA File Offset: 0x00653EAA
		[XmlIgnore]
		public bool UniqueSpecified
		{
			get
			{
				return this.uniqueFieldSpecified;
			}
			set
			{
				this.uniqueFieldSpecified = value;
			}
		}

		// Token: 0x0400A6D0 RID: 42704
		private string baseTypeField;

		// Token: 0x0400A6D1 RID: 42705
		private string descriptionField;

		// Token: 0x0400A6D2 RID: 42706
		private string hiddenField;

		// Token: 0x0400A6D3 RID: 42707
		private string imageUrlField;

		// Token: 0x0400A6D4 RID: 42708
		private string internalNameField;

		// Token: 0x0400A6D5 RID: 42709
		private bool isCustomTemplateField;

		// Token: 0x0400A6D6 RID: 42710
		private bool isCustomTemplateFieldSpecified;

		// Token: 0x0400A6D7 RID: 42711
		private string nameField;

		// Token: 0x0400A6D8 RID: 42712
		private string onQuickLaunchField;

		// Token: 0x0400A6D9 RID: 42713
		private string schemaXmlField;

		// Token: 0x0400A6DA RID: 42714
		private string typeField;

		// Token: 0x0400A6DB RID: 42715
		private bool uniqueField;

		// Token: 0x0400A6DC RID: 42716
		private bool uniqueFieldSpecified;
	}
}

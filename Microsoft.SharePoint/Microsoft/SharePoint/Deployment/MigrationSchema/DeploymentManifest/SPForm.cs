using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200194E RID: 6478
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPForm
	{
		// Token: 0x17005061 RID: 20577
		// (get) Token: 0x060104B8 RID: 66744 RVA: 0x00655B68 File Offset: 0x00653D68
		// (set) Token: 0x060104B9 RID: 66745 RVA: 0x00655B70 File Offset: 0x00653D70
		[XmlAnyElement]
		public XmlElement[] Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17005062 RID: 20578
		// (get) Token: 0x060104BA RID: 66746 RVA: 0x00655B79 File Offset: 0x00653D79
		// (set) Token: 0x060104BB RID: 66747 RVA: 0x00655B81 File Offset: 0x00653D81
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

		// Token: 0x17005063 RID: 20579
		// (get) Token: 0x060104BC RID: 66748 RVA: 0x00655B8A File Offset: 0x00653D8A
		// (set) Token: 0x060104BD RID: 66749 RVA: 0x00655B92 File Offset: 0x00653D92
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

		// Token: 0x17005064 RID: 20580
		// (get) Token: 0x060104BE RID: 66750 RVA: 0x00655B9B File Offset: 0x00653D9B
		// (set) Token: 0x060104BF RID: 66751 RVA: 0x00655BA3 File Offset: 0x00653DA3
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

		// Token: 0x17005065 RID: 20581
		// (get) Token: 0x060104C0 RID: 66752 RVA: 0x00655BAC File Offset: 0x00653DAC
		// (set) Token: 0x060104C1 RID: 66753 RVA: 0x00655BB4 File Offset: 0x00653DB4
		[XmlAttribute]
		public string WebPartIdProperty
		{
			get
			{
				return this.webPartIdPropertyField;
			}
			set
			{
				this.webPartIdPropertyField = value;
			}
		}

		// Token: 0x17005066 RID: 20582
		// (get) Token: 0x060104C2 RID: 66754 RVA: 0x00655BBD File Offset: 0x00653DBD
		// (set) Token: 0x060104C3 RID: 66755 RVA: 0x00655BC5 File Offset: 0x00653DC5
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x0400A6CA RID: 42698
		private XmlElement[] anyField;

		// Token: 0x0400A6CB RID: 42699
		private string nameField;

		// Token: 0x0400A6CC RID: 42700
		private string typeField;

		// Token: 0x0400A6CD RID: 42701
		private string urlField;

		// Token: 0x0400A6CE RID: 42702
		private string webPartIdPropertyField;

		// Token: 0x0400A6CF RID: 42703
		private XmlAttribute[] anyAttrField;
	}
}

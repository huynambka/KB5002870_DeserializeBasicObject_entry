using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001966 RID: 6502
	[XmlInclude(typeof(SPPictureLibrary))]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPDocumentLibrary : SPList
	{
		// Token: 0x1700514A RID: 20810
		// (get) Token: 0x0601069D RID: 67229 RVA: 0x00656B79 File Offset: 0x00654D79
		// (set) Token: 0x0601069E RID: 67230 RVA: 0x00656B81 File Offset: 0x00654D81
		[XmlAttribute]
		public string DocumentTemplateUrl
		{
			get
			{
				return this.documentTemplateUrlField;
			}
			set
			{
				this.documentTemplateUrlField = value;
			}
		}

		// Token: 0x1700514B RID: 20811
		// (get) Token: 0x0601069F RID: 67231 RVA: 0x00656B8A File Offset: 0x00654D8A
		// (set) Token: 0x060106A0 RID: 67232 RVA: 0x00656B92 File Offset: 0x00654D92
		[XmlAttribute]
		public bool IsCatalog
		{
			get
			{
				return this.isCatalogField;
			}
			set
			{
				this.isCatalogField = value;
			}
		}

		// Token: 0x1700514C RID: 20812
		// (get) Token: 0x060106A1 RID: 67233 RVA: 0x00656B9B File Offset: 0x00654D9B
		// (set) Token: 0x060106A2 RID: 67234 RVA: 0x00656BA3 File Offset: 0x00654DA3
		[XmlIgnore]
		public bool IsCatalogSpecified
		{
			get
			{
				return this.isCatalogFieldSpecified;
			}
			set
			{
				this.isCatalogFieldSpecified = value;
			}
		}

		// Token: 0x1700514D RID: 20813
		// (get) Token: 0x060106A3 RID: 67235 RVA: 0x00656BAC File Offset: 0x00654DAC
		// (set) Token: 0x060106A4 RID: 67236 RVA: 0x00656BB4 File Offset: 0x00654DB4
		[XmlAttribute]
		public int ThumbnailSize
		{
			get
			{
				return this.thumbnailSizeField;
			}
			set
			{
				this.thumbnailSizeField = value;
			}
		}

		// Token: 0x1700514E RID: 20814
		// (get) Token: 0x060106A5 RID: 67237 RVA: 0x00656BBD File Offset: 0x00654DBD
		// (set) Token: 0x060106A6 RID: 67238 RVA: 0x00656BC5 File Offset: 0x00654DC5
		[XmlIgnore]
		public bool ThumbnailSizeSpecified
		{
			get
			{
				return this.thumbnailSizeFieldSpecified;
			}
			set
			{
				this.thumbnailSizeFieldSpecified = value;
			}
		}

		// Token: 0x1700514F RID: 20815
		// (get) Token: 0x060106A7 RID: 67239 RVA: 0x00656BCE File Offset: 0x00654DCE
		// (set) Token: 0x060106A8 RID: 67240 RVA: 0x00656BD6 File Offset: 0x00654DD6
		[XmlAttribute]
		public int WebImageHeight
		{
			get
			{
				return this.webImageHeightField;
			}
			set
			{
				this.webImageHeightField = value;
			}
		}

		// Token: 0x17005150 RID: 20816
		// (get) Token: 0x060106A9 RID: 67241 RVA: 0x00656BDF File Offset: 0x00654DDF
		// (set) Token: 0x060106AA RID: 67242 RVA: 0x00656BE7 File Offset: 0x00654DE7
		[XmlIgnore]
		public bool WebImageHeightSpecified
		{
			get
			{
				return this.webImageHeightFieldSpecified;
			}
			set
			{
				this.webImageHeightFieldSpecified = value;
			}
		}

		// Token: 0x17005151 RID: 20817
		// (get) Token: 0x060106AB RID: 67243 RVA: 0x00656BF0 File Offset: 0x00654DF0
		// (set) Token: 0x060106AC RID: 67244 RVA: 0x00656BF8 File Offset: 0x00654DF8
		[XmlAttribute]
		public int WebImageWidth
		{
			get
			{
				return this.webImageWidthField;
			}
			set
			{
				this.webImageWidthField = value;
			}
		}

		// Token: 0x17005152 RID: 20818
		// (get) Token: 0x060106AD RID: 67245 RVA: 0x00656C01 File Offset: 0x00654E01
		// (set) Token: 0x060106AE RID: 67246 RVA: 0x00656C09 File Offset: 0x00654E09
		[XmlIgnore]
		public bool WebImageWidthSpecified
		{
			get
			{
				return this.webImageWidthFieldSpecified;
			}
			set
			{
				this.webImageWidthFieldSpecified = value;
			}
		}

		// Token: 0x0400A7D2 RID: 42962
		private string documentTemplateUrlField;

		// Token: 0x0400A7D3 RID: 42963
		private bool isCatalogField;

		// Token: 0x0400A7D4 RID: 42964
		private bool isCatalogFieldSpecified;

		// Token: 0x0400A7D5 RID: 42965
		private int thumbnailSizeField;

		// Token: 0x0400A7D6 RID: 42966
		private bool thumbnailSizeFieldSpecified;

		// Token: 0x0400A7D7 RID: 42967
		private int webImageHeightField;

		// Token: 0x0400A7D8 RID: 42968
		private bool webImageHeightFieldSpecified;

		// Token: 0x0400A7D9 RID: 42969
		private int webImageWidthField;

		// Token: 0x0400A7DA RID: 42970
		private bool webImageWidthFieldSpecified;
	}
}

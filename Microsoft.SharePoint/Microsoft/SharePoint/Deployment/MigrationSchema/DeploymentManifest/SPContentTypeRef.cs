using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001927 RID: 6439
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPContentTypeRef
	{
		// Token: 0x17004F53 RID: 20307
		// (get) Token: 0x0601027C RID: 66172 RVA: 0x0065483D File Offset: 0x00652A3D
		// (set) Token: 0x0601027D RID: 66173 RVA: 0x00654845 File Offset: 0x00652A45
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

		// Token: 0x17004F54 RID: 20308
		// (get) Token: 0x0601027E RID: 66174 RVA: 0x0065484E File Offset: 0x00652A4E
		// (set) Token: 0x0601027F RID: 66175 RVA: 0x00654856 File Offset: 0x00652A56
		[XmlAttribute]
		public string ID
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

		// Token: 0x17004F55 RID: 20309
		// (get) Token: 0x06010280 RID: 66176 RVA: 0x0065485F File Offset: 0x00652A5F
		// (set) Token: 0x06010281 RID: 66177 RVA: 0x00654867 File Offset: 0x00652A67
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

		// Token: 0x0400A52A RID: 42282
		private XmlElement[] anyField;

		// Token: 0x0400A52B RID: 42283
		private string idField;

		// Token: 0x0400A52C RID: 42284
		private XmlAttribute[] anyAttrField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001929 RID: 6441
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPXmlDocumentCollection
	{
		// Token: 0x17004F68 RID: 20328
		// (get) Token: 0x060102A8 RID: 66216 RVA: 0x006549B2 File Offset: 0x00652BB2
		// (set) Token: 0x060102A9 RID: 66217 RVA: 0x006549BA File Offset: 0x00652BBA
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

		// Token: 0x17004F69 RID: 20329
		// (get) Token: 0x060102AA RID: 66218 RVA: 0x006549C3 File Offset: 0x00652BC3
		// (set) Token: 0x060102AB RID: 66219 RVA: 0x006549CB File Offset: 0x00652BCB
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

		// Token: 0x0400A53F RID: 42303
		private XmlElement[] anyField;

		// Token: 0x0400A540 RID: 42304
		private XmlAttribute[] anyAttrField;
	}
}

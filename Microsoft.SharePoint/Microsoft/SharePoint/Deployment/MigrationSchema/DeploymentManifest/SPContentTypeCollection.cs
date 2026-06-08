using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200195B RID: 6491
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPContentTypeCollection
	{
		// Token: 0x170050C5 RID: 20677
		// (get) Token: 0x0601058C RID: 66956 RVA: 0x0065626C File Offset: 0x0065446C
		// (set) Token: 0x0601058D RID: 66957 RVA: 0x00656274 File Offset: 0x00654474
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

		// Token: 0x0400A73B RID: 42811
		private XmlElement[] anyField;
	}
}

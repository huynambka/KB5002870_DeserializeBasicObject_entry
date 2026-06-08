using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001938 RID: 6456
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPLinkCollection
	{
		// Token: 0x17004FC1 RID: 20417
		// (get) Token: 0x06010364 RID: 66404 RVA: 0x0065500B File Offset: 0x0065320B
		// (set) Token: 0x06010365 RID: 66405 RVA: 0x00655013 File Offset: 0x00653213
		[XmlElement("Link")]
		public SPLink[] Link
		{
			get
			{
				return this.linkField;
			}
			set
			{
				this.linkField = value;
			}
		}

		// Token: 0x0400A5F8 RID: 42488
		private SPLink[] linkField;
	}
}

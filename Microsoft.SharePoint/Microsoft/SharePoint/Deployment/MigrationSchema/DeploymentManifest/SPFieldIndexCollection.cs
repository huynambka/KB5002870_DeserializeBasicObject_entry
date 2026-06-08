using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001944 RID: 6468
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPFieldIndexCollection
	{
		// Token: 0x17005056 RID: 20566
		// (get) Token: 0x06010498 RID: 66712 RVA: 0x00655A5D File Offset: 0x00653C5D
		// (set) Token: 0x06010499 RID: 66713 RVA: 0x00655A65 File Offset: 0x00653C65
		[XmlElement("Index")]
		public SPFieldIndex[] Index
		{
			get
			{
				return this.indexField;
			}
			set
			{
				this.indexField = value;
			}
		}

		// Token: 0x0400A6BF RID: 42687
		private SPFieldIndex[] indexField;
	}
}

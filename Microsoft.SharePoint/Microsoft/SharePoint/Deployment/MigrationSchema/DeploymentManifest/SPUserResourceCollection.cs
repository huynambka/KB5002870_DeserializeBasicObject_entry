using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200195D RID: 6493
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class SPUserResourceCollection
	{
		// Token: 0x1700513F RID: 20799
		// (get) Token: 0x06010682 RID: 67202 RVA: 0x00656A96 File Offset: 0x00654C96
		// (set) Token: 0x06010683 RID: 67203 RVA: 0x00656A9E File Offset: 0x00654C9E
		[XmlElement("Resource")]
		public SPUserResourceDefinition[] Resource
		{
			get
			{
				return this.resourceField;
			}
			set
			{
				this.resourceField = value;
			}
		}

		// Token: 0x0400A7B5 RID: 42933
		private SPUserResourceDefinition[] resourceField;
	}
}

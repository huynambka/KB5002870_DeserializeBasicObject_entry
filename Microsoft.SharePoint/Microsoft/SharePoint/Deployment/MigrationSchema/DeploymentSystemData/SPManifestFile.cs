using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData
{
	// Token: 0x02001980 RID: 6528
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-systemdata-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPManifestFile
	{
		// Token: 0x17005204 RID: 20996
		// (get) Token: 0x06010820 RID: 67616 RVA: 0x0065784B File Offset: 0x00655A4B
		// (set) Token: 0x06010821 RID: 67617 RVA: 0x00657853 File Offset: 0x00655A53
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

		// Token: 0x0400A8D5 RID: 43221
		private string nameField;
	}
}

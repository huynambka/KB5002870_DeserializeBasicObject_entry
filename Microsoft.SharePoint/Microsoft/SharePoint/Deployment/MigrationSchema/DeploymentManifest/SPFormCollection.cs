using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200194D RID: 6477
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPFormCollection
	{
		// Token: 0x17005060 RID: 20576
		// (get) Token: 0x060104B5 RID: 66741 RVA: 0x00655B4F File Offset: 0x00653D4F
		// (set) Token: 0x060104B6 RID: 66742 RVA: 0x00655B57 File Offset: 0x00653D57
		[XmlElement("Form")]
		public SPForm[] Form
		{
			get
			{
				return this.formField;
			}
			set
			{
				this.formField = value;
			}
		}

		// Token: 0x0400A6C9 RID: 42697
		private SPForm[] formField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200191C RID: 6428
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(TypeName = "SPViewCollection", Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPViewCollection1
	{
		// Token: 0x17004EDE RID: 20190
		// (get) Token: 0x0601018A RID: 65930 RVA: 0x00654038 File Offset: 0x00652238
		// (set) Token: 0x0601018B RID: 65931 RVA: 0x00654040 File Offset: 0x00652240
		[XmlElement("View")]
		public SPView[] View
		{
			get
			{
				return this.viewField;
			}
			set
			{
				this.viewField = value;
			}
		}

		// Token: 0x0400A483 RID: 42115
		private SPView[] viewField;
	}
}

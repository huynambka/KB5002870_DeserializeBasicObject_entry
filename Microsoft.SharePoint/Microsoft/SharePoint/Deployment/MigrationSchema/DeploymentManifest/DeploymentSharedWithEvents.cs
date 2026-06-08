using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001919 RID: 6425
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class DeploymentSharedWithEvents
	{
		// Token: 0x17004ED2 RID: 20178
		// (get) Token: 0x0601016F RID: 65903 RVA: 0x00653F54 File Offset: 0x00652154
		// (set) Token: 0x06010170 RID: 65904 RVA: 0x00653F5C File Offset: 0x0065215C
		[XmlElement]
		public DeploymentSharedWithEvent[] SharedWithEvents
		{
			get
			{
				return this.sharedWithEventsField;
			}
			set
			{
				this.sharedWithEventsField = value;
			}
		}

		// Token: 0x0400A477 RID: 42103
		private DeploymentSharedWithEvent[] sharedWithEventsField;
	}
}

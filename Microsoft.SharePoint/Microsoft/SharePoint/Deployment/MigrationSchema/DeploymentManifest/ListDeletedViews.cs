using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001949 RID: 6473
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class ListDeletedViews
	{
		// Token: 0x1700505C RID: 20572
		// (get) Token: 0x060104A9 RID: 66729 RVA: 0x00655AEB File Offset: 0x00653CEB
		// (set) Token: 0x060104AA RID: 66730 RVA: 0x00655AF3 File Offset: 0x00653CF3
		[XmlElement("DeletedView")]
		public DeletedView[] DeletedView
		{
			get
			{
				return this.deletedViewField;
			}
			set
			{
				this.deletedViewField = value;
			}
		}

		// Token: 0x0400A6C5 RID: 42693
		private DeletedView[] deletedViewField;
	}
}

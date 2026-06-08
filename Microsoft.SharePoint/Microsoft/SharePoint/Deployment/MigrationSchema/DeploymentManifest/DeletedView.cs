using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200194A RID: 6474
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DeletedView
	{
		// Token: 0x1700505D RID: 20573
		// (get) Token: 0x060104AC RID: 66732 RVA: 0x00655B04 File Offset: 0x00653D04
		// (set) Token: 0x060104AD RID: 66733 RVA: 0x00655B0C File Offset: 0x00653D0C
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x0400A6C6 RID: 42694
		private string idField;
	}
}

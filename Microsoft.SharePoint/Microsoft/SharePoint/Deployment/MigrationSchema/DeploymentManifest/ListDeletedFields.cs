using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200194B RID: 6475
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class ListDeletedFields
	{
		// Token: 0x1700505E RID: 20574
		// (get) Token: 0x060104AF RID: 66735 RVA: 0x00655B1D File Offset: 0x00653D1D
		// (set) Token: 0x060104B0 RID: 66736 RVA: 0x00655B25 File Offset: 0x00653D25
		[XmlElement("DeletedField")]
		public DeletedField[] DeletedField
		{
			get
			{
				return this.deletedFieldField;
			}
			set
			{
				this.deletedFieldField = value;
			}
		}

		// Token: 0x0400A6C7 RID: 42695
		private DeletedField[] deletedFieldField;
	}
}

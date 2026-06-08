using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200194C RID: 6476
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DeletedField
	{
		// Token: 0x1700505F RID: 20575
		// (get) Token: 0x060104B2 RID: 66738 RVA: 0x00655B36 File Offset: 0x00653D36
		// (set) Token: 0x060104B3 RID: 66739 RVA: 0x00655B3E File Offset: 0x00653D3E
		[XmlAttribute]
		public string FieldId
		{
			get
			{
				return this.fieldIdField;
			}
			set
			{
				this.fieldIdField = value;
			}
		}

		// Token: 0x0400A6C8 RID: 42696
		private string fieldIdField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001948 RID: 6472
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class DeletedContentType
	{
		// Token: 0x1700505B RID: 20571
		// (get) Token: 0x060104A6 RID: 66726 RVA: 0x00655AD2 File Offset: 0x00653CD2
		// (set) Token: 0x060104A7 RID: 66727 RVA: 0x00655ADA File Offset: 0x00653CDA
		[XmlAttribute]
		public string ContentTypeId
		{
			get
			{
				return this.contentTypeIdField;
			}
			set
			{
				this.contentTypeIdField = value;
			}
		}

		// Token: 0x0400A6C4 RID: 42692
		private string contentTypeIdField;
	}
}

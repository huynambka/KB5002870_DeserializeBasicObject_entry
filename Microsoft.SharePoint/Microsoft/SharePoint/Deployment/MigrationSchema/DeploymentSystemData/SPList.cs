using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData
{
	// Token: 0x0200197D RID: 6525
	[XmlType(Namespace = "urn:deployment-systemdata-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPList
	{
		// Token: 0x170051FF RID: 20991
		// (get) Token: 0x06010814 RID: 67604 RVA: 0x006577E6 File Offset: 0x006559E6
		// (set) Token: 0x06010815 RID: 67605 RVA: 0x006577EE File Offset: 0x006559EE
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

		// Token: 0x0400A8C9 RID: 43209
		private string idField;
	}
}

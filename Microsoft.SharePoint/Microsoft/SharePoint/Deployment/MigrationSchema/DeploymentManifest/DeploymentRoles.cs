using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001956 RID: 6486
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class DeploymentRoles
	{
		// Token: 0x1700508F RID: 20623
		// (get) Token: 0x0601051B RID: 66843 RVA: 0x00655EAE File Offset: 0x006540AE
		// (set) Token: 0x0601051C RID: 66844 RVA: 0x00655EB6 File Offset: 0x006540B6
		[XmlElement("Role")]
		public DeploymentRole[] Role
		{
			get
			{
				return this.roleField;
			}
			set
			{
				this.roleField = value;
			}
		}

		// Token: 0x0400A705 RID: 42757
		private DeploymentRole[] roleField;
	}
}

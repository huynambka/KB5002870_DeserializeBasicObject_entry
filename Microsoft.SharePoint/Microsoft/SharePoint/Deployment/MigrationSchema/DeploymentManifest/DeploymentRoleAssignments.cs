using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001951 RID: 6481
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[Serializable]
	public class DeploymentRoleAssignments
	{
		// Token: 0x17005077 RID: 20599
		// (get) Token: 0x060104E7 RID: 66791 RVA: 0x00655CF6 File Offset: 0x00653EF6
		// (set) Token: 0x060104E8 RID: 66792 RVA: 0x00655CFE File Offset: 0x00653EFE
		[XmlElement("RoleAssignment")]
		public DeploymentRoleAssignment[] RoleAssignment
		{
			get
			{
				return this.roleAssignmentField;
			}
			set
			{
				this.roleAssignmentField = value;
			}
		}

		// Token: 0x0400A6E0 RID: 42720
		private DeploymentRoleAssignment[] roleAssignmentField;
	}
}

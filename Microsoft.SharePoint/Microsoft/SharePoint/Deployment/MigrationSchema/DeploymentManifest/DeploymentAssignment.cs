using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001953 RID: 6483
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class DeploymentAssignment
	{
		// Token: 0x17005080 RID: 20608
		// (get) Token: 0x060104FB RID: 66811 RVA: 0x00655D9F File Offset: 0x00653F9F
		// (set) Token: 0x060104FC RID: 66812 RVA: 0x00655DA7 File Offset: 0x00653FA7
		[XmlAttribute]
		public string RoleId
		{
			get
			{
				return this.roleIdField;
			}
			set
			{
				this.roleIdField = value;
			}
		}

		// Token: 0x17005081 RID: 20609
		// (get) Token: 0x060104FD RID: 66813 RVA: 0x00655DB0 File Offset: 0x00653FB0
		// (set) Token: 0x060104FE RID: 66814 RVA: 0x00655DB8 File Offset: 0x00653FB8
		[XmlAttribute]
		public string PrincipalId
		{
			get
			{
				return this.principalIdField;
			}
			set
			{
				this.principalIdField = value;
			}
		}

		// Token: 0x0400A6E9 RID: 42729
		private string roleIdField;

		// Token: 0x0400A6EA RID: 42730
		private string principalIdField;
	}
}

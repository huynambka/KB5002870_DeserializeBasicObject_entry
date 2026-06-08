using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200196E RID: 6510
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPSite
	{
		// Token: 0x170051E4 RID: 20964
		// (get) Token: 0x060107D7 RID: 67543 RVA: 0x006575E3 File Offset: 0x006557E3
		// (set) Token: 0x060107D8 RID: 67544 RVA: 0x006575EB File Offset: 0x006557EB
		[XmlArrayItem("UserCustomAction", IsNullable = false)]
		public SPUserCustomActionDefinition[] UserCustomActions
		{
			get
			{
				return this.userCustomActionsField;
			}
			set
			{
				this.userCustomActionsField = value;
			}
		}

		// Token: 0x170051E5 RID: 20965
		// (get) Token: 0x060107D9 RID: 67545 RVA: 0x006575F4 File Offset: 0x006557F4
		// (set) Token: 0x060107DA RID: 67546 RVA: 0x006575FC File Offset: 0x006557FC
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

		// Token: 0x0400A874 RID: 43124
		private SPUserCustomActionDefinition[] userCustomActionsField;

		// Token: 0x0400A875 RID: 43125
		private string idField;
	}
}

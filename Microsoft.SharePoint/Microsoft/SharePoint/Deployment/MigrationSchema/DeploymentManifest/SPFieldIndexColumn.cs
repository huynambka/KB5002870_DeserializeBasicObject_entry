using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001946 RID: 6470
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPFieldIndexColumn
	{
		// Token: 0x17005059 RID: 20569
		// (get) Token: 0x060104A0 RID: 66720 RVA: 0x00655AA0 File Offset: 0x00653CA0
		// (set) Token: 0x060104A1 RID: 66721 RVA: 0x00655AA8 File Offset: 0x00653CA8
		[XmlAttribute]
		public string ID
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

		// Token: 0x0400A6C2 RID: 42690
		private string idField;
	}
}

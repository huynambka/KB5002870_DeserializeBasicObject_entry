using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001960 RID: 6496
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPUserCustomActionCollection
	{
		// Token: 0x17005146 RID: 20806
		// (get) Token: 0x06010693 RID: 67219 RVA: 0x00656B25 File Offset: 0x00654D25
		// (set) Token: 0x06010694 RID: 67220 RVA: 0x00656B2D File Offset: 0x00654D2D
		[XmlElement("UserCustomAction")]
		public SPUserCustomActionDefinition[] UserCustomAction
		{
			get
			{
				return this.userCustomActionField;
			}
			set
			{
				this.userCustomActionField = value;
			}
		}

		// Token: 0x0400A7BC RID: 42940
		private SPUserCustomActionDefinition[] userCustomActionField;
	}
}

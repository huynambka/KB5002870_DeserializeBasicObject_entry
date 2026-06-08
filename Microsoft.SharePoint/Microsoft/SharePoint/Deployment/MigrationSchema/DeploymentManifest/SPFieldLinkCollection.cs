using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200191E RID: 6430
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPFieldLinkCollection
	{
		// Token: 0x17004F00 RID: 20224
		// (get) Token: 0x060101D0 RID: 66000 RVA: 0x0065428A File Offset: 0x0065248A
		// (set) Token: 0x060101D1 RID: 66001 RVA: 0x00654292 File Offset: 0x00652492
		[XmlElement("FieldRef")]
		public SPFieldLink[] FieldRef
		{
			get
			{
				return this.fieldRefField;
			}
			set
			{
				this.fieldRefField = value;
			}
		}

		// Token: 0x0400A4A5 RID: 42149
		private SPFieldLink[] fieldRefField;
	}
}

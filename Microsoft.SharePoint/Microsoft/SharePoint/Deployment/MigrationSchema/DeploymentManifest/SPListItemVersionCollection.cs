using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200192B RID: 6443
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPListItemVersionCollection
	{
		// Token: 0x17004F70 RID: 20336
		// (get) Token: 0x060102BA RID: 66234 RVA: 0x00654A4A File Offset: 0x00652C4A
		// (set) Token: 0x060102BB RID: 66235 RVA: 0x00654A52 File Offset: 0x00652C52
		[XmlElement("ListItem")]
		public SPListItem[] ListItem
		{
			get
			{
				return this.listItemField;
			}
			set
			{
				this.listItemField = value;
			}
		}

		// Token: 0x0400A547 RID: 42311
		private SPListItem[] listItemField;
	}
}

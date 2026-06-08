using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200192D RID: 6445
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPAttachmentCollection
	{
		// Token: 0x17004F92 RID: 20370
		// (get) Token: 0x06010300 RID: 66304 RVA: 0x00654CAE File Offset: 0x00652EAE
		// (set) Token: 0x06010301 RID: 66305 RVA: 0x00654CB6 File Offset: 0x00652EB6
		[XmlElement("Attachment")]
		public SPAttachment[] Attachment
		{
			get
			{
				return this.attachmentField;
			}
			set
			{
				this.attachmentField = value;
			}
		}

		// Token: 0x0400A569 RID: 42345
		private SPAttachment[] attachmentField;
	}
}

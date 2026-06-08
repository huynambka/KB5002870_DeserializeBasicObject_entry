using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001947 RID: 6471
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ListDeletedContentTypes
	{
		// Token: 0x1700505A RID: 20570
		// (get) Token: 0x060104A3 RID: 66723 RVA: 0x00655AB9 File Offset: 0x00653CB9
		// (set) Token: 0x060104A4 RID: 66724 RVA: 0x00655AC1 File Offset: 0x00653CC1
		[XmlElement("DeletedContentType")]
		public DeletedContentType[] DeletedContentType
		{
			get
			{
				return this.deletedContentTypeField;
			}
			set
			{
				this.deletedContentTypeField = value;
			}
		}

		// Token: 0x0400A6C3 RID: 42691
		private DeletedContentType[] deletedContentTypeField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentViewFormsList
{
	// Token: 0x02001985 RID: 6533
	[XmlRoot("ViewFormsList", Namespace = "urn:deployment-viewformlist-schema", IsNullable = false)]
	[XmlType(Namespace = "urn:deployment-viewformlist-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPViewFormsList
	{
		// Token: 0x17005224 RID: 21028
		// (get) Token: 0x06010865 RID: 67685 RVA: 0x00657A93 File Offset: 0x00655C93
		// (set) Token: 0x06010866 RID: 67686 RVA: 0x00657A9B File Offset: 0x00655C9B
		[XmlElement("ViewForm")]
		public SPViewForm[] ViewForm
		{
			get
			{
				return this.viewFormField;
			}
			set
			{
				this.viewFormField = value;
			}
		}

		// Token: 0x0400A8F5 RID: 43253
		private SPViewForm[] viewFormField;
	}
}

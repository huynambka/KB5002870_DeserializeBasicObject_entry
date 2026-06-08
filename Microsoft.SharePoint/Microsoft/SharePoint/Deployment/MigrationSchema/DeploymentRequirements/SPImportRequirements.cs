using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRequirements
{
	// Token: 0x02001975 RID: 6517
	[XmlRoot("Requirements", Namespace = "urn:deployment-requirements-schema", IsNullable = false)]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-requirements-schema")]
	[Serializable]
	public class SPImportRequirements
	{
		// Token: 0x170051E6 RID: 20966
		// (get) Token: 0x060107DC RID: 67548 RVA: 0x0065760D File Offset: 0x0065580D
		// (set) Token: 0x060107DD RID: 67549 RVA: 0x00657615 File Offset: 0x00655815
		[XmlElement("Requirement")]
		public SPRequirement[] Requirement
		{
			get
			{
				return this.requirementField;
			}
			set
			{
				this.requirementField = value;
			}
		}

		// Token: 0x0400A8A4 RID: 43172
		private SPRequirement[] requirementField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentRootObjectMap
{
	// Token: 0x02001978 RID: 6520
	[XmlType(Namespace = "urn:deployment-rootobjectmap-schema")]
	[XmlRoot("RootObjects", Namespace = "urn:deployment-rootobjectmap-schema", IsNullable = false)]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPRootObjects
	{
		// Token: 0x170051EC RID: 20972
		// (get) Token: 0x060107EA RID: 67562 RVA: 0x00657683 File Offset: 0x00655883
		// (set) Token: 0x060107EB RID: 67563 RVA: 0x0065768B File Offset: 0x0065588B
		[XmlElement("RootObject")]
		public SPRootObject[] RootObject
		{
			get
			{
				return this.rootObjectField;
			}
			set
			{
				this.rootObjectField = value;
			}
		}

		// Token: 0x0400A8AF RID: 43183
		private SPRootObject[] rootObjectField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001914 RID: 6420
	[DebuggerStepThrough]
	[XmlType(TypeName = "SPGenericObjectCollection", Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlRoot("SPObjects", Namespace = "urn:deployment-manifest-schema", IsNullable = false)]
	[DesignerCategory("code")]
	[Serializable]
	public class SPGenericObjectCollection1
	{
		// Token: 0x17004EA5 RID: 20133
		// (get) Token: 0x06010110 RID: 65808 RVA: 0x00653C2F File Offset: 0x00651E2F
		// (set) Token: 0x06010111 RID: 65809 RVA: 0x00653C37 File Offset: 0x00651E37
		[XmlElement("SPObject")]
		public SPGenericObject[] SPObject
		{
			get
			{
				return this.sPObjectField;
			}
			set
			{
				this.sPObjectField = value;
			}
		}

		// Token: 0x0400A44A RID: 42058
		private SPGenericObject[] sPObjectField;
	}
}

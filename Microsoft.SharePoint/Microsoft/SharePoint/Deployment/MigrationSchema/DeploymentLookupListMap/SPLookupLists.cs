using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentLookupListMap
{
	// Token: 0x02001911 RID: 6417
	[XmlType(Namespace = "urn:deployment-lookuplistmap-schema")]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[XmlRoot("LookupLists", Namespace = "urn:deployment-lookuplistmap-schema", IsNullable = false)]
	[Serializable]
	public class SPLookupLists
	{
		// Token: 0x17004E9A RID: 20122
		// (get) Token: 0x060100F7 RID: 65783 RVA: 0x00653B5C File Offset: 0x00651D5C
		// (set) Token: 0x060100F8 RID: 65784 RVA: 0x00653B64 File Offset: 0x00651D64
		[XmlElement("LookupList")]
		public SPLookupList[] LookupList
		{
			get
			{
				return this.lookupListField;
			}
			set
			{
				this.lookupListField = value;
			}
		}

		// Token: 0x0400A43F RID: 42047
		private SPLookupList[] lookupListField;
	}
}

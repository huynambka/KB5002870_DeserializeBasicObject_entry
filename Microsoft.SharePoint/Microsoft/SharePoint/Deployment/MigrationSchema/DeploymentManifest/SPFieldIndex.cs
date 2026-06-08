using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001945 RID: 6469
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPFieldIndex
	{
		// Token: 0x17005057 RID: 20567
		// (get) Token: 0x0601049B RID: 66715 RVA: 0x00655A76 File Offset: 0x00653C76
		// (set) Token: 0x0601049C RID: 66716 RVA: 0x00655A7E File Offset: 0x00653C7E
		[XmlElement("FieldRef")]
		public SPFieldIndexColumn[] FieldRef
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

		// Token: 0x17005058 RID: 20568
		// (get) Token: 0x0601049D RID: 66717 RVA: 0x00655A87 File Offset: 0x00653C87
		// (set) Token: 0x0601049E RID: 66718 RVA: 0x00655A8F File Offset: 0x00653C8F
		[XmlAttribute]
		public string ID
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x0400A6C0 RID: 42688
		private SPFieldIndexColumn[] fieldRefField;

		// Token: 0x0400A6C1 RID: 42689
		private string idField;
	}
}

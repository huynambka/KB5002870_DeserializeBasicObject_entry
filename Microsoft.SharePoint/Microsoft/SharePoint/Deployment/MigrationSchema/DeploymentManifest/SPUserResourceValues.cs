using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200195F RID: 6495
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPUserResourceValues
	{
		// Token: 0x17005143 RID: 20803
		// (get) Token: 0x0601068C RID: 67212 RVA: 0x00656AEA File Offset: 0x00654CEA
		// (set) Token: 0x0601068D RID: 67213 RVA: 0x00656AF2 File Offset: 0x00654CF2
		[XmlAttribute]
		public int Language
		{
			get
			{
				return this.languageField;
			}
			set
			{
				this.languageField = value;
			}
		}

		// Token: 0x17005144 RID: 20804
		// (get) Token: 0x0601068E RID: 67214 RVA: 0x00656AFB File Offset: 0x00654CFB
		// (set) Token: 0x0601068F RID: 67215 RVA: 0x00656B03 File Offset: 0x00654D03
		[XmlAttribute]
		public bool Dirty
		{
			get
			{
				return this.dirtyField;
			}
			set
			{
				this.dirtyField = value;
			}
		}

		// Token: 0x17005145 RID: 20805
		// (get) Token: 0x06010690 RID: 67216 RVA: 0x00656B0C File Offset: 0x00654D0C
		// (set) Token: 0x06010691 RID: 67217 RVA: 0x00656B14 File Offset: 0x00654D14
		[XmlAttribute]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x0400A7B9 RID: 42937
		private int languageField;

		// Token: 0x0400A7BA RID: 42938
		private bool dirtyField;

		// Token: 0x0400A7BB RID: 42939
		private string valueField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200191B RID: 6427
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class ValidationDefinition
	{
		// Token: 0x17004EDC RID: 20188
		// (get) Token: 0x06010185 RID: 65925 RVA: 0x0065400E File Offset: 0x0065220E
		// (set) Token: 0x06010186 RID: 65926 RVA: 0x00654016 File Offset: 0x00652216
		[XmlAttribute]
		public string Message
		{
			get
			{
				return this.messageField;
			}
			set
			{
				this.messageField = value;
			}
		}

		// Token: 0x17004EDD RID: 20189
		// (get) Token: 0x06010187 RID: 65927 RVA: 0x0065401F File Offset: 0x0065221F
		// (set) Token: 0x06010188 RID: 65928 RVA: 0x00654027 File Offset: 0x00652227
		[XmlText]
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

		// Token: 0x0400A481 RID: 42113
		private string messageField;

		// Token: 0x0400A482 RID: 42114
		private string valueField;
	}
}

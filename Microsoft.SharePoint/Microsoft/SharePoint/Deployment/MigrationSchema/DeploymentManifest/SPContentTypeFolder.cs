using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001926 RID: 6438
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPContentTypeFolder
	{
		// Token: 0x17004F51 RID: 20305
		// (get) Token: 0x06010277 RID: 66167 RVA: 0x00654813 File Offset: 0x00652A13
		// (set) Token: 0x06010278 RID: 66168 RVA: 0x0065481B File Offset: 0x00652A1B
		[XmlAttribute]
		public string TargetName
		{
			get
			{
				return this.targetNameField;
			}
			set
			{
				this.targetNameField = value;
			}
		}

		// Token: 0x17004F52 RID: 20306
		// (get) Token: 0x06010279 RID: 66169 RVA: 0x00654824 File Offset: 0x00652A24
		// (set) Token: 0x0601027A RID: 66170 RVA: 0x0065482C File Offset: 0x00652A2C
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x0400A528 RID: 42280
		private string targetNameField;

		// Token: 0x0400A529 RID: 42281
		private XmlAttribute[] anyAttrField;
	}
}

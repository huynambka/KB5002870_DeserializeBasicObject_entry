using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001917 RID: 6423
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DeploymentSharedWithMember
	{
		// Token: 0x17004ECB RID: 20171
		// (get) Token: 0x0601015F RID: 65887 RVA: 0x00653ECD File Offset: 0x006520CD
		// (set) Token: 0x06010160 RID: 65888 RVA: 0x00653ED5 File Offset: 0x006520D5
		[XmlAttribute]
		public int SharedWithPrincipalId
		{
			get
			{
				return this.sharedWithPrincipalIdField;
			}
			set
			{
				this.sharedWithPrincipalIdField = value;
			}
		}

		// Token: 0x17004ECC RID: 20172
		// (get) Token: 0x06010161 RID: 65889 RVA: 0x00653EDE File Offset: 0x006520DE
		// (set) Token: 0x06010162 RID: 65890 RVA: 0x00653EE6 File Offset: 0x006520E6
		[XmlAttribute]
		public string SharedWithEmailAddressField
		{
			get
			{
				return this.sharedWithEmailAddressField;
			}
			set
			{
				this.sharedWithEmailAddressField = value;
			}
		}

		// Token: 0x0400A470 RID: 42096
		private int sharedWithPrincipalIdField;

		// Token: 0x0400A471 RID: 42097
		private string sharedWithEmailAddressField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200195E RID: 6494
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPUserResourceDefinition
	{
		// Token: 0x17005140 RID: 20800
		// (get) Token: 0x06010685 RID: 67205 RVA: 0x00656AAF File Offset: 0x00654CAF
		// (set) Token: 0x06010686 RID: 67206 RVA: 0x00656AB7 File Offset: 0x00654CB7
		[XmlElement("Data")]
		public SPUserResourceValues[] Data
		{
			get
			{
				return this.dataField;
			}
			set
			{
				this.dataField = value;
			}
		}

		// Token: 0x17005141 RID: 20801
		// (get) Token: 0x06010687 RID: 67207 RVA: 0x00656AC0 File Offset: 0x00654CC0
		// (set) Token: 0x06010688 RID: 67208 RVA: 0x00656AC8 File Offset: 0x00654CC8
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17005142 RID: 20802
		// (get) Token: 0x06010689 RID: 67209 RVA: 0x00656AD1 File Offset: 0x00654CD1
		// (set) Token: 0x0601068A RID: 67210 RVA: 0x00656AD9 File Offset: 0x00654CD9
		[XmlAttribute]
		public bool Type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x0400A7B6 RID: 42934
		private SPUserResourceValues[] dataField;

		// Token: 0x0400A7B7 RID: 42935
		private string nameField;

		// Token: 0x0400A7B8 RID: 42936
		private bool typeField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001961 RID: 6497
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPUserCustomActionDefinition
	{
		// Token: 0x17005147 RID: 20807
		// (get) Token: 0x06010696 RID: 67222 RVA: 0x00656B3E File Offset: 0x00654D3E
		// (set) Token: 0x06010697 RID: 67223 RVA: 0x00656B46 File Offset: 0x00654D46
		[XmlAnyElement]
		public XmlElement[] Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17005148 RID: 20808
		// (get) Token: 0x06010698 RID: 67224 RVA: 0x00656B4F File Offset: 0x00654D4F
		// (set) Token: 0x06010699 RID: 67225 RVA: 0x00656B57 File Offset: 0x00654D57
		[XmlAttribute]
		public string Id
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

		// Token: 0x17005149 RID: 20809
		// (get) Token: 0x0601069A RID: 67226 RVA: 0x00656B60 File Offset: 0x00654D60
		// (set) Token: 0x0601069B RID: 67227 RVA: 0x00656B68 File Offset: 0x00654D68
		[XmlAttribute]
		public string Version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x0400A7BD RID: 42941
		private XmlElement[] anyField;

		// Token: 0x0400A7BE RID: 42942
		private string idField;

		// Token: 0x0400A7BF RID: 42943
		private string versionField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001925 RID: 6437
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class DeploymentWebStructure
	{
		// Token: 0x17004F4C RID: 20300
		// (get) Token: 0x0601026C RID: 66156 RVA: 0x006547B6 File Offset: 0x006529B6
		// (set) Token: 0x0601026D RID: 66157 RVA: 0x006547BE File Offset: 0x006529BE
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

		// Token: 0x17004F4D RID: 20301
		// (get) Token: 0x0601026E RID: 66158 RVA: 0x006547C7 File Offset: 0x006529C7
		// (set) Token: 0x0601026F RID: 66159 RVA: 0x006547CF File Offset: 0x006529CF
		[XmlAttribute]
		public string WebId
		{
			get
			{
				return this.webIdField;
			}
			set
			{
				this.webIdField = value;
			}
		}

		// Token: 0x17004F4E RID: 20302
		// (get) Token: 0x06010270 RID: 66160 RVA: 0x006547D8 File Offset: 0x006529D8
		// (set) Token: 0x06010271 RID: 66161 RVA: 0x006547E0 File Offset: 0x006529E0
		[XmlAttribute]
		public string WebUrl
		{
			get
			{
				return this.webUrlField;
			}
			set
			{
				this.webUrlField = value;
			}
		}

		// Token: 0x17004F4F RID: 20303
		// (get) Token: 0x06010272 RID: 66162 RVA: 0x006547E9 File Offset: 0x006529E9
		// (set) Token: 0x06010273 RID: 66163 RVA: 0x006547F1 File Offset: 0x006529F1
		[XmlAttribute]
		public bool UseSharedNavigation
		{
			get
			{
				return this.useSharedNavigationField;
			}
			set
			{
				this.useSharedNavigationField = value;
			}
		}

		// Token: 0x17004F50 RID: 20304
		// (get) Token: 0x06010274 RID: 66164 RVA: 0x006547FA File Offset: 0x006529FA
		// (set) Token: 0x06010275 RID: 66165 RVA: 0x00654802 File Offset: 0x00652A02
		[XmlIgnore]
		public bool UseSharedNavigationSpecified
		{
			get
			{
				return this.useSharedNavigationFieldSpecified;
			}
			set
			{
				this.useSharedNavigationFieldSpecified = value;
			}
		}

		// Token: 0x0400A523 RID: 42275
		private XmlElement[] anyField;

		// Token: 0x0400A524 RID: 42276
		private string webIdField;

		// Token: 0x0400A525 RID: 42277
		private string webUrlField;

		// Token: 0x0400A526 RID: 42278
		private bool useSharedNavigationField;

		// Token: 0x0400A527 RID: 42279
		private bool useSharedNavigationFieldSpecified;
	}
}

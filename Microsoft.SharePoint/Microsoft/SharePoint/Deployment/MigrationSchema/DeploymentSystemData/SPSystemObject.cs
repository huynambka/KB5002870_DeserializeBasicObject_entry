using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentSystemData
{
	// Token: 0x0200197E RID: 6526
	[DesignerCategory("code")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-systemdata-schema")]
	[Serializable]
	public class SPSystemObject
	{
		// Token: 0x17005200 RID: 20992
		// (get) Token: 0x06010817 RID: 67607 RVA: 0x006577FF File Offset: 0x006559FF
		// (set) Token: 0x06010818 RID: 67608 RVA: 0x00657807 File Offset: 0x00655A07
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

		// Token: 0x17005201 RID: 20993
		// (get) Token: 0x06010819 RID: 67609 RVA: 0x00657810 File Offset: 0x00655A10
		// (set) Token: 0x0601081A RID: 67610 RVA: 0x00657818 File Offset: 0x00655A18
		[XmlAttribute]
		public SPDeploymentObjectType Type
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

		// Token: 0x17005202 RID: 20994
		// (get) Token: 0x0601081B RID: 67611 RVA: 0x00657821 File Offset: 0x00655A21
		// (set) Token: 0x0601081C RID: 67612 RVA: 0x00657829 File Offset: 0x00655A29
		[XmlIgnore]
		public bool TypeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17005203 RID: 20995
		// (get) Token: 0x0601081D RID: 67613 RVA: 0x00657832 File Offset: 0x00655A32
		// (set) Token: 0x0601081E RID: 67614 RVA: 0x0065783A File Offset: 0x00655A3A
		[XmlAttribute]
		public string Url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x0400A8CA RID: 43210
		private string idField;

		// Token: 0x0400A8CB RID: 43211
		private SPDeploymentObjectType typeField;

		// Token: 0x0400A8CC RID: 43212
		private bool typeFieldSpecified;

		// Token: 0x0400A8CD RID: 43213
		private string urlField;
	}
}

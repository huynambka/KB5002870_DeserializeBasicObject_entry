using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001950 RID: 6480
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class SPModerationInformation
	{
		// Token: 0x17005074 RID: 20596
		// (get) Token: 0x060104E0 RID: 66784 RVA: 0x00655CBB File Offset: 0x00653EBB
		// (set) Token: 0x060104E1 RID: 66785 RVA: 0x00655CC3 File Offset: 0x00653EC3
		[XmlAttribute]
		public string Comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x17005075 RID: 20597
		// (get) Token: 0x060104E2 RID: 66786 RVA: 0x00655CCC File Offset: 0x00653ECC
		// (set) Token: 0x060104E3 RID: 66787 RVA: 0x00655CD4 File Offset: 0x00653ED4
		[XmlAttribute]
		public SPModerationStatusType ModerationStatus
		{
			get
			{
				return this.moderationStatusField;
			}
			set
			{
				this.moderationStatusField = value;
			}
		}

		// Token: 0x17005076 RID: 20598
		// (get) Token: 0x060104E4 RID: 66788 RVA: 0x00655CDD File Offset: 0x00653EDD
		// (set) Token: 0x060104E5 RID: 66789 RVA: 0x00655CE5 File Offset: 0x00653EE5
		[XmlIgnore]
		public bool ModerationStatusSpecified
		{
			get
			{
				return this.moderationStatusFieldSpecified;
			}
			set
			{
				this.moderationStatusFieldSpecified = value;
			}
		}

		// Token: 0x0400A6DD RID: 42717
		private string commentField;

		// Token: 0x0400A6DE RID: 42718
		private SPModerationStatusType moderationStatusField;

		// Token: 0x0400A6DF RID: 42719
		private bool moderationStatusFieldSpecified;
	}
}

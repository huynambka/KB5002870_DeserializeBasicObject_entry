using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001918 RID: 6424
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class DeploymentSharedWithEvent
	{
		// Token: 0x17004ECD RID: 20173
		// (get) Token: 0x06010164 RID: 65892 RVA: 0x00653EF7 File Offset: 0x006520F7
		// (set) Token: 0x06010165 RID: 65893 RVA: 0x00653EFF File Offset: 0x006520FF
		[XmlElement]
		public DeploymentSharedWithMember[] SharedWithMembers
		{
			get
			{
				return this.sharedWithMembersField;
			}
			set
			{
				this.sharedWithMembersField = value;
			}
		}

		// Token: 0x17004ECE RID: 20174
		// (get) Token: 0x06010166 RID: 65894 RVA: 0x00653F08 File Offset: 0x00652108
		// (set) Token: 0x06010167 RID: 65895 RVA: 0x00653F10 File Offset: 0x00652110
		[XmlAttribute]
		internal SharedWithEntryPointType SharedWithEntryPointType
		{
			get
			{
				return this.sharedWithEntryPointType;
			}
			set
			{
				this.sharedWithEntryPointType = value;
			}
		}

		// Token: 0x17004ECF RID: 20175
		// (get) Token: 0x06010168 RID: 65896 RVA: 0x00653F19 File Offset: 0x00652119
		// (set) Token: 0x06010169 RID: 65897 RVA: 0x00653F21 File Offset: 0x00652121
		[XmlAttribute]
		public int SharedByPrincipalId
		{
			get
			{
				return this.sharedByPrincipalIdField;
			}
			set
			{
				this.sharedByPrincipalIdField = value;
			}
		}

		// Token: 0x17004ED0 RID: 20176
		// (get) Token: 0x0601016A RID: 65898 RVA: 0x00653F2A File Offset: 0x0065212A
		// (set) Token: 0x0601016B RID: 65899 RVA: 0x00653F32 File Offset: 0x00652132
		[XmlAttribute]
		public int SharingInitiatorPrincipalId
		{
			get
			{
				return this.sharingInitiatorPrincipalIdField;
			}
			set
			{
				this.sharingInitiatorPrincipalIdField = value;
			}
		}

		// Token: 0x17004ED1 RID: 20177
		// (get) Token: 0x0601016C RID: 65900 RVA: 0x00653F3B File Offset: 0x0065213B
		// (set) Token: 0x0601016D RID: 65901 RVA: 0x00653F43 File Offset: 0x00652143
		[XmlAttribute]
		public DateTime SharedTime
		{
			get
			{
				return this.sharedTimeField;
			}
			set
			{
				this.sharedTimeField = value;
			}
		}

		// Token: 0x0400A472 RID: 42098
		private SharedWithEntryPointType sharedWithEntryPointType;

		// Token: 0x0400A473 RID: 42099
		private int sharedByPrincipalIdField;

		// Token: 0x0400A474 RID: 42100
		private int sharingInitiatorPrincipalIdField;

		// Token: 0x0400A475 RID: 42101
		private DateTime sharedTimeField;

		// Token: 0x0400A476 RID: 42102
		private DeploymentSharedWithMember[] sharedWithMembersField;
	}
}

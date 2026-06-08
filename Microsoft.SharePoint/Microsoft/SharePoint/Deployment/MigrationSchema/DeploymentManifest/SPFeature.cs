using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001941 RID: 6465
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPFeature
	{
		// Token: 0x06010451 RID: 66641 RVA: 0x006557F8 File Offset: 0x006539F8
		public SPFeature()
		{
			this.versionField = "0.0.0.0";
		}

		// Token: 0x17005034 RID: 20532
		// (get) Token: 0x06010452 RID: 66642 RVA: 0x0065580B File Offset: 0x00653A0B
		// (set) Token: 0x06010453 RID: 66643 RVA: 0x00655813 File Offset: 0x00653A13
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

		// Token: 0x17005035 RID: 20533
		// (get) Token: 0x06010454 RID: 66644 RVA: 0x0065581C File Offset: 0x00653A1C
		// (set) Token: 0x06010455 RID: 66645 RVA: 0x00655824 File Offset: 0x00653A24
		[DefaultValue("0.0.0.0")]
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

		// Token: 0x17005036 RID: 20534
		// (get) Token: 0x06010456 RID: 66646 RVA: 0x0065582D File Offset: 0x00653A2D
		// (set) Token: 0x06010457 RID: 66647 RVA: 0x00655835 File Offset: 0x00653A35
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

		// Token: 0x17005037 RID: 20535
		// (get) Token: 0x06010458 RID: 66648 RVA: 0x0065583E File Offset: 0x00653A3E
		// (set) Token: 0x06010459 RID: 66649 RVA: 0x00655846 File Offset: 0x00653A46
		[XmlAttribute]
		public string Properties
		{
			get
			{
				return this.propertiesField;
			}
			set
			{
				this.propertiesField = value;
			}
		}

		// Token: 0x17005038 RID: 20536
		// (get) Token: 0x0601045A RID: 66650 RVA: 0x0065584F File Offset: 0x00653A4F
		// (set) Token: 0x0601045B RID: 66651 RVA: 0x00655857 File Offset: 0x00653A57
		[XmlAttribute]
		public string FeatureDefinitionName
		{
			get
			{
				return this.featureDefinitionNameField;
			}
			set
			{
				this.featureDefinitionNameField = value;
			}
		}

		// Token: 0x17005039 RID: 20537
		// (get) Token: 0x0601045C RID: 66652 RVA: 0x00655860 File Offset: 0x00653A60
		// (set) Token: 0x0601045D RID: 66653 RVA: 0x00655868 File Offset: 0x00653A68
		[XmlAttribute]
		public bool IsUserSolutionFeature
		{
			get
			{
				return this.isUserSolutionFeatureField;
			}
			set
			{
				this.isUserSolutionFeatureField = value;
			}
		}

		// Token: 0x1700503A RID: 20538
		// (get) Token: 0x0601045E RID: 66654 RVA: 0x00655871 File Offset: 0x00653A71
		// (set) Token: 0x0601045F RID: 66655 RVA: 0x00655879 File Offset: 0x00653A79
		[XmlIgnore]
		public bool IsUserSolutionFeatureSpecified
		{
			get
			{
				return this.isUserSolutionFeatureFieldSpecified;
			}
			set
			{
				this.isUserSolutionFeatureFieldSpecified = value;
			}
		}

		// Token: 0x1700503B RID: 20539
		// (get) Token: 0x06010460 RID: 66656 RVA: 0x00655882 File Offset: 0x00653A82
		// (set) Token: 0x06010461 RID: 66657 RVA: 0x0065588A File Offset: 0x00653A8A
		[XmlAttribute]
		public int FeatureDefinitionScope
		{
			get
			{
				return this.featureDefinitionScopeField;
			}
			set
			{
				this.featureDefinitionScopeField = value;
			}
		}

		// Token: 0x0400A69D RID: 42653
		private string idField;

		// Token: 0x0400A69E RID: 42654
		private string versionField;

		// Token: 0x0400A69F RID: 42655
		private string webIdField;

		// Token: 0x0400A6A0 RID: 42656
		private string propertiesField;

		// Token: 0x0400A6A1 RID: 42657
		private string featureDefinitionNameField;

		// Token: 0x0400A6A2 RID: 42658
		private bool isUserSolutionFeatureField;

		// Token: 0x0400A6A3 RID: 42659
		private bool isUserSolutionFeatureFieldSpecified;

		// Token: 0x0400A6A4 RID: 42660
		private int featureDefinitionScopeField;
	}
}

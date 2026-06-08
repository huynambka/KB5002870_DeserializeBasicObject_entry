using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001969 RID: 6505
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPUserSolutionFile
	{
		// Token: 0x1700515E RID: 20830
		// (get) Token: 0x060106C8 RID: 67272 RVA: 0x00656CE5 File Offset: 0x00654EE5
		// (set) Token: 0x060106C9 RID: 67273 RVA: 0x00656CED File Offset: 0x00654EED
		[XmlAttribute]
		public string ContentDataMappingName
		{
			get
			{
				return this.contentDataMappingNameField;
			}
			set
			{
				this.contentDataMappingNameField = value;
			}
		}

		// Token: 0x1700515F RID: 20831
		// (get) Token: 0x060106CA RID: 67274 RVA: 0x00656CF6 File Offset: 0x00654EF6
		// (set) Token: 0x060106CB RID: 67275 RVA: 0x00656CFE File Offset: 0x00654EFE
		[XmlAttribute]
		public string SolutionFilePath
		{
			get
			{
				return this.solutionFilePathField;
			}
			set
			{
				this.solutionFilePathField = value;
			}
		}

		// Token: 0x17005160 RID: 20832
		// (get) Token: 0x060106CC RID: 67276 RVA: 0x00656D07 File Offset: 0x00654F07
		// (set) Token: 0x060106CD RID: 67277 RVA: 0x00656D0F File Offset: 0x00654F0F
		[XmlAttribute]
		public string Flags
		{
			get
			{
				return this.flagsField;
			}
			set
			{
				this.flagsField = value;
			}
		}

		// Token: 0x17005161 RID: 20833
		// (get) Token: 0x060106CE RID: 67278 RVA: 0x00656D18 File Offset: 0x00654F18
		// (set) Token: 0x060106CF RID: 67279 RVA: 0x00656D20 File Offset: 0x00654F20
		[XmlAttribute]
		public string LastModifiedTime
		{
			get
			{
				return this.lastModifiedTimeField;
			}
			set
			{
				this.lastModifiedTimeField = value;
			}
		}

		// Token: 0x17005162 RID: 20834
		// (get) Token: 0x060106D0 RID: 67280 RVA: 0x00656D29 File Offset: 0x00654F29
		// (set) Token: 0x060106D1 RID: 67281 RVA: 0x00656D31 File Offset: 0x00654F31
		[XmlAttribute]
		public string FeatureId
		{
			get
			{
				return this.featureIdField;
			}
			set
			{
				this.featureIdField = value;
			}
		}

		// Token: 0x0400A7E6 RID: 42982
		private string contentDataMappingNameField;

		// Token: 0x0400A7E7 RID: 42983
		private string solutionFilePathField;

		// Token: 0x0400A7E8 RID: 42984
		private string flagsField;

		// Token: 0x0400A7E9 RID: 42985
		private string lastModifiedTimeField;

		// Token: 0x0400A7EA RID: 42986
		private string featureIdField;
	}
}

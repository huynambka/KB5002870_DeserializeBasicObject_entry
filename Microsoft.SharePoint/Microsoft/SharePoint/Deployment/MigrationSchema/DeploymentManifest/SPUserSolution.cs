using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200196A RID: 6506
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[Serializable]
	public class SPUserSolution
	{
		// Token: 0x17005163 RID: 20835
		// (get) Token: 0x060106D3 RID: 67283 RVA: 0x00656D42 File Offset: 0x00654F42
		// (set) Token: 0x060106D4 RID: 67284 RVA: 0x00656D4A File Offset: 0x00654F4A
		[XmlArrayItem("SolutionFile", IsNullable = false)]
		public SPUserSolutionFile[] SolutionFiles
		{
			get
			{
				return this.solutionFilesField;
			}
			set
			{
				this.solutionFilesField = value;
			}
		}

		// Token: 0x17005164 RID: 20836
		// (get) Token: 0x060106D5 RID: 67285 RVA: 0x00656D53 File Offset: 0x00654F53
		// (set) Token: 0x060106D6 RID: 67286 RVA: 0x00656D5B File Offset: 0x00654F5B
		[XmlAttribute]
		public string SolutionName
		{
			get
			{
				return this.solutionNameField;
			}
			set
			{
				this.solutionNameField = value;
			}
		}

		// Token: 0x17005165 RID: 20837
		// (get) Token: 0x060106D7 RID: 67287 RVA: 0x00656D64 File Offset: 0x00654F64
		// (set) Token: 0x060106D8 RID: 67288 RVA: 0x00656D6C File Offset: 0x00654F6C
		[XmlAttribute]
		public string WSPFile
		{
			get
			{
				return this.wSPFileField;
			}
			set
			{
				this.wSPFileField = value;
			}
		}

		// Token: 0x17005166 RID: 20838
		// (get) Token: 0x060106D9 RID: 67289 RVA: 0x00656D75 File Offset: 0x00654F75
		// (set) Token: 0x060106DA RID: 67290 RVA: 0x00656D7D File Offset: 0x00654F7D
		[XmlAttribute]
		public string WebPartDataFile
		{
			get
			{
				return this.webPartDataFileField;
			}
			set
			{
				this.webPartDataFileField = value;
			}
		}

		// Token: 0x17005167 RID: 20839
		// (get) Token: 0x060106DB RID: 67291 RVA: 0x00656D86 File Offset: 0x00654F86
		// (set) Token: 0x060106DC RID: 67292 RVA: 0x00656D8E File Offset: 0x00654F8E
		[XmlAttribute]
		public string SolutionId
		{
			get
			{
				return this.solutionIdField;
			}
			set
			{
				this.solutionIdField = value;
			}
		}

		// Token: 0x17005168 RID: 20840
		// (get) Token: 0x060106DD RID: 67293 RVA: 0x00656D97 File Offset: 0x00654F97
		// (set) Token: 0x060106DE RID: 67294 RVA: 0x00656D9F File Offset: 0x00654F9F
		[XmlAttribute]
		public string SolutionHash
		{
			get
			{
				return this.solutionHashField;
			}
			set
			{
				this.solutionHashField = value;
			}
		}

		// Token: 0x17005169 RID: 20841
		// (get) Token: 0x060106DF RID: 67295 RVA: 0x00656DA8 File Offset: 0x00654FA8
		// (set) Token: 0x060106E0 RID: 67296 RVA: 0x00656DB0 File Offset: 0x00654FB0
		[XmlAttribute]
		public string SolutionLevel
		{
			get
			{
				return this.solutionLevelField;
			}
			set
			{
				this.solutionLevelField = value;
			}
		}

		// Token: 0x1700516A RID: 20842
		// (get) Token: 0x060106E1 RID: 67297 RVA: 0x00656DB9 File Offset: 0x00654FB9
		// (set) Token: 0x060106E2 RID: 67298 RVA: 0x00656DC1 File Offset: 0x00654FC1
		[XmlAttribute]
		public string FeatureDefinitionScope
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

		// Token: 0x1700516B RID: 20843
		// (get) Token: 0x060106E3 RID: 67299 RVA: 0x00656DCA File Offset: 0x00654FCA
		// (set) Token: 0x060106E4 RID: 67300 RVA: 0x00656DD2 File Offset: 0x00654FD2
		[XmlAttribute]
		public bool HasAssemblies
		{
			get
			{
				return this.hasAssembliesField;
			}
			set
			{
				this.hasAssembliesField = value;
			}
		}

		// Token: 0x1700516C RID: 20844
		// (get) Token: 0x060106E5 RID: 67301 RVA: 0x00656DDB File Offset: 0x00654FDB
		// (set) Token: 0x060106E6 RID: 67302 RVA: 0x00656DE3 File Offset: 0x00654FE3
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

		// Token: 0x0400A7EB RID: 42987
		private SPUserSolutionFile[] solutionFilesField;

		// Token: 0x0400A7EC RID: 42988
		private string solutionNameField;

		// Token: 0x0400A7ED RID: 42989
		private string wSPFileField;

		// Token: 0x0400A7EE RID: 42990
		private string webPartDataFileField;

		// Token: 0x0400A7EF RID: 42991
		private string solutionIdField;

		// Token: 0x0400A7F0 RID: 42992
		private string solutionHashField;

		// Token: 0x0400A7F1 RID: 42993
		private string solutionLevelField;

		// Token: 0x0400A7F2 RID: 42994
		private string featureDefinitionScopeField;

		// Token: 0x0400A7F3 RID: 42995
		private bool hasAssembliesField;

		// Token: 0x0400A7F4 RID: 42996
		private string flagsField;
	}
}

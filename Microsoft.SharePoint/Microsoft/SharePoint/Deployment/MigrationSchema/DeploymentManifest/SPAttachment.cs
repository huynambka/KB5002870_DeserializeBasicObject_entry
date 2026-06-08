using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200192E RID: 6446
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPAttachment
	{
		// Token: 0x17004F93 RID: 20371
		// (get) Token: 0x06010303 RID: 66307 RVA: 0x00654CC7 File Offset: 0x00652EC7
		// (set) Token: 0x06010304 RID: 66308 RVA: 0x00654CCF File Offset: 0x00652ECF
		[XmlArrayItem("Property", IsNullable = false)]
		public DictionaryEntry[] Properties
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

		// Token: 0x17004F94 RID: 20372
		// (get) Token: 0x06010305 RID: 66309 RVA: 0x00654CD8 File Offset: 0x00652ED8
		// (set) Token: 0x06010306 RID: 66310 RVA: 0x00654CE0 File Offset: 0x00652EE0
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

		// Token: 0x17004F95 RID: 20373
		// (get) Token: 0x06010307 RID: 66311 RVA: 0x00654CE9 File Offset: 0x00652EE9
		// (set) Token: 0x06010308 RID: 66312 RVA: 0x00654CF1 File Offset: 0x00652EF1
		[XmlAttribute]
		public string DirName
		{
			get
			{
				return this.dirNameField;
			}
			set
			{
				this.dirNameField = value;
			}
		}

		// Token: 0x17004F96 RID: 20374
		// (get) Token: 0x06010309 RID: 66313 RVA: 0x00654CFA File Offset: 0x00652EFA
		// (set) Token: 0x0601030A RID: 66314 RVA: 0x00654D02 File Offset: 0x00652F02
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

		// Token: 0x17004F97 RID: 20375
		// (get) Token: 0x0601030B RID: 66315 RVA: 0x00654D0B File Offset: 0x00652F0B
		// (set) Token: 0x0601030C RID: 66316 RVA: 0x00654D13 File Offset: 0x00652F13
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

		// Token: 0x17004F98 RID: 20376
		// (get) Token: 0x0601030D RID: 66317 RVA: 0x00654D1C File Offset: 0x00652F1C
		// (set) Token: 0x0601030E RID: 66318 RVA: 0x00654D24 File Offset: 0x00652F24
		[XmlAttribute]
		public string ParentWebId
		{
			get
			{
				return this.parentWebIdField;
			}
			set
			{
				this.parentWebIdField = value;
			}
		}

		// Token: 0x17004F99 RID: 20377
		// (get) Token: 0x0601030F RID: 66319 RVA: 0x00654D2D File Offset: 0x00652F2D
		// (set) Token: 0x06010310 RID: 66320 RVA: 0x00654D35 File Offset: 0x00652F35
		[XmlAttribute]
		public string FileValue
		{
			get
			{
				return this.fileValueField;
			}
			set
			{
				this.fileValueField = value;
			}
		}

		// Token: 0x17004F9A RID: 20378
		// (get) Token: 0x06010311 RID: 66321 RVA: 0x00654D3E File Offset: 0x00652F3E
		// (set) Token: 0x06010312 RID: 66322 RVA: 0x00654D46 File Offset: 0x00652F46
		[XmlAttribute]
		public string MetaInfo
		{
			get
			{
				return this.metaInfoField;
			}
			set
			{
				this.metaInfoField = value;
			}
		}

		// Token: 0x17004F9B RID: 20379
		// (get) Token: 0x06010313 RID: 66323 RVA: 0x00654D4F File Offset: 0x00652F4F
		// (set) Token: 0x06010314 RID: 66324 RVA: 0x00654D57 File Offset: 0x00652F57
		[XmlAttribute]
		public string Author
		{
			get
			{
				return this.authorField;
			}
			set
			{
				this.authorField = value;
			}
		}

		// Token: 0x17004F9C RID: 20380
		// (get) Token: 0x06010315 RID: 66325 RVA: 0x00654D60 File Offset: 0x00652F60
		// (set) Token: 0x06010316 RID: 66326 RVA: 0x00654D68 File Offset: 0x00652F68
		[XmlAttribute]
		public string ModifiedBy
		{
			get
			{
				return this.modifiedByField;
			}
			set
			{
				this.modifiedByField = value;
			}
		}

		// Token: 0x17004F9D RID: 20381
		// (get) Token: 0x06010317 RID: 66327 RVA: 0x00654D71 File Offset: 0x00652F71
		// (set) Token: 0x06010318 RID: 66328 RVA: 0x00654D79 File Offset: 0x00652F79
		[XmlAttribute]
		public DateTime TimeCreated
		{
			get
			{
				return this.timeCreatedField;
			}
			set
			{
				this.timeCreatedField = value;
			}
		}

		// Token: 0x17004F9E RID: 20382
		// (get) Token: 0x06010319 RID: 66329 RVA: 0x00654D82 File Offset: 0x00652F82
		// (set) Token: 0x0601031A RID: 66330 RVA: 0x00654D8A File Offset: 0x00652F8A
		[XmlIgnore]
		public bool TimeCreatedSpecified
		{
			get
			{
				return this.timeCreatedFieldSpecified;
			}
			set
			{
				this.timeCreatedFieldSpecified = value;
			}
		}

		// Token: 0x17004F9F RID: 20383
		// (get) Token: 0x0601031B RID: 66331 RVA: 0x00654D93 File Offset: 0x00652F93
		// (set) Token: 0x0601031C RID: 66332 RVA: 0x00654D9B File Offset: 0x00652F9B
		[XmlAttribute]
		public DateTime TimeLastModified
		{
			get
			{
				return this.timeLastModifiedField;
			}
			set
			{
				this.timeLastModifiedField = value;
			}
		}

		// Token: 0x17004FA0 RID: 20384
		// (get) Token: 0x0601031D RID: 66333 RVA: 0x00654DA4 File Offset: 0x00652FA4
		// (set) Token: 0x0601031E RID: 66334 RVA: 0x00654DAC File Offset: 0x00652FAC
		[XmlIgnore]
		public bool TimeLastModifiedSpecified
		{
			get
			{
				return this.timeLastModifiedFieldSpecified;
			}
			set
			{
				this.timeLastModifiedFieldSpecified = value;
			}
		}

		// Token: 0x17004FA1 RID: 20385
		// (get) Token: 0x0601031F RID: 66335 RVA: 0x00654DB5 File Offset: 0x00652FB5
		// (set) Token: 0x06010320 RID: 66336 RVA: 0x00654DBD File Offset: 0x00652FBD
		[XmlAttribute]
		public string FailureMessage
		{
			get
			{
				return this.failureMessageField;
			}
			set
			{
				this.failureMessageField = value;
			}
		}

		// Token: 0x0400A56A RID: 42346
		private DictionaryEntry[] propertiesField;

		// Token: 0x0400A56B RID: 42347
		private string nameField;

		// Token: 0x0400A56C RID: 42348
		private string dirNameField;

		// Token: 0x0400A56D RID: 42349
		private string urlField;

		// Token: 0x0400A56E RID: 42350
		private string idField;

		// Token: 0x0400A56F RID: 42351
		private string parentWebIdField;

		// Token: 0x0400A570 RID: 42352
		private string fileValueField;

		// Token: 0x0400A571 RID: 42353
		private string metaInfoField;

		// Token: 0x0400A572 RID: 42354
		private string authorField;

		// Token: 0x0400A573 RID: 42355
		private string modifiedByField;

		// Token: 0x0400A574 RID: 42356
		private DateTime timeCreatedField;

		// Token: 0x0400A575 RID: 42357
		private bool timeCreatedFieldSpecified;

		// Token: 0x0400A576 RID: 42358
		private DateTime timeLastModifiedField;

		// Token: 0x0400A577 RID: 42359
		private bool timeLastModifiedFieldSpecified;

		// Token: 0x0400A578 RID: 42360
		private string failureMessageField;
	}
}

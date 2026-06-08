using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001939 RID: 6457
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPLink
	{
		// Token: 0x17004FC2 RID: 20418
		// (get) Token: 0x06010367 RID: 66407 RVA: 0x00655024 File Offset: 0x00653224
		// (set) Token: 0x06010368 RID: 66408 RVA: 0x0065502C File Offset: 0x0065322C
		[XmlAttribute]
		public string TargetId
		{
			get
			{
				return this.targetIdField;
			}
			set
			{
				this.targetIdField = value;
			}
		}

		// Token: 0x17004FC3 RID: 20419
		// (get) Token: 0x06010369 RID: 66409 RVA: 0x00655035 File Offset: 0x00653235
		// (set) Token: 0x0601036A RID: 66410 RVA: 0x0065503D File Offset: 0x0065323D
		[XmlAttribute]
		public string TargetUrl
		{
			get
			{
				return this.targetUrlField;
			}
			set
			{
				this.targetUrlField = value;
			}
		}

		// Token: 0x17004FC4 RID: 20420
		// (get) Token: 0x0601036B RID: 66411 RVA: 0x00655046 File Offset: 0x00653246
		// (set) Token: 0x0601036C RID: 66412 RVA: 0x0065504E File Offset: 0x0065324E
		[XmlAttribute]
		public bool IsDirty
		{
			get
			{
				return this.isDirtyField;
			}
			set
			{
				this.isDirtyField = value;
			}
		}

		// Token: 0x17004FC5 RID: 20421
		// (get) Token: 0x0601036D RID: 66413 RVA: 0x00655057 File Offset: 0x00653257
		// (set) Token: 0x0601036E RID: 66414 RVA: 0x0065505F File Offset: 0x0065325F
		[XmlAttribute]
		public string WebPartId
		{
			get
			{
				return this.webPartIdField;
			}
			set
			{
				this.webPartIdField = value;
			}
		}

		// Token: 0x17004FC6 RID: 20422
		// (get) Token: 0x0601036F RID: 66415 RVA: 0x00655068 File Offset: 0x00653268
		// (set) Token: 0x06010370 RID: 66416 RVA: 0x00655070 File Offset: 0x00653270
		[XmlAttribute]
		public int LinkNumber
		{
			get
			{
				return this.linkNumberField;
			}
			set
			{
				this.linkNumberField = value;
			}
		}

		// Token: 0x17004FC7 RID: 20423
		// (get) Token: 0x06010371 RID: 66417 RVA: 0x00655079 File Offset: 0x00653279
		// (set) Token: 0x06010372 RID: 66418 RVA: 0x00655081 File Offset: 0x00653281
		[XmlIgnore]
		public bool LinkNumberSpecified
		{
			get
			{
				return this.linkNumberFieldSpecified;
			}
			set
			{
				this.linkNumberFieldSpecified = value;
			}
		}

		// Token: 0x17004FC8 RID: 20424
		// (get) Token: 0x06010373 RID: 66419 RVA: 0x0065508A File Offset: 0x0065328A
		// (set) Token: 0x06010374 RID: 66420 RVA: 0x00655092 File Offset: 0x00653292
		[XmlAttribute]
		public byte Type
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

		// Token: 0x17004FC9 RID: 20425
		// (get) Token: 0x06010375 RID: 66421 RVA: 0x0065509B File Offset: 0x0065329B
		// (set) Token: 0x06010376 RID: 66422 RVA: 0x006550A3 File Offset: 0x006532A3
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

		// Token: 0x17004FCA RID: 20426
		// (get) Token: 0x06010377 RID: 66423 RVA: 0x006550AC File Offset: 0x006532AC
		// (set) Token: 0x06010378 RID: 66424 RVA: 0x006550B4 File Offset: 0x006532B4
		[XmlAttribute]
		public byte Security
		{
			get
			{
				return this.securityField;
			}
			set
			{
				this.securityField = value;
			}
		}

		// Token: 0x17004FCB RID: 20427
		// (get) Token: 0x06010379 RID: 66425 RVA: 0x006550BD File Offset: 0x006532BD
		// (set) Token: 0x0601037A RID: 66426 RVA: 0x006550C5 File Offset: 0x006532C5
		[XmlIgnore]
		public bool SecuritySpecified
		{
			get
			{
				return this.securityFieldSpecified;
			}
			set
			{
				this.securityFieldSpecified = value;
			}
		}

		// Token: 0x17004FCC RID: 20428
		// (get) Token: 0x0601037B RID: 66427 RVA: 0x006550CE File Offset: 0x006532CE
		// (set) Token: 0x0601037C RID: 66428 RVA: 0x006550D6 File Offset: 0x006532D6
		[XmlAttribute]
		public byte Dynamic
		{
			get
			{
				return this.dynamicField;
			}
			set
			{
				this.dynamicField = value;
			}
		}

		// Token: 0x17004FCD RID: 20429
		// (get) Token: 0x0601037D RID: 66429 RVA: 0x006550DF File Offset: 0x006532DF
		// (set) Token: 0x0601037E RID: 66430 RVA: 0x006550E7 File Offset: 0x006532E7
		[XmlIgnore]
		public bool DynamicSpecified
		{
			get
			{
				return this.dynamicFieldSpecified;
			}
			set
			{
				this.dynamicFieldSpecified = value;
			}
		}

		// Token: 0x17004FCE RID: 20430
		// (get) Token: 0x0601037F RID: 66431 RVA: 0x006550F0 File Offset: 0x006532F0
		// (set) Token: 0x06010380 RID: 66432 RVA: 0x006550F8 File Offset: 0x006532F8
		[XmlAttribute]
		public bool ServerRel
		{
			get
			{
				return this.serverRelField;
			}
			set
			{
				this.serverRelField = value;
			}
		}

		// Token: 0x17004FCF RID: 20431
		// (get) Token: 0x06010381 RID: 66433 RVA: 0x00655101 File Offset: 0x00653301
		// (set) Token: 0x06010382 RID: 66434 RVA: 0x00655109 File Offset: 0x00653309
		[XmlIgnore]
		public bool ServerRelSpecified
		{
			get
			{
				return this.serverRelFieldSpecified;
			}
			set
			{
				this.serverRelFieldSpecified = value;
			}
		}

		// Token: 0x17004FD0 RID: 20432
		// (get) Token: 0x06010383 RID: 66435 RVA: 0x00655112 File Offset: 0x00653312
		// (set) Token: 0x06010384 RID: 66436 RVA: 0x0065511A File Offset: 0x0065331A
		[XmlAttribute]
		public byte Level
		{
			get
			{
				return this.levelField;
			}
			set
			{
				this.levelField = value;
			}
		}

		// Token: 0x17004FD1 RID: 20433
		// (get) Token: 0x06010385 RID: 66437 RVA: 0x00655123 File Offset: 0x00653323
		// (set) Token: 0x06010386 RID: 66438 RVA: 0x0065512B File Offset: 0x0065332B
		[XmlIgnore]
		public bool LevelSpecified
		{
			get
			{
				return this.levelFieldSpecified;
			}
			set
			{
				this.levelFieldSpecified = value;
			}
		}

		// Token: 0x17004FD2 RID: 20434
		// (get) Token: 0x06010387 RID: 66439 RVA: 0x00655134 File Offset: 0x00653334
		// (set) Token: 0x06010388 RID: 66440 RVA: 0x0065513C File Offset: 0x0065333C
		[XmlAttribute]
		public string Search
		{
			get
			{
				return this.searchField;
			}
			set
			{
				this.searchField = value;
			}
		}

		// Token: 0x0400A5F9 RID: 42489
		private string targetIdField;

		// Token: 0x0400A5FA RID: 42490
		private string targetUrlField;

		// Token: 0x0400A5FB RID: 42491
		private bool isDirtyField;

		// Token: 0x0400A5FC RID: 42492
		private string webPartIdField;

		// Token: 0x0400A5FD RID: 42493
		private int linkNumberField;

		// Token: 0x0400A5FE RID: 42494
		private bool linkNumberFieldSpecified;

		// Token: 0x0400A5FF RID: 42495
		private byte typeField;

		// Token: 0x0400A600 RID: 42496
		private bool typeFieldSpecified;

		// Token: 0x0400A601 RID: 42497
		private byte securityField;

		// Token: 0x0400A602 RID: 42498
		private bool securityFieldSpecified;

		// Token: 0x0400A603 RID: 42499
		private byte dynamicField;

		// Token: 0x0400A604 RID: 42500
		private bool dynamicFieldSpecified;

		// Token: 0x0400A605 RID: 42501
		private bool serverRelField;

		// Token: 0x0400A606 RID: 42502
		private bool serverRelFieldSpecified;

		// Token: 0x0400A607 RID: 42503
		private byte levelField;

		// Token: 0x0400A608 RID: 42504
		private bool levelFieldSpecified;

		// Token: 0x0400A609 RID: 42505
		private string searchField;
	}
}

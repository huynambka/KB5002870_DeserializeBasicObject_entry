using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200193C RID: 6460
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPFileVersionEvent
	{
		// Token: 0x17004FD3 RID: 20435
		// (get) Token: 0x0601038A RID: 66442 RVA: 0x0065514D File Offset: 0x0065334D
		// (set) Token: 0x0601038B RID: 66443 RVA: 0x00655155 File Offset: 0x00653355
		[XmlAttribute]
		public int Id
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

		// Token: 0x17004FD4 RID: 20436
		// (get) Token: 0x0601038C RID: 66444 RVA: 0x0065515E File Offset: 0x0065335E
		// (set) Token: 0x0601038D RID: 66445 RVA: 0x00655166 File Offset: 0x00653366
		[XmlIgnore]
		public bool IdSpecified
		{
			get
			{
				return this.idFieldSpecified;
			}
			set
			{
				this.idFieldSpecified = value;
			}
		}

		// Token: 0x17004FD5 RID: 20437
		// (get) Token: 0x0601038E RID: 66446 RVA: 0x0065516F File Offset: 0x0065336F
		// (set) Token: 0x0601038F RID: 66447 RVA: 0x00655177 File Offset: 0x00653377
		[XmlAttribute]
		public int UIVersion
		{
			get
			{
				return this.uIVersionField;
			}
			set
			{
				this.uIVersionField = value;
			}
		}

		// Token: 0x17004FD6 RID: 20438
		// (get) Token: 0x06010390 RID: 66448 RVA: 0x00655180 File Offset: 0x00653380
		// (set) Token: 0x06010391 RID: 66449 RVA: 0x00655188 File Offset: 0x00653388
		[XmlIgnore]
		public bool UIVersionSpecified
		{
			get
			{
				return this.uIVersionFieldSpecified;
			}
			set
			{
				this.uIVersionFieldSpecified = value;
			}
		}

		// Token: 0x17004FD7 RID: 20439
		// (get) Token: 0x06010392 RID: 66450 RVA: 0x00655191 File Offset: 0x00653391
		// (set) Token: 0x06010393 RID: 66451 RVA: 0x00655199 File Offset: 0x00653399
		[XmlAttribute]
		public int Type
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

		// Token: 0x17004FD8 RID: 20440
		// (get) Token: 0x06010394 RID: 66452 RVA: 0x006551A2 File Offset: 0x006533A2
		// (set) Token: 0x06010395 RID: 66453 RVA: 0x006551AA File Offset: 0x006533AA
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

		// Token: 0x17004FD9 RID: 20441
		// (get) Token: 0x06010396 RID: 66454 RVA: 0x006551B3 File Offset: 0x006533B3
		// (set) Token: 0x06010397 RID: 66455 RVA: 0x006551BB File Offset: 0x006533BB
		[XmlAttribute]
		public DateTime Time
		{
			get
			{
				return this.timeField;
			}
			set
			{
				this.timeField = value;
			}
		}

		// Token: 0x17004FDA RID: 20442
		// (get) Token: 0x06010398 RID: 66456 RVA: 0x006551C4 File Offset: 0x006533C4
		// (set) Token: 0x06010399 RID: 66457 RVA: 0x006551CC File Offset: 0x006533CC
		[XmlIgnore]
		public bool TimeSpecified
		{
			get
			{
				return this.timeFieldSpecified;
			}
			set
			{
				this.timeFieldSpecified = value;
			}
		}

		// Token: 0x17004FDB RID: 20443
		// (get) Token: 0x0601039A RID: 66458 RVA: 0x006551D5 File Offset: 0x006533D5
		// (set) Token: 0x0601039B RID: 66459 RVA: 0x006551DD File Offset: 0x006533DD
		[XmlAttribute]
		public int UserId
		{
			get
			{
				return this.userIdField;
			}
			set
			{
				this.userIdField = value;
			}
		}

		// Token: 0x17004FDC RID: 20444
		// (get) Token: 0x0601039C RID: 66460 RVA: 0x006551E6 File Offset: 0x006533E6
		// (set) Token: 0x0601039D RID: 66461 RVA: 0x006551EE File Offset: 0x006533EE
		[XmlIgnore]
		public bool UserIdSpecified
		{
			get
			{
				return this.userIdFieldSpecified;
			}
			set
			{
				this.userIdFieldSpecified = value;
			}
		}

		// Token: 0x0400A614 RID: 42516
		private int idField;

		// Token: 0x0400A615 RID: 42517
		private bool idFieldSpecified;

		// Token: 0x0400A616 RID: 42518
		private int uIVersionField;

		// Token: 0x0400A617 RID: 42519
		private bool uIVersionFieldSpecified;

		// Token: 0x0400A618 RID: 42520
		private int typeField;

		// Token: 0x0400A619 RID: 42521
		private bool typeFieldSpecified;

		// Token: 0x0400A61A RID: 42522
		private DateTime timeField;

		// Token: 0x0400A61B RID: 42523
		private bool timeFieldSpecified;

		// Token: 0x0400A61C RID: 42524
		private int userIdField;

		// Token: 0x0400A61D RID: 42525
		private bool userIdFieldSpecified;
	}
}

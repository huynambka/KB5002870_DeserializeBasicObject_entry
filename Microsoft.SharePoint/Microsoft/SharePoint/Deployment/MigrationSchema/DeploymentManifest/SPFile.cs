using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200193D RID: 6461
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[Serializable]
	public class SPFile
	{
		// Token: 0x0601039F RID: 66463 RVA: 0x006551FF File Offset: 0x006533FF
		public SPFile()
		{
			this.versionField = "1.0";
			this.setupPathVersionField = 15;
		}

		// Token: 0x17004FDD RID: 20445
		// (get) Token: 0x060103A0 RID: 66464 RVA: 0x0065521A File Offset: 0x0065341A
		// (set) Token: 0x060103A1 RID: 66465 RVA: 0x00655222 File Offset: 0x00653422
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

		// Token: 0x17004FDE RID: 20446
		// (get) Token: 0x060103A2 RID: 66466 RVA: 0x0065522B File Offset: 0x0065342B
		// (set) Token: 0x060103A3 RID: 66467 RVA: 0x00655233 File Offset: 0x00653433
		[XmlArrayItem("File", IsNullable = false)]
		public SPFile[] Versions
		{
			get
			{
				return this.versionsField;
			}
			set
			{
				this.versionsField = value;
			}
		}

		// Token: 0x17004FDF RID: 20447
		// (get) Token: 0x060103A4 RID: 66468 RVA: 0x0065523C File Offset: 0x0065343C
		// (set) Token: 0x060103A5 RID: 66469 RVA: 0x00655244 File Offset: 0x00653444
		[XmlArrayItem("WebPart", IsNullable = false)]
		public SPWebPart[] WebParts
		{
			get
			{
				return this.webPartsField;
			}
			set
			{
				this.webPartsField = value;
			}
		}

		// Token: 0x17004FE0 RID: 20448
		// (get) Token: 0x060103A6 RID: 66470 RVA: 0x0065524D File Offset: 0x0065344D
		// (set) Token: 0x060103A7 RID: 66471 RVA: 0x00655255 File Offset: 0x00653455
		[XmlArrayItem("Personalization", IsNullable = false)]
		public SPPersonalization[] Personalizations
		{
			get
			{
				return this.personalizationsField;
			}
			set
			{
				this.personalizationsField = value;
			}
		}

		// Token: 0x17004FE1 RID: 20449
		// (get) Token: 0x060103A8 RID: 66472 RVA: 0x0065525E File Offset: 0x0065345E
		// (set) Token: 0x060103A9 RID: 66473 RVA: 0x00655266 File Offset: 0x00653466
		[XmlArrayItem("Link", IsNullable = false)]
		public SPLink[] Links
		{
			get
			{
				return this.linksField;
			}
			set
			{
				this.linksField = value;
			}
		}

		// Token: 0x17004FE2 RID: 20450
		// (get) Token: 0x060103AA RID: 66474 RVA: 0x0065526F File Offset: 0x0065346F
		// (set) Token: 0x060103AB RID: 66475 RVA: 0x00655277 File Offset: 0x00653477
		[XmlArrayItem("EventReceiver", IsNullable = false)]
		public SPEventReceiverDefinition[] EventReceivers
		{
			get
			{
				return this.eventReceiversField;
			}
			set
			{
				this.eventReceiversField = value;
			}
		}

		// Token: 0x17004FE3 RID: 20451
		// (get) Token: 0x060103AC RID: 66476 RVA: 0x00655280 File Offset: 0x00653480
		// (set) Token: 0x060103AD RID: 66477 RVA: 0x00655288 File Offset: 0x00653488
		[XmlArrayItem("VersionEvent", IsNullable = false)]
		public SPFileVersionEvent[] VersionEvents
		{
			get
			{
				return this.versionEventsField;
			}
			set
			{
				this.versionEventsField = value;
			}
		}

		// Token: 0x17004FE4 RID: 20452
		// (get) Token: 0x060103AE RID: 66478 RVA: 0x00655291 File Offset: 0x00653491
		// (set) Token: 0x060103AF RID: 66479 RVA: 0x00655299 File Offset: 0x00653499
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

		// Token: 0x17004FE5 RID: 20453
		// (get) Token: 0x060103B0 RID: 66480 RVA: 0x006552A2 File Offset: 0x006534A2
		// (set) Token: 0x060103B1 RID: 66481 RVA: 0x006552AA File Offset: 0x006534AA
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

		// Token: 0x17004FE6 RID: 20454
		// (get) Token: 0x060103B2 RID: 66482 RVA: 0x006552B3 File Offset: 0x006534B3
		// (set) Token: 0x060103B3 RID: 66483 RVA: 0x006552BB File Offset: 0x006534BB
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

		// Token: 0x17004FE7 RID: 20455
		// (get) Token: 0x060103B4 RID: 66484 RVA: 0x006552C4 File Offset: 0x006534C4
		// (set) Token: 0x060103B5 RID: 66485 RVA: 0x006552CC File Offset: 0x006534CC
		[XmlAttribute]
		public int ListItemIntId
		{
			get
			{
				return this.listItemIntIdField;
			}
			set
			{
				this.listItemIntIdField = value;
			}
		}

		// Token: 0x17004FE8 RID: 20456
		// (get) Token: 0x060103B6 RID: 66486 RVA: 0x006552D5 File Offset: 0x006534D5
		// (set) Token: 0x060103B7 RID: 66487 RVA: 0x006552DD File Offset: 0x006534DD
		[XmlIgnore]
		public bool ListItemIntIdSpecified
		{
			get
			{
				return this.listItemIntIdFieldSpecified;
			}
			set
			{
				this.listItemIntIdFieldSpecified = value;
			}
		}

		// Token: 0x17004FE9 RID: 20457
		// (get) Token: 0x060103B8 RID: 66488 RVA: 0x006552E6 File Offset: 0x006534E6
		// (set) Token: 0x060103B9 RID: 66489 RVA: 0x006552EE File Offset: 0x006534EE
		[XmlAttribute]
		public bool InDocumentLibrary
		{
			get
			{
				return this.inDocumentLibraryField;
			}
			set
			{
				this.inDocumentLibraryField = value;
			}
		}

		// Token: 0x17004FEA RID: 20458
		// (get) Token: 0x060103BA RID: 66490 RVA: 0x006552F7 File Offset: 0x006534F7
		// (set) Token: 0x060103BB RID: 66491 RVA: 0x006552FF File Offset: 0x006534FF
		[XmlIgnore]
		public bool InDocumentLibrarySpecified
		{
			get
			{
				return this.inDocumentLibraryFieldSpecified;
			}
			set
			{
				this.inDocumentLibraryFieldSpecified = value;
			}
		}

		// Token: 0x17004FEB RID: 20459
		// (get) Token: 0x060103BC RID: 66492 RVA: 0x00655308 File Offset: 0x00653508
		// (set) Token: 0x060103BD RID: 66493 RVA: 0x00655310 File Offset: 0x00653510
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

		// Token: 0x17004FEC RID: 20460
		// (get) Token: 0x060103BE RID: 66494 RVA: 0x00655319 File Offset: 0x00653519
		// (set) Token: 0x060103BF RID: 66495 RVA: 0x00655321 File Offset: 0x00653521
		[XmlAttribute]
		public string ParentWebUrl
		{
			get
			{
				return this.parentWebUrlField;
			}
			set
			{
				this.parentWebUrlField = value;
			}
		}

		// Token: 0x17004FED RID: 20461
		// (get) Token: 0x060103C0 RID: 66496 RVA: 0x0065532A File Offset: 0x0065352A
		// (set) Token: 0x060103C1 RID: 66497 RVA: 0x00655332 File Offset: 0x00653532
		[XmlAttribute]
		public string ParentId
		{
			get
			{
				return this.parentIdField;
			}
			set
			{
				this.parentIdField = value;
			}
		}

		// Token: 0x17004FEE RID: 20462
		// (get) Token: 0x060103C2 RID: 66498 RVA: 0x0065533B File Offset: 0x0065353B
		// (set) Token: 0x060103C3 RID: 66499 RVA: 0x00655343 File Offset: 0x00653543
		[XmlAttribute]
		public string ListId
		{
			get
			{
				return this.listIdField;
			}
			set
			{
				this.listIdField = value;
			}
		}

		// Token: 0x17004FEF RID: 20463
		// (get) Token: 0x060103C4 RID: 66500 RVA: 0x0065534C File Offset: 0x0065354C
		// (set) Token: 0x060103C5 RID: 66501 RVA: 0x00655354 File Offset: 0x00653554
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

		// Token: 0x17004FF0 RID: 20464
		// (get) Token: 0x060103C6 RID: 66502 RVA: 0x0065535D File Offset: 0x0065355D
		// (set) Token: 0x060103C7 RID: 66503 RVA: 0x00655365 File Offset: 0x00653565
		[XmlAttribute]
		public string CheckinComment
		{
			get
			{
				return this.checkinCommentField;
			}
			set
			{
				this.checkinCommentField = value;
			}
		}

		// Token: 0x17004FF1 RID: 20465
		// (get) Token: 0x060103C8 RID: 66504 RVA: 0x0065536E File Offset: 0x0065356E
		// (set) Token: 0x060103C9 RID: 66505 RVA: 0x00655376 File Offset: 0x00653576
		[DefaultValue("1.0")]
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

		// Token: 0x17004FF2 RID: 20466
		// (get) Token: 0x060103CA RID: 66506 RVA: 0x0065537F File Offset: 0x0065357F
		// (set) Token: 0x060103CB RID: 66507 RVA: 0x00655387 File Offset: 0x00653587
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

		// Token: 0x17004FF3 RID: 20467
		// (get) Token: 0x060103CC RID: 66508 RVA: 0x00655390 File Offset: 0x00653590
		// (set) Token: 0x060103CD RID: 66509 RVA: 0x00655398 File Offset: 0x00653598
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

		// Token: 0x17004FF4 RID: 20468
		// (get) Token: 0x060103CE RID: 66510 RVA: 0x006553A1 File Offset: 0x006535A1
		// (set) Token: 0x060103CF RID: 66511 RVA: 0x006553A9 File Offset: 0x006535A9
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

		// Token: 0x17004FF5 RID: 20469
		// (get) Token: 0x060103D0 RID: 66512 RVA: 0x006553B2 File Offset: 0x006535B2
		// (set) Token: 0x060103D1 RID: 66513 RVA: 0x006553BA File Offset: 0x006535BA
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

		// Token: 0x17004FF6 RID: 20470
		// (get) Token: 0x060103D2 RID: 66514 RVA: 0x006553C3 File Offset: 0x006535C3
		// (set) Token: 0x060103D3 RID: 66515 RVA: 0x006553CB File Offset: 0x006535CB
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

		// Token: 0x17004FF7 RID: 20471
		// (get) Token: 0x060103D4 RID: 66516 RVA: 0x006553D4 File Offset: 0x006535D4
		// (set) Token: 0x060103D5 RID: 66517 RVA: 0x006553DC File Offset: 0x006535DC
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

		// Token: 0x17004FF8 RID: 20472
		// (get) Token: 0x060103D6 RID: 66518 RVA: 0x006553E5 File Offset: 0x006535E5
		// (set) Token: 0x060103D7 RID: 66519 RVA: 0x006553ED File Offset: 0x006535ED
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

		// Token: 0x17004FF9 RID: 20473
		// (get) Token: 0x060103D8 RID: 66520 RVA: 0x006553F6 File Offset: 0x006535F6
		// (set) Token: 0x060103D9 RID: 66521 RVA: 0x006553FE File Offset: 0x006535FE
		[XmlAttribute]
		public bool IsGhosted
		{
			get
			{
				return this.isGhostedField;
			}
			set
			{
				this.isGhostedField = value;
			}
		}

		// Token: 0x17004FFA RID: 20474
		// (get) Token: 0x060103DA RID: 66522 RVA: 0x00655407 File Offset: 0x00653607
		// (set) Token: 0x060103DB RID: 66523 RVA: 0x0065540F File Offset: 0x0065360F
		[XmlIgnore]
		public bool IsGhostedSpecified
		{
			get
			{
				return this.isGhostedFieldSpecified;
			}
			set
			{
				this.isGhostedFieldSpecified = value;
			}
		}

		// Token: 0x17004FFB RID: 20475
		// (get) Token: 0x060103DC RID: 66524 RVA: 0x00655418 File Offset: 0x00653618
		// (set) Token: 0x060103DD RID: 66525 RVA: 0x00655420 File Offset: 0x00653620
		[XmlAttribute]
		public string SetupPath
		{
			get
			{
				return this.setupPathField;
			}
			set
			{
				this.setupPathField = value;
			}
		}

		// Token: 0x17004FFC RID: 20476
		// (get) Token: 0x060103DE RID: 66526 RVA: 0x00655429 File Offset: 0x00653629
		// (set) Token: 0x060103DF RID: 66527 RVA: 0x00655431 File Offset: 0x00653631
		[XmlAttribute]
		public string SetupPathUser
		{
			get
			{
				return this.setupPathUserField;
			}
			set
			{
				this.setupPathUserField = value;
			}
		}

		// Token: 0x17004FFD RID: 20477
		// (get) Token: 0x060103E0 RID: 66528 RVA: 0x0065543A File Offset: 0x0065363A
		// (set) Token: 0x060103E1 RID: 66529 RVA: 0x00655442 File Offset: 0x00653642
		[DefaultValue(typeof(sbyte), "15")]
		[XmlAttribute]
		public sbyte SetupPathVersion
		{
			get
			{
				return this.setupPathVersionField;
			}
			set
			{
				this.setupPathVersionField = value;
			}
		}

		// Token: 0x17004FFE RID: 20478
		// (get) Token: 0x060103E2 RID: 66530 RVA: 0x0065544B File Offset: 0x0065364B
		// (set) Token: 0x060103E3 RID: 66531 RVA: 0x00655453 File Offset: 0x00653653
		[XmlAttribute]
		public string MD5Hash
		{
			get
			{
				return this.mD5HashField;
			}
			set
			{
				this.mD5HashField = value;
			}
		}

		// Token: 0x17004FFF RID: 20479
		// (get) Token: 0x060103E4 RID: 66532 RVA: 0x0065545C File Offset: 0x0065365C
		// (set) Token: 0x060103E5 RID: 66533 RVA: 0x00655464 File Offset: 0x00653664
		[XmlAttribute]
		public string InitializationVector
		{
			get
			{
				return this.initializationVectorField;
			}
			set
			{
				this.initializationVectorField = value;
			}
		}

		// Token: 0x17005000 RID: 20480
		// (get) Token: 0x060103E6 RID: 66534 RVA: 0x0065546D File Offset: 0x0065366D
		// (set) Token: 0x060103E7 RID: 66535 RVA: 0x00655475 File Offset: 0x00653675
		[XmlAttribute]
		public bool NoExecute
		{
			get
			{
				return this.noExecuteField;
			}
			set
			{
				this.noExecuteField = value;
			}
		}

		// Token: 0x17005001 RID: 20481
		// (get) Token: 0x060103E8 RID: 66536 RVA: 0x0065547E File Offset: 0x0065367E
		// (set) Token: 0x060103E9 RID: 66537 RVA: 0x00655486 File Offset: 0x00653686
		[XmlIgnore]
		public bool NoExecuteSpecified
		{
			get
			{
				return this.noExecuteFieldSpecified;
			}
			set
			{
				this.noExecuteFieldSpecified = value;
			}
		}

		// Token: 0x17005002 RID: 20482
		// (get) Token: 0x060103EA RID: 66538 RVA: 0x0065548F File Offset: 0x0065368F
		// (set) Token: 0x060103EB RID: 66539 RVA: 0x00655497 File Offset: 0x00653697
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x060103EC RID: 66540 RVA: 0x006554A0 File Offset: 0x006536A0
		public static explicit operator SPFile(SPGenericObject v)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400A61E RID: 42526
		private DictionaryEntry[] propertiesField;

		// Token: 0x0400A61F RID: 42527
		private SPFile[] versionsField;

		// Token: 0x0400A620 RID: 42528
		private SPWebPart[] webPartsField;

		// Token: 0x0400A621 RID: 42529
		private SPPersonalization[] personalizationsField;

		// Token: 0x0400A622 RID: 42530
		private SPLink[] linksField;

		// Token: 0x0400A623 RID: 42531
		private SPEventReceiverDefinition[] eventReceiversField;

		// Token: 0x0400A624 RID: 42532
		private SPFileVersionEvent[] versionEventsField;

		// Token: 0x0400A625 RID: 42533
		private string nameField;

		// Token: 0x0400A626 RID: 42534
		private string idField;

		// Token: 0x0400A627 RID: 42535
		private string urlField;

		// Token: 0x0400A628 RID: 42536
		private int listItemIntIdField;

		// Token: 0x0400A629 RID: 42537
		private bool listItemIntIdFieldSpecified;

		// Token: 0x0400A62A RID: 42538
		private bool inDocumentLibraryField;

		// Token: 0x0400A62B RID: 42539
		private bool inDocumentLibraryFieldSpecified;

		// Token: 0x0400A62C RID: 42540
		private string parentWebIdField;

		// Token: 0x0400A62D RID: 42541
		private string parentWebUrlField;

		// Token: 0x0400A62E RID: 42542
		private string parentIdField;

		// Token: 0x0400A62F RID: 42543
		private string listIdField;

		// Token: 0x0400A630 RID: 42544
		private string fileValueField;

		// Token: 0x0400A631 RID: 42545
		private string checkinCommentField;

		// Token: 0x0400A632 RID: 42546
		private string versionField;

		// Token: 0x0400A633 RID: 42547
		private string authorField;

		// Token: 0x0400A634 RID: 42548
		private string modifiedByField;

		// Token: 0x0400A635 RID: 42549
		private DateTime timeCreatedField;

		// Token: 0x0400A636 RID: 42550
		private bool timeCreatedFieldSpecified;

		// Token: 0x0400A637 RID: 42551
		private DateTime timeLastModifiedField;

		// Token: 0x0400A638 RID: 42552
		private bool timeLastModifiedFieldSpecified;

		// Token: 0x0400A639 RID: 42553
		private string failureMessageField;

		// Token: 0x0400A63A RID: 42554
		private bool isGhostedField;

		// Token: 0x0400A63B RID: 42555
		private bool isGhostedFieldSpecified;

		// Token: 0x0400A63C RID: 42556
		private string setupPathField;

		// Token: 0x0400A63D RID: 42557
		private string setupPathUserField;

		// Token: 0x0400A63E RID: 42558
		private sbyte setupPathVersionField;

		// Token: 0x0400A63F RID: 42559
		private string mD5HashField;

		// Token: 0x0400A640 RID: 42560
		private string initializationVectorField;

		// Token: 0x0400A641 RID: 42561
		private bool noExecuteField;

		// Token: 0x0400A642 RID: 42562
		private bool noExecuteFieldSpecified;

		// Token: 0x0400A643 RID: 42563
		private XmlAttribute[] anyAttrField;
	}
}

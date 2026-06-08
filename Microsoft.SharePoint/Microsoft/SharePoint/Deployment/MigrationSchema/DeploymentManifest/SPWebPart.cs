using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200193E RID: 6462
	[DebuggerStepThrough]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[Serializable]
	public class SPWebPart
	{
		// Token: 0x17005003 RID: 20483
		// (get) Token: 0x060103ED RID: 66541 RVA: 0x006554A7 File Offset: 0x006536A7
		// (set) Token: 0x060103EE RID: 66542 RVA: 0x006554AF File Offset: 0x006536AF
		[XmlElement("ViewBody", typeof(object))]
		[XmlElement("RowLimit", typeof(object))]
		[XmlElement("View", typeof(object))]
		[XmlElement("ViewBidiHeader", typeof(object))]
		[XmlElement("Aggregations", typeof(object))]
		[XmlElement("ViewData", typeof(object))]
		[XmlElement("ViewEmpty", typeof(object))]
		[XmlElement("ViewFields", typeof(SPFieldLinkCollection))]
		[XmlElement("ViewFooter", typeof(object))]
		[XmlElement("ViewHeader", typeof(object))]
		[XmlElement("ViewStyle", typeof(object))]
		[XmlElement("WebParts", typeof(object))]
		[XmlElement("Xsl", typeof(object))]
		[XmlElement("XslLink", typeof(object))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("GroupByHeader", typeof(object))]
		[XmlElement("Query", typeof(object))]
		[XmlElement("RowLimitExceeded", typeof(object))]
		[XmlElement("Script", typeof(object))]
		[XmlElement("Toolbar", typeof(object))]
		[XmlElement("CalendarSettings", typeof(object))]
		[XmlElement("CalendarViewStyles", typeof(object))]
		[XmlElement("Formats", typeof(object))]
		[XmlElement("GroupByFooter", typeof(object))]
		[XmlElement("InlineEdit", typeof(object))]
		[XmlElement("JS", typeof(object))]
		[XmlElement("JSLink", typeof(object))]
		[XmlElement("Joins", typeof(object))]
		[XmlElement("List", typeof(object))]
		[XmlElement("ListFormBody", typeof(object))]
		[XmlElement("MetaData", typeof(object))]
		[XmlElement("Method", typeof(object))]
		[XmlElement("Mobile", typeof(object))]
		[XmlElement("MobileItemLimit", typeof(object))]
		[XmlElement("OpenApplicationExtension", typeof(object))]
		[XmlElement("PagedClientCallbackRowset", typeof(object))]
		[XmlElement("PagedRecurrenceRowset", typeof(object))]
		[XmlElement("PagedRowset", typeof(object))]
		[XmlElement("ParameterBindings", typeof(object))]
		[XmlElement("ProjectedFields", typeof(object))]
		public object[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17005004 RID: 20484
		// (get) Token: 0x060103EF RID: 66543 RVA: 0x006554B8 File Offset: 0x006536B8
		// (set) Token: 0x060103F0 RID: 66544 RVA: 0x006554C0 File Offset: 0x006536C0
		[XmlIgnore]
		[XmlElement("ItemsElementName")]
		public ItemsChoiceType[] ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x17005005 RID: 20485
		// (get) Token: 0x060103F1 RID: 66545 RVA: 0x006554C9 File Offset: 0x006536C9
		// (set) Token: 0x060103F2 RID: 66546 RVA: 0x006554D1 File Offset: 0x006536D1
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

		// Token: 0x17005006 RID: 20486
		// (get) Token: 0x060103F3 RID: 66547 RVA: 0x006554DA File Offset: 0x006536DA
		// (set) Token: 0x060103F4 RID: 66548 RVA: 0x006554E2 File Offset: 0x006536E2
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

		// Token: 0x17005007 RID: 20487
		// (get) Token: 0x060103F5 RID: 66549 RVA: 0x006554EB File Offset: 0x006536EB
		// (set) Token: 0x060103F6 RID: 66550 RVA: 0x006554F3 File Offset: 0x006536F3
		[XmlAttribute]
		public string ListRootFolderUrl
		{
			get
			{
				return this.listRootFolderUrlField;
			}
			set
			{
				this.listRootFolderUrlField = value;
			}
		}

		// Token: 0x17005008 RID: 20488
		// (get) Token: 0x060103F7 RID: 66551 RVA: 0x006554FC File Offset: 0x006536FC
		// (set) Token: 0x060103F8 RID: 66552 RVA: 0x00655504 File Offset: 0x00653704
		[XmlAttribute]
		public string Type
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

		// Token: 0x17005009 RID: 20489
		// (get) Token: 0x060103F9 RID: 66553 RVA: 0x0065550D File Offset: 0x0065370D
		// (set) Token: 0x060103FA RID: 66554 RVA: 0x00655515 File Offset: 0x00653715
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

		// Token: 0x1700500A RID: 20490
		// (get) Token: 0x060103FB RID: 66555 RVA: 0x0065551E File Offset: 0x0065371E
		// (set) Token: 0x060103FC RID: 66556 RVA: 0x00655526 File Offset: 0x00653726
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

		// Token: 0x1700500B RID: 20491
		// (get) Token: 0x060103FD RID: 66557 RVA: 0x0065552F File Offset: 0x0065372F
		// (set) Token: 0x060103FE RID: 66558 RVA: 0x00655537 File Offset: 0x00653737
		[XmlAttribute]
		public string DisplayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x1700500C RID: 20492
		// (get) Token: 0x060103FF RID: 66559 RVA: 0x00655540 File Offset: 0x00653740
		// (set) Token: 0x06010400 RID: 66560 RVA: 0x00655548 File Offset: 0x00653748
		[XmlAttribute]
		public string WebPartTypeId
		{
			get
			{
				return this.webPartTypeIdField;
			}
			set
			{
				this.webPartTypeIdField = value;
			}
		}

		// Token: 0x1700500D RID: 20493
		// (get) Token: 0x06010401 RID: 66561 RVA: 0x00655551 File Offset: 0x00653751
		// (set) Token: 0x06010402 RID: 66562 RVA: 0x00655559 File Offset: 0x00653759
		[XmlAttribute]
		public string Assembly
		{
			get
			{
				return this.assemblyField;
			}
			set
			{
				this.assemblyField = value;
			}
		}

		// Token: 0x1700500E RID: 20494
		// (get) Token: 0x06010403 RID: 66563 RVA: 0x00655562 File Offset: 0x00653762
		// (set) Token: 0x06010404 RID: 66564 RVA: 0x0065556A File Offset: 0x0065376A
		[XmlAttribute]
		public string Class
		{
			get
			{
				return this.classField;
			}
			set
			{
				this.classField = value;
			}
		}

		// Token: 0x1700500F RID: 20495
		// (get) Token: 0x06010405 RID: 66565 RVA: 0x00655573 File Offset: 0x00653773
		// (set) Token: 0x06010406 RID: 66566 RVA: 0x0065557B File Offset: 0x0065377B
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

		// Token: 0x17005010 RID: 20496
		// (get) Token: 0x06010407 RID: 66567 RVA: 0x00655584 File Offset: 0x00653784
		// (set) Token: 0x06010408 RID: 66568 RVA: 0x0065558C File Offset: 0x0065378C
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

		// Token: 0x17005011 RID: 20497
		// (get) Token: 0x06010409 RID: 66569 RVA: 0x00655595 File Offset: 0x00653795
		// (set) Token: 0x0601040A RID: 66570 RVA: 0x0065559D File Offset: 0x0065379D
		[XmlAttribute]
		public string BaseViewID
		{
			get
			{
				return this.baseViewIDField;
			}
			set
			{
				this.baseViewIDField = value;
			}
		}

		// Token: 0x17005012 RID: 20498
		// (get) Token: 0x0601040B RID: 66571 RVA: 0x006555A6 File Offset: 0x006537A6
		// (set) Token: 0x0601040C RID: 66572 RVA: 0x006555AE File Offset: 0x006537AE
		[XmlAttribute]
		public string WebPartZoneID
		{
			get
			{
				return this.webPartZoneIDField;
			}
			set
			{
				this.webPartZoneIDField = value;
			}
		}

		// Token: 0x17005013 RID: 20499
		// (get) Token: 0x0601040D RID: 66573 RVA: 0x006555B7 File Offset: 0x006537B7
		// (set) Token: 0x0601040E RID: 66574 RVA: 0x006555BF File Offset: 0x006537BF
		[XmlAttribute]
		public string IsIncluded
		{
			get
			{
				return this.isIncludedField;
			}
			set
			{
				this.isIncludedField = value;
			}
		}

		// Token: 0x17005014 RID: 20500
		// (get) Token: 0x0601040F RID: 66575 RVA: 0x006555C8 File Offset: 0x006537C8
		// (set) Token: 0x06010410 RID: 66576 RVA: 0x006555D0 File Offset: 0x006537D0
		[XmlAttribute]
		public string WebPartOrder
		{
			get
			{
				return this.webPartOrderField;
			}
			set
			{
				this.webPartOrderField = value;
			}
		}

		// Token: 0x17005015 RID: 20501
		// (get) Token: 0x06010411 RID: 66577 RVA: 0x006555D9 File Offset: 0x006537D9
		// (set) Token: 0x06010412 RID: 66578 RVA: 0x006555E1 File Offset: 0x006537E1
		[XmlAttribute]
		public string FrameState
		{
			get
			{
				return this.frameStateField;
			}
			set
			{
				this.frameStateField = value;
			}
		}

		// Token: 0x17005016 RID: 20502
		// (get) Token: 0x06010413 RID: 66579 RVA: 0x006555EA File Offset: 0x006537EA
		// (set) Token: 0x06010414 RID: 66580 RVA: 0x006555F2 File Offset: 0x006537F2
		[XmlAttribute]
		public string Source
		{
			get
			{
				return this.sourceField;
			}
			set
			{
				this.sourceField = value;
			}
		}

		// Token: 0x17005017 RID: 20503
		// (get) Token: 0x06010415 RID: 66581 RVA: 0x006555FB File Offset: 0x006537FB
		// (set) Token: 0x06010416 RID: 66582 RVA: 0x00655603 File Offset: 0x00653803
		[XmlAttribute]
		public string AllUsersProperties
		{
			get
			{
				return this.allUsersPropertiesField;
			}
			set
			{
				this.allUsersPropertiesField = value;
			}
		}

		// Token: 0x17005018 RID: 20504
		// (get) Token: 0x06010417 RID: 66583 RVA: 0x0065560C File Offset: 0x0065380C
		// (set) Token: 0x06010418 RID: 66584 RVA: 0x00655614 File Offset: 0x00653814
		[XmlAttribute]
		public string PerUserProperties
		{
			get
			{
				return this.perUserPropertiesField;
			}
			set
			{
				this.perUserPropertiesField = value;
			}
		}

		// Token: 0x17005019 RID: 20505
		// (get) Token: 0x06010419 RID: 66585 RVA: 0x0065561D File Offset: 0x0065381D
		// (set) Token: 0x0601041A RID: 66586 RVA: 0x00655625 File Offset: 0x00653825
		[XmlAttribute]
		public string WebPartIdProperty
		{
			get
			{
				return this.webPartIdPropertyField;
			}
			set
			{
				this.webPartIdPropertyField = value;
			}
		}

		// Token: 0x1700501A RID: 20506
		// (get) Token: 0x0601041B RID: 66587 RVA: 0x0065562E File Offset: 0x0065382E
		// (set) Token: 0x0601041C RID: 66588 RVA: 0x00655636 File Offset: 0x00653836
		[XmlAttribute]
		public string ContentTypeId
		{
			get
			{
				return this.contentTypeIdField;
			}
			set
			{
				this.contentTypeIdField = value;
			}
		}

		// Token: 0x1700501B RID: 20507
		// (get) Token: 0x0601041D RID: 66589 RVA: 0x0065563F File Offset: 0x0065383F
		// (set) Token: 0x0601041E RID: 66590 RVA: 0x00655647 File Offset: 0x00653847
		[XmlAttribute]
		public string Level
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

		// Token: 0x1700501C RID: 20508
		// (get) Token: 0x0601041F RID: 66591 RVA: 0x00655650 File Offset: 0x00653850
		// (set) Token: 0x06010420 RID: 66592 RVA: 0x00655658 File Offset: 0x00653858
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

		// Token: 0x1700501D RID: 20509
		// (get) Token: 0x06010421 RID: 66593 RVA: 0x00655661 File Offset: 0x00653861
		// (set) Token: 0x06010422 RID: 66594 RVA: 0x00655669 File Offset: 0x00653869
		[XmlAttribute]
		public string Scope
		{
			get
			{
				return this.scopeField;
			}
			set
			{
				this.scopeField = value;
			}
		}

		// Token: 0x1700501E RID: 20510
		// (get) Token: 0x06010423 RID: 66595 RVA: 0x00655672 File Offset: 0x00653872
		// (set) Token: 0x06010424 RID: 66596 RVA: 0x0065567A File Offset: 0x0065387A
		[XmlAttribute]
		public bool Hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x1700501F RID: 20511
		// (get) Token: 0x06010425 RID: 66597 RVA: 0x00655683 File Offset: 0x00653883
		// (set) Token: 0x06010426 RID: 66598 RVA: 0x0065568B File Offset: 0x0065388B
		[XmlIgnore]
		public bool HiddenSpecified
		{
			get
			{
				return this.hiddenFieldSpecified;
			}
			set
			{
				this.hiddenFieldSpecified = value;
			}
		}

		// Token: 0x17005020 RID: 20512
		// (get) Token: 0x06010427 RID: 66599 RVA: 0x00655694 File Offset: 0x00653894
		// (set) Token: 0x06010428 RID: 66600 RVA: 0x0065569C File Offset: 0x0065389C
		[XmlAttribute]
		public bool Threaded
		{
			get
			{
				return this.threadedField;
			}
			set
			{
				this.threadedField = value;
			}
		}

		// Token: 0x17005021 RID: 20513
		// (get) Token: 0x06010429 RID: 66601 RVA: 0x006556A5 File Offset: 0x006538A5
		// (set) Token: 0x0601042A RID: 66602 RVA: 0x006556AD File Offset: 0x006538AD
		[XmlIgnore]
		public bool ThreadedSpecified
		{
			get
			{
				return this.threadedFieldSpecified;
			}
			set
			{
				this.threadedFieldSpecified = value;
			}
		}

		// Token: 0x17005022 RID: 20514
		// (get) Token: 0x0601042B RID: 66603 RVA: 0x006556B6 File Offset: 0x006538B6
		// (set) Token: 0x0601042C RID: 66604 RVA: 0x006556BE File Offset: 0x006538BE
		[XmlAttribute]
		public bool ReadOnly
		{
			get
			{
				return this.readOnlyField;
			}
			set
			{
				this.readOnlyField = value;
			}
		}

		// Token: 0x17005023 RID: 20515
		// (get) Token: 0x0601042D RID: 66605 RVA: 0x006556C7 File Offset: 0x006538C7
		// (set) Token: 0x0601042E RID: 66606 RVA: 0x006556CF File Offset: 0x006538CF
		[XmlIgnore]
		public bool ReadOnlySpecified
		{
			get
			{
				return this.readOnlyFieldSpecified;
			}
			set
			{
				this.readOnlyFieldSpecified = value;
			}
		}

		// Token: 0x17005024 RID: 20516
		// (get) Token: 0x0601042F RID: 66607 RVA: 0x006556D8 File Offset: 0x006538D8
		// (set) Token: 0x06010430 RID: 66608 RVA: 0x006556E0 File Offset: 0x006538E0
		[XmlAttribute]
		public bool RecurrenceRowset
		{
			get
			{
				return this.recurrenceRowsetField;
			}
			set
			{
				this.recurrenceRowsetField = value;
			}
		}

		// Token: 0x17005025 RID: 20517
		// (get) Token: 0x06010431 RID: 66609 RVA: 0x006556E9 File Offset: 0x006538E9
		// (set) Token: 0x06010432 RID: 66610 RVA: 0x006556F1 File Offset: 0x006538F1
		[XmlIgnore]
		public bool RecurrenceRowsetSpecified
		{
			get
			{
				return this.recurrenceRowsetFieldSpecified;
			}
			set
			{
				this.recurrenceRowsetFieldSpecified = value;
			}
		}

		// Token: 0x17005026 RID: 20518
		// (get) Token: 0x06010433 RID: 66611 RVA: 0x006556FA File Offset: 0x006538FA
		// (set) Token: 0x06010434 RID: 66612 RVA: 0x00655702 File Offset: 0x00653902
		[XmlAttribute]
		public bool FPModified
		{
			get
			{
				return this.fPModifiedField;
			}
			set
			{
				this.fPModifiedField = value;
			}
		}

		// Token: 0x17005027 RID: 20519
		// (get) Token: 0x06010435 RID: 66613 RVA: 0x0065570B File Offset: 0x0065390B
		// (set) Token: 0x06010436 RID: 66614 RVA: 0x00655713 File Offset: 0x00653913
		[XmlIgnore]
		public bool FPModifiedSpecified
		{
			get
			{
				return this.fPModifiedFieldSpecified;
			}
			set
			{
				this.fPModifiedFieldSpecified = value;
			}
		}

		// Token: 0x17005028 RID: 20520
		// (get) Token: 0x06010437 RID: 66615 RVA: 0x0065571C File Offset: 0x0065391C
		// (set) Token: 0x06010438 RID: 66616 RVA: 0x00655724 File Offset: 0x00653924
		[XmlAttribute]
		public string ModerationType
		{
			get
			{
				return this.moderationTypeField;
			}
			set
			{
				this.moderationTypeField = value;
			}
		}

		// Token: 0x17005029 RID: 20521
		// (get) Token: 0x06010439 RID: 66617 RVA: 0x0065572D File Offset: 0x0065392D
		// (set) Token: 0x0601043A RID: 66618 RVA: 0x00655735 File Offset: 0x00653935
		[XmlAttribute]
		public bool Personal
		{
			get
			{
				return this.personalField;
			}
			set
			{
				this.personalField = value;
			}
		}

		// Token: 0x1700502A RID: 20522
		// (get) Token: 0x0601043B RID: 66619 RVA: 0x0065573E File Offset: 0x0065393E
		// (set) Token: 0x0601043C RID: 66620 RVA: 0x00655746 File Offset: 0x00653946
		[XmlIgnore]
		public bool PersonalSpecified
		{
			get
			{
				return this.personalFieldSpecified;
			}
			set
			{
				this.personalFieldSpecified = value;
			}
		}

		// Token: 0x1700502B RID: 20523
		// (get) Token: 0x0601043D RID: 66621 RVA: 0x0065574F File Offset: 0x0065394F
		// (set) Token: 0x0601043E RID: 66622 RVA: 0x00655757 File Offset: 0x00653957
		[XmlAttribute]
		public bool OrderedView
		{
			get
			{
				return this.orderedViewField;
			}
			set
			{
				this.orderedViewField = value;
			}
		}

		// Token: 0x1700502C RID: 20524
		// (get) Token: 0x0601043F RID: 66623 RVA: 0x00655760 File Offset: 0x00653960
		// (set) Token: 0x06010440 RID: 66624 RVA: 0x00655768 File Offset: 0x00653968
		[XmlIgnore]
		public bool OrderedViewSpecified
		{
			get
			{
				return this.orderedViewFieldSpecified;
			}
			set
			{
				this.orderedViewFieldSpecified = value;
			}
		}

		// Token: 0x0400A644 RID: 42564
		private object[] itemsField;

		// Token: 0x0400A645 RID: 42565
		private ItemsChoiceType[] itemsElementNameField;

		// Token: 0x0400A646 RID: 42566
		private string nameField;

		// Token: 0x0400A647 RID: 42567
		private string listIdField;

		// Token: 0x0400A648 RID: 42568
		private string listRootFolderUrlField;

		// Token: 0x0400A649 RID: 42569
		private string typeField;

		// Token: 0x0400A64A RID: 42570
		private int userIdField;

		// Token: 0x0400A64B RID: 42571
		private bool userIdFieldSpecified;

		// Token: 0x0400A64C RID: 42572
		private string displayNameField;

		// Token: 0x0400A64D RID: 42573
		private string webPartTypeIdField;

		// Token: 0x0400A64E RID: 42574
		private string assemblyField;

		// Token: 0x0400A64F RID: 42575
		private string classField;

		// Token: 0x0400A650 RID: 42576
		private string solutionIdField;

		// Token: 0x0400A651 RID: 42577
		private string versionField;

		// Token: 0x0400A652 RID: 42578
		private string baseViewIDField;

		// Token: 0x0400A653 RID: 42579
		private string webPartZoneIDField;

		// Token: 0x0400A654 RID: 42580
		private string isIncludedField;

		// Token: 0x0400A655 RID: 42581
		private string webPartOrderField;

		// Token: 0x0400A656 RID: 42582
		private string frameStateField;

		// Token: 0x0400A657 RID: 42583
		private string sourceField;

		// Token: 0x0400A658 RID: 42584
		private string allUsersPropertiesField;

		// Token: 0x0400A659 RID: 42585
		private string perUserPropertiesField;

		// Token: 0x0400A65A RID: 42586
		private string webPartIdPropertyField;

		// Token: 0x0400A65B RID: 42587
		private string contentTypeIdField;

		// Token: 0x0400A65C RID: 42588
		private string levelField;

		// Token: 0x0400A65D RID: 42589
		private string flagsField;

		// Token: 0x0400A65E RID: 42590
		private string scopeField;

		// Token: 0x0400A65F RID: 42591
		private bool hiddenField;

		// Token: 0x0400A660 RID: 42592
		private bool hiddenFieldSpecified;

		// Token: 0x0400A661 RID: 42593
		private bool threadedField;

		// Token: 0x0400A662 RID: 42594
		private bool threadedFieldSpecified;

		// Token: 0x0400A663 RID: 42595
		private bool readOnlyField;

		// Token: 0x0400A664 RID: 42596
		private bool readOnlyFieldSpecified;

		// Token: 0x0400A665 RID: 42597
		private bool recurrenceRowsetField;

		// Token: 0x0400A666 RID: 42598
		private bool recurrenceRowsetFieldSpecified;

		// Token: 0x0400A667 RID: 42599
		private bool fPModifiedField;

		// Token: 0x0400A668 RID: 42600
		private bool fPModifiedFieldSpecified;

		// Token: 0x0400A669 RID: 42601
		private string moderationTypeField;

		// Token: 0x0400A66A RID: 42602
		private bool personalField;

		// Token: 0x0400A66B RID: 42603
		private bool personalFieldSpecified;

		// Token: 0x0400A66C RID: 42604
		private bool orderedViewField;

		// Token: 0x0400A66D RID: 42605
		private bool orderedViewFieldSpecified;
	}
}

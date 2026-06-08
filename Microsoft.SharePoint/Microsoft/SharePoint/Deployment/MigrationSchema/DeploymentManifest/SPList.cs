using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200195C RID: 6492
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[XmlInclude(typeof(SPDocumentLibrary))]
	[XmlInclude(typeof(SPPictureLibrary))]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPList
	{
		// Token: 0x170050C6 RID: 20678
		// (get) Token: 0x0601058F RID: 66959 RVA: 0x00656285 File Offset: 0x00654485
		// (set) Token: 0x06010590 RID: 66960 RVA: 0x0065628D File Offset: 0x0065448D
		[XmlElement("Fields", typeof(SPFieldCollection))]
		[XmlElement("Resources", typeof(SPUserResourceCollection))]
		[XmlElement("ContentTypes", typeof(SPContentTypeCollection))]
		[XmlElement("DeletedContentTypes", typeof(ListDeletedContentTypes))]
		[XmlElement("DeletedFields", typeof(ListDeletedFields))]
		[XmlElement("DeletedViews", typeof(ListDeletedViews))]
		[XmlElement("EventReceivers", typeof(SPEventReceiverDefinitionCollection))]
		[XmlElement("FieldIndexes", typeof(SPFieldIndexCollection))]
		[XmlElement("Forms", typeof(SPFormCollection))]
		[XmlElement("Views", typeof(SPViewCollection1))]
		[XmlElement("UserCustomActions", typeof(SPUserCustomActionCollection))]
		[XmlElement("Validation", typeof(ValidationDefinition))]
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

		// Token: 0x170050C7 RID: 20679
		// (get) Token: 0x06010591 RID: 66961 RVA: 0x00656296 File Offset: 0x00654496
		// (set) Token: 0x06010592 RID: 66962 RVA: 0x0065629E File Offset: 0x0065449E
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

		// Token: 0x170050C8 RID: 20680
		// (get) Token: 0x06010593 RID: 66963 RVA: 0x006562A7 File Offset: 0x006544A7
		// (set) Token: 0x06010594 RID: 66964 RVA: 0x006562AF File Offset: 0x006544AF
		[XmlAttribute]
		public string Title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x170050C9 RID: 20681
		// (get) Token: 0x06010595 RID: 66965 RVA: 0x006562B8 File Offset: 0x006544B8
		// (set) Token: 0x06010596 RID: 66966 RVA: 0x006562C0 File Offset: 0x006544C0
		[XmlAttribute]
		public string RootFolderId
		{
			get
			{
				return this.rootFolderIdField;
			}
			set
			{
				this.rootFolderIdField = value;
			}
		}

		// Token: 0x170050CA RID: 20682
		// (get) Token: 0x06010597 RID: 66967 RVA: 0x006562C9 File Offset: 0x006544C9
		// (set) Token: 0x06010598 RID: 66968 RVA: 0x006562D1 File Offset: 0x006544D1
		[XmlAttribute]
		public string RootFolderUrl
		{
			get
			{
				return this.rootFolderUrlField;
			}
			set
			{
				this.rootFolderUrlField = value;
			}
		}

		// Token: 0x170050CB RID: 20683
		// (get) Token: 0x06010599 RID: 66969 RVA: 0x006562DA File Offset: 0x006544DA
		// (set) Token: 0x0601059A RID: 66970 RVA: 0x006562E2 File Offset: 0x006544E2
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

		// Token: 0x170050CC RID: 20684
		// (get) Token: 0x0601059B RID: 66971 RVA: 0x006562EB File Offset: 0x006544EB
		// (set) Token: 0x0601059C RID: 66972 RVA: 0x006562F3 File Offset: 0x006544F3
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

		// Token: 0x170050CD RID: 20685
		// (get) Token: 0x0601059D RID: 66973 RVA: 0x006562FC File Offset: 0x006544FC
		// (set) Token: 0x0601059E RID: 66974 RVA: 0x00656304 File Offset: 0x00654504
		[XmlAttribute]
		public SPBaseType BaseType
		{
			get
			{
				return this.baseTypeField;
			}
			set
			{
				this.baseTypeField = value;
			}
		}

		// Token: 0x170050CE RID: 20686
		// (get) Token: 0x0601059F RID: 66975 RVA: 0x0065630D File Offset: 0x0065450D
		// (set) Token: 0x060105A0 RID: 66976 RVA: 0x00656315 File Offset: 0x00654515
		[XmlIgnore]
		public bool BaseTypeSpecified
		{
			get
			{
				return this.baseTypeFieldSpecified;
			}
			set
			{
				this.baseTypeFieldSpecified = value;
			}
		}

		// Token: 0x170050CF RID: 20687
		// (get) Token: 0x060105A1 RID: 66977 RVA: 0x0065631E File Offset: 0x0065451E
		// (set) Token: 0x060105A2 RID: 66978 RVA: 0x00656326 File Offset: 0x00654526
		[XmlAttribute]
		public string BaseTemplate
		{
			get
			{
				return this.baseTemplateField;
			}
			set
			{
				this.baseTemplateField = value;
			}
		}

		// Token: 0x170050D0 RID: 20688
		// (get) Token: 0x060105A3 RID: 66979 RVA: 0x0065632F File Offset: 0x0065452F
		// (set) Token: 0x060105A4 RID: 66980 RVA: 0x00656337 File Offset: 0x00654537
		[XmlAttribute]
		public string TemplateFeatureId
		{
			get
			{
				return this.templateFeatureIdField;
			}
			set
			{
				this.templateFeatureIdField = value;
			}
		}

		// Token: 0x170050D1 RID: 20689
		// (get) Token: 0x060105A5 RID: 66981 RVA: 0x00656340 File Offset: 0x00654540
		// (set) Token: 0x060105A6 RID: 66982 RVA: 0x00656348 File Offset: 0x00654548
		[XmlAttribute]
		public string Description
		{
			get
			{
				return this.descriptionField;
			}
			set
			{
				this.descriptionField = value;
			}
		}

		// Token: 0x170050D2 RID: 20690
		// (get) Token: 0x060105A7 RID: 66983 RVA: 0x00656351 File Offset: 0x00654551
		// (set) Token: 0x060105A8 RID: 66984 RVA: 0x00656359 File Offset: 0x00654559
		[XmlAttribute]
		public string Direction
		{
			get
			{
				return this.directionField;
			}
			set
			{
				this.directionField = value;
			}
		}

		// Token: 0x170050D3 RID: 20691
		// (get) Token: 0x060105A9 RID: 66985 RVA: 0x00656362 File Offset: 0x00654562
		// (set) Token: 0x060105AA RID: 66986 RVA: 0x0065636A File Offset: 0x0065456A
		[XmlAttribute]
		public string DocumentTemplateId
		{
			get
			{
				return this.documentTemplateIdField;
			}
			set
			{
				this.documentTemplateIdField = value;
			}
		}

		// Token: 0x170050D4 RID: 20692
		// (get) Token: 0x060105AB RID: 66987 RVA: 0x00656373 File Offset: 0x00654573
		// (set) Token: 0x060105AC RID: 66988 RVA: 0x0065637B File Offset: 0x0065457B
		[XmlAttribute]
		public string EventSinkAssembly
		{
			get
			{
				return this.eventSinkAssemblyField;
			}
			set
			{
				this.eventSinkAssemblyField = value;
			}
		}

		// Token: 0x170050D5 RID: 20693
		// (get) Token: 0x060105AD RID: 66989 RVA: 0x00656384 File Offset: 0x00654584
		// (set) Token: 0x060105AE RID: 66990 RVA: 0x0065638C File Offset: 0x0065458C
		[XmlAttribute]
		public string SendToLocationName
		{
			get
			{
				return this.sendToLocationNameField;
			}
			set
			{
				this.sendToLocationNameField = value;
			}
		}

		// Token: 0x170050D6 RID: 20694
		// (get) Token: 0x060105AF RID: 66991 RVA: 0x00656395 File Offset: 0x00654595
		// (set) Token: 0x060105B0 RID: 66992 RVA: 0x0065639D File Offset: 0x0065459D
		[XmlAttribute]
		public string SendToLocationUrl
		{
			get
			{
				return this.sendToLocationUrlField;
			}
			set
			{
				this.sendToLocationUrlField = value;
			}
		}

		// Token: 0x170050D7 RID: 20695
		// (get) Token: 0x060105B1 RID: 66993 RVA: 0x006563A6 File Offset: 0x006545A6
		// (set) Token: 0x060105B2 RID: 66994 RVA: 0x006563AE File Offset: 0x006545AE
		[XmlAttribute]
		public string EventSinkClass
		{
			get
			{
				return this.eventSinkClassField;
			}
			set
			{
				this.eventSinkClassField = value;
			}
		}

		// Token: 0x170050D8 RID: 20696
		// (get) Token: 0x060105B3 RID: 66995 RVA: 0x006563B7 File Offset: 0x006545B7
		// (set) Token: 0x060105B4 RID: 66996 RVA: 0x006563BF File Offset: 0x006545BF
		[XmlAttribute]
		public string EventSinkData
		{
			get
			{
				return this.eventSinkDataField;
			}
			set
			{
				this.eventSinkDataField = value;
			}
		}

		// Token: 0x170050D9 RID: 20697
		// (get) Token: 0x060105B5 RID: 66997 RVA: 0x006563C8 File Offset: 0x006545C8
		// (set) Token: 0x060105B6 RID: 66998 RVA: 0x006563D0 File Offset: 0x006545D0
		[XmlAttribute]
		public string ImageUrl
		{
			get
			{
				return this.imageUrlField;
			}
			set
			{
				this.imageUrlField = value;
			}
		}

		// Token: 0x170050DA RID: 20698
		// (get) Token: 0x060105B7 RID: 66999 RVA: 0x006563D9 File Offset: 0x006545D9
		// (set) Token: 0x060105B8 RID: 67000 RVA: 0x006563E1 File Offset: 0x006545E1
		[XmlAttribute]
		public bool AllowDeletion
		{
			get
			{
				return this.allowDeletionField;
			}
			set
			{
				this.allowDeletionField = value;
			}
		}

		// Token: 0x170050DB RID: 20699
		// (get) Token: 0x060105B9 RID: 67001 RVA: 0x006563EA File Offset: 0x006545EA
		// (set) Token: 0x060105BA RID: 67002 RVA: 0x006563F2 File Offset: 0x006545F2
		[XmlIgnore]
		public bool AllowDeletionSpecified
		{
			get
			{
				return this.allowDeletionFieldSpecified;
			}
			set
			{
				this.allowDeletionFieldSpecified = value;
			}
		}

		// Token: 0x170050DC RID: 20700
		// (get) Token: 0x060105BB RID: 67003 RVA: 0x006563FB File Offset: 0x006545FB
		// (set) Token: 0x060105BC RID: 67004 RVA: 0x00656403 File Offset: 0x00654603
		[XmlAttribute]
		public bool AllowMultiResponses
		{
			get
			{
				return this.allowMultiResponsesField;
			}
			set
			{
				this.allowMultiResponsesField = value;
			}
		}

		// Token: 0x170050DD RID: 20701
		// (get) Token: 0x060105BD RID: 67005 RVA: 0x0065640C File Offset: 0x0065460C
		// (set) Token: 0x060105BE RID: 67006 RVA: 0x00656414 File Offset: 0x00654614
		[XmlIgnore]
		public bool AllowMultiResponsesSpecified
		{
			get
			{
				return this.allowMultiResponsesFieldSpecified;
			}
			set
			{
				this.allowMultiResponsesFieldSpecified = value;
			}
		}

		// Token: 0x170050DE RID: 20702
		// (get) Token: 0x060105BF RID: 67007 RVA: 0x0065641D File Offset: 0x0065461D
		// (set) Token: 0x060105C0 RID: 67008 RVA: 0x00656425 File Offset: 0x00654625
		[XmlAttribute]
		public bool EnableAttachments
		{
			get
			{
				return this.enableAttachmentsField;
			}
			set
			{
				this.enableAttachmentsField = value;
			}
		}

		// Token: 0x170050DF RID: 20703
		// (get) Token: 0x060105C1 RID: 67009 RVA: 0x0065642E File Offset: 0x0065462E
		// (set) Token: 0x060105C2 RID: 67010 RVA: 0x00656436 File Offset: 0x00654636
		[XmlIgnore]
		public bool EnableAttachmentsSpecified
		{
			get
			{
				return this.enableAttachmentsFieldSpecified;
			}
			set
			{
				this.enableAttachmentsFieldSpecified = value;
			}
		}

		// Token: 0x170050E0 RID: 20704
		// (get) Token: 0x060105C3 RID: 67011 RVA: 0x0065643F File Offset: 0x0065463F
		// (set) Token: 0x060105C4 RID: 67012 RVA: 0x00656447 File Offset: 0x00654647
		[XmlAttribute]
		public bool EnableModeration
		{
			get
			{
				return this.enableModerationField;
			}
			set
			{
				this.enableModerationField = value;
			}
		}

		// Token: 0x170050E1 RID: 20705
		// (get) Token: 0x060105C5 RID: 67013 RVA: 0x00656450 File Offset: 0x00654650
		// (set) Token: 0x060105C6 RID: 67014 RVA: 0x00656458 File Offset: 0x00654658
		[XmlIgnore]
		public bool EnableModerationSpecified
		{
			get
			{
				return this.enableModerationFieldSpecified;
			}
			set
			{
				this.enableModerationFieldSpecified = value;
			}
		}

		// Token: 0x170050E2 RID: 20706
		// (get) Token: 0x060105C7 RID: 67015 RVA: 0x00656461 File Offset: 0x00654661
		// (set) Token: 0x060105C8 RID: 67016 RVA: 0x00656469 File Offset: 0x00654669
		[XmlAttribute]
		public bool EnableVersioning
		{
			get
			{
				return this.enableVersioningField;
			}
			set
			{
				this.enableVersioningField = value;
			}
		}

		// Token: 0x170050E3 RID: 20707
		// (get) Token: 0x060105C9 RID: 67017 RVA: 0x00656472 File Offset: 0x00654672
		// (set) Token: 0x060105CA RID: 67018 RVA: 0x0065647A File Offset: 0x0065467A
		[XmlIgnore]
		public bool EnableVersioningSpecified
		{
			get
			{
				return this.enableVersioningFieldSpecified;
			}
			set
			{
				this.enableVersioningFieldSpecified = value;
			}
		}

		// Token: 0x170050E4 RID: 20708
		// (get) Token: 0x060105CB RID: 67019 RVA: 0x00656483 File Offset: 0x00654683
		// (set) Token: 0x060105CC RID: 67020 RVA: 0x0065648B File Offset: 0x0065468B
		[XmlAttribute]
		public bool EnableMinorVersions
		{
			get
			{
				return this.enableMinorVersionsField;
			}
			set
			{
				this.enableMinorVersionsField = value;
			}
		}

		// Token: 0x170050E5 RID: 20709
		// (get) Token: 0x060105CD RID: 67021 RVA: 0x00656494 File Offset: 0x00654694
		// (set) Token: 0x060105CE RID: 67022 RVA: 0x0065649C File Offset: 0x0065469C
		[XmlIgnore]
		public bool EnableMinorVersionsSpecified
		{
			get
			{
				return this.enableMinorVersionsFieldSpecified;
			}
			set
			{
				this.enableMinorVersionsFieldSpecified = value;
			}
		}

		// Token: 0x170050E6 RID: 20710
		// (get) Token: 0x060105CF RID: 67023 RVA: 0x006564A5 File Offset: 0x006546A5
		// (set) Token: 0x060105D0 RID: 67024 RVA: 0x006564AD File Offset: 0x006546AD
		[XmlAttribute]
		public bool RequestAccessEnabled
		{
			get
			{
				return this.requestAccessEnabledField;
			}
			set
			{
				this.requestAccessEnabledField = value;
			}
		}

		// Token: 0x170050E7 RID: 20711
		// (get) Token: 0x060105D1 RID: 67025 RVA: 0x006564B6 File Offset: 0x006546B6
		// (set) Token: 0x060105D2 RID: 67026 RVA: 0x006564BE File Offset: 0x006546BE
		[XmlIgnore]
		public bool RequestAccessEnabledSpecified
		{
			get
			{
				return this.requestAccessEnabledFieldSpecified;
			}
			set
			{
				this.requestAccessEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170050E8 RID: 20712
		// (get) Token: 0x060105D3 RID: 67027 RVA: 0x006564C7 File Offset: 0x006546C7
		// (set) Token: 0x060105D4 RID: 67028 RVA: 0x006564CF File Offset: 0x006546CF
		[XmlAttribute]
		public DraftVisibilityType DraftVersionVisibility
		{
			get
			{
				return this.draftVersionVisibilityField;
			}
			set
			{
				this.draftVersionVisibilityField = value;
			}
		}

		// Token: 0x170050E9 RID: 20713
		// (get) Token: 0x060105D5 RID: 67029 RVA: 0x006564D8 File Offset: 0x006546D8
		// (set) Token: 0x060105D6 RID: 67030 RVA: 0x006564E0 File Offset: 0x006546E0
		[XmlIgnore]
		public bool DraftVersionVisibilitySpecified
		{
			get
			{
				return this.draftVersionVisibilityFieldSpecified;
			}
			set
			{
				this.draftVersionVisibilityFieldSpecified = value;
			}
		}

		// Token: 0x170050EA RID: 20714
		// (get) Token: 0x060105D7 RID: 67031 RVA: 0x006564E9 File Offset: 0x006546E9
		// (set) Token: 0x060105D8 RID: 67032 RVA: 0x006564F1 File Offset: 0x006546F1
		[XmlAttribute]
		public bool ForceCheckout
		{
			get
			{
				return this.forceCheckoutField;
			}
			set
			{
				this.forceCheckoutField = value;
			}
		}

		// Token: 0x170050EB RID: 20715
		// (get) Token: 0x060105D9 RID: 67033 RVA: 0x006564FA File Offset: 0x006546FA
		// (set) Token: 0x060105DA RID: 67034 RVA: 0x00656502 File Offset: 0x00654702
		[XmlIgnore]
		public bool ForceCheckoutSpecified
		{
			get
			{
				return this.forceCheckoutFieldSpecified;
			}
			set
			{
				this.forceCheckoutFieldSpecified = value;
			}
		}

		// Token: 0x170050EC RID: 20716
		// (get) Token: 0x060105DB RID: 67035 RVA: 0x0065650B File Offset: 0x0065470B
		// (set) Token: 0x060105DC RID: 67036 RVA: 0x00656513 File Offset: 0x00654713
		[XmlAttribute]
		public bool ExcludeFromTemplate
		{
			get
			{
				return this.excludeFromTemplateField;
			}
			set
			{
				this.excludeFromTemplateField = value;
			}
		}

		// Token: 0x170050ED RID: 20717
		// (get) Token: 0x060105DD RID: 67037 RVA: 0x0065651C File Offset: 0x0065471C
		// (set) Token: 0x060105DE RID: 67038 RVA: 0x00656524 File Offset: 0x00654724
		[XmlIgnore]
		public bool ExcludeFromTemplateSpecified
		{
			get
			{
				return this.excludeFromTemplateFieldSpecified;
			}
			set
			{
				this.excludeFromTemplateFieldSpecified = value;
			}
		}

		// Token: 0x170050EE RID: 20718
		// (get) Token: 0x060105DF RID: 67039 RVA: 0x0065652D File Offset: 0x0065472D
		// (set) Token: 0x060105E0 RID: 67040 RVA: 0x00656535 File Offset: 0x00654735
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

		// Token: 0x170050EF RID: 20719
		// (get) Token: 0x060105E1 RID: 67041 RVA: 0x0065653E File Offset: 0x0065473E
		// (set) Token: 0x060105E2 RID: 67042 RVA: 0x00656546 File Offset: 0x00654746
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

		// Token: 0x170050F0 RID: 20720
		// (get) Token: 0x060105E3 RID: 67043 RVA: 0x0065654F File Offset: 0x0065474F
		// (set) Token: 0x060105E4 RID: 67044 RVA: 0x00656557 File Offset: 0x00654757
		[XmlAttribute]
		public bool MultipleDataList
		{
			get
			{
				return this.multipleDataListField;
			}
			set
			{
				this.multipleDataListField = value;
			}
		}

		// Token: 0x170050F1 RID: 20721
		// (get) Token: 0x060105E5 RID: 67045 RVA: 0x00656560 File Offset: 0x00654760
		// (set) Token: 0x060105E6 RID: 67046 RVA: 0x00656568 File Offset: 0x00654768
		[XmlIgnore]
		public bool MultipleDataListSpecified
		{
			get
			{
				return this.multipleDataListFieldSpecified;
			}
			set
			{
				this.multipleDataListFieldSpecified = value;
			}
		}

		// Token: 0x170050F2 RID: 20722
		// (get) Token: 0x060105E7 RID: 67047 RVA: 0x00656571 File Offset: 0x00654771
		// (set) Token: 0x060105E8 RID: 67048 RVA: 0x00656579 File Offset: 0x00654779
		[XmlAttribute]
		public bool Ordered
		{
			get
			{
				return this.orderedField;
			}
			set
			{
				this.orderedField = value;
			}
		}

		// Token: 0x170050F3 RID: 20723
		// (get) Token: 0x060105E9 RID: 67049 RVA: 0x00656582 File Offset: 0x00654782
		// (set) Token: 0x060105EA RID: 67050 RVA: 0x0065658A File Offset: 0x0065478A
		[XmlIgnore]
		public bool OrderedSpecified
		{
			get
			{
				return this.orderedFieldSpecified;
			}
			set
			{
				this.orderedFieldSpecified = value;
			}
		}

		// Token: 0x170050F4 RID: 20724
		// (get) Token: 0x060105EB RID: 67051 RVA: 0x00656593 File Offset: 0x00654793
		// (set) Token: 0x060105EC RID: 67052 RVA: 0x0065659B File Offset: 0x0065479B
		[XmlAttribute]
		public bool ShowUser
		{
			get
			{
				return this.showUserField;
			}
			set
			{
				this.showUserField = value;
			}
		}

		// Token: 0x170050F5 RID: 20725
		// (get) Token: 0x060105ED RID: 67053 RVA: 0x006565A4 File Offset: 0x006547A4
		// (set) Token: 0x060105EE RID: 67054 RVA: 0x006565AC File Offset: 0x006547AC
		[XmlIgnore]
		public bool ShowUserSpecified
		{
			get
			{
				return this.showUserFieldSpecified;
			}
			set
			{
				this.showUserFieldSpecified = value;
			}
		}

		// Token: 0x170050F6 RID: 20726
		// (get) Token: 0x060105EF RID: 67055 RVA: 0x006565B5 File Offset: 0x006547B5
		// (set) Token: 0x060105F0 RID: 67056 RVA: 0x006565BD File Offset: 0x006547BD
		[XmlAttribute]
		public bool EnablePeopleSelector
		{
			get
			{
				return this.enablePeopleSelectorField;
			}
			set
			{
				this.enablePeopleSelectorField = value;
			}
		}

		// Token: 0x170050F7 RID: 20727
		// (get) Token: 0x060105F1 RID: 67057 RVA: 0x006565C6 File Offset: 0x006547C6
		// (set) Token: 0x060105F2 RID: 67058 RVA: 0x006565CE File Offset: 0x006547CE
		[XmlIgnore]
		public bool EnablePeopleSelectorSpecified
		{
			get
			{
				return this.enablePeopleSelectorFieldSpecified;
			}
			set
			{
				this.enablePeopleSelectorFieldSpecified = value;
			}
		}

		// Token: 0x170050F8 RID: 20728
		// (get) Token: 0x060105F3 RID: 67059 RVA: 0x006565D7 File Offset: 0x006547D7
		// (set) Token: 0x060105F4 RID: 67060 RVA: 0x006565DF File Offset: 0x006547DF
		[XmlAttribute]
		public bool EnableResourceSelector
		{
			get
			{
				return this.enableResourceSelectorField;
			}
			set
			{
				this.enableResourceSelectorField = value;
			}
		}

		// Token: 0x170050F9 RID: 20729
		// (get) Token: 0x060105F5 RID: 67061 RVA: 0x006565E8 File Offset: 0x006547E8
		// (set) Token: 0x060105F6 RID: 67062 RVA: 0x006565F0 File Offset: 0x006547F0
		[XmlIgnore]
		public bool EnableResourceSelectorSpecified
		{
			get
			{
				return this.enableResourceSelectorFieldSpecified;
			}
			set
			{
				this.enableResourceSelectorFieldSpecified = value;
			}
		}

		// Token: 0x170050FA RID: 20730
		// (get) Token: 0x060105F7 RID: 67063 RVA: 0x006565F9 File Offset: 0x006547F9
		// (set) Token: 0x060105F8 RID: 67064 RVA: 0x00656601 File Offset: 0x00654801
		[XmlAttribute]
		public bool NoThrottleListOperations
		{
			get
			{
				return this.noThrottleListOperationsField;
			}
			set
			{
				this.noThrottleListOperationsField = value;
			}
		}

		// Token: 0x170050FB RID: 20731
		// (get) Token: 0x060105F9 RID: 67065 RVA: 0x0065660A File Offset: 0x0065480A
		// (set) Token: 0x060105FA RID: 67066 RVA: 0x00656612 File Offset: 0x00654812
		[XmlIgnore]
		public bool NoThrottleListOperationsSpecified
		{
			get
			{
				return this.noThrottleListOperationsFieldSpecified;
			}
			set
			{
				this.noThrottleListOperationsFieldSpecified = value;
			}
		}

		// Token: 0x170050FC RID: 20732
		// (get) Token: 0x060105FB RID: 67067 RVA: 0x0065661B File Offset: 0x0065481B
		// (set) Token: 0x060105FC RID: 67068 RVA: 0x00656623 File Offset: 0x00654823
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

		// Token: 0x170050FD RID: 20733
		// (get) Token: 0x060105FD RID: 67069 RVA: 0x0065662C File Offset: 0x0065482C
		// (set) Token: 0x060105FE RID: 67070 RVA: 0x00656634 File Offset: 0x00654834
		[XmlAttribute]
		public DateTime Created
		{
			get
			{
				return this.createdField;
			}
			set
			{
				this.createdField = value;
			}
		}

		// Token: 0x170050FE RID: 20734
		// (get) Token: 0x060105FF RID: 67071 RVA: 0x0065663D File Offset: 0x0065483D
		// (set) Token: 0x06010600 RID: 67072 RVA: 0x00656645 File Offset: 0x00654845
		[XmlIgnore]
		public bool CreatedSpecified
		{
			get
			{
				return this.createdFieldSpecified;
			}
			set
			{
				this.createdFieldSpecified = value;
			}
		}

		// Token: 0x170050FF RID: 20735
		// (get) Token: 0x06010601 RID: 67073 RVA: 0x0065664E File Offset: 0x0065484E
		// (set) Token: 0x06010602 RID: 67074 RVA: 0x00656656 File Offset: 0x00654856
		[XmlAttribute]
		public bool OnQuickLaunch
		{
			get
			{
				return this.onQuickLaunchField;
			}
			set
			{
				this.onQuickLaunchField = value;
			}
		}

		// Token: 0x17005100 RID: 20736
		// (get) Token: 0x06010603 RID: 67075 RVA: 0x0065665F File Offset: 0x0065485F
		// (set) Token: 0x06010604 RID: 67076 RVA: 0x00656667 File Offset: 0x00654867
		[XmlIgnore]
		public bool OnQuickLaunchSpecified
		{
			get
			{
				return this.onQuickLaunchFieldSpecified;
			}
			set
			{
				this.onQuickLaunchFieldSpecified = value;
			}
		}

		// Token: 0x17005101 RID: 20737
		// (get) Token: 0x06010605 RID: 67077 RVA: 0x00656670 File Offset: 0x00654870
		// (set) Token: 0x06010606 RID: 67078 RVA: 0x00656678 File Offset: 0x00654878
		[XmlAttribute]
		public int ReadSecurity
		{
			get
			{
				return this.readSecurityField;
			}
			set
			{
				this.readSecurityField = value;
			}
		}

		// Token: 0x17005102 RID: 20738
		// (get) Token: 0x06010607 RID: 67079 RVA: 0x00656681 File Offset: 0x00654881
		// (set) Token: 0x06010608 RID: 67080 RVA: 0x00656689 File Offset: 0x00654889
		[XmlIgnore]
		public bool ReadSecuritySpecified
		{
			get
			{
				return this.readSecurityFieldSpecified;
			}
			set
			{
				this.readSecurityFieldSpecified = value;
			}
		}

		// Token: 0x17005103 RID: 20739
		// (get) Token: 0x06010609 RID: 67081 RVA: 0x00656692 File Offset: 0x00654892
		// (set) Token: 0x0601060A RID: 67082 RVA: 0x0065669A File Offset: 0x0065489A
		[XmlAttribute]
		public int WriteSecurity
		{
			get
			{
				return this.writeSecurityField;
			}
			set
			{
				this.writeSecurityField = value;
			}
		}

		// Token: 0x17005104 RID: 20740
		// (get) Token: 0x0601060B RID: 67083 RVA: 0x006566A3 File Offset: 0x006548A3
		// (set) Token: 0x0601060C RID: 67084 RVA: 0x006566AB File Offset: 0x006548AB
		[XmlIgnore]
		public bool WriteSecuritySpecified
		{
			get
			{
				return this.writeSecurityFieldSpecified;
			}
			set
			{
				this.writeSecurityFieldSpecified = value;
			}
		}

		// Token: 0x17005105 RID: 20741
		// (get) Token: 0x0601060D RID: 67085 RVA: 0x006566B4 File Offset: 0x006548B4
		// (set) Token: 0x0601060E RID: 67086 RVA: 0x006566BC File Offset: 0x006548BC
		[XmlAttribute]
		public int Version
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

		// Token: 0x17005106 RID: 20742
		// (get) Token: 0x0601060F RID: 67087 RVA: 0x006566C5 File Offset: 0x006548C5
		// (set) Token: 0x06010610 RID: 67088 RVA: 0x006566CD File Offset: 0x006548CD
		[XmlIgnore]
		public bool VersionSpecified
		{
			get
			{
				return this.versionFieldSpecified;
			}
			set
			{
				this.versionFieldSpecified = value;
			}
		}

		// Token: 0x17005107 RID: 20743
		// (get) Token: 0x06010611 RID: 67089 RVA: 0x006566D6 File Offset: 0x006548D6
		// (set) Token: 0x06010612 RID: 67090 RVA: 0x006566DE File Offset: 0x006548DE
		[XmlAttribute]
		public int MajorVersionLimit
		{
			get
			{
				return this.majorVersionLimitField;
			}
			set
			{
				this.majorVersionLimitField = value;
			}
		}

		// Token: 0x17005108 RID: 20744
		// (get) Token: 0x06010613 RID: 67091 RVA: 0x006566E7 File Offset: 0x006548E7
		// (set) Token: 0x06010614 RID: 67092 RVA: 0x006566EF File Offset: 0x006548EF
		[XmlIgnore]
		public bool MajorVersionLimitSpecified
		{
			get
			{
				return this.majorVersionLimitFieldSpecified;
			}
			set
			{
				this.majorVersionLimitFieldSpecified = value;
			}
		}

		// Token: 0x17005109 RID: 20745
		// (get) Token: 0x06010615 RID: 67093 RVA: 0x006566F8 File Offset: 0x006548F8
		// (set) Token: 0x06010616 RID: 67094 RVA: 0x00656700 File Offset: 0x00654900
		[XmlAttribute]
		public int MajorWithMinorVersionsLimit
		{
			get
			{
				return this.majorWithMinorVersionsLimitField;
			}
			set
			{
				this.majorWithMinorVersionsLimitField = value;
			}
		}

		// Token: 0x1700510A RID: 20746
		// (get) Token: 0x06010617 RID: 67095 RVA: 0x00656709 File Offset: 0x00654909
		// (set) Token: 0x06010618 RID: 67096 RVA: 0x00656711 File Offset: 0x00654911
		[XmlIgnore]
		public bool MajorWithMinorVersionsLimitSpecified
		{
			get
			{
				return this.majorWithMinorVersionsLimitFieldSpecified;
			}
			set
			{
				this.majorWithMinorVersionsLimitFieldSpecified = value;
			}
		}

		// Token: 0x1700510B RID: 20747
		// (get) Token: 0x06010619 RID: 67097 RVA: 0x0065671A File Offset: 0x0065491A
		// (set) Token: 0x0601061A RID: 67098 RVA: 0x00656722 File Offset: 0x00654922
		[XmlAttribute]
		public string EmailAlias
		{
			get
			{
				return this.emailAliasField;
			}
			set
			{
				this.emailAliasField = value;
			}
		}

		// Token: 0x1700510C RID: 20748
		// (get) Token: 0x0601061B RID: 67099 RVA: 0x0065672B File Offset: 0x0065492B
		// (set) Token: 0x0601061C RID: 67100 RVA: 0x00656733 File Offset: 0x00654933
		[XmlAttribute]
		public bool EnableContentTypes
		{
			get
			{
				return this.enableContentTypesField;
			}
			set
			{
				this.enableContentTypesField = value;
			}
		}

		// Token: 0x1700510D RID: 20749
		// (get) Token: 0x0601061D RID: 67101 RVA: 0x0065673C File Offset: 0x0065493C
		// (set) Token: 0x0601061E RID: 67102 RVA: 0x00656744 File Offset: 0x00654944
		[XmlIgnore]
		public bool EnableContentTypesSpecified
		{
			get
			{
				return this.enableContentTypesFieldSpecified;
			}
			set
			{
				this.enableContentTypesFieldSpecified = value;
			}
		}

		// Token: 0x1700510E RID: 20750
		// (get) Token: 0x0601061F RID: 67103 RVA: 0x0065674D File Offset: 0x0065494D
		// (set) Token: 0x06010620 RID: 67104 RVA: 0x00656755 File Offset: 0x00654955
		[XmlAttribute]
		public bool NavigateForFormsPages
		{
			get
			{
				return this.navigateForFormsPagesField;
			}
			set
			{
				this.navigateForFormsPagesField = value;
			}
		}

		// Token: 0x1700510F RID: 20751
		// (get) Token: 0x06010621 RID: 67105 RVA: 0x0065675E File Offset: 0x0065495E
		// (set) Token: 0x06010622 RID: 67106 RVA: 0x00656766 File Offset: 0x00654966
		[XmlIgnore]
		public bool NavigateForFormsPagesSpecified
		{
			get
			{
				return this.navigateForFormsPagesFieldSpecified;
			}
			set
			{
				this.navigateForFormsPagesFieldSpecified = value;
			}
		}

		// Token: 0x17005110 RID: 20752
		// (get) Token: 0x06010623 RID: 67107 RVA: 0x0065676F File Offset: 0x0065496F
		// (set) Token: 0x06010624 RID: 67108 RVA: 0x00656777 File Offset: 0x00654977
		[XmlAttribute]
		public bool NeedUpdateSiteClientTag
		{
			get
			{
				return this.needUpdateSiteClientTagField;
			}
			set
			{
				this.needUpdateSiteClientTagField = value;
			}
		}

		// Token: 0x17005111 RID: 20753
		// (get) Token: 0x06010625 RID: 67109 RVA: 0x00656780 File Offset: 0x00654980
		// (set) Token: 0x06010626 RID: 67110 RVA: 0x00656788 File Offset: 0x00654988
		[XmlIgnore]
		public bool NeedUpdateSiteClientTagSpecified
		{
			get
			{
				return this.needUpdateSiteClientTagFieldSpecified;
			}
			set
			{
				this.needUpdateSiteClientTagFieldSpecified = value;
			}
		}

		// Token: 0x17005112 RID: 20754
		// (get) Token: 0x06010627 RID: 67111 RVA: 0x00656791 File Offset: 0x00654991
		// (set) Token: 0x06010628 RID: 67112 RVA: 0x00656799 File Offset: 0x00654999
		[XmlAttribute]
		public bool EnableDeployWithDependentList
		{
			get
			{
				return this.enableDeployWithDependentListField;
			}
			set
			{
				this.enableDeployWithDependentListField = value;
			}
		}

		// Token: 0x17005113 RID: 20755
		// (get) Token: 0x06010629 RID: 67113 RVA: 0x006567A2 File Offset: 0x006549A2
		// (set) Token: 0x0601062A RID: 67114 RVA: 0x006567AA File Offset: 0x006549AA
		[XmlIgnore]
		public bool EnableDeployWithDependentListSpecified
		{
			get
			{
				return this.enableDeployWithDependentListFieldSpecified;
			}
			set
			{
				this.enableDeployWithDependentListFieldSpecified = value;
			}
		}

		// Token: 0x17005114 RID: 20756
		// (get) Token: 0x0601062B RID: 67115 RVA: 0x006567B3 File Offset: 0x006549B3
		// (set) Token: 0x0601062C RID: 67116 RVA: 0x006567BB File Offset: 0x006549BB
		[XmlAttribute]
		public bool EnableFolderCreation
		{
			get
			{
				return this.enableFolderCreationField;
			}
			set
			{
				this.enableFolderCreationField = value;
			}
		}

		// Token: 0x17005115 RID: 20757
		// (get) Token: 0x0601062D RID: 67117 RVA: 0x006567C4 File Offset: 0x006549C4
		// (set) Token: 0x0601062E RID: 67118 RVA: 0x006567CC File Offset: 0x006549CC
		[XmlIgnore]
		public bool EnableFolderCreationSpecified
		{
			get
			{
				return this.enableFolderCreationFieldSpecified;
			}
			set
			{
				this.enableFolderCreationFieldSpecified = value;
			}
		}

		// Token: 0x17005116 RID: 20758
		// (get) Token: 0x0601062F RID: 67119 RVA: 0x006567D5 File Offset: 0x006549D5
		// (set) Token: 0x06010630 RID: 67120 RVA: 0x006567DD File Offset: 0x006549DD
		[XmlAttribute]
		public DefaultItemOpen DefaultItemOpen
		{
			get
			{
				return this.defaultItemOpenField;
			}
			set
			{
				this.defaultItemOpenField = value;
			}
		}

		// Token: 0x17005117 RID: 20759
		// (get) Token: 0x06010631 RID: 67121 RVA: 0x006567E6 File Offset: 0x006549E6
		// (set) Token: 0x06010632 RID: 67122 RVA: 0x006567EE File Offset: 0x006549EE
		[XmlIgnore]
		public bool DefaultItemOpenSpecified
		{
			get
			{
				return this.defaultItemOpenFieldSpecified;
			}
			set
			{
				this.defaultItemOpenFieldSpecified = value;
			}
		}

		// Token: 0x17005118 RID: 20760
		// (get) Token: 0x06010633 RID: 67123 RVA: 0x006567F7 File Offset: 0x006549F7
		// (set) Token: 0x06010634 RID: 67124 RVA: 0x006567FF File Offset: 0x006549FF
		[XmlAttribute]
		public string DefaultContentApprovalWorkflowId
		{
			get
			{
				return this.defaultContentApprovalWorkflowIdField;
			}
			set
			{
				this.defaultContentApprovalWorkflowIdField = value;
			}
		}

		// Token: 0x17005119 RID: 20761
		// (get) Token: 0x06010635 RID: 67125 RVA: 0x00656808 File Offset: 0x00654A08
		// (set) Token: 0x06010636 RID: 67126 RVA: 0x00656810 File Offset: 0x00654A10
		[XmlAttribute]
		public bool EnableAssignToEmail
		{
			get
			{
				return this.enableAssignToEmailField;
			}
			set
			{
				this.enableAssignToEmailField = value;
			}
		}

		// Token: 0x1700511A RID: 20762
		// (get) Token: 0x06010637 RID: 67127 RVA: 0x00656819 File Offset: 0x00654A19
		// (set) Token: 0x06010638 RID: 67128 RVA: 0x00656821 File Offset: 0x00654A21
		[XmlIgnore]
		public bool EnableAssignToEmailSpecified
		{
			get
			{
				return this.enableAssignToEmailFieldSpecified;
			}
			set
			{
				this.enableAssignToEmailFieldSpecified = value;
			}
		}

		// Token: 0x1700511B RID: 20763
		// (get) Token: 0x06010639 RID: 67129 RVA: 0x0065682A File Offset: 0x00654A2A
		// (set) Token: 0x0601063A RID: 67130 RVA: 0x00656832 File Offset: 0x00654A32
		[XmlAttribute]
		public bool EnableSyndication
		{
			get
			{
				return this.enableSyndicationField;
			}
			set
			{
				this.enableSyndicationField = value;
			}
		}

		// Token: 0x1700511C RID: 20764
		// (get) Token: 0x0601063B RID: 67131 RVA: 0x0065683B File Offset: 0x00654A3B
		// (set) Token: 0x0601063C RID: 67132 RVA: 0x00656843 File Offset: 0x00654A43
		[XmlIgnore]
		public bool EnableSyndicationSpecified
		{
			get
			{
				return this.enableSyndicationFieldSpecified;
			}
			set
			{
				this.enableSyndicationFieldSpecified = value;
			}
		}

		// Token: 0x1700511D RID: 20765
		// (get) Token: 0x0601063D RID: 67133 RVA: 0x0065684C File Offset: 0x00654A4C
		// (set) Token: 0x0601063E RID: 67134 RVA: 0x00656854 File Offset: 0x00654A54
		[XmlAttribute]
		public bool IrmEnabled
		{
			get
			{
				return this.irmEnabledField;
			}
			set
			{
				this.irmEnabledField = value;
			}
		}

		// Token: 0x1700511E RID: 20766
		// (get) Token: 0x0601063F RID: 67135 RVA: 0x0065685D File Offset: 0x00654A5D
		// (set) Token: 0x06010640 RID: 67136 RVA: 0x00656865 File Offset: 0x00654A65
		[XmlIgnore]
		public bool IrmEnabledSpecified
		{
			get
			{
				return this.irmEnabledFieldSpecified;
			}
			set
			{
				this.irmEnabledFieldSpecified = value;
			}
		}

		// Token: 0x1700511F RID: 20767
		// (get) Token: 0x06010641 RID: 67137 RVA: 0x0065686E File Offset: 0x00654A6E
		// (set) Token: 0x06010642 RID: 67138 RVA: 0x00656876 File Offset: 0x00654A76
		[XmlAttribute]
		public bool IrmExpire
		{
			get
			{
				return this.irmExpireField;
			}
			set
			{
				this.irmExpireField = value;
			}
		}

		// Token: 0x17005120 RID: 20768
		// (get) Token: 0x06010643 RID: 67139 RVA: 0x0065687F File Offset: 0x00654A7F
		// (set) Token: 0x06010644 RID: 67140 RVA: 0x00656887 File Offset: 0x00654A87
		[XmlIgnore]
		public bool IrmExpireSpecified
		{
			get
			{
				return this.irmExpireFieldSpecified;
			}
			set
			{
				this.irmExpireFieldSpecified = value;
			}
		}

		// Token: 0x17005121 RID: 20769
		// (get) Token: 0x06010645 RID: 67141 RVA: 0x00656890 File Offset: 0x00654A90
		// (set) Token: 0x06010646 RID: 67142 RVA: 0x00656898 File Offset: 0x00654A98
		[XmlAttribute]
		public bool IrmReject
		{
			get
			{
				return this.irmRejectField;
			}
			set
			{
				this.irmRejectField = value;
			}
		}

		// Token: 0x17005122 RID: 20770
		// (get) Token: 0x06010647 RID: 67143 RVA: 0x006568A1 File Offset: 0x00654AA1
		// (set) Token: 0x06010648 RID: 67144 RVA: 0x006568A9 File Offset: 0x00654AA9
		[XmlIgnore]
		public bool IrmRejectSpecified
		{
			get
			{
				return this.irmRejectFieldSpecified;
			}
			set
			{
				this.irmRejectFieldSpecified = value;
			}
		}

		// Token: 0x17005123 RID: 20771
		// (get) Token: 0x06010649 RID: 67145 RVA: 0x006568B2 File Offset: 0x00654AB2
		// (set) Token: 0x0601064A RID: 67146 RVA: 0x006568BA File Offset: 0x00654ABA
		[XmlAttribute]
		public bool NoCrawl
		{
			get
			{
				return this.noCrawlField;
			}
			set
			{
				this.noCrawlField = value;
			}
		}

		// Token: 0x17005124 RID: 20772
		// (get) Token: 0x0601064B RID: 67147 RVA: 0x006568C3 File Offset: 0x00654AC3
		// (set) Token: 0x0601064C RID: 67148 RVA: 0x006568CB File Offset: 0x00654ACB
		[XmlIgnore]
		public bool NoCrawlSpecified
		{
			get
			{
				return this.noCrawlFieldSpecified;
			}
			set
			{
				this.noCrawlFieldSpecified = value;
			}
		}

		// Token: 0x17005125 RID: 20773
		// (get) Token: 0x0601064D RID: 67149 RVA: 0x006568D4 File Offset: 0x00654AD4
		// (set) Token: 0x0601064E RID: 67150 RVA: 0x006568DC File Offset: 0x00654ADC
		[XmlAttribute]
		public bool EnforceDataValidation
		{
			get
			{
				return this.enforceDataValidationField;
			}
			set
			{
				this.enforceDataValidationField = value;
			}
		}

		// Token: 0x17005126 RID: 20774
		// (get) Token: 0x0601064F RID: 67151 RVA: 0x006568E5 File Offset: 0x00654AE5
		// (set) Token: 0x06010650 RID: 67152 RVA: 0x006568ED File Offset: 0x00654AED
		[XmlIgnore]
		public bool EnforceDataValidationSpecified
		{
			get
			{
				return this.enforceDataValidationFieldSpecified;
			}
			set
			{
				this.enforceDataValidationFieldSpecified = value;
			}
		}

		// Token: 0x17005127 RID: 20775
		// (get) Token: 0x06010651 RID: 67153 RVA: 0x006568F6 File Offset: 0x00654AF6
		// (set) Token: 0x06010652 RID: 67154 RVA: 0x006568FE File Offset: 0x00654AFE
		[XmlAttribute]
		public bool PreserveEmptyValues
		{
			get
			{
				return this.preserveEmptyValuesField;
			}
			set
			{
				this.preserveEmptyValuesField = value;
			}
		}

		// Token: 0x17005128 RID: 20776
		// (get) Token: 0x06010653 RID: 67155 RVA: 0x00656907 File Offset: 0x00654B07
		// (set) Token: 0x06010654 RID: 67156 RVA: 0x0065690F File Offset: 0x00654B0F
		[XmlIgnore]
		public bool PreserveEmptyValuesSpecified
		{
			get
			{
				return this.preserveEmptyValuesFieldSpecified;
			}
			set
			{
				this.preserveEmptyValuesFieldSpecified = value;
			}
		}

		// Token: 0x17005129 RID: 20777
		// (get) Token: 0x06010655 RID: 67157 RVA: 0x00656918 File Offset: 0x00654B18
		// (set) Token: 0x06010656 RID: 67158 RVA: 0x00656920 File Offset: 0x00654B20
		[XmlAttribute]
		public bool StrictTypeCoercion
		{
			get
			{
				return this.strictTypeCoercionField;
			}
			set
			{
				this.strictTypeCoercionField = value;
			}
		}

		// Token: 0x1700512A RID: 20778
		// (get) Token: 0x06010657 RID: 67159 RVA: 0x00656929 File Offset: 0x00654B29
		// (set) Token: 0x06010658 RID: 67160 RVA: 0x00656931 File Offset: 0x00654B31
		[XmlIgnore]
		public bool StrictTypeCoercionSpecified
		{
			get
			{
				return this.strictTypeCoercionFieldSpecified;
			}
			set
			{
				this.strictTypeCoercionFieldSpecified = value;
			}
		}

		// Token: 0x1700512B RID: 20779
		// (get) Token: 0x06010659 RID: 67161 RVA: 0x0065693A File Offset: 0x00654B3A
		// (set) Token: 0x0601065A RID: 67162 RVA: 0x00656942 File Offset: 0x00654B42
		[XmlAttribute]
		public string TitleResource
		{
			get
			{
				return this.titleResourceField;
			}
			set
			{
				this.titleResourceField = value;
			}
		}

		// Token: 0x1700512C RID: 20780
		// (get) Token: 0x0601065B RID: 67163 RVA: 0x0065694B File Offset: 0x00654B4B
		// (set) Token: 0x0601065C RID: 67164 RVA: 0x00656953 File Offset: 0x00654B53
		[XmlAttribute]
		public string DescriptionResource
		{
			get
			{
				return this.descriptionResourceField;
			}
			set
			{
				this.descriptionResourceField = value;
			}
		}

		// Token: 0x1700512D RID: 20781
		// (get) Token: 0x0601065D RID: 67165 RVA: 0x0065695C File Offset: 0x00654B5C
		// (set) Token: 0x0601065E RID: 67166 RVA: 0x00656964 File Offset: 0x00654B64
		[XmlAttribute]
		public string DataSource
		{
			get
			{
				return this.dataSourceField;
			}
			set
			{
				this.dataSourceField = value;
			}
		}

		// Token: 0x1700512E RID: 20782
		// (get) Token: 0x0601065F RID: 67167 RVA: 0x0065696D File Offset: 0x00654B6D
		// (set) Token: 0x06010660 RID: 67168 RVA: 0x00656975 File Offset: 0x00654B75
		[XmlAttribute]
		public string ValidationFormula
		{
			get
			{
				return this.validationFormulaField;
			}
			set
			{
				this.validationFormulaField = value;
			}
		}

		// Token: 0x1700512F RID: 20783
		// (get) Token: 0x06010661 RID: 67169 RVA: 0x0065697E File Offset: 0x00654B7E
		// (set) Token: 0x06010662 RID: 67170 RVA: 0x00656986 File Offset: 0x00654B86
		[XmlAttribute]
		public string ValidationMessage
		{
			get
			{
				return this.validationMessageField;
			}
			set
			{
				this.validationMessageField = value;
			}
		}

		// Token: 0x17005130 RID: 20784
		// (get) Token: 0x06010663 RID: 67171 RVA: 0x0065698F File Offset: 0x00654B8F
		// (set) Token: 0x06010664 RID: 67172 RVA: 0x00656997 File Offset: 0x00654B97
		[XmlAttribute]
		public bool DisableGridEditing
		{
			get
			{
				return this.disableGridEditingField;
			}
			set
			{
				this.disableGridEditingField = value;
			}
		}

		// Token: 0x17005131 RID: 20785
		// (get) Token: 0x06010665 RID: 67173 RVA: 0x006569A0 File Offset: 0x00654BA0
		// (set) Token: 0x06010666 RID: 67174 RVA: 0x006569A8 File Offset: 0x00654BA8
		[XmlIgnore]
		public bool DisableGridEditingSpecified
		{
			get
			{
				return this.disableGridEditingFieldSpecified;
			}
			set
			{
				this.disableGridEditingFieldSpecified = value;
			}
		}

		// Token: 0x17005132 RID: 20786
		// (get) Token: 0x06010667 RID: 67175 RVA: 0x006569B1 File Offset: 0x00654BB1
		// (set) Token: 0x06010668 RID: 67176 RVA: 0x006569B9 File Offset: 0x00654BB9
		[XmlAttribute]
		public SPBrowserFileHandling BrowserFileHandling
		{
			get
			{
				return this.browserFileHandlingField;
			}
			set
			{
				this.browserFileHandlingField = value;
			}
		}

		// Token: 0x17005133 RID: 20787
		// (get) Token: 0x06010669 RID: 67177 RVA: 0x006569C2 File Offset: 0x00654BC2
		// (set) Token: 0x0601066A RID: 67178 RVA: 0x006569CA File Offset: 0x00654BCA
		[XmlIgnore]
		public bool BrowserFileHandlingSpecified
		{
			get
			{
				return this.browserFileHandlingFieldSpecified;
			}
			set
			{
				this.browserFileHandlingFieldSpecified = value;
			}
		}

		// Token: 0x17005134 RID: 20788
		// (get) Token: 0x0601066B RID: 67179 RVA: 0x006569D3 File Offset: 0x00654BD3
		// (set) Token: 0x0601066C RID: 67180 RVA: 0x006569DB File Offset: 0x00654BDB
		[XmlAttribute]
		public bool HasUniqueRoleAssignments
		{
			get
			{
				return this.hasUniqueRoleAssignmentsField;
			}
			set
			{
				this.hasUniqueRoleAssignmentsField = value;
			}
		}

		// Token: 0x17005135 RID: 20789
		// (get) Token: 0x0601066D RID: 67181 RVA: 0x006569E4 File Offset: 0x00654BE4
		// (set) Token: 0x0601066E RID: 67182 RVA: 0x006569EC File Offset: 0x00654BEC
		[XmlIgnore]
		public bool HasUniqueRoleAssignmentsSpecified
		{
			get
			{
				return this.hasUniqueRoleAssignmentsFieldSpecified;
			}
			set
			{
				this.hasUniqueRoleAssignmentsFieldSpecified = value;
			}
		}

		// Token: 0x17005136 RID: 20790
		// (get) Token: 0x0601066F RID: 67183 RVA: 0x006569F5 File Offset: 0x00654BF5
		// (set) Token: 0x06010670 RID: 67184 RVA: 0x006569FD File Offset: 0x00654BFD
		[XmlAttribute]
		public bool ReadOnlyUI
		{
			get
			{
				return this.readOnlyUIField;
			}
			set
			{
				this.readOnlyUIField = value;
			}
		}

		// Token: 0x17005137 RID: 20791
		// (get) Token: 0x06010671 RID: 67185 RVA: 0x00656A06 File Offset: 0x00654C06
		// (set) Token: 0x06010672 RID: 67186 RVA: 0x00656A0E File Offset: 0x00654C0E
		[XmlIgnore]
		public bool ReadOnlyUISpecified
		{
			get
			{
				return this.readOnlyUIFieldSpecified;
			}
			set
			{
				this.readOnlyUIFieldSpecified = value;
			}
		}

		// Token: 0x17005138 RID: 20792
		// (get) Token: 0x06010673 RID: 67187 RVA: 0x00656A17 File Offset: 0x00654C17
		// (set) Token: 0x06010674 RID: 67188 RVA: 0x00656A1F File Offset: 0x00654C1F
		[XmlAttribute]
		public bool IncludedInMyFilesScope
		{
			get
			{
				return this.includedInMyFilesScopeField;
			}
			set
			{
				this.includedInMyFilesScopeField = value;
			}
		}

		// Token: 0x17005139 RID: 20793
		// (get) Token: 0x06010675 RID: 67189 RVA: 0x00656A28 File Offset: 0x00654C28
		// (set) Token: 0x06010676 RID: 67190 RVA: 0x00656A30 File Offset: 0x00654C30
		[XmlIgnore]
		public bool IncludedInMyFilesScopeSpecified
		{
			get
			{
				return this.includedInMyFilesScopeFieldSpecified;
			}
			set
			{
				this.includedInMyFilesScopeFieldSpecified = value;
			}
		}

		// Token: 0x1700513A RID: 20794
		// (get) Token: 0x06010677 RID: 67191 RVA: 0x00656A39 File Offset: 0x00654C39
		// (set) Token: 0x06010678 RID: 67192 RVA: 0x00656A41 File Offset: 0x00654C41
		[XmlAttribute]
		public bool EnableManagedIndexes
		{
			get
			{
				return this.enableManagedIndexesField;
			}
			set
			{
				this.enableManagedIndexesField = value;
			}
		}

		// Token: 0x1700513B RID: 20795
		// (get) Token: 0x06010679 RID: 67193 RVA: 0x00656A4A File Offset: 0x00654C4A
		// (set) Token: 0x0601067A RID: 67194 RVA: 0x00656A52 File Offset: 0x00654C52
		[XmlIgnore]
		public bool EnableManagedIndexesSpecified
		{
			get
			{
				return this.enableManagedIndexesFieldSpecified;
			}
			set
			{
				this.enableManagedIndexesFieldSpecified = value;
			}
		}

		// Token: 0x1700513C RID: 20796
		// (get) Token: 0x0601067B RID: 67195 RVA: 0x00656A5B File Offset: 0x00654C5B
		// (set) Token: 0x0601067C RID: 67196 RVA: 0x00656A63 File Offset: 0x00654C63
		[XmlAttribute]
		public DateTime Modified
		{
			get
			{
				return this.modifiedField;
			}
			set
			{
				this.modifiedField = value;
			}
		}

		// Token: 0x1700513D RID: 20797
		// (get) Token: 0x0601067D RID: 67197 RVA: 0x00656A6C File Offset: 0x00654C6C
		// (set) Token: 0x0601067E RID: 67198 RVA: 0x00656A74 File Offset: 0x00654C74
		[XmlIgnore]
		public bool ModifiedSpecified
		{
			get
			{
				return this.modifiedFieldSpecified;
			}
			set
			{
				this.modifiedFieldSpecified = value;
			}
		}

		// Token: 0x1700513E RID: 20798
		// (get) Token: 0x0601067F RID: 67199 RVA: 0x00656A7D File Offset: 0x00654C7D
		// (set) Token: 0x06010680 RID: 67200 RVA: 0x00656A85 File Offset: 0x00654C85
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

		// Token: 0x0400A73C RID: 42812
		private object[] itemsField;

		// Token: 0x0400A73D RID: 42813
		private string idField;

		// Token: 0x0400A73E RID: 42814
		private string titleField;

		// Token: 0x0400A73F RID: 42815
		private string rootFolderIdField;

		// Token: 0x0400A740 RID: 42816
		private string rootFolderUrlField;

		// Token: 0x0400A741 RID: 42817
		private string parentWebIdField;

		// Token: 0x0400A742 RID: 42818
		private string parentWebUrlField;

		// Token: 0x0400A743 RID: 42819
		private SPBaseType baseTypeField;

		// Token: 0x0400A744 RID: 42820
		private bool baseTypeFieldSpecified;

		// Token: 0x0400A745 RID: 42821
		private string baseTemplateField;

		// Token: 0x0400A746 RID: 42822
		private string templateFeatureIdField;

		// Token: 0x0400A747 RID: 42823
		private string descriptionField;

		// Token: 0x0400A748 RID: 42824
		private string directionField;

		// Token: 0x0400A749 RID: 42825
		private string documentTemplateIdField;

		// Token: 0x0400A74A RID: 42826
		private string eventSinkAssemblyField;

		// Token: 0x0400A74B RID: 42827
		private string sendToLocationNameField;

		// Token: 0x0400A74C RID: 42828
		private string sendToLocationUrlField;

		// Token: 0x0400A74D RID: 42829
		private string eventSinkClassField;

		// Token: 0x0400A74E RID: 42830
		private string eventSinkDataField;

		// Token: 0x0400A74F RID: 42831
		private string imageUrlField;

		// Token: 0x0400A750 RID: 42832
		private bool allowDeletionField;

		// Token: 0x0400A751 RID: 42833
		private bool allowDeletionFieldSpecified;

		// Token: 0x0400A752 RID: 42834
		private bool allowMultiResponsesField;

		// Token: 0x0400A753 RID: 42835
		private bool allowMultiResponsesFieldSpecified;

		// Token: 0x0400A754 RID: 42836
		private bool enableAttachmentsField;

		// Token: 0x0400A755 RID: 42837
		private bool enableAttachmentsFieldSpecified;

		// Token: 0x0400A756 RID: 42838
		private bool enableModerationField;

		// Token: 0x0400A757 RID: 42839
		private bool enableModerationFieldSpecified;

		// Token: 0x0400A758 RID: 42840
		private bool enableVersioningField;

		// Token: 0x0400A759 RID: 42841
		private bool enableVersioningFieldSpecified;

		// Token: 0x0400A75A RID: 42842
		private bool enableMinorVersionsField;

		// Token: 0x0400A75B RID: 42843
		private bool enableMinorVersionsFieldSpecified;

		// Token: 0x0400A75C RID: 42844
		private bool requestAccessEnabledField;

		// Token: 0x0400A75D RID: 42845
		private bool requestAccessEnabledFieldSpecified;

		// Token: 0x0400A75E RID: 42846
		private DraftVisibilityType draftVersionVisibilityField;

		// Token: 0x0400A75F RID: 42847
		private bool draftVersionVisibilityFieldSpecified;

		// Token: 0x0400A760 RID: 42848
		private bool forceCheckoutField;

		// Token: 0x0400A761 RID: 42849
		private bool forceCheckoutFieldSpecified;

		// Token: 0x0400A762 RID: 42850
		private bool excludeFromTemplateField;

		// Token: 0x0400A763 RID: 42851
		private bool excludeFromTemplateFieldSpecified;

		// Token: 0x0400A764 RID: 42852
		private bool hiddenField;

		// Token: 0x0400A765 RID: 42853
		private bool hiddenFieldSpecified;

		// Token: 0x0400A766 RID: 42854
		private bool multipleDataListField;

		// Token: 0x0400A767 RID: 42855
		private bool multipleDataListFieldSpecified;

		// Token: 0x0400A768 RID: 42856
		private bool orderedField;

		// Token: 0x0400A769 RID: 42857
		private bool orderedFieldSpecified;

		// Token: 0x0400A76A RID: 42858
		private bool showUserField;

		// Token: 0x0400A76B RID: 42859
		private bool showUserFieldSpecified;

		// Token: 0x0400A76C RID: 42860
		private bool enablePeopleSelectorField;

		// Token: 0x0400A76D RID: 42861
		private bool enablePeopleSelectorFieldSpecified;

		// Token: 0x0400A76E RID: 42862
		private bool enableResourceSelectorField;

		// Token: 0x0400A76F RID: 42863
		private bool enableResourceSelectorFieldSpecified;

		// Token: 0x0400A770 RID: 42864
		private bool noThrottleListOperationsField;

		// Token: 0x0400A771 RID: 42865
		private bool noThrottleListOperationsFieldSpecified;

		// Token: 0x0400A772 RID: 42866
		private string authorField;

		// Token: 0x0400A773 RID: 42867
		private DateTime createdField;

		// Token: 0x0400A774 RID: 42868
		private bool createdFieldSpecified;

		// Token: 0x0400A775 RID: 42869
		private bool onQuickLaunchField;

		// Token: 0x0400A776 RID: 42870
		private bool onQuickLaunchFieldSpecified;

		// Token: 0x0400A777 RID: 42871
		private int readSecurityField;

		// Token: 0x0400A778 RID: 42872
		private bool readSecurityFieldSpecified;

		// Token: 0x0400A779 RID: 42873
		private int writeSecurityField;

		// Token: 0x0400A77A RID: 42874
		private bool writeSecurityFieldSpecified;

		// Token: 0x0400A77B RID: 42875
		private int versionField;

		// Token: 0x0400A77C RID: 42876
		private bool versionFieldSpecified;

		// Token: 0x0400A77D RID: 42877
		private int majorVersionLimitField;

		// Token: 0x0400A77E RID: 42878
		private bool majorVersionLimitFieldSpecified;

		// Token: 0x0400A77F RID: 42879
		private int majorWithMinorVersionsLimitField;

		// Token: 0x0400A780 RID: 42880
		private bool majorWithMinorVersionsLimitFieldSpecified;

		// Token: 0x0400A781 RID: 42881
		private string emailAliasField;

		// Token: 0x0400A782 RID: 42882
		private bool enableContentTypesField;

		// Token: 0x0400A783 RID: 42883
		private bool enableContentTypesFieldSpecified;

		// Token: 0x0400A784 RID: 42884
		private bool navigateForFormsPagesField;

		// Token: 0x0400A785 RID: 42885
		private bool navigateForFormsPagesFieldSpecified;

		// Token: 0x0400A786 RID: 42886
		private bool needUpdateSiteClientTagField;

		// Token: 0x0400A787 RID: 42887
		private bool needUpdateSiteClientTagFieldSpecified;

		// Token: 0x0400A788 RID: 42888
		private bool enableDeployWithDependentListField;

		// Token: 0x0400A789 RID: 42889
		private bool enableDeployWithDependentListFieldSpecified;

		// Token: 0x0400A78A RID: 42890
		private bool enableFolderCreationField;

		// Token: 0x0400A78B RID: 42891
		private bool enableFolderCreationFieldSpecified;

		// Token: 0x0400A78C RID: 42892
		private DefaultItemOpen defaultItemOpenField;

		// Token: 0x0400A78D RID: 42893
		private bool defaultItemOpenFieldSpecified;

		// Token: 0x0400A78E RID: 42894
		private string defaultContentApprovalWorkflowIdField;

		// Token: 0x0400A78F RID: 42895
		private bool enableAssignToEmailField;

		// Token: 0x0400A790 RID: 42896
		private bool enableAssignToEmailFieldSpecified;

		// Token: 0x0400A791 RID: 42897
		private bool enableSyndicationField;

		// Token: 0x0400A792 RID: 42898
		private bool enableSyndicationFieldSpecified;

		// Token: 0x0400A793 RID: 42899
		private bool irmEnabledField;

		// Token: 0x0400A794 RID: 42900
		private bool irmEnabledFieldSpecified;

		// Token: 0x0400A795 RID: 42901
		private bool irmExpireField;

		// Token: 0x0400A796 RID: 42902
		private bool irmExpireFieldSpecified;

		// Token: 0x0400A797 RID: 42903
		private bool irmRejectField;

		// Token: 0x0400A798 RID: 42904
		private bool irmRejectFieldSpecified;

		// Token: 0x0400A799 RID: 42905
		private bool noCrawlField;

		// Token: 0x0400A79A RID: 42906
		private bool noCrawlFieldSpecified;

		// Token: 0x0400A79B RID: 42907
		private bool enforceDataValidationField;

		// Token: 0x0400A79C RID: 42908
		private bool enforceDataValidationFieldSpecified;

		// Token: 0x0400A79D RID: 42909
		private bool preserveEmptyValuesField;

		// Token: 0x0400A79E RID: 42910
		private bool preserveEmptyValuesFieldSpecified;

		// Token: 0x0400A79F RID: 42911
		private bool strictTypeCoercionField;

		// Token: 0x0400A7A0 RID: 42912
		private bool strictTypeCoercionFieldSpecified;

		// Token: 0x0400A7A1 RID: 42913
		private string titleResourceField;

		// Token: 0x0400A7A2 RID: 42914
		private string descriptionResourceField;

		// Token: 0x0400A7A3 RID: 42915
		private string dataSourceField;

		// Token: 0x0400A7A4 RID: 42916
		private string validationFormulaField;

		// Token: 0x0400A7A5 RID: 42917
		private string validationMessageField;

		// Token: 0x0400A7A6 RID: 42918
		private bool disableGridEditingField;

		// Token: 0x0400A7A7 RID: 42919
		private bool disableGridEditingFieldSpecified;

		// Token: 0x0400A7A8 RID: 42920
		private SPBrowserFileHandling browserFileHandlingField;

		// Token: 0x0400A7A9 RID: 42921
		private bool browserFileHandlingFieldSpecified;

		// Token: 0x0400A7AA RID: 42922
		private bool hasUniqueRoleAssignmentsField;

		// Token: 0x0400A7AB RID: 42923
		private bool hasUniqueRoleAssignmentsFieldSpecified;

		// Token: 0x0400A7AC RID: 42924
		private bool readOnlyUIField;

		// Token: 0x0400A7AD RID: 42925
		private bool readOnlyUIFieldSpecified;

		// Token: 0x0400A7AE RID: 42926
		private bool includedInMyFilesScopeField;

		// Token: 0x0400A7AF RID: 42927
		private bool includedInMyFilesScopeFieldSpecified;

		// Token: 0x0400A7B0 RID: 42928
		private bool enableManagedIndexesField;

		// Token: 0x0400A7B1 RID: 42929
		private bool enableManagedIndexesFieldSpecified;

		// Token: 0x0400A7B2 RID: 42930
		private DateTime modifiedField;

		// Token: 0x0400A7B3 RID: 42931
		private bool modifiedFieldSpecified;

		// Token: 0x0400A7B4 RID: 42932
		private XmlAttribute[] anyAttrField;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200191D RID: 6429
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPView
	{
		// Token: 0x17004EDF RID: 20191
		// (get) Token: 0x0601018D RID: 65933 RVA: 0x00654051 File Offset: 0x00652251
		// (set) Token: 0x0601018E RID: 65934 RVA: 0x00654059 File Offset: 0x00652259
		[XmlElement("ParameterBindings", typeof(object))]
		[XmlElement("ViewBody", typeof(object))]
		[XmlElement("ViewData", typeof(object))]
		[XmlElement("ViewFields", typeof(SPFieldLinkCollection))]
		[XmlElement("Aggregations", typeof(object))]
		[XmlElement("CalendarSettings", typeof(object))]
		[XmlElement("CalendarViewStyles", typeof(object))]
		[XmlElement("Formats", typeof(object))]
		[XmlElement("GroupByFooter", typeof(object))]
		[XmlElement("GroupByHeader", typeof(object))]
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
		[XmlElement("ProjectedFields", typeof(object))]
		[XmlElement("Query", typeof(object))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("RowLimitExceeded", typeof(object))]
		[XmlElement("Script", typeof(object))]
		[XmlElement("Toolbar", typeof(object))]
		[XmlElement("View", typeof(object))]
		[XmlElement("ViewBidiHeader", typeof(object))]
		[XmlElement("ViewEmpty", typeof(object))]
		[XmlElement("RowLimit", typeof(object))]
		[XmlElement("ViewFooter", typeof(object))]
		[XmlElement("ViewHeader", typeof(object))]
		[XmlElement("ViewStyle", typeof(object))]
		[XmlElement("WebParts", typeof(object))]
		[XmlElement("Xsl", typeof(object))]
		[XmlElement("XslLink", typeof(object))]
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

		// Token: 0x17004EE0 RID: 20192
		// (get) Token: 0x0601018F RID: 65935 RVA: 0x00654062 File Offset: 0x00652262
		// (set) Token: 0x06010190 RID: 65936 RVA: 0x0065406A File Offset: 0x0065226A
		[XmlIgnore]
		[XmlElement("ItemsElementName")]
		public ItemsChoiceType1[] ItemsElementName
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

		// Token: 0x17004EE1 RID: 20193
		// (get) Token: 0x06010191 RID: 65937 RVA: 0x00654073 File Offset: 0x00652273
		// (set) Token: 0x06010192 RID: 65938 RVA: 0x0065407B File Offset: 0x0065227B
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

		// Token: 0x17004EE2 RID: 20194
		// (get) Token: 0x06010193 RID: 65939 RVA: 0x00654084 File Offset: 0x00652284
		// (set) Token: 0x06010194 RID: 65940 RVA: 0x0065408C File Offset: 0x0065228C
		[XmlAttribute]
		public bool DefaultView
		{
			get
			{
				return this.defaultViewField;
			}
			set
			{
				this.defaultViewField = value;
			}
		}

		// Token: 0x17004EE3 RID: 20195
		// (get) Token: 0x06010195 RID: 65941 RVA: 0x00654095 File Offset: 0x00652295
		// (set) Token: 0x06010196 RID: 65942 RVA: 0x0065409D File Offset: 0x0065229D
		[XmlIgnore]
		public bool DefaultViewSpecified
		{
			get
			{
				return this.defaultViewFieldSpecified;
			}
			set
			{
				this.defaultViewFieldSpecified = value;
			}
		}

		// Token: 0x17004EE4 RID: 20196
		// (get) Token: 0x06010197 RID: 65943 RVA: 0x006540A6 File Offset: 0x006522A6
		// (set) Token: 0x06010198 RID: 65944 RVA: 0x006540AE File Offset: 0x006522AE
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

		// Token: 0x17004EE5 RID: 20197
		// (get) Token: 0x06010199 RID: 65945 RVA: 0x006540B7 File Offset: 0x006522B7
		// (set) Token: 0x0601019A RID: 65946 RVA: 0x006540BF File Offset: 0x006522BF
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

		// Token: 0x17004EE6 RID: 20198
		// (get) Token: 0x0601019B RID: 65947 RVA: 0x006540C8 File Offset: 0x006522C8
		// (set) Token: 0x0601019C RID: 65948 RVA: 0x006540D0 File Offset: 0x006522D0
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

		// Token: 0x17004EE7 RID: 20199
		// (get) Token: 0x0601019D RID: 65949 RVA: 0x006540D9 File Offset: 0x006522D9
		// (set) Token: 0x0601019E RID: 65950 RVA: 0x006540E1 File Offset: 0x006522E1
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

		// Token: 0x17004EE8 RID: 20200
		// (get) Token: 0x0601019F RID: 65951 RVA: 0x006540EA File Offset: 0x006522EA
		// (set) Token: 0x060101A0 RID: 65952 RVA: 0x006540F2 File Offset: 0x006522F2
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

		// Token: 0x17004EE9 RID: 20201
		// (get) Token: 0x060101A1 RID: 65953 RVA: 0x006540FB File Offset: 0x006522FB
		// (set) Token: 0x060101A2 RID: 65954 RVA: 0x00654103 File Offset: 0x00652303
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

		// Token: 0x17004EEA RID: 20202
		// (get) Token: 0x060101A3 RID: 65955 RVA: 0x0065410C File Offset: 0x0065230C
		// (set) Token: 0x060101A4 RID: 65956 RVA: 0x00654114 File Offset: 0x00652314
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

		// Token: 0x17004EEB RID: 20203
		// (get) Token: 0x060101A5 RID: 65957 RVA: 0x0065411D File Offset: 0x0065231D
		// (set) Token: 0x060101A6 RID: 65958 RVA: 0x00654125 File Offset: 0x00652325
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

		// Token: 0x17004EEC RID: 20204
		// (get) Token: 0x060101A7 RID: 65959 RVA: 0x0065412E File Offset: 0x0065232E
		// (set) Token: 0x060101A8 RID: 65960 RVA: 0x00654136 File Offset: 0x00652336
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

		// Token: 0x17004EED RID: 20205
		// (get) Token: 0x060101A9 RID: 65961 RVA: 0x0065413F File Offset: 0x0065233F
		// (set) Token: 0x060101AA RID: 65962 RVA: 0x00654147 File Offset: 0x00652347
		[XmlAttribute]
		public SPViewScope Scope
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

		// Token: 0x17004EEE RID: 20206
		// (get) Token: 0x060101AB RID: 65963 RVA: 0x00654150 File Offset: 0x00652350
		// (set) Token: 0x060101AC RID: 65964 RVA: 0x00654158 File Offset: 0x00652358
		[XmlIgnore]
		public bool ScopeSpecified
		{
			get
			{
				return this.scopeFieldSpecified;
			}
			set
			{
				this.scopeFieldSpecified = value;
			}
		}

		// Token: 0x17004EEF RID: 20207
		// (get) Token: 0x060101AD RID: 65965 RVA: 0x00654161 File Offset: 0x00652361
		// (set) Token: 0x060101AE RID: 65966 RVA: 0x00654169 File Offset: 0x00652369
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

		// Token: 0x17004EF0 RID: 20208
		// (get) Token: 0x060101AF RID: 65967 RVA: 0x00654172 File Offset: 0x00652372
		// (set) Token: 0x060101B0 RID: 65968 RVA: 0x0065417A File Offset: 0x0065237A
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

		// Token: 0x17004EF1 RID: 20209
		// (get) Token: 0x060101B1 RID: 65969 RVA: 0x00654183 File Offset: 0x00652383
		// (set) Token: 0x060101B2 RID: 65970 RVA: 0x0065418B File Offset: 0x0065238B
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

		// Token: 0x17004EF2 RID: 20210
		// (get) Token: 0x060101B3 RID: 65971 RVA: 0x00654194 File Offset: 0x00652394
		// (set) Token: 0x060101B4 RID: 65972 RVA: 0x0065419C File Offset: 0x0065239C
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

		// Token: 0x17004EF3 RID: 20211
		// (get) Token: 0x060101B5 RID: 65973 RVA: 0x006541A5 File Offset: 0x006523A5
		// (set) Token: 0x060101B6 RID: 65974 RVA: 0x006541AD File Offset: 0x006523AD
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

		// Token: 0x17004EF4 RID: 20212
		// (get) Token: 0x060101B7 RID: 65975 RVA: 0x006541B6 File Offset: 0x006523B6
		// (set) Token: 0x060101B8 RID: 65976 RVA: 0x006541BE File Offset: 0x006523BE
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

		// Token: 0x17004EF5 RID: 20213
		// (get) Token: 0x060101B9 RID: 65977 RVA: 0x006541C7 File Offset: 0x006523C7
		// (set) Token: 0x060101BA RID: 65978 RVA: 0x006541CF File Offset: 0x006523CF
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

		// Token: 0x17004EF6 RID: 20214
		// (get) Token: 0x060101BB RID: 65979 RVA: 0x006541D8 File Offset: 0x006523D8
		// (set) Token: 0x060101BC RID: 65980 RVA: 0x006541E0 File Offset: 0x006523E0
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

		// Token: 0x17004EF7 RID: 20215
		// (get) Token: 0x060101BD RID: 65981 RVA: 0x006541E9 File Offset: 0x006523E9
		// (set) Token: 0x060101BE RID: 65982 RVA: 0x006541F1 File Offset: 0x006523F1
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

		// Token: 0x17004EF8 RID: 20216
		// (get) Token: 0x060101BF RID: 65983 RVA: 0x006541FA File Offset: 0x006523FA
		// (set) Token: 0x060101C0 RID: 65984 RVA: 0x00654202 File Offset: 0x00652402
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

		// Token: 0x17004EF9 RID: 20217
		// (get) Token: 0x060101C1 RID: 65985 RVA: 0x0065420B File Offset: 0x0065240B
		// (set) Token: 0x060101C2 RID: 65986 RVA: 0x00654213 File Offset: 0x00652413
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

		// Token: 0x17004EFA RID: 20218
		// (get) Token: 0x060101C3 RID: 65987 RVA: 0x0065421C File Offset: 0x0065241C
		// (set) Token: 0x060101C4 RID: 65988 RVA: 0x00654224 File Offset: 0x00652424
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

		// Token: 0x17004EFB RID: 20219
		// (get) Token: 0x060101C5 RID: 65989 RVA: 0x0065422D File Offset: 0x0065242D
		// (set) Token: 0x060101C6 RID: 65990 RVA: 0x00654235 File Offset: 0x00652435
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

		// Token: 0x17004EFC RID: 20220
		// (get) Token: 0x060101C7 RID: 65991 RVA: 0x0065423E File Offset: 0x0065243E
		// (set) Token: 0x060101C8 RID: 65992 RVA: 0x00654246 File Offset: 0x00652446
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

		// Token: 0x17004EFD RID: 20221
		// (get) Token: 0x060101C9 RID: 65993 RVA: 0x0065424F File Offset: 0x0065244F
		// (set) Token: 0x060101CA RID: 65994 RVA: 0x00654257 File Offset: 0x00652457
		[XmlAttribute]
		public bool TabularView
		{
			get
			{
				return this.tabularViewField;
			}
			set
			{
				this.tabularViewField = value;
			}
		}

		// Token: 0x17004EFE RID: 20222
		// (get) Token: 0x060101CB RID: 65995 RVA: 0x00654260 File Offset: 0x00652460
		// (set) Token: 0x060101CC RID: 65996 RVA: 0x00654268 File Offset: 0x00652468
		[XmlIgnore]
		public bool TabularViewSpecified
		{
			get
			{
				return this.tabularViewFieldSpecified;
			}
			set
			{
				this.tabularViewFieldSpecified = value;
			}
		}

		// Token: 0x17004EFF RID: 20223
		// (get) Token: 0x060101CD RID: 65997 RVA: 0x00654271 File Offset: 0x00652471
		// (set) Token: 0x060101CE RID: 65998 RVA: 0x00654279 File Offset: 0x00652479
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

		// Token: 0x0400A484 RID: 42116
		private object[] itemsField;

		// Token: 0x0400A485 RID: 42117
		private ItemsChoiceType1[] itemsElementNameField;

		// Token: 0x0400A486 RID: 42118
		private string nameField;

		// Token: 0x0400A487 RID: 42119
		private bool defaultViewField;

		// Token: 0x0400A488 RID: 42120
		private bool defaultViewFieldSpecified;

		// Token: 0x0400A489 RID: 42121
		private string typeField;

		// Token: 0x0400A48A RID: 42122
		private bool hiddenField;

		// Token: 0x0400A48B RID: 42123
		private bool hiddenFieldSpecified;

		// Token: 0x0400A48C RID: 42124
		private bool threadedField;

		// Token: 0x0400A48D RID: 42125
		private bool threadedFieldSpecified;

		// Token: 0x0400A48E RID: 42126
		private bool fPModifiedField;

		// Token: 0x0400A48F RID: 42127
		private bool fPModifiedFieldSpecified;

		// Token: 0x0400A490 RID: 42128
		private bool readOnlyField;

		// Token: 0x0400A491 RID: 42129
		private bool readOnlyFieldSpecified;

		// Token: 0x0400A492 RID: 42130
		private SPViewScope scopeField;

		// Token: 0x0400A493 RID: 42131
		private bool scopeFieldSpecified;

		// Token: 0x0400A494 RID: 42132
		private bool recurrenceRowsetField;

		// Token: 0x0400A495 RID: 42133
		private bool recurrenceRowsetFieldSpecified;

		// Token: 0x0400A496 RID: 42134
		private string moderationTypeField;

		// Token: 0x0400A497 RID: 42135
		private bool personalField;

		// Token: 0x0400A498 RID: 42136
		private bool personalFieldSpecified;

		// Token: 0x0400A499 RID: 42137
		private bool orderedViewField;

		// Token: 0x0400A49A RID: 42138
		private bool orderedViewFieldSpecified;

		// Token: 0x0400A49B RID: 42139
		private string displayNameField;

		// Token: 0x0400A49C RID: 42140
		private string contentTypeIdField;

		// Token: 0x0400A49D RID: 42141
		private string urlField;

		// Token: 0x0400A49E RID: 42142
		private string baseViewIDField;

		// Token: 0x0400A49F RID: 42143
		private string webPartTypeIdField;

		// Token: 0x0400A4A0 RID: 42144
		private string webPartZoneIDField;

		// Token: 0x0400A4A1 RID: 42145
		private string webPartIdPropertyField;

		// Token: 0x0400A4A2 RID: 42146
		private bool tabularViewField;

		// Token: 0x0400A4A3 RID: 42147
		private bool tabularViewFieldSpecified;

		// Token: 0x0400A4A4 RID: 42148
		private XmlAttribute[] anyAttrField;
	}
}

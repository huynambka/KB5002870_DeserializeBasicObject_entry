using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x02001924 RID: 6436
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPField
	{
		// Token: 0x17004F1E RID: 20254
		// (get) Token: 0x0601020F RID: 66063 RVA: 0x006544A0 File Offset: 0x006526A0
		// (set) Token: 0x06010210 RID: 66064 RVA: 0x006544A8 File Offset: 0x006526A8
		[XmlAnyElement]
		public XmlElement[] Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17004F1F RID: 20255
		// (get) Token: 0x06010211 RID: 66065 RVA: 0x006544B1 File Offset: 0x006526B1
		// (set) Token: 0x06010212 RID: 66066 RVA: 0x006544B9 File Offset: 0x006526B9
		[XmlAttribute]
		public string ID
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

		// Token: 0x17004F20 RID: 20256
		// (get) Token: 0x06010213 RID: 66067 RVA: 0x006544C2 File Offset: 0x006526C2
		// (set) Token: 0x06010214 RID: 66068 RVA: 0x006544CA File Offset: 0x006526CA
		[XmlAttribute]
		public string FieldId
		{
			get
			{
				return this.fieldIdField;
			}
			set
			{
				this.fieldIdField = value;
			}
		}

		// Token: 0x17004F21 RID: 20257
		// (get) Token: 0x06010215 RID: 66069 RVA: 0x006544D3 File Offset: 0x006526D3
		// (set) Token: 0x06010216 RID: 66070 RVA: 0x006544DB File Offset: 0x006526DB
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

		// Token: 0x17004F22 RID: 20258
		// (get) Token: 0x06010217 RID: 66071 RVA: 0x006544E4 File Offset: 0x006526E4
		// (set) Token: 0x06010218 RID: 66072 RVA: 0x006544EC File Offset: 0x006526EC
		[XmlAttribute]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x17004F23 RID: 20259
		// (get) Token: 0x06010219 RID: 66073 RVA: 0x006544F5 File Offset: 0x006526F5
		// (set) Token: 0x0601021A RID: 66074 RVA: 0x006544FD File Offset: 0x006526FD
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

		// Token: 0x17004F24 RID: 20260
		// (get) Token: 0x0601021B RID: 66075 RVA: 0x00654506 File Offset: 0x00652706
		// (set) Token: 0x0601021C RID: 66076 RVA: 0x0065450E File Offset: 0x0065270E
		[XmlAttribute]
		public int RowOrdinal
		{
			get
			{
				return this.rowOrdinalField;
			}
			set
			{
				this.rowOrdinalField = value;
			}
		}

		// Token: 0x17004F25 RID: 20261
		// (get) Token: 0x0601021D RID: 66077 RVA: 0x00654517 File Offset: 0x00652717
		// (set) Token: 0x0601021E RID: 66078 RVA: 0x0065451F File Offset: 0x0065271F
		[XmlIgnore]
		public bool RowOrdinalSpecified
		{
			get
			{
				return this.rowOrdinalFieldSpecified;
			}
			set
			{
				this.rowOrdinalFieldSpecified = value;
			}
		}

		// Token: 0x17004F26 RID: 20262
		// (get) Token: 0x0601021F RID: 66079 RVA: 0x00654528 File Offset: 0x00652728
		// (set) Token: 0x06010220 RID: 66080 RVA: 0x00654530 File Offset: 0x00652730
		[XmlAttribute]
		public int RowOrdinal2
		{
			get
			{
				return this.rowOrdinal2Field;
			}
			set
			{
				this.rowOrdinal2Field = value;
			}
		}

		// Token: 0x17004F27 RID: 20263
		// (get) Token: 0x06010221 RID: 66081 RVA: 0x00654539 File Offset: 0x00652739
		// (set) Token: 0x06010222 RID: 66082 RVA: 0x00654541 File Offset: 0x00652741
		[XmlIgnore]
		public bool RowOrdinal2Specified
		{
			get
			{
				return this.rowOrdinal2FieldSpecified;
			}
			set
			{
				this.rowOrdinal2FieldSpecified = value;
			}
		}

		// Token: 0x17004F28 RID: 20264
		// (get) Token: 0x06010223 RID: 66083 RVA: 0x0065454A File Offset: 0x0065274A
		// (set) Token: 0x06010224 RID: 66084 RVA: 0x00654552 File Offset: 0x00652752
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

		// Token: 0x17004F29 RID: 20265
		// (get) Token: 0x06010225 RID: 66085 RVA: 0x0065455B File Offset: 0x0065275B
		// (set) Token: 0x06010226 RID: 66086 RVA: 0x00654563 File Offset: 0x00652763
		[XmlAttribute]
		public string ColName
		{
			get
			{
				return this.colNameField;
			}
			set
			{
				this.colNameField = value;
			}
		}

		// Token: 0x17004F2A RID: 20266
		// (get) Token: 0x06010227 RID: 66087 RVA: 0x0065456C File Offset: 0x0065276C
		// (set) Token: 0x06010228 RID: 66088 RVA: 0x00654574 File Offset: 0x00652774
		[XmlAttribute]
		public string ColName2
		{
			get
			{
				return this.colName2Field;
			}
			set
			{
				this.colName2Field = value;
			}
		}

		// Token: 0x17004F2B RID: 20267
		// (get) Token: 0x06010229 RID: 66089 RVA: 0x0065457D File Offset: 0x0065277D
		// (set) Token: 0x0601022A RID: 66090 RVA: 0x00654585 File Offset: 0x00652785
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

		// Token: 0x17004F2C RID: 20268
		// (get) Token: 0x0601022B RID: 66091 RVA: 0x0065458E File Offset: 0x0065278E
		// (set) Token: 0x0601022C RID: 66092 RVA: 0x00654596 File Offset: 0x00652796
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

		// Token: 0x17004F2D RID: 20269
		// (get) Token: 0x0601022D RID: 66093 RVA: 0x0065459F File Offset: 0x0065279F
		// (set) Token: 0x0601022E RID: 66094 RVA: 0x006545A7 File Offset: 0x006527A7
		[XmlAttribute]
		public string DefaultValue
		{
			get
			{
				return this.defaultValueField;
			}
			set
			{
				this.defaultValueField = value;
			}
		}

		// Token: 0x17004F2E RID: 20270
		// (get) Token: 0x0601022F RID: 66095 RVA: 0x006545B0 File Offset: 0x006527B0
		// (set) Token: 0x06010230 RID: 66096 RVA: 0x006545B8 File Offset: 0x006527B8
		[XmlAttribute]
		public string DefaultFormula
		{
			get
			{
				return this.defaultFormulaField;
			}
			set
			{
				this.defaultFormulaField = value;
			}
		}

		// Token: 0x17004F2F RID: 20271
		// (get) Token: 0x06010231 RID: 66097 RVA: 0x006545C1 File Offset: 0x006527C1
		// (set) Token: 0x06010232 RID: 66098 RVA: 0x006545C9 File Offset: 0x006527C9
		[XmlAttribute]
		public string FromBaseType
		{
			get
			{
				return this.fromBaseTypeField;
			}
			set
			{
				this.fromBaseTypeField = value;
			}
		}

		// Token: 0x17004F30 RID: 20272
		// (get) Token: 0x06010233 RID: 66099 RVA: 0x006545D2 File Offset: 0x006527D2
		// (set) Token: 0x06010234 RID: 66100 RVA: 0x006545DA File Offset: 0x006527DA
		[XmlAttribute]
		public string Sealed
		{
			get
			{
				return this.sealedField;
			}
			set
			{
				this.sealedField = value;
			}
		}

		// Token: 0x17004F31 RID: 20273
		// (get) Token: 0x06010235 RID: 66101 RVA: 0x006545E3 File Offset: 0x006527E3
		// (set) Token: 0x06010236 RID: 66102 RVA: 0x006545EB File Offset: 0x006527EB
		[XmlAttribute]
		public string CanToggleHidden
		{
			get
			{
				return this.canToggleHiddenField;
			}
			set
			{
				this.canToggleHiddenField = value;
			}
		}

		// Token: 0x17004F32 RID: 20274
		// (get) Token: 0x06010237 RID: 66103 RVA: 0x006545F4 File Offset: 0x006527F4
		// (set) Token: 0x06010238 RID: 66104 RVA: 0x006545FC File Offset: 0x006527FC
		[XmlAttribute]
		public string DisplaySize
		{
			get
			{
				return this.displaySizeField;
			}
			set
			{
				this.displaySizeField = value;
			}
		}

		// Token: 0x17004F33 RID: 20275
		// (get) Token: 0x06010239 RID: 66105 RVA: 0x00654605 File Offset: 0x00652805
		// (set) Token: 0x0601023A RID: 66106 RVA: 0x0065460D File Offset: 0x0065280D
		[XmlAttribute]
		public string Required
		{
			get
			{
				return this.requiredField;
			}
			set
			{
				this.requiredField = value;
			}
		}

		// Token: 0x17004F34 RID: 20276
		// (get) Token: 0x0601023B RID: 66107 RVA: 0x00654616 File Offset: 0x00652816
		// (set) Token: 0x0601023C RID: 66108 RVA: 0x0065461E File Offset: 0x0065281E
		[XmlAttribute]
		public string ReadOnly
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

		// Token: 0x17004F35 RID: 20277
		// (get) Token: 0x0601023D RID: 66109 RVA: 0x00654627 File Offset: 0x00652827
		// (set) Token: 0x0601023E RID: 66110 RVA: 0x0065462F File Offset: 0x0065282F
		[XmlAttribute]
		public string Hidden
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

		// Token: 0x17004F36 RID: 20278
		// (get) Token: 0x0601023F RID: 66111 RVA: 0x00654638 File Offset: 0x00652838
		// (set) Token: 0x06010240 RID: 66112 RVA: 0x00654640 File Offset: 0x00652840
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

		// Token: 0x17004F37 RID: 20279
		// (get) Token: 0x06010241 RID: 66113 RVA: 0x00654649 File Offset: 0x00652849
		// (set) Token: 0x06010242 RID: 66114 RVA: 0x00654651 File Offset: 0x00652851
		[XmlAttribute]
		public string IMEMode
		{
			get
			{
				return this.iMEModeField;
			}
			set
			{
				this.iMEModeField = value;
			}
		}

		// Token: 0x17004F38 RID: 20280
		// (get) Token: 0x06010243 RID: 66115 RVA: 0x0065465A File Offset: 0x0065285A
		// (set) Token: 0x06010244 RID: 66116 RVA: 0x00654662 File Offset: 0x00652862
		[XmlAttribute]
		public string SortableBySchema
		{
			get
			{
				return this.sortableBySchemaField;
			}
			set
			{
				this.sortableBySchemaField = value;
			}
		}

		// Token: 0x17004F39 RID: 20281
		// (get) Token: 0x06010245 RID: 66117 RVA: 0x0065466B File Offset: 0x0065286B
		// (set) Token: 0x06010246 RID: 66118 RVA: 0x00654673 File Offset: 0x00652873
		[XmlAttribute]
		public string Sortable
		{
			get
			{
				return this.sortableField;
			}
			set
			{
				this.sortableField = value;
			}
		}

		// Token: 0x17004F3A RID: 20282
		// (get) Token: 0x06010247 RID: 66119 RVA: 0x0065467C File Offset: 0x0065287C
		// (set) Token: 0x06010248 RID: 66120 RVA: 0x00654684 File Offset: 0x00652884
		[XmlAttribute]
		public string FilterableBySchema
		{
			get
			{
				return this.filterableBySchemaField;
			}
			set
			{
				this.filterableBySchemaField = value;
			}
		}

		// Token: 0x17004F3B RID: 20283
		// (get) Token: 0x06010249 RID: 66121 RVA: 0x0065468D File Offset: 0x0065288D
		// (set) Token: 0x0601024A RID: 66122 RVA: 0x00654695 File Offset: 0x00652895
		[XmlAttribute]
		public string Filterable
		{
			get
			{
				return this.filterableField;
			}
			set
			{
				this.filterableField = value;
			}
		}

		// Token: 0x17004F3C RID: 20284
		// (get) Token: 0x0601024B RID: 66123 RVA: 0x0065469E File Offset: 0x0065289E
		// (set) Token: 0x0601024C RID: 66124 RVA: 0x006546A6 File Offset: 0x006528A6
		[XmlAttribute]
		public string FilterableNoRecurrenceBySchema
		{
			get
			{
				return this.filterableNoRecurrenceBySchemaField;
			}
			set
			{
				this.filterableNoRecurrenceBySchemaField = value;
			}
		}

		// Token: 0x17004F3D RID: 20285
		// (get) Token: 0x0601024D RID: 66125 RVA: 0x006546AF File Offset: 0x006528AF
		// (set) Token: 0x0601024E RID: 66126 RVA: 0x006546B7 File Offset: 0x006528B7
		[XmlAttribute]
		public string FilterableNoRecurrence
		{
			get
			{
				return this.filterableNoRecurrenceField;
			}
			set
			{
				this.filterableNoRecurrenceField = value;
			}
		}

		// Token: 0x17004F3E RID: 20286
		// (get) Token: 0x0601024F RID: 66127 RVA: 0x006546C0 File Offset: 0x006528C0
		// (set) Token: 0x06010250 RID: 66128 RVA: 0x006546C8 File Offset: 0x006528C8
		[XmlAttribute]
		public string Reorderable
		{
			get
			{
				return this.reorderableField;
			}
			set
			{
				this.reorderableField = value;
			}
		}

		// Token: 0x17004F3F RID: 20287
		// (get) Token: 0x06010251 RID: 66129 RVA: 0x006546D1 File Offset: 0x006528D1
		// (set) Token: 0x06010252 RID: 66130 RVA: 0x006546D9 File Offset: 0x006528D9
		[XmlAttribute]
		public string Format
		{
			get
			{
				return this.formatField;
			}
			set
			{
				this.formatField = value;
			}
		}

		// Token: 0x17004F40 RID: 20288
		// (get) Token: 0x06010253 RID: 66131 RVA: 0x006546E2 File Offset: 0x006528E2
		// (set) Token: 0x06010254 RID: 66132 RVA: 0x006546EA File Offset: 0x006528EA
		[XmlAttribute]
		public string FillInChoice
		{
			get
			{
				return this.fillInChoiceField;
			}
			set
			{
				this.fillInChoiceField = value;
			}
		}

		// Token: 0x17004F41 RID: 20289
		// (get) Token: 0x06010255 RID: 66133 RVA: 0x006546F3 File Offset: 0x006528F3
		// (set) Token: 0x06010256 RID: 66134 RVA: 0x006546FB File Offset: 0x006528FB
		[XmlAttribute]
		public string SchemaXml
		{
			get
			{
				return this.schemaXmlField;
			}
			set
			{
				this.schemaXmlField = value;
			}
		}

		// Token: 0x17004F42 RID: 20290
		// (get) Token: 0x06010257 RID: 66135 RVA: 0x00654704 File Offset: 0x00652904
		// (set) Token: 0x06010258 RID: 66136 RVA: 0x0065470C File Offset: 0x0065290C
		[XmlAttribute]
		public string JSLink
		{
			get
			{
				return this.jSLinkField;
			}
			set
			{
				this.jSLinkField = value;
			}
		}

		// Token: 0x17004F43 RID: 20291
		// (get) Token: 0x06010259 RID: 66137 RVA: 0x00654715 File Offset: 0x00652915
		// (set) Token: 0x0601025A RID: 66138 RVA: 0x0065471D File Offset: 0x0065291D
		[XmlAttribute]
		public string CAMLRendering
		{
			get
			{
				return this.cAMLRenderingField;
			}
			set
			{
				this.cAMLRenderingField = value;
			}
		}

		// Token: 0x17004F44 RID: 20292
		// (get) Token: 0x0601025B RID: 66139 RVA: 0x00654726 File Offset: 0x00652926
		// (set) Token: 0x0601025C RID: 66140 RVA: 0x0065472E File Offset: 0x0065292E
		[XmlAttribute]
		public string ServerRender
		{
			get
			{
				return this.serverRenderField;
			}
			set
			{
				this.serverRenderField = value;
			}
		}

		// Token: 0x17004F45 RID: 20293
		// (get) Token: 0x0601025D RID: 66141 RVA: 0x00654737 File Offset: 0x00652937
		// (set) Token: 0x0601025E RID: 66142 RVA: 0x0065473F File Offset: 0x0065293F
		[XmlAttribute]
		public string ListItemMenu
		{
			get
			{
				return this.listItemMenuField;
			}
			set
			{
				this.listItemMenuField = value;
			}
		}

		// Token: 0x17004F46 RID: 20294
		// (get) Token: 0x0601025F RID: 66143 RVA: 0x00654748 File Offset: 0x00652948
		// (set) Token: 0x06010260 RID: 66144 RVA: 0x00654750 File Offset: 0x00652950
		[XmlAttribute]
		public string ListItemMenuAllowed
		{
			get
			{
				return this.listItemMenuAllowedField;
			}
			set
			{
				this.listItemMenuAllowedField = value;
			}
		}

		// Token: 0x17004F47 RID: 20295
		// (get) Token: 0x06010261 RID: 66145 RVA: 0x00654759 File Offset: 0x00652959
		// (set) Token: 0x06010262 RID: 66146 RVA: 0x00654761 File Offset: 0x00652961
		[XmlAttribute]
		public string LinkToItem
		{
			get
			{
				return this.linkToItemField;
			}
			set
			{
				this.linkToItemField = value;
			}
		}

		// Token: 0x17004F48 RID: 20296
		// (get) Token: 0x06010263 RID: 66147 RVA: 0x0065476A File Offset: 0x0065296A
		// (set) Token: 0x06010264 RID: 66148 RVA: 0x00654772 File Offset: 0x00652972
		[XmlAttribute]
		public string LinkToItemAllowed
		{
			get
			{
				return this.linkToItemAllowedField;
			}
			set
			{
				this.linkToItemAllowedField = value;
			}
		}

		// Token: 0x17004F49 RID: 20297
		// (get) Token: 0x06010265 RID: 66149 RVA: 0x0065477B File Offset: 0x0065297B
		// (set) Token: 0x06010266 RID: 66150 RVA: 0x00654783 File Offset: 0x00652983
		[XmlAttribute]
		public string CalloutMenu
		{
			get
			{
				return this.calloutMenuField;
			}
			set
			{
				this.calloutMenuField = value;
			}
		}

		// Token: 0x17004F4A RID: 20298
		// (get) Token: 0x06010267 RID: 66151 RVA: 0x0065478C File Offset: 0x0065298C
		// (set) Token: 0x06010268 RID: 66152 RVA: 0x00654794 File Offset: 0x00652994
		[XmlAttribute]
		public string CalloutMenuAllowed
		{
			get
			{
				return this.calloutMenuAllowedField;
			}
			set
			{
				this.calloutMenuAllowedField = value;
			}
		}

		// Token: 0x17004F4B RID: 20299
		// (get) Token: 0x06010269 RID: 66153 RVA: 0x0065479D File Offset: 0x0065299D
		// (set) Token: 0x0601026A RID: 66154 RVA: 0x006547A5 File Offset: 0x006529A5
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

		// Token: 0x0400A4F5 RID: 42229
		private XmlElement[] anyField;

		// Token: 0x0400A4F6 RID: 42230
		private string idField;

		// Token: 0x0400A4F7 RID: 42231
		private string fieldIdField;

		// Token: 0x0400A4F8 RID: 42232
		private string nameField;

		// Token: 0x0400A4F9 RID: 42233
		private string valueField;

		// Token: 0x0400A4FA RID: 42234
		private string displayNameField;

		// Token: 0x0400A4FB RID: 42235
		private int rowOrdinalField;

		// Token: 0x0400A4FC RID: 42236
		private bool rowOrdinalFieldSpecified;

		// Token: 0x0400A4FD RID: 42237
		private int rowOrdinal2Field;

		// Token: 0x0400A4FE RID: 42238
		private bool rowOrdinal2FieldSpecified;

		// Token: 0x0400A4FF RID: 42239
		private string typeField;

		// Token: 0x0400A500 RID: 42240
		private string colNameField;

		// Token: 0x0400A501 RID: 42241
		private string colName2Field;

		// Token: 0x0400A502 RID: 42242
		private string titleField;

		// Token: 0x0400A503 RID: 42243
		private string descriptionField;

		// Token: 0x0400A504 RID: 42244
		private string defaultValueField;

		// Token: 0x0400A505 RID: 42245
		private string defaultFormulaField;

		// Token: 0x0400A506 RID: 42246
		private string fromBaseTypeField;

		// Token: 0x0400A507 RID: 42247
		private string sealedField;

		// Token: 0x0400A508 RID: 42248
		private string canToggleHiddenField;

		// Token: 0x0400A509 RID: 42249
		private string displaySizeField;

		// Token: 0x0400A50A RID: 42250
		private string requiredField;

		// Token: 0x0400A50B RID: 42251
		private string readOnlyField;

		// Token: 0x0400A50C RID: 42252
		private string hiddenField;

		// Token: 0x0400A50D RID: 42253
		private string directionField;

		// Token: 0x0400A50E RID: 42254
		private string iMEModeField;

		// Token: 0x0400A50F RID: 42255
		private string sortableBySchemaField;

		// Token: 0x0400A510 RID: 42256
		private string sortableField;

		// Token: 0x0400A511 RID: 42257
		private string filterableBySchemaField;

		// Token: 0x0400A512 RID: 42258
		private string filterableField;

		// Token: 0x0400A513 RID: 42259
		private string filterableNoRecurrenceBySchemaField;

		// Token: 0x0400A514 RID: 42260
		private string filterableNoRecurrenceField;

		// Token: 0x0400A515 RID: 42261
		private string reorderableField;

		// Token: 0x0400A516 RID: 42262
		private string formatField;

		// Token: 0x0400A517 RID: 42263
		private string fillInChoiceField;

		// Token: 0x0400A518 RID: 42264
		private string schemaXmlField;

		// Token: 0x0400A519 RID: 42265
		private string jSLinkField;

		// Token: 0x0400A51A RID: 42266
		private string cAMLRenderingField;

		// Token: 0x0400A51B RID: 42267
		private string serverRenderField;

		// Token: 0x0400A51C RID: 42268
		private string listItemMenuField;

		// Token: 0x0400A51D RID: 42269
		private string listItemMenuAllowedField;

		// Token: 0x0400A51E RID: 42270
		private string linkToItemField;

		// Token: 0x0400A51F RID: 42271
		private string linkToItemAllowedField;

		// Token: 0x0400A520 RID: 42272
		private string calloutMenuField;

		// Token: 0x0400A521 RID: 42273
		private string calloutMenuAllowedField;

		// Token: 0x0400A522 RID: 42274
		private XmlAttribute[] anyAttrField;
	}
}

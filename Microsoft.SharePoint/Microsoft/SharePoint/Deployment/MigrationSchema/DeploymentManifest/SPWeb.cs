using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200196B RID: 6507
	[GeneratedCode("xsd", "4.6.81.0")]
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SPWeb
	{
		// Token: 0x1700516D RID: 20845
		// (get) Token: 0x060106E8 RID: 67304 RVA: 0x00656DF4 File Offset: 0x00654FF4
		// (set) Token: 0x060106E9 RID: 67305 RVA: 0x00656DFC File Offset: 0x00654FFC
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

		// Token: 0x1700516E RID: 20846
		// (get) Token: 0x060106EA RID: 67306 RVA: 0x00656E05 File Offset: 0x00655005
		// (set) Token: 0x060106EB RID: 67307 RVA: 0x00656E0D File Offset: 0x0065500D
		[XmlArrayItem("EventReceiver", IsNullable = false)]
		public SPEventReceiverDefinition[] SiteEventReceivers
		{
			get
			{
				return this.siteEventReceiversField;
			}
			set
			{
				this.siteEventReceiversField = value;
			}
		}

		// Token: 0x1700516F RID: 20847
		// (get) Token: 0x060106EC RID: 67308 RVA: 0x00656E16 File Offset: 0x00655016
		// (set) Token: 0x060106ED RID: 67309 RVA: 0x00656E1E File Offset: 0x0065501E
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

		// Token: 0x17005170 RID: 20848
		// (get) Token: 0x060106EE RID: 67310 RVA: 0x00656E27 File Offset: 0x00655027
		// (set) Token: 0x060106EF RID: 67311 RVA: 0x00656E2F File Offset: 0x0065502F
		[XmlArrayItem("UserCustomAction", IsNullable = false)]
		public SPUserCustomActionDefinition[] UserCustomActions
		{
			get
			{
				return this.userCustomActionsField;
			}
			set
			{
				this.userCustomActionsField = value;
			}
		}

		// Token: 0x17005171 RID: 20849
		// (get) Token: 0x060106F0 RID: 67312 RVA: 0x00656E38 File Offset: 0x00655038
		// (set) Token: 0x060106F1 RID: 67313 RVA: 0x00656E40 File Offset: 0x00655040
		[XmlArrayItem("Resource", IsNullable = false)]
		public SPUserResourceDefinition[] Resources
		{
			get
			{
				return this.resourcesField;
			}
			set
			{
				this.resourcesField = value;
			}
		}

		// Token: 0x17005172 RID: 20850
		// (get) Token: 0x060106F2 RID: 67314 RVA: 0x00656E49 File Offset: 0x00655049
		// (set) Token: 0x060106F3 RID: 67315 RVA: 0x00656E51 File Offset: 0x00655051
		[XmlArrayItem("UserSolution", IsNullable = false)]
		public SPUserSolution[] UserSolutions
		{
			get
			{
				return this.userSolutionsField;
			}
			set
			{
				this.userSolutionsField = value;
			}
		}

		// Token: 0x17005173 RID: 20851
		// (get) Token: 0x060106F4 RID: 67316 RVA: 0x00656E5A File Offset: 0x0065505A
		// (set) Token: 0x060106F5 RID: 67317 RVA: 0x00656E62 File Offset: 0x00655062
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

		// Token: 0x17005174 RID: 20852
		// (get) Token: 0x060106F6 RID: 67318 RVA: 0x00656E6B File Offset: 0x0065506B
		// (set) Token: 0x060106F7 RID: 67319 RVA: 0x00656E73 File Offset: 0x00655073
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

		// Token: 0x17005175 RID: 20853
		// (get) Token: 0x060106F8 RID: 67320 RVA: 0x00656E7C File Offset: 0x0065507C
		// (set) Token: 0x060106F9 RID: 67321 RVA: 0x00656E84 File Offset: 0x00655084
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

		// Token: 0x17005176 RID: 20854
		// (get) Token: 0x060106FA RID: 67322 RVA: 0x00656E8D File Offset: 0x0065508D
		// (set) Token: 0x060106FB RID: 67323 RVA: 0x00656E95 File Offset: 0x00655095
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

		// Token: 0x17005177 RID: 20855
		// (get) Token: 0x060106FC RID: 67324 RVA: 0x00656E9E File Offset: 0x0065509E
		// (set) Token: 0x060106FD RID: 67325 RVA: 0x00656EA6 File Offset: 0x006550A6
		[XmlAttribute]
		public string Locale
		{
			get
			{
				return this.localeField;
			}
			set
			{
				this.localeField = value;
			}
		}

		// Token: 0x17005178 RID: 20856
		// (get) Token: 0x060106FE RID: 67326 RVA: 0x00656EAF File Offset: 0x006550AF
		// (set) Token: 0x060106FF RID: 67327 RVA: 0x00656EB7 File Offset: 0x006550B7
		[XmlAttribute]
		public long Language
		{
			get
			{
				return this.languageField;
			}
			set
			{
				this.languageField = value;
			}
		}

		// Token: 0x17005179 RID: 20857
		// (get) Token: 0x06010700 RID: 67328 RVA: 0x00656EC0 File Offset: 0x006550C0
		// (set) Token: 0x06010701 RID: 67329 RVA: 0x00656EC8 File Offset: 0x006550C8
		[XmlIgnore]
		public bool LanguageSpecified
		{
			get
			{
				return this.languageFieldSpecified;
			}
			set
			{
				this.languageFieldSpecified = value;
			}
		}

		// Token: 0x1700517A RID: 20858
		// (get) Token: 0x06010702 RID: 67330 RVA: 0x00656ED1 File Offset: 0x006550D1
		// (set) Token: 0x06010703 RID: 67331 RVA: 0x00656ED9 File Offset: 0x006550D9
		[XmlAttribute]
		public bool IsRootWeb
		{
			get
			{
				return this.isRootWebField;
			}
			set
			{
				this.isRootWebField = value;
			}
		}

		// Token: 0x1700517B RID: 20859
		// (get) Token: 0x06010704 RID: 67332 RVA: 0x00656EE2 File Offset: 0x006550E2
		// (set) Token: 0x06010705 RID: 67333 RVA: 0x00656EEA File Offset: 0x006550EA
		[XmlAttribute]
		public string ServerRelativeUrl
		{
			get
			{
				return this.serverRelativeUrlField;
			}
			set
			{
				this.serverRelativeUrlField = value;
			}
		}

		// Token: 0x1700517C RID: 20860
		// (get) Token: 0x06010706 RID: 67334 RVA: 0x00656EF3 File Offset: 0x006550F3
		// (set) Token: 0x06010707 RID: 67335 RVA: 0x00656EFB File Offset: 0x006550FB
		[XmlAttribute]
		public int CurrencyLocaleId
		{
			get
			{
				return this.currencyLocaleIdField;
			}
			set
			{
				this.currencyLocaleIdField = value;
			}
		}

		// Token: 0x1700517D RID: 20861
		// (get) Token: 0x06010708 RID: 67336 RVA: 0x00656F04 File Offset: 0x00655104
		// (set) Token: 0x06010709 RID: 67337 RVA: 0x00656F0C File Offset: 0x0065510C
		[XmlIgnore]
		public bool CurrencyLocaleIdSpecified
		{
			get
			{
				return this.currencyLocaleIdFieldSpecified;
			}
			set
			{
				this.currencyLocaleIdFieldSpecified = value;
			}
		}

		// Token: 0x1700517E RID: 20862
		// (get) Token: 0x0601070A RID: 67338 RVA: 0x00656F15 File Offset: 0x00655115
		// (set) Token: 0x0601070B RID: 67339 RVA: 0x00656F1D File Offset: 0x0065511D
		[XmlAttribute]
		public long RegionalSettingsLocaleId
		{
			get
			{
				return this.regionalSettingsLocaleIdField;
			}
			set
			{
				this.regionalSettingsLocaleIdField = value;
			}
		}

		// Token: 0x1700517F RID: 20863
		// (get) Token: 0x0601070C RID: 67340 RVA: 0x00656F26 File Offset: 0x00655126
		// (set) Token: 0x0601070D RID: 67341 RVA: 0x00656F2E File Offset: 0x0065512E
		[XmlIgnore]
		public bool RegionalSettingsLocaleIdSpecified
		{
			get
			{
				return this.regionalSettingsLocaleIdFieldSpecified;
			}
			set
			{
				this.regionalSettingsLocaleIdFieldSpecified = value;
			}
		}

		// Token: 0x17005180 RID: 20864
		// (get) Token: 0x0601070E RID: 67342 RVA: 0x00656F37 File Offset: 0x00655137
		// (set) Token: 0x0601070F RID: 67343 RVA: 0x00656F3F File Offset: 0x0065513F
		[XmlAttribute]
		public string RequestAccessEmail
		{
			get
			{
				return this.requestAccessEmailField;
			}
			set
			{
				this.requestAccessEmailField = value;
			}
		}

		// Token: 0x17005181 RID: 20865
		// (get) Token: 0x06010710 RID: 67344 RVA: 0x00656F48 File Offset: 0x00655148
		// (set) Token: 0x06010711 RID: 67345 RVA: 0x00656F50 File Offset: 0x00655150
		[XmlAttribute]
		public int TimeZoneId
		{
			get
			{
				return this.timeZoneIdField;
			}
			set
			{
				this.timeZoneIdField = value;
			}
		}

		// Token: 0x17005182 RID: 20866
		// (get) Token: 0x06010712 RID: 67346 RVA: 0x00656F59 File Offset: 0x00655159
		// (set) Token: 0x06010713 RID: 67347 RVA: 0x00656F61 File Offset: 0x00655161
		[XmlIgnore]
		public bool TimeZoneIdSpecified
		{
			get
			{
				return this.timeZoneIdFieldSpecified;
			}
			set
			{
				this.timeZoneIdFieldSpecified = value;
			}
		}

		// Token: 0x17005183 RID: 20867
		// (get) Token: 0x06010714 RID: 67348 RVA: 0x00656F6A File Offset: 0x0065516A
		// (set) Token: 0x06010715 RID: 67349 RVA: 0x00656F72 File Offset: 0x00655172
		[XmlAttribute]
		public bool Time24
		{
			get
			{
				return this.time24Field;
			}
			set
			{
				this.time24Field = value;
			}
		}

		// Token: 0x17005184 RID: 20868
		// (get) Token: 0x06010716 RID: 67350 RVA: 0x00656F7B File Offset: 0x0065517B
		// (set) Token: 0x06010717 RID: 67351 RVA: 0x00656F83 File Offset: 0x00655183
		[XmlIgnore]
		public bool Time24Specified
		{
			get
			{
				return this.time24FieldSpecified;
			}
			set
			{
				this.time24FieldSpecified = value;
			}
		}

		// Token: 0x17005185 RID: 20869
		// (get) Token: 0x06010718 RID: 67352 RVA: 0x00656F8C File Offset: 0x0065518C
		// (set) Token: 0x06010719 RID: 67353 RVA: 0x00656F94 File Offset: 0x00655194
		[XmlAttribute]
		public int CalendarType
		{
			get
			{
				return this.calendarTypeField;
			}
			set
			{
				this.calendarTypeField = value;
			}
		}

		// Token: 0x17005186 RID: 20870
		// (get) Token: 0x0601071A RID: 67354 RVA: 0x00656F9D File Offset: 0x0065519D
		// (set) Token: 0x0601071B RID: 67355 RVA: 0x00656FA5 File Offset: 0x006551A5
		[XmlIgnore]
		public bool CalendarTypeSpecified
		{
			get
			{
				return this.calendarTypeFieldSpecified;
			}
			set
			{
				this.calendarTypeFieldSpecified = value;
			}
		}

		// Token: 0x17005187 RID: 20871
		// (get) Token: 0x0601071C RID: 67356 RVA: 0x00656FAE File Offset: 0x006551AE
		// (set) Token: 0x0601071D RID: 67357 RVA: 0x00656FB6 File Offset: 0x006551B6
		[XmlAttribute]
		public int AdjustHijriDays
		{
			get
			{
				return this.adjustHijriDaysField;
			}
			set
			{
				this.adjustHijriDaysField = value;
			}
		}

		// Token: 0x17005188 RID: 20872
		// (get) Token: 0x0601071E RID: 67358 RVA: 0x00656FBF File Offset: 0x006551BF
		// (set) Token: 0x0601071F RID: 67359 RVA: 0x00656FC7 File Offset: 0x006551C7
		[XmlIgnore]
		public bool AdjustHijriDaysSpecified
		{
			get
			{
				return this.adjustHijriDaysFieldSpecified;
			}
			set
			{
				this.adjustHijriDaysFieldSpecified = value;
			}
		}

		// Token: 0x17005189 RID: 20873
		// (get) Token: 0x06010720 RID: 67360 RVA: 0x00656FD0 File Offset: 0x006551D0
		// (set) Token: 0x06010721 RID: 67361 RVA: 0x00656FD8 File Offset: 0x006551D8
		[XmlAttribute]
		public int Collation
		{
			get
			{
				return this.collationField;
			}
			set
			{
				this.collationField = value;
			}
		}

		// Token: 0x1700518A RID: 20874
		// (get) Token: 0x06010722 RID: 67362 RVA: 0x00656FE1 File Offset: 0x006551E1
		// (set) Token: 0x06010723 RID: 67363 RVA: 0x00656FE9 File Offset: 0x006551E9
		[XmlIgnore]
		public bool CollationSpecified
		{
			get
			{
				return this.collationFieldSpecified;
			}
			set
			{
				this.collationFieldSpecified = value;
			}
		}

		// Token: 0x1700518B RID: 20875
		// (get) Token: 0x06010724 RID: 67364 RVA: 0x00656FF2 File Offset: 0x006551F2
		// (set) Token: 0x06010725 RID: 67365 RVA: 0x00656FFA File Offset: 0x006551FA
		[XmlAttribute]
		public short AlternateCalendarType
		{
			get
			{
				return this.alternateCalendarTypeField;
			}
			set
			{
				this.alternateCalendarTypeField = value;
			}
		}

		// Token: 0x1700518C RID: 20876
		// (get) Token: 0x06010726 RID: 67366 RVA: 0x00657003 File Offset: 0x00655203
		// (set) Token: 0x06010727 RID: 67367 RVA: 0x0065700B File Offset: 0x0065520B
		[XmlIgnore]
		public bool AlternateCalendarTypeSpecified
		{
			get
			{
				return this.alternateCalendarTypeFieldSpecified;
			}
			set
			{
				this.alternateCalendarTypeFieldSpecified = value;
			}
		}

		// Token: 0x1700518D RID: 20877
		// (get) Token: 0x06010728 RID: 67368 RVA: 0x00657014 File Offset: 0x00655214
		// (set) Token: 0x06010729 RID: 67369 RVA: 0x0065701C File Offset: 0x0065521C
		[XmlAttribute]
		public bool ShowWeeks
		{
			get
			{
				return this.showWeeksField;
			}
			set
			{
				this.showWeeksField = value;
			}
		}

		// Token: 0x1700518E RID: 20878
		// (get) Token: 0x0601072A RID: 67370 RVA: 0x00657025 File Offset: 0x00655225
		// (set) Token: 0x0601072B RID: 67371 RVA: 0x0065702D File Offset: 0x0065522D
		[XmlIgnore]
		public bool ShowWeeksSpecified
		{
			get
			{
				return this.showWeeksFieldSpecified;
			}
			set
			{
				this.showWeeksFieldSpecified = value;
			}
		}

		// Token: 0x1700518F RID: 20879
		// (get) Token: 0x0601072C RID: 67372 RVA: 0x00657036 File Offset: 0x00655236
		// (set) Token: 0x0601072D RID: 67373 RVA: 0x0065703E File Offset: 0x0065523E
		[XmlAttribute]
		public short FirstWeekOfYear
		{
			get
			{
				return this.firstWeekOfYearField;
			}
			set
			{
				this.firstWeekOfYearField = value;
			}
		}

		// Token: 0x17005190 RID: 20880
		// (get) Token: 0x0601072E RID: 67374 RVA: 0x00657047 File Offset: 0x00655247
		// (set) Token: 0x0601072F RID: 67375 RVA: 0x0065704F File Offset: 0x0065524F
		[XmlIgnore]
		public bool FirstWeekOfYearSpecified
		{
			get
			{
				return this.firstWeekOfYearFieldSpecified;
			}
			set
			{
				this.firstWeekOfYearFieldSpecified = value;
			}
		}

		// Token: 0x17005191 RID: 20881
		// (get) Token: 0x06010730 RID: 67376 RVA: 0x00657058 File Offset: 0x00655258
		// (set) Token: 0x06010731 RID: 67377 RVA: 0x00657060 File Offset: 0x00655260
		[XmlAttribute]
		public short WorkDays
		{
			get
			{
				return this.workDaysField;
			}
			set
			{
				this.workDaysField = value;
			}
		}

		// Token: 0x17005192 RID: 20882
		// (get) Token: 0x06010732 RID: 67378 RVA: 0x00657069 File Offset: 0x00655269
		// (set) Token: 0x06010733 RID: 67379 RVA: 0x00657071 File Offset: 0x00655271
		[XmlIgnore]
		public bool WorkDaysSpecified
		{
			get
			{
				return this.workDaysFieldSpecified;
			}
			set
			{
				this.workDaysFieldSpecified = value;
			}
		}

		// Token: 0x17005193 RID: 20883
		// (get) Token: 0x06010734 RID: 67380 RVA: 0x0065707A File Offset: 0x0065527A
		// (set) Token: 0x06010735 RID: 67381 RVA: 0x00657082 File Offset: 0x00655282
		[XmlAttribute]
		public short WorkDayStartHour
		{
			get
			{
				return this.workDayStartHourField;
			}
			set
			{
				this.workDayStartHourField = value;
			}
		}

		// Token: 0x17005194 RID: 20884
		// (get) Token: 0x06010736 RID: 67382 RVA: 0x0065708B File Offset: 0x0065528B
		// (set) Token: 0x06010737 RID: 67383 RVA: 0x00657093 File Offset: 0x00655293
		[XmlIgnore]
		public bool WorkDayStartHourSpecified
		{
			get
			{
				return this.workDayStartHourFieldSpecified;
			}
			set
			{
				this.workDayStartHourFieldSpecified = value;
			}
		}

		// Token: 0x17005195 RID: 20885
		// (get) Token: 0x06010738 RID: 67384 RVA: 0x0065709C File Offset: 0x0065529C
		// (set) Token: 0x06010739 RID: 67385 RVA: 0x006570A4 File Offset: 0x006552A4
		[XmlAttribute]
		public short WorkDayEndHour
		{
			get
			{
				return this.workDayEndHourField;
			}
			set
			{
				this.workDayEndHourField = value;
			}
		}

		// Token: 0x17005196 RID: 20886
		// (get) Token: 0x0601073A RID: 67386 RVA: 0x006570AD File Offset: 0x006552AD
		// (set) Token: 0x0601073B RID: 67387 RVA: 0x006570B5 File Offset: 0x006552B5
		[XmlIgnore]
		public bool WorkDayEndHourSpecified
		{
			get
			{
				return this.workDayEndHourFieldSpecified;
			}
			set
			{
				this.workDayEndHourFieldSpecified = value;
			}
		}

		// Token: 0x17005197 RID: 20887
		// (get) Token: 0x0601073C RID: 67388 RVA: 0x006570BE File Offset: 0x006552BE
		// (set) Token: 0x0601073D RID: 67389 RVA: 0x006570C6 File Offset: 0x006552C6
		[XmlAttribute]
		public long FirstDayOfWeek
		{
			get
			{
				return this.firstDayOfWeekField;
			}
			set
			{
				this.firstDayOfWeekField = value;
			}
		}

		// Token: 0x17005198 RID: 20888
		// (get) Token: 0x0601073E RID: 67390 RVA: 0x006570CF File Offset: 0x006552CF
		// (set) Token: 0x0601073F RID: 67391 RVA: 0x006570D7 File Offset: 0x006552D7
		[XmlIgnore]
		public bool FirstDayOfWeekSpecified
		{
			get
			{
				return this.firstDayOfWeekFieldSpecified;
			}
			set
			{
				this.firstDayOfWeekFieldSpecified = value;
			}
		}

		// Token: 0x17005199 RID: 20889
		// (get) Token: 0x06010740 RID: 67392 RVA: 0x006570E0 File Offset: 0x006552E0
		// (set) Token: 0x06010741 RID: 67393 RVA: 0x006570E8 File Offset: 0x006552E8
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

		// Token: 0x1700519A RID: 20890
		// (get) Token: 0x06010742 RID: 67394 RVA: 0x006570F1 File Offset: 0x006552F1
		// (set) Token: 0x06010743 RID: 67395 RVA: 0x006570F9 File Offset: 0x006552F9
		[XmlAttribute]
		public string AlternateHeader
		{
			get
			{
				return this.alternateHeaderField;
			}
			set
			{
				this.alternateHeaderField = value;
			}
		}

		// Token: 0x1700519B RID: 20891
		// (get) Token: 0x06010744 RID: 67396 RVA: 0x00657102 File Offset: 0x00655302
		// (set) Token: 0x06010745 RID: 67397 RVA: 0x0065710A File Offset: 0x0065530A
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

		// Token: 0x1700519C RID: 20892
		// (get) Token: 0x06010746 RID: 67398 RVA: 0x00657113 File Offset: 0x00655313
		// (set) Token: 0x06010747 RID: 67399 RVA: 0x0065711B File Offset: 0x0065531B
		[XmlAttribute]
		public int Configuration
		{
			get
			{
				return this.configurationField;
			}
			set
			{
				this.configurationField = value;
			}
		}

		// Token: 0x1700519D RID: 20893
		// (get) Token: 0x06010748 RID: 67400 RVA: 0x00657124 File Offset: 0x00655324
		// (set) Token: 0x06010749 RID: 67401 RVA: 0x0065712C File Offset: 0x0065532C
		[XmlIgnore]
		public bool ConfigurationSpecified
		{
			get
			{
				return this.configurationFieldSpecified;
			}
			set
			{
				this.configurationFieldSpecified = value;
			}
		}

		// Token: 0x1700519E RID: 20894
		// (get) Token: 0x0601074A RID: 67402 RVA: 0x00657135 File Offset: 0x00655335
		// (set) Token: 0x0601074B RID: 67403 RVA: 0x0065713D File Offset: 0x0065533D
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

		// Token: 0x1700519F RID: 20895
		// (get) Token: 0x0601074C RID: 67404 RVA: 0x00657146 File Offset: 0x00655346
		// (set) Token: 0x0601074D RID: 67405 RVA: 0x0065714E File Offset: 0x0065534E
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

		// Token: 0x170051A0 RID: 20896
		// (get) Token: 0x0601074E RID: 67406 RVA: 0x00657157 File Offset: 0x00655357
		// (set) Token: 0x0601074F RID: 67407 RVA: 0x0065715F File Offset: 0x0065535F
		[XmlAttribute]
		public bool HasUniqueRoleDefinitions
		{
			get
			{
				return this.hasUniqueRoleDefinitionsField;
			}
			set
			{
				this.hasUniqueRoleDefinitionsField = value;
			}
		}

		// Token: 0x170051A1 RID: 20897
		// (get) Token: 0x06010750 RID: 67408 RVA: 0x00657168 File Offset: 0x00655368
		// (set) Token: 0x06010751 RID: 67409 RVA: 0x00657170 File Offset: 0x00655370
		[XmlIgnore]
		public bool HasUniqueRoleDefinitionsSpecified
		{
			get
			{
				return this.hasUniqueRoleDefinitionsFieldSpecified;
			}
			set
			{
				this.hasUniqueRoleDefinitionsFieldSpecified = value;
			}
		}

		// Token: 0x170051A2 RID: 20898
		// (get) Token: 0x06010752 RID: 67410 RVA: 0x00657179 File Offset: 0x00655379
		// (set) Token: 0x06010753 RID: 67411 RVA: 0x00657181 File Offset: 0x00655381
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

		// Token: 0x170051A3 RID: 20899
		// (get) Token: 0x06010754 RID: 67412 RVA: 0x0065718A File Offset: 0x0065538A
		// (set) Token: 0x06010755 RID: 67413 RVA: 0x00657192 File Offset: 0x00655392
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

		// Token: 0x170051A4 RID: 20900
		// (get) Token: 0x06010756 RID: 67414 RVA: 0x0065719B File Offset: 0x0065539B
		// (set) Token: 0x06010757 RID: 67415 RVA: 0x006571A3 File Offset: 0x006553A3
		[XmlAttribute]
		public string ThemeComposite
		{
			get
			{
				return this.themeCompositeField;
			}
			set
			{
				this.themeCompositeField = value;
			}
		}

		// Token: 0x170051A5 RID: 20901
		// (get) Token: 0x06010758 RID: 67416 RVA: 0x006571AC File Offset: 0x006553AC
		// (set) Token: 0x06010759 RID: 67417 RVA: 0x006571B4 File Offset: 0x006553B4
		[XmlAttribute]
		public string ThemedCssFolderUrl
		{
			get
			{
				return this.themedCssFolderUrlField;
			}
			set
			{
				this.themedCssFolderUrlField = value;
			}
		}

		// Token: 0x170051A6 RID: 20902
		// (get) Token: 0x0601075A RID: 67418 RVA: 0x006571BD File Offset: 0x006553BD
		// (set) Token: 0x0601075B RID: 67419 RVA: 0x006571C5 File Offset: 0x006553C5
		[XmlAttribute]
		public string WebTemplate
		{
			get
			{
				return this.webTemplateField;
			}
			set
			{
				this.webTemplateField = value;
			}
		}

		// Token: 0x170051A7 RID: 20903
		// (get) Token: 0x0601075C RID: 67420 RVA: 0x006571CE File Offset: 0x006553CE
		// (set) Token: 0x0601075D RID: 67421 RVA: 0x006571D6 File Offset: 0x006553D6
		[XmlAttribute]
		public AnonymousState AnonymousState
		{
			get
			{
				return this.anonymousStateField;
			}
			set
			{
				this.anonymousStateField = value;
			}
		}

		// Token: 0x170051A8 RID: 20904
		// (get) Token: 0x0601075E RID: 67422 RVA: 0x006571DF File Offset: 0x006553DF
		// (set) Token: 0x0601075F RID: 67423 RVA: 0x006571E7 File Offset: 0x006553E7
		[XmlIgnore]
		public bool AnonymousStateSpecified
		{
			get
			{
				return this.anonymousStateFieldSpecified;
			}
			set
			{
				this.anonymousStateFieldSpecified = value;
			}
		}

		// Token: 0x170051A9 RID: 20905
		// (get) Token: 0x06010760 RID: 67424 RVA: 0x006571F0 File Offset: 0x006553F0
		// (set) Token: 0x06010761 RID: 67425 RVA: 0x006571F8 File Offset: 0x006553F8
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

		// Token: 0x170051AA RID: 20906
		// (get) Token: 0x06010762 RID: 67426 RVA: 0x00657201 File Offset: 0x00655401
		// (set) Token: 0x06010763 RID: 67427 RVA: 0x00657209 File Offset: 0x00655409
		[XmlAttribute]
		public bool SystemCatalogsIncluded
		{
			get
			{
				return this.systemCatalogsIncludedField;
			}
			set
			{
				this.systemCatalogsIncludedField = value;
			}
		}

		// Token: 0x170051AB RID: 20907
		// (get) Token: 0x06010764 RID: 67428 RVA: 0x00657212 File Offset: 0x00655412
		// (set) Token: 0x06010765 RID: 67429 RVA: 0x0065721A File Offset: 0x0065541A
		[XmlIgnore]
		public bool SystemCatalogsIncludedSpecified
		{
			get
			{
				return this.systemCatalogsIncludedFieldSpecified;
			}
			set
			{
				this.systemCatalogsIncludedFieldSpecified = value;
			}
		}

		// Token: 0x170051AC RID: 20908
		// (get) Token: 0x06010766 RID: 67430 RVA: 0x00657223 File Offset: 0x00655423
		// (set) Token: 0x06010767 RID: 67431 RVA: 0x0065722B File Offset: 0x0065542B
		[XmlAttribute]
		public string WelcomePageUrl
		{
			get
			{
				return this.welcomePageUrlField;
			}
			set
			{
				this.welcomePageUrlField = value;
			}
		}

		// Token: 0x170051AD RID: 20909
		// (get) Token: 0x06010768 RID: 67432 RVA: 0x00657234 File Offset: 0x00655434
		// (set) Token: 0x06010769 RID: 67433 RVA: 0x0065723C File Offset: 0x0065543C
		[XmlAttribute]
		public string AlternateCssUrl
		{
			get
			{
				return this.alternateCssUrlField;
			}
			set
			{
				this.alternateCssUrlField = value;
			}
		}

		// Token: 0x170051AE RID: 20910
		// (get) Token: 0x0601076A RID: 67434 RVA: 0x00657245 File Offset: 0x00655445
		// (set) Token: 0x0601076B RID: 67435 RVA: 0x0065724D File Offset: 0x0065544D
		[XmlAttribute]
		public string CustomizedCssFiles
		{
			get
			{
				return this.customizedCssFilesField;
			}
			set
			{
				this.customizedCssFilesField = value;
			}
		}

		// Token: 0x170051AF RID: 20911
		// (get) Token: 0x0601076C RID: 67436 RVA: 0x00657256 File Offset: 0x00655456
		// (set) Token: 0x0601076D RID: 67437 RVA: 0x0065725E File Offset: 0x0065545E
		[XmlAttribute]
		public string CustomJSUrl
		{
			get
			{
				return this.customJSUrlField;
			}
			set
			{
				this.customJSUrlField = value;
			}
		}

		// Token: 0x170051B0 RID: 20912
		// (get) Token: 0x0601076E RID: 67438 RVA: 0x00657267 File Offset: 0x00655467
		// (set) Token: 0x0601076F RID: 67439 RVA: 0x0065726F File Offset: 0x0065546F
		[XmlAttribute]
		public bool IncludeSupportingFolders
		{
			get
			{
				return this.includeSupportingFoldersField;
			}
			set
			{
				this.includeSupportingFoldersField = value;
			}
		}

		// Token: 0x170051B1 RID: 20913
		// (get) Token: 0x06010770 RID: 67440 RVA: 0x00657278 File Offset: 0x00655478
		// (set) Token: 0x06010771 RID: 67441 RVA: 0x00657280 File Offset: 0x00655480
		[XmlIgnore]
		public bool IncludeSupportingFoldersSpecified
		{
			get
			{
				return this.includeSupportingFoldersFieldSpecified;
			}
			set
			{
				this.includeSupportingFoldersFieldSpecified = value;
			}
		}

		// Token: 0x170051B2 RID: 20914
		// (get) Token: 0x06010772 RID: 67442 RVA: 0x00657289 File Offset: 0x00655489
		// (set) Token: 0x06010773 RID: 67443 RVA: 0x00657291 File Offset: 0x00655491
		[XmlAttribute]
		public string SecurityProvider
		{
			get
			{
				return this.securityProviderField;
			}
			set
			{
				this.securityProviderField = value;
			}
		}

		// Token: 0x170051B3 RID: 20915
		// (get) Token: 0x06010774 RID: 67444 RVA: 0x0065729A File Offset: 0x0065549A
		// (set) Token: 0x06010775 RID: 67445 RVA: 0x006572A2 File Offset: 0x006554A2
		[XmlAttribute]
		public string MasterUrl
		{
			get
			{
				return this.masterUrlField;
			}
			set
			{
				this.masterUrlField = value;
			}
		}

		// Token: 0x170051B4 RID: 20916
		// (get) Token: 0x06010776 RID: 67446 RVA: 0x006572AB File Offset: 0x006554AB
		// (set) Token: 0x06010777 RID: 67447 RVA: 0x006572B3 File Offset: 0x006554B3
		[XmlAttribute]
		public string CustomMasterUrl
		{
			get
			{
				return this.customMasterUrlField;
			}
			set
			{
				this.customMasterUrlField = value;
			}
		}

		// Token: 0x170051B5 RID: 20917
		// (get) Token: 0x06010778 RID: 67448 RVA: 0x006572BC File Offset: 0x006554BC
		// (set) Token: 0x06010779 RID: 67449 RVA: 0x006572C4 File Offset: 0x006554C4
		[XmlAttribute]
		public string SiteLogoUrl
		{
			get
			{
				return this.siteLogoUrlField;
			}
			set
			{
				this.siteLogoUrlField = value;
			}
		}

		// Token: 0x170051B6 RID: 20918
		// (get) Token: 0x0601077A RID: 67450 RVA: 0x006572CD File Offset: 0x006554CD
		// (set) Token: 0x0601077B RID: 67451 RVA: 0x006572D5 File Offset: 0x006554D5
		[XmlAttribute]
		public string SiteLogoDescription
		{
			get
			{
				return this.siteLogoDescriptionField;
			}
			set
			{
				this.siteLogoDescriptionField = value;
			}
		}

		// Token: 0x170051B7 RID: 20919
		// (get) Token: 0x0601077C RID: 67452 RVA: 0x006572DE File Offset: 0x006554DE
		// (set) Token: 0x0601077D RID: 67453 RVA: 0x006572E6 File Offset: 0x006554E6
		[XmlAttribute]
		public bool UseSharedNavigation
		{
			get
			{
				return this.useSharedNavigationField;
			}
			set
			{
				this.useSharedNavigationField = value;
			}
		}

		// Token: 0x170051B8 RID: 20920
		// (get) Token: 0x0601077E RID: 67454 RVA: 0x006572EF File Offset: 0x006554EF
		// (set) Token: 0x0601077F RID: 67455 RVA: 0x006572F7 File Offset: 0x006554F7
		[XmlIgnore]
		public bool UseSharedNavigationSpecified
		{
			get
			{
				return this.useSharedNavigationFieldSpecified;
			}
			set
			{
				this.useSharedNavigationFieldSpecified = value;
			}
		}

		// Token: 0x170051B9 RID: 20921
		// (get) Token: 0x06010780 RID: 67456 RVA: 0x00657300 File Offset: 0x00655500
		// (set) Token: 0x06010781 RID: 67457 RVA: 0x00657308 File Offset: 0x00655508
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

		// Token: 0x170051BA RID: 20922
		// (get) Token: 0x06010782 RID: 67458 RVA: 0x00657311 File Offset: 0x00655511
		// (set) Token: 0x06010783 RID: 67459 RVA: 0x00657319 File Offset: 0x00655519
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

		// Token: 0x170051BB RID: 20923
		// (get) Token: 0x06010784 RID: 67460 RVA: 0x00657322 File Offset: 0x00655522
		// (set) Token: 0x06010785 RID: 67461 RVA: 0x0065732A File Offset: 0x0065552A
		[XmlAttribute]
		public short ClientTag
		{
			get
			{
				return this.clientTagField;
			}
			set
			{
				this.clientTagField = value;
			}
		}

		// Token: 0x170051BC RID: 20924
		// (get) Token: 0x06010786 RID: 67462 RVA: 0x00657333 File Offset: 0x00655533
		// (set) Token: 0x06010787 RID: 67463 RVA: 0x0065733B File Offset: 0x0065553B
		[XmlIgnore]
		public bool ClientTagSpecified
		{
			get
			{
				return this.clientTagFieldSpecified;
			}
			set
			{
				this.clientTagFieldSpecified = value;
			}
		}

		// Token: 0x170051BD RID: 20925
		// (get) Token: 0x06010788 RID: 67464 RVA: 0x00657344 File Offset: 0x00655544
		// (set) Token: 0x06010789 RID: 67465 RVA: 0x0065734C File Offset: 0x0065554C
		[XmlAttribute]
		public bool IsMultilingual
		{
			get
			{
				return this.isMultilingualField;
			}
			set
			{
				this.isMultilingualField = value;
			}
		}

		// Token: 0x170051BE RID: 20926
		// (get) Token: 0x0601078A RID: 67466 RVA: 0x00657355 File Offset: 0x00655555
		// (set) Token: 0x0601078B RID: 67467 RVA: 0x0065735D File Offset: 0x0065555D
		[XmlIgnore]
		public bool IsMultilingualSpecified
		{
			get
			{
				return this.isMultilingualFieldSpecified;
			}
			set
			{
				this.isMultilingualFieldSpecified = value;
			}
		}

		// Token: 0x170051BF RID: 20927
		// (get) Token: 0x0601078C RID: 67468 RVA: 0x00657366 File Offset: 0x00655566
		// (set) Token: 0x0601078D RID: 67469 RVA: 0x0065736E File Offset: 0x0065556E
		[XmlAttribute]
		public string AlternateUICultures
		{
			get
			{
				return this.alternateUICulturesField;
			}
			set
			{
				this.alternateUICulturesField = value;
			}
		}

		// Token: 0x170051C0 RID: 20928
		// (get) Token: 0x0601078E RID: 67470 RVA: 0x00657377 File Offset: 0x00655577
		// (set) Token: 0x0601078F RID: 67471 RVA: 0x0065737F File Offset: 0x0065557F
		[XmlAttribute]
		public bool OverwriteTranslationsOnChange
		{
			get
			{
				return this.overwriteTranslationsOnChangeField;
			}
			set
			{
				this.overwriteTranslationsOnChangeField = value;
			}
		}

		// Token: 0x170051C1 RID: 20929
		// (get) Token: 0x06010790 RID: 67472 RVA: 0x00657388 File Offset: 0x00655588
		// (set) Token: 0x06010791 RID: 67473 RVA: 0x00657390 File Offset: 0x00655590
		[XmlIgnore]
		public bool OverwriteTranslationsOnChangeSpecified
		{
			get
			{
				return this.overwriteTranslationsOnChangeFieldSpecified;
			}
			set
			{
				this.overwriteTranslationsOnChangeFieldSpecified = value;
			}
		}

		// Token: 0x170051C2 RID: 20930
		// (get) Token: 0x06010792 RID: 67474 RVA: 0x00657399 File Offset: 0x00655599
		// (set) Token: 0x06010793 RID: 67475 RVA: 0x006573A1 File Offset: 0x006555A1
		[XmlAttribute]
		public string AppInstanceId
		{
			get
			{
				return this.appInstanceIdField;
			}
			set
			{
				this.appInstanceIdField = value;
			}
		}

		// Token: 0x170051C3 RID: 20931
		// (get) Token: 0x06010794 RID: 67476 RVA: 0x006573AA File Offset: 0x006555AA
		// (set) Token: 0x06010795 RID: 67477 RVA: 0x006573B2 File Offset: 0x006555B2
		[XmlAttribute]
		public string AppWebDomainId
		{
			get
			{
				return this.appWebDomainIdField;
			}
			set
			{
				this.appWebDomainIdField = value;
			}
		}

		// Token: 0x170051C4 RID: 20932
		// (get) Token: 0x06010796 RID: 67478 RVA: 0x006573BB File Offset: 0x006555BB
		// (set) Token: 0x06010797 RID: 67479 RVA: 0x006573C3 File Offset: 0x006555C3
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

		// Token: 0x170051C5 RID: 20933
		// (get) Token: 0x06010798 RID: 67480 RVA: 0x006573CC File Offset: 0x006555CC
		// (set) Token: 0x06010799 RID: 67481 RVA: 0x006573D4 File Offset: 0x006555D4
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

		// Token: 0x170051C6 RID: 20934
		// (get) Token: 0x0601079A RID: 67482 RVA: 0x006573DD File Offset: 0x006555DD
		// (set) Token: 0x0601079B RID: 67483 RVA: 0x006573E5 File Offset: 0x006555E5
		[XmlAttribute]
		public bool AllowAutomaticASPXPageIndexing
		{
			get
			{
				return this.allowAutomaticASPXPageIndexingField;
			}
			set
			{
				this.allowAutomaticASPXPageIndexingField = value;
			}
		}

		// Token: 0x170051C7 RID: 20935
		// (get) Token: 0x0601079C RID: 67484 RVA: 0x006573EE File Offset: 0x006555EE
		// (set) Token: 0x0601079D RID: 67485 RVA: 0x006573F6 File Offset: 0x006555F6
		[XmlIgnore]
		public bool AllowAutomaticASPXPageIndexingSpecified
		{
			get
			{
				return this.allowAutomaticASPXPageIndexingFieldSpecified;
			}
			set
			{
				this.allowAutomaticASPXPageIndexingFieldSpecified = value;
			}
		}

		// Token: 0x170051C8 RID: 20936
		// (get) Token: 0x0601079E RID: 67486 RVA: 0x006573FF File Offset: 0x006555FF
		// (set) Token: 0x0601079F RID: 67487 RVA: 0x00657407 File Offset: 0x00655607
		[XmlAttribute]
		public bool PresenceEnabled
		{
			get
			{
				return this.presenceEnabledField;
			}
			set
			{
				this.presenceEnabledField = value;
			}
		}

		// Token: 0x170051C9 RID: 20937
		// (get) Token: 0x060107A0 RID: 67488 RVA: 0x00657410 File Offset: 0x00655610
		// (set) Token: 0x060107A1 RID: 67489 RVA: 0x00657418 File Offset: 0x00655618
		[XmlIgnore]
		public bool PresenceEnabledSpecified
		{
			get
			{
				return this.presenceEnabledFieldSpecified;
			}
			set
			{
				this.presenceEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170051CA RID: 20938
		// (get) Token: 0x060107A2 RID: 67490 RVA: 0x00657421 File Offset: 0x00655621
		// (set) Token: 0x060107A3 RID: 67491 RVA: 0x00657429 File Offset: 0x00655629
		[XmlAttribute]
		public bool SyndicationEnabled
		{
			get
			{
				return this.syndicationEnabledField;
			}
			set
			{
				this.syndicationEnabledField = value;
			}
		}

		// Token: 0x170051CB RID: 20939
		// (get) Token: 0x060107A4 RID: 67492 RVA: 0x00657432 File Offset: 0x00655632
		// (set) Token: 0x060107A5 RID: 67493 RVA: 0x0065743A File Offset: 0x0065563A
		[XmlIgnore]
		public bool SyndicationEnabledSpecified
		{
			get
			{
				return this.syndicationEnabledFieldSpecified;
			}
			set
			{
				this.syndicationEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170051CC RID: 20940
		// (get) Token: 0x060107A6 RID: 67494 RVA: 0x00657443 File Offset: 0x00655643
		// (set) Token: 0x060107A7 RID: 67495 RVA: 0x0065744B File Offset: 0x0065564B
		[XmlAttribute]
		public bool QuickLaunchEnabled
		{
			get
			{
				return this.quickLaunchEnabledField;
			}
			set
			{
				this.quickLaunchEnabledField = value;
			}
		}

		// Token: 0x170051CD RID: 20941
		// (get) Token: 0x060107A8 RID: 67496 RVA: 0x00657454 File Offset: 0x00655654
		// (set) Token: 0x060107A9 RID: 67497 RVA: 0x0065745C File Offset: 0x0065565C
		[XmlIgnore]
		public bool QuickLaunchEnabledSpecified
		{
			get
			{
				return this.quickLaunchEnabledFieldSpecified;
			}
			set
			{
				this.quickLaunchEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170051CE RID: 20942
		// (get) Token: 0x060107AA RID: 67498 RVA: 0x00657465 File Offset: 0x00655665
		// (set) Token: 0x060107AB RID: 67499 RVA: 0x0065746D File Offset: 0x0065566D
		[XmlAttribute]
		public bool TreeViewEnabled
		{
			get
			{
				return this.treeViewEnabledField;
			}
			set
			{
				this.treeViewEnabledField = value;
			}
		}

		// Token: 0x170051CF RID: 20943
		// (get) Token: 0x060107AC RID: 67500 RVA: 0x00657476 File Offset: 0x00655676
		// (set) Token: 0x060107AD RID: 67501 RVA: 0x0065747E File Offset: 0x0065567E
		[XmlIgnore]
		public bool TreeViewEnabledSpecified
		{
			get
			{
				return this.treeViewEnabledFieldSpecified;
			}
			set
			{
				this.treeViewEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170051D0 RID: 20944
		// (get) Token: 0x060107AE RID: 67502 RVA: 0x00657487 File Offset: 0x00655687
		// (set) Token: 0x060107AF RID: 67503 RVA: 0x0065748F File Offset: 0x0065568F
		[XmlAttribute]
		public bool ParserEnabled
		{
			get
			{
				return this.parserEnabledField;
			}
			set
			{
				this.parserEnabledField = value;
			}
		}

		// Token: 0x170051D1 RID: 20945
		// (get) Token: 0x060107B0 RID: 67504 RVA: 0x00657498 File Offset: 0x00655698
		// (set) Token: 0x060107B1 RID: 67505 RVA: 0x006574A0 File Offset: 0x006556A0
		[XmlIgnore]
		public bool ParserEnabledSpecified
		{
			get
			{
				return this.parserEnabledFieldSpecified;
			}
			set
			{
				this.parserEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170051D2 RID: 20946
		// (get) Token: 0x060107B2 RID: 67506 RVA: 0x006574A9 File Offset: 0x006556A9
		// (set) Token: 0x060107B3 RID: 67507 RVA: 0x006574B1 File Offset: 0x006556B1
		[XmlAttribute]
		public bool Provisioned
		{
			get
			{
				return this.provisionedField;
			}
			set
			{
				this.provisionedField = value;
			}
		}

		// Token: 0x170051D3 RID: 20947
		// (get) Token: 0x060107B4 RID: 67508 RVA: 0x006574BA File Offset: 0x006556BA
		// (set) Token: 0x060107B5 RID: 67509 RVA: 0x006574C2 File Offset: 0x006556C2
		[XmlIgnore]
		public bool ProvisionedSpecified
		{
			get
			{
				return this.provisionedFieldSpecified;
			}
			set
			{
				this.provisionedFieldSpecified = value;
			}
		}

		// Token: 0x170051D4 RID: 20948
		// (get) Token: 0x060107B6 RID: 67510 RVA: 0x006574CB File Offset: 0x006556CB
		// (set) Token: 0x060107B7 RID: 67511 RVA: 0x006574D3 File Offset: 0x006556D3
		[XmlAttribute]
		public bool CacheAllSchema
		{
			get
			{
				return this.cacheAllSchemaField;
			}
			set
			{
				this.cacheAllSchemaField = value;
			}
		}

		// Token: 0x170051D5 RID: 20949
		// (get) Token: 0x060107B8 RID: 67512 RVA: 0x006574DC File Offset: 0x006556DC
		// (set) Token: 0x060107B9 RID: 67513 RVA: 0x006574E4 File Offset: 0x006556E4
		[XmlIgnore]
		public bool CacheAllSchemaSpecified
		{
			get
			{
				return this.cacheAllSchemaFieldSpecified;
			}
			set
			{
				this.cacheAllSchemaFieldSpecified = value;
			}
		}

		// Token: 0x170051D6 RID: 20950
		// (get) Token: 0x060107BA RID: 67514 RVA: 0x006574ED File Offset: 0x006556ED
		// (set) Token: 0x060107BB RID: 67515 RVA: 0x006574F5 File Offset: 0x006556F5
		[XmlAttribute]
		public WebASPXPageIndexMode ASPXPageIndexMode
		{
			get
			{
				return this.aSPXPageIndexModeField;
			}
			set
			{
				this.aSPXPageIndexModeField = value;
			}
		}

		// Token: 0x170051D7 RID: 20951
		// (get) Token: 0x060107BC RID: 67516 RVA: 0x006574FE File Offset: 0x006556FE
		// (set) Token: 0x060107BD RID: 67517 RVA: 0x00657506 File Offset: 0x00655706
		[XmlIgnore]
		public bool ASPXPageIndexModeSpecified
		{
			get
			{
				return this.aSPXPageIndexModeFieldSpecified;
			}
			set
			{
				this.aSPXPageIndexModeFieldSpecified = value;
			}
		}

		// Token: 0x170051D8 RID: 20952
		// (get) Token: 0x060107BE RID: 67518 RVA: 0x0065750F File Offset: 0x0065570F
		// (set) Token: 0x060107BF RID: 67519 RVA: 0x00657517 File Offset: 0x00655717
		[XmlAttribute]
		public bool UIVersionConfigurationEnabled
		{
			get
			{
				return this.uIVersionConfigurationEnabledField;
			}
			set
			{
				this.uIVersionConfigurationEnabledField = value;
			}
		}

		// Token: 0x170051D9 RID: 20953
		// (get) Token: 0x060107C0 RID: 67520 RVA: 0x00657520 File Offset: 0x00655720
		// (set) Token: 0x060107C1 RID: 67521 RVA: 0x00657528 File Offset: 0x00655728
		[XmlIgnore]
		public bool UIVersionConfigurationEnabledSpecified
		{
			get
			{
				return this.uIVersionConfigurationEnabledFieldSpecified;
			}
			set
			{
				this.uIVersionConfigurationEnabledFieldSpecified = value;
			}
		}

		// Token: 0x170051DA RID: 20954
		// (get) Token: 0x060107C2 RID: 67522 RVA: 0x00657531 File Offset: 0x00655731
		// (set) Token: 0x060107C3 RID: 67523 RVA: 0x00657539 File Offset: 0x00655739
		[XmlAttribute]
		public bool ExcludeFromOfflineClient
		{
			get
			{
				return this.excludeFromOfflineClientField;
			}
			set
			{
				this.excludeFromOfflineClientField = value;
			}
		}

		// Token: 0x170051DB RID: 20955
		// (get) Token: 0x060107C4 RID: 67524 RVA: 0x00657542 File Offset: 0x00655742
		// (set) Token: 0x060107C5 RID: 67525 RVA: 0x0065754A File Offset: 0x0065574A
		[XmlIgnore]
		public bool ExcludeFromOfflineClientSpecified
		{
			get
			{
				return this.excludeFromOfflineClientFieldSpecified;
			}
			set
			{
				this.excludeFromOfflineClientFieldSpecified = value;
			}
		}

		// Token: 0x170051DC RID: 20956
		// (get) Token: 0x060107C6 RID: 67526 RVA: 0x00657553 File Offset: 0x00655753
		// (set) Token: 0x060107C7 RID: 67527 RVA: 0x0065755B File Offset: 0x0065575B
		[XmlAttribute]
		public bool EnableMinimalDownload
		{
			get
			{
				return this.enableMinimalDownloadField;
			}
			set
			{
				this.enableMinimalDownloadField = value;
			}
		}

		// Token: 0x170051DD RID: 20957
		// (get) Token: 0x060107C8 RID: 67528 RVA: 0x00657564 File Offset: 0x00655764
		// (set) Token: 0x060107C9 RID: 67529 RVA: 0x0065756C File Offset: 0x0065576C
		[XmlIgnore]
		public bool EnableMinimalDownloadSpecified
		{
			get
			{
				return this.enableMinimalDownloadFieldSpecified;
			}
			set
			{
				this.enableMinimalDownloadFieldSpecified = value;
			}
		}

		// Token: 0x170051DE RID: 20958
		// (get) Token: 0x060107CA RID: 67530 RVA: 0x00657575 File Offset: 0x00655775
		// (set) Token: 0x060107CB RID: 67531 RVA: 0x0065757D File Offset: 0x0065577D
		[XmlAttribute]
		public bool HideSiteContentsLink
		{
			get
			{
				return this.hideSiteContentsLinkField;
			}
			set
			{
				this.hideSiteContentsLinkField = value;
			}
		}

		// Token: 0x170051DF RID: 20959
		// (get) Token: 0x060107CC RID: 67532 RVA: 0x00657586 File Offset: 0x00655786
		// (set) Token: 0x060107CD RID: 67533 RVA: 0x0065758E File Offset: 0x0065578E
		[XmlIgnore]
		public bool HideSiteContentsLinkSpecified
		{
			get
			{
				return this.hideSiteContentsLinkFieldSpecified;
			}
			set
			{
				this.hideSiteContentsLinkFieldSpecified = value;
			}
		}

		// Token: 0x170051E0 RID: 20960
		// (get) Token: 0x060107CE RID: 67534 RVA: 0x00657597 File Offset: 0x00655797
		// (set) Token: 0x060107CF RID: 67535 RVA: 0x0065759F File Offset: 0x0065579F
		[XmlAttribute]
		public bool DisableAppViews
		{
			get
			{
				return this.disableAppViewsField;
			}
			set
			{
				this.disableAppViewsField = value;
			}
		}

		// Token: 0x170051E1 RID: 20961
		// (get) Token: 0x060107D0 RID: 67536 RVA: 0x006575A8 File Offset: 0x006557A8
		// (set) Token: 0x060107D1 RID: 67537 RVA: 0x006575B0 File Offset: 0x006557B0
		[XmlIgnore]
		public bool DisableAppViewsSpecified
		{
			get
			{
				return this.disableAppViewsFieldSpecified;
			}
			set
			{
				this.disableAppViewsFieldSpecified = value;
			}
		}

		// Token: 0x170051E2 RID: 20962
		// (get) Token: 0x060107D2 RID: 67538 RVA: 0x006575B9 File Offset: 0x006557B9
		// (set) Token: 0x060107D3 RID: 67539 RVA: 0x006575C1 File Offset: 0x006557C1
		[XmlAttribute]
		public bool DisableFlows
		{
			get
			{
				return this.disableFlowsField;
			}
			set
			{
				this.disableFlowsField = value;
			}
		}

		// Token: 0x170051E3 RID: 20963
		// (get) Token: 0x060107D4 RID: 67540 RVA: 0x006575CA File Offset: 0x006557CA
		// (set) Token: 0x060107D5 RID: 67541 RVA: 0x006575D2 File Offset: 0x006557D2
		[XmlIgnore]
		public bool DisableFlowsSpecified
		{
			get
			{
				return this.disableFlowsFieldSpecified;
			}
			set
			{
				this.disableFlowsFieldSpecified = value;
			}
		}

		// Token: 0x0400A7F5 RID: 42997
		private DictionaryEntry[] propertiesField;

		// Token: 0x0400A7F6 RID: 42998
		private SPEventReceiverDefinition[] siteEventReceiversField;

		// Token: 0x0400A7F7 RID: 42999
		private SPEventReceiverDefinition[] eventReceiversField;

		// Token: 0x0400A7F8 RID: 43000
		private SPUserCustomActionDefinition[] userCustomActionsField;

		// Token: 0x0400A7F9 RID: 43001
		private SPUserResourceDefinition[] resourcesField;

		// Token: 0x0400A7FA RID: 43002
		private SPUserSolution[] userSolutionsField;

		// Token: 0x0400A7FB RID: 43003
		private string idField;

		// Token: 0x0400A7FC RID: 43004
		private string parentIdField;

		// Token: 0x0400A7FD RID: 43005
		private string nameField;

		// Token: 0x0400A7FE RID: 43006
		private string titleField;

		// Token: 0x0400A7FF RID: 43007
		private string localeField;

		// Token: 0x0400A800 RID: 43008
		private long languageField;

		// Token: 0x0400A801 RID: 43009
		private bool languageFieldSpecified;

		// Token: 0x0400A802 RID: 43010
		private bool isRootWebField;

		// Token: 0x0400A803 RID: 43011
		private string serverRelativeUrlField;

		// Token: 0x0400A804 RID: 43012
		private int currencyLocaleIdField;

		// Token: 0x0400A805 RID: 43013
		private bool currencyLocaleIdFieldSpecified;

		// Token: 0x0400A806 RID: 43014
		private long regionalSettingsLocaleIdField;

		// Token: 0x0400A807 RID: 43015
		private bool regionalSettingsLocaleIdFieldSpecified;

		// Token: 0x0400A808 RID: 43016
		private string requestAccessEmailField;

		// Token: 0x0400A809 RID: 43017
		private int timeZoneIdField;

		// Token: 0x0400A80A RID: 43018
		private bool timeZoneIdFieldSpecified;

		// Token: 0x0400A80B RID: 43019
		private bool time24Field;

		// Token: 0x0400A80C RID: 43020
		private bool time24FieldSpecified;

		// Token: 0x0400A80D RID: 43021
		private int calendarTypeField;

		// Token: 0x0400A80E RID: 43022
		private bool calendarTypeFieldSpecified;

		// Token: 0x0400A80F RID: 43023
		private int adjustHijriDaysField;

		// Token: 0x0400A810 RID: 43024
		private bool adjustHijriDaysFieldSpecified;

		// Token: 0x0400A811 RID: 43025
		private int collationField;

		// Token: 0x0400A812 RID: 43026
		private bool collationFieldSpecified;

		// Token: 0x0400A813 RID: 43027
		private short alternateCalendarTypeField;

		// Token: 0x0400A814 RID: 43028
		private bool alternateCalendarTypeFieldSpecified;

		// Token: 0x0400A815 RID: 43029
		private bool showWeeksField;

		// Token: 0x0400A816 RID: 43030
		private bool showWeeksFieldSpecified;

		// Token: 0x0400A817 RID: 43031
		private short firstWeekOfYearField;

		// Token: 0x0400A818 RID: 43032
		private bool firstWeekOfYearFieldSpecified;

		// Token: 0x0400A819 RID: 43033
		private short workDaysField;

		// Token: 0x0400A81A RID: 43034
		private bool workDaysFieldSpecified;

		// Token: 0x0400A81B RID: 43035
		private short workDayStartHourField;

		// Token: 0x0400A81C RID: 43036
		private bool workDayStartHourFieldSpecified;

		// Token: 0x0400A81D RID: 43037
		private short workDayEndHourField;

		// Token: 0x0400A81E RID: 43038
		private bool workDayEndHourFieldSpecified;

		// Token: 0x0400A81F RID: 43039
		private long firstDayOfWeekField;

		// Token: 0x0400A820 RID: 43040
		private bool firstDayOfWeekFieldSpecified;

		// Token: 0x0400A821 RID: 43041
		private string descriptionField;

		// Token: 0x0400A822 RID: 43042
		private string alternateHeaderField;

		// Token: 0x0400A823 RID: 43043
		private string authorField;

		// Token: 0x0400A824 RID: 43044
		private int configurationField;

		// Token: 0x0400A825 RID: 43045
		private bool configurationFieldSpecified;

		// Token: 0x0400A826 RID: 43046
		private bool hasUniqueRoleAssignmentsField;

		// Token: 0x0400A827 RID: 43047
		private bool hasUniqueRoleAssignmentsFieldSpecified;

		// Token: 0x0400A828 RID: 43048
		private bool hasUniqueRoleDefinitionsField;

		// Token: 0x0400A829 RID: 43049
		private bool hasUniqueRoleDefinitionsFieldSpecified;

		// Token: 0x0400A82A RID: 43050
		private DateTime createdField;

		// Token: 0x0400A82B RID: 43051
		private bool createdFieldSpecified;

		// Token: 0x0400A82C RID: 43052
		private string themeCompositeField;

		// Token: 0x0400A82D RID: 43053
		private string themedCssFolderUrlField;

		// Token: 0x0400A82E RID: 43054
		private string webTemplateField;

		// Token: 0x0400A82F RID: 43055
		private AnonymousState anonymousStateField;

		// Token: 0x0400A830 RID: 43056
		private bool anonymousStateFieldSpecified;

		// Token: 0x0400A831 RID: 43057
		private string rootFolderIdField;

		// Token: 0x0400A832 RID: 43058
		private bool systemCatalogsIncludedField;

		// Token: 0x0400A833 RID: 43059
		private bool systemCatalogsIncludedFieldSpecified;

		// Token: 0x0400A834 RID: 43060
		private string welcomePageUrlField;

		// Token: 0x0400A835 RID: 43061
		private string alternateCssUrlField;

		// Token: 0x0400A836 RID: 43062
		private string customizedCssFilesField;

		// Token: 0x0400A837 RID: 43063
		private string customJSUrlField;

		// Token: 0x0400A838 RID: 43064
		private bool includeSupportingFoldersField;

		// Token: 0x0400A839 RID: 43065
		private bool includeSupportingFoldersFieldSpecified;

		// Token: 0x0400A83A RID: 43066
		private string securityProviderField;

		// Token: 0x0400A83B RID: 43067
		private string masterUrlField;

		// Token: 0x0400A83C RID: 43068
		private string customMasterUrlField;

		// Token: 0x0400A83D RID: 43069
		private string siteLogoUrlField;

		// Token: 0x0400A83E RID: 43070
		private string siteLogoDescriptionField;

		// Token: 0x0400A83F RID: 43071
		private bool useSharedNavigationField;

		// Token: 0x0400A840 RID: 43072
		private bool useSharedNavigationFieldSpecified;

		// Token: 0x0400A841 RID: 43073
		private int uIVersionField;

		// Token: 0x0400A842 RID: 43074
		private bool uIVersionFieldSpecified;

		// Token: 0x0400A843 RID: 43075
		private short clientTagField;

		// Token: 0x0400A844 RID: 43076
		private bool clientTagFieldSpecified;

		// Token: 0x0400A845 RID: 43077
		private bool isMultilingualField;

		// Token: 0x0400A846 RID: 43078
		private bool isMultilingualFieldSpecified;

		// Token: 0x0400A847 RID: 43079
		private string alternateUICulturesField;

		// Token: 0x0400A848 RID: 43080
		private bool overwriteTranslationsOnChangeField;

		// Token: 0x0400A849 RID: 43081
		private bool overwriteTranslationsOnChangeFieldSpecified;

		// Token: 0x0400A84A RID: 43082
		private string appInstanceIdField;

		// Token: 0x0400A84B RID: 43083
		private string appWebDomainIdField;

		// Token: 0x0400A84C RID: 43084
		private bool noCrawlField;

		// Token: 0x0400A84D RID: 43085
		private bool noCrawlFieldSpecified;

		// Token: 0x0400A84E RID: 43086
		private bool allowAutomaticASPXPageIndexingField;

		// Token: 0x0400A84F RID: 43087
		private bool allowAutomaticASPXPageIndexingFieldSpecified;

		// Token: 0x0400A850 RID: 43088
		private bool presenceEnabledField;

		// Token: 0x0400A851 RID: 43089
		private bool presenceEnabledFieldSpecified;

		// Token: 0x0400A852 RID: 43090
		private bool syndicationEnabledField;

		// Token: 0x0400A853 RID: 43091
		private bool syndicationEnabledFieldSpecified;

		// Token: 0x0400A854 RID: 43092
		private bool quickLaunchEnabledField;

		// Token: 0x0400A855 RID: 43093
		private bool quickLaunchEnabledFieldSpecified;

		// Token: 0x0400A856 RID: 43094
		private bool treeViewEnabledField;

		// Token: 0x0400A857 RID: 43095
		private bool treeViewEnabledFieldSpecified;

		// Token: 0x0400A858 RID: 43096
		private bool parserEnabledField;

		// Token: 0x0400A859 RID: 43097
		private bool parserEnabledFieldSpecified;

		// Token: 0x0400A85A RID: 43098
		private bool provisionedField;

		// Token: 0x0400A85B RID: 43099
		private bool provisionedFieldSpecified;

		// Token: 0x0400A85C RID: 43100
		private bool cacheAllSchemaField;

		// Token: 0x0400A85D RID: 43101
		private bool cacheAllSchemaFieldSpecified;

		// Token: 0x0400A85E RID: 43102
		private WebASPXPageIndexMode aSPXPageIndexModeField;

		// Token: 0x0400A85F RID: 43103
		private bool aSPXPageIndexModeFieldSpecified;

		// Token: 0x0400A860 RID: 43104
		private bool uIVersionConfigurationEnabledField;

		// Token: 0x0400A861 RID: 43105
		private bool uIVersionConfigurationEnabledFieldSpecified;

		// Token: 0x0400A862 RID: 43106
		private bool excludeFromOfflineClientField;

		// Token: 0x0400A863 RID: 43107
		private bool excludeFromOfflineClientFieldSpecified;

		// Token: 0x0400A864 RID: 43108
		private bool enableMinimalDownloadField;

		// Token: 0x0400A865 RID: 43109
		private bool enableMinimalDownloadFieldSpecified;

		// Token: 0x0400A866 RID: 43110
		private bool hideSiteContentsLinkField;

		// Token: 0x0400A867 RID: 43111
		private bool hideSiteContentsLinkFieldSpecified;

		// Token: 0x0400A868 RID: 43112
		private bool disableAppViewsField;

		// Token: 0x0400A869 RID: 43113
		private bool disableAppViewsFieldSpecified;

		// Token: 0x0400A86A RID: 43114
		private bool disableFlowsField;

		// Token: 0x0400A86B RID: 43115
		private bool disableFlowsFieldSpecified;
	}
}

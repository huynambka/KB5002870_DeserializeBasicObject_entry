using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EBB RID: 3771
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class SuggestionsViewOptionsType
	{
		// Token: 0x17002FF5 RID: 12277
		// (get) Token: 0x06009D28 RID: 40232 RVA: 0x0040BCF3 File Offset: 0x00409EF3
		// (set) Token: 0x06009D29 RID: 40233 RVA: 0x0040BCFB File Offset: 0x00409EFB
		[XmlElement(Order = 0)]
		public int GoodThreshold
		{
			get
			{
				return this.goodThresholdField;
			}
			set
			{
				this.goodThresholdField = value;
			}
		}

		// Token: 0x17002FF6 RID: 12278
		// (get) Token: 0x06009D2A RID: 40234 RVA: 0x0040BD04 File Offset: 0x00409F04
		// (set) Token: 0x06009D2B RID: 40235 RVA: 0x0040BD0C File Offset: 0x00409F0C
		[XmlIgnore]
		public bool GoodThresholdSpecified
		{
			get
			{
				return this.goodThresholdFieldSpecified;
			}
			set
			{
				this.goodThresholdFieldSpecified = value;
			}
		}

		// Token: 0x17002FF7 RID: 12279
		// (get) Token: 0x06009D2C RID: 40236 RVA: 0x0040BD15 File Offset: 0x00409F15
		// (set) Token: 0x06009D2D RID: 40237 RVA: 0x0040BD1D File Offset: 0x00409F1D
		[XmlElement(Order = 1)]
		public int MaximumResultsByDay
		{
			get
			{
				return this.maximumResultsByDayField;
			}
			set
			{
				this.maximumResultsByDayField = value;
			}
		}

		// Token: 0x17002FF8 RID: 12280
		// (get) Token: 0x06009D2E RID: 40238 RVA: 0x0040BD26 File Offset: 0x00409F26
		// (set) Token: 0x06009D2F RID: 40239 RVA: 0x0040BD2E File Offset: 0x00409F2E
		[XmlIgnore]
		public bool MaximumResultsByDaySpecified
		{
			get
			{
				return this.maximumResultsByDayFieldSpecified;
			}
			set
			{
				this.maximumResultsByDayFieldSpecified = value;
			}
		}

		// Token: 0x17002FF9 RID: 12281
		// (get) Token: 0x06009D30 RID: 40240 RVA: 0x0040BD37 File Offset: 0x00409F37
		// (set) Token: 0x06009D31 RID: 40241 RVA: 0x0040BD3F File Offset: 0x00409F3F
		[XmlElement(Order = 2)]
		public int MaximumNonWorkHourResultsByDay
		{
			get
			{
				return this.maximumNonWorkHourResultsByDayField;
			}
			set
			{
				this.maximumNonWorkHourResultsByDayField = value;
			}
		}

		// Token: 0x17002FFA RID: 12282
		// (get) Token: 0x06009D32 RID: 40242 RVA: 0x0040BD48 File Offset: 0x00409F48
		// (set) Token: 0x06009D33 RID: 40243 RVA: 0x0040BD50 File Offset: 0x00409F50
		[XmlIgnore]
		public bool MaximumNonWorkHourResultsByDaySpecified
		{
			get
			{
				return this.maximumNonWorkHourResultsByDayFieldSpecified;
			}
			set
			{
				this.maximumNonWorkHourResultsByDayFieldSpecified = value;
			}
		}

		// Token: 0x17002FFB RID: 12283
		// (get) Token: 0x06009D34 RID: 40244 RVA: 0x0040BD59 File Offset: 0x00409F59
		// (set) Token: 0x06009D35 RID: 40245 RVA: 0x0040BD61 File Offset: 0x00409F61
		[XmlElement(Order = 3)]
		public int MeetingDurationInMinutes
		{
			get
			{
				return this.meetingDurationInMinutesField;
			}
			set
			{
				this.meetingDurationInMinutesField = value;
			}
		}

		// Token: 0x17002FFC RID: 12284
		// (get) Token: 0x06009D36 RID: 40246 RVA: 0x0040BD6A File Offset: 0x00409F6A
		// (set) Token: 0x06009D37 RID: 40247 RVA: 0x0040BD72 File Offset: 0x00409F72
		[XmlIgnore]
		public bool MeetingDurationInMinutesSpecified
		{
			get
			{
				return this.meetingDurationInMinutesFieldSpecified;
			}
			set
			{
				this.meetingDurationInMinutesFieldSpecified = value;
			}
		}

		// Token: 0x17002FFD RID: 12285
		// (get) Token: 0x06009D38 RID: 40248 RVA: 0x0040BD7B File Offset: 0x00409F7B
		// (set) Token: 0x06009D39 RID: 40249 RVA: 0x0040BD83 File Offset: 0x00409F83
		[XmlElement(Order = 4)]
		public SuggestionQuality MinimumSuggestionQuality
		{
			get
			{
				return this.minimumSuggestionQualityField;
			}
			set
			{
				this.minimumSuggestionQualityField = value;
			}
		}

		// Token: 0x17002FFE RID: 12286
		// (get) Token: 0x06009D3A RID: 40250 RVA: 0x0040BD8C File Offset: 0x00409F8C
		// (set) Token: 0x06009D3B RID: 40251 RVA: 0x0040BD94 File Offset: 0x00409F94
		[XmlIgnore]
		public bool MinimumSuggestionQualitySpecified
		{
			get
			{
				return this.minimumSuggestionQualityFieldSpecified;
			}
			set
			{
				this.minimumSuggestionQualityFieldSpecified = value;
			}
		}

		// Token: 0x17002FFF RID: 12287
		// (get) Token: 0x06009D3C RID: 40252 RVA: 0x0040BD9D File Offset: 0x00409F9D
		// (set) Token: 0x06009D3D RID: 40253 RVA: 0x0040BDA5 File Offset: 0x00409FA5
		[XmlElement(Order = 5)]
		public Duration DetailedSuggestionsWindow
		{
			get
			{
				return this.detailedSuggestionsWindowField;
			}
			set
			{
				this.detailedSuggestionsWindowField = value;
			}
		}

		// Token: 0x17003000 RID: 12288
		// (get) Token: 0x06009D3E RID: 40254 RVA: 0x0040BDAE File Offset: 0x00409FAE
		// (set) Token: 0x06009D3F RID: 40255 RVA: 0x0040BDB6 File Offset: 0x00409FB6
		[XmlElement(Order = 6)]
		public DateTime CurrentMeetingTime
		{
			get
			{
				return this.currentMeetingTimeField;
			}
			set
			{
				this.currentMeetingTimeField = value;
			}
		}

		// Token: 0x17003001 RID: 12289
		// (get) Token: 0x06009D40 RID: 40256 RVA: 0x0040BDBF File Offset: 0x00409FBF
		// (set) Token: 0x06009D41 RID: 40257 RVA: 0x0040BDC7 File Offset: 0x00409FC7
		[XmlIgnore]
		public bool CurrentMeetingTimeSpecified
		{
			get
			{
				return this.currentMeetingTimeFieldSpecified;
			}
			set
			{
				this.currentMeetingTimeFieldSpecified = value;
			}
		}

		// Token: 0x17003002 RID: 12290
		// (get) Token: 0x06009D42 RID: 40258 RVA: 0x0040BDD0 File Offset: 0x00409FD0
		// (set) Token: 0x06009D43 RID: 40259 RVA: 0x0040BDD8 File Offset: 0x00409FD8
		[XmlElement(Order = 7)]
		public string GlobalObjectId
		{
			get
			{
				return this.globalObjectIdField;
			}
			set
			{
				this.globalObjectIdField = value;
			}
		}

		// Token: 0x040059E0 RID: 23008
		private int goodThresholdField;

		// Token: 0x040059E1 RID: 23009
		private bool goodThresholdFieldSpecified;

		// Token: 0x040059E2 RID: 23010
		private int maximumResultsByDayField;

		// Token: 0x040059E3 RID: 23011
		private bool maximumResultsByDayFieldSpecified;

		// Token: 0x040059E4 RID: 23012
		private int maximumNonWorkHourResultsByDayField;

		// Token: 0x040059E5 RID: 23013
		private bool maximumNonWorkHourResultsByDayFieldSpecified;

		// Token: 0x040059E6 RID: 23014
		private int meetingDurationInMinutesField;

		// Token: 0x040059E7 RID: 23015
		private bool meetingDurationInMinutesFieldSpecified;

		// Token: 0x040059E8 RID: 23016
		private SuggestionQuality minimumSuggestionQualityField;

		// Token: 0x040059E9 RID: 23017
		private bool minimumSuggestionQualityFieldSpecified;

		// Token: 0x040059EA RID: 23018
		private Duration detailedSuggestionsWindowField;

		// Token: 0x040059EB RID: 23019
		private DateTime currentMeetingTimeField;

		// Token: 0x040059EC RID: 23020
		private bool currentMeetingTimeFieldSpecified;

		// Token: 0x040059ED RID: 23021
		private string globalObjectIdField;
	}
}

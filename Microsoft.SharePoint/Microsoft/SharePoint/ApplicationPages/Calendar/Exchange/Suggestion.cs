using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E8C RID: 3724
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class Suggestion
	{
		// Token: 0x17002FC1 RID: 12225
		// (get) Token: 0x06009C94 RID: 40084 RVA: 0x0040B81F File Offset: 0x00409A1F
		// (set) Token: 0x06009C95 RID: 40085 RVA: 0x0040B827 File Offset: 0x00409A27
		[XmlElement(Order = 0)]
		public DateTime MeetingTime
		{
			get
			{
				return this.meetingTimeField;
			}
			set
			{
				this.meetingTimeField = value;
			}
		}

		// Token: 0x17002FC2 RID: 12226
		// (get) Token: 0x06009C96 RID: 40086 RVA: 0x0040B830 File Offset: 0x00409A30
		// (set) Token: 0x06009C97 RID: 40087 RVA: 0x0040B838 File Offset: 0x00409A38
		[XmlElement(Order = 1)]
		public bool IsWorkTime
		{
			get
			{
				return this.isWorkTimeField;
			}
			set
			{
				this.isWorkTimeField = value;
			}
		}

		// Token: 0x17002FC3 RID: 12227
		// (get) Token: 0x06009C98 RID: 40088 RVA: 0x0040B841 File Offset: 0x00409A41
		// (set) Token: 0x06009C99 RID: 40089 RVA: 0x0040B849 File Offset: 0x00409A49
		[XmlElement(Order = 2)]
		public SuggestionQuality SuggestionQuality
		{
			get
			{
				return this.suggestionQualityField;
			}
			set
			{
				this.suggestionQualityField = value;
			}
		}

		// Token: 0x17002FC4 RID: 12228
		// (get) Token: 0x06009C9A RID: 40090 RVA: 0x0040B852 File Offset: 0x00409A52
		// (set) Token: 0x06009C9B RID: 40091 RVA: 0x0040B85A File Offset: 0x00409A5A
		[XmlArrayItem(typeof(TooBigGroupAttendeeConflictData))]
		[XmlArrayItem(typeof(IndividualAttendeeConflictData))]
		[XmlArray(Order = 3)]
		[XmlArrayItem(typeof(UnknownAttendeeConflictData))]
		[XmlArrayItem(typeof(GroupAttendeeConflictData))]
		public AttendeeConflictData[] AttendeeConflictDataArray
		{
			get
			{
				return this.attendeeConflictDataArrayField;
			}
			set
			{
				this.attendeeConflictDataArrayField = value;
			}
		}

		// Token: 0x04005983 RID: 22915
		private DateTime meetingTimeField;

		// Token: 0x04005984 RID: 22916
		private bool isWorkTimeField;

		// Token: 0x04005985 RID: 22917
		private SuggestionQuality suggestionQualityField;

		// Token: 0x04005986 RID: 22918
		private AttendeeConflictData[] attendeeConflictDataArrayField;
	}
}

using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BCF RID: 3023
	[Obsolete("Rating usage collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPRatingUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600809F RID: 32927 RVA: 0x003A1F7E File Offset: 0x003A017E
		public SPRatingUsageEntry()
		{
		}

		// Token: 0x060080A0 RID: 32928 RVA: 0x003A1F88 File Offset: 0x003A0188
		internal SPRatingUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<string>("browserSessionId", out this.m_BrowserSessionId);
			info.TryGetValue<object>("customData", out this.m_CustomData);
			info.TryGetValue<Guid?>("feedbackAnswerId", out this.m_FeedbackAnswerId);
			info.TryGetValue<int?>("feedbackAnswerNumericEquivalent", out this.m_FeedbackAnswerNumericEquivalent);
			info.TryGetValue<string>("feedbackAnswerText", out this.m_FeedbackAnswerText);
			info.TryGetValue<string>("feedbackControlCulture", out this.m_FeedbackControlCulture);
			info.TryGetValue<Guid>("feedbackIdentifier", out this.m_FeedbackIdentifier);
			info.TryGetValue<Guid>("feedbackQuestionId", out this.m_FeedbackQuestionId);
			info.TryGetValue<string>("feedbackQuestionText", out this.m_FeedbackQuestionText);
			info.TryGetValue<DateTime>("feedbackTime", out this.m_FeedbackTime);
			info.TryGetValue<bool?>("isUserSatisfactionAnswer", out this.m_IsUserSatisfactionAnswer);
			info.TryGetValue<Guid?>("queryId", out this.m_QueryId);
			info.TryGetValue<string>("ratedAssetId", out this.m_RatedAssetId);
			info.TryGetValue<Guid>("ratedAssetWebId", out this.m_RatedAssetWebId);
			info.TryGetValue<string>("ratedAssetTitle", out this.m_RatedAssetTitle);
			info.TryGetValue<byte?>("sampleRate", out this.m_SampleRate);
			info.TryGetValue<Guid>("siteId", out this.m_SiteId);
			info.TryGetValue<string>("userDepartment", out this.m_UserDepartment);
			info.TryGetValue<string>("userId", out this.m_UserId);
			info.TryGetValue<string>("userTitle", out this.m_UserTitle);
			info.TryGetValue<string>("userVerbatim", out this.m_UserVerbatim);
		}

		// Token: 0x060080A1 RID: 32929 RVA: 0x003A2118 File Offset: 0x003A0318
		public SPRatingUsageEntry(object[] value)
			: base(value)
		{
			this.m_BrowserSessionId = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_CustomData = value[SPUsageEntry.CommonColumnCount + 1];
			this.m_FeedbackAnswerId = new Guid?((Guid)value[SPUsageEntry.CommonColumnCount + 2]);
			this.m_FeedbackAnswerNumericEquivalent = new int?((int)value[SPUsageEntry.CommonColumnCount + 3]);
			this.m_FeedbackAnswerText = (string)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_FeedbackControlCulture = (string)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_FeedbackIdentifier = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_FeedbackQuestionId = (Guid)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_FeedbackQuestionText = (string)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_FeedbackTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_IsUserSatisfactionAnswer = new bool?((bool)value[SPUsageEntry.CommonColumnCount + 10]);
			this.m_QueryId = new Guid?((Guid)value[SPUsageEntry.CommonColumnCount + 11]);
			this.m_RatedAssetId = (string)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_RatedAssetWebId = (Guid)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_RatedAssetTitle = (string)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_SampleRate = new byte?((byte)value[SPUsageEntry.CommonColumnCount + 15]);
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_UserDepartment = (string)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_UserId = (string)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_UserTitle = (string)value[SPUsageEntry.CommonColumnCount + 19];
			this.m_UserVerbatim = (string)value[SPUsageEntry.CommonColumnCount + 20];
		}

		// Token: 0x170025C2 RID: 9666
		// (get) Token: 0x060080A2 RID: 32930 RVA: 0x003A22EE File Offset: 0x003A04EE
		public override Type ParentType
		{
			get
			{
				return typeof(SPRatingUsageDefinition);
			}
		}

		// Token: 0x170025C3 RID: 9667
		// (get) Token: 0x060080A3 RID: 32931 RVA: 0x003A22FA File Offset: 0x003A04FA
		// (set) Token: 0x060080A4 RID: 32932 RVA: 0x003A2302 File Offset: 0x003A0502
		public string BrowserSessionId
		{
			get
			{
				return this.m_BrowserSessionId;
			}
			set
			{
				this.m_BrowserSessionId = value;
			}
		}

		// Token: 0x170025C4 RID: 9668
		// (get) Token: 0x060080A5 RID: 32933 RVA: 0x003A230B File Offset: 0x003A050B
		// (set) Token: 0x060080A6 RID: 32934 RVA: 0x003A2313 File Offset: 0x003A0513
		public object CustomData
		{
			get
			{
				return this.m_CustomData;
			}
			set
			{
				this.m_CustomData = value;
			}
		}

		// Token: 0x170025C5 RID: 9669
		// (get) Token: 0x060080A7 RID: 32935 RVA: 0x003A231C File Offset: 0x003A051C
		// (set) Token: 0x060080A8 RID: 32936 RVA: 0x003A2324 File Offset: 0x003A0524
		public Guid? FeedbackAnswerId
		{
			get
			{
				return this.m_FeedbackAnswerId;
			}
			set
			{
				this.m_FeedbackAnswerId = value;
			}
		}

		// Token: 0x170025C6 RID: 9670
		// (get) Token: 0x060080A9 RID: 32937 RVA: 0x003A232D File Offset: 0x003A052D
		// (set) Token: 0x060080AA RID: 32938 RVA: 0x003A2335 File Offset: 0x003A0535
		public int? FeedbackAnswerNumericEquivalent
		{
			get
			{
				return this.m_FeedbackAnswerNumericEquivalent;
			}
			set
			{
				this.m_FeedbackAnswerNumericEquivalent = value;
			}
		}

		// Token: 0x170025C7 RID: 9671
		// (get) Token: 0x060080AB RID: 32939 RVA: 0x003A233E File Offset: 0x003A053E
		// (set) Token: 0x060080AC RID: 32940 RVA: 0x003A2346 File Offset: 0x003A0546
		public string FeedbackAnswerText
		{
			get
			{
				return this.m_FeedbackAnswerText;
			}
			set
			{
				this.m_FeedbackAnswerText = value;
			}
		}

		// Token: 0x170025C8 RID: 9672
		// (get) Token: 0x060080AD RID: 32941 RVA: 0x003A234F File Offset: 0x003A054F
		// (set) Token: 0x060080AE RID: 32942 RVA: 0x003A2357 File Offset: 0x003A0557
		public string FeedbackControlCulture
		{
			get
			{
				return this.m_FeedbackControlCulture;
			}
			set
			{
				this.m_FeedbackControlCulture = value;
			}
		}

		// Token: 0x170025C9 RID: 9673
		// (get) Token: 0x060080AF RID: 32943 RVA: 0x003A2360 File Offset: 0x003A0560
		// (set) Token: 0x060080B0 RID: 32944 RVA: 0x003A2368 File Offset: 0x003A0568
		public Guid FeedbackIdentifier
		{
			get
			{
				return this.m_FeedbackIdentifier;
			}
			set
			{
				this.m_FeedbackIdentifier = value;
			}
		}

		// Token: 0x170025CA RID: 9674
		// (get) Token: 0x060080B1 RID: 32945 RVA: 0x003A2371 File Offset: 0x003A0571
		// (set) Token: 0x060080B2 RID: 32946 RVA: 0x003A2379 File Offset: 0x003A0579
		public Guid FeedbackQuestionId
		{
			get
			{
				return this.m_FeedbackQuestionId;
			}
			set
			{
				this.m_FeedbackQuestionId = value;
			}
		}

		// Token: 0x170025CB RID: 9675
		// (get) Token: 0x060080B3 RID: 32947 RVA: 0x003A2382 File Offset: 0x003A0582
		// (set) Token: 0x060080B4 RID: 32948 RVA: 0x003A238A File Offset: 0x003A058A
		public string FeedbackQuestionText
		{
			get
			{
				return this.m_FeedbackQuestionText;
			}
			set
			{
				this.m_FeedbackQuestionText = value;
			}
		}

		// Token: 0x170025CC RID: 9676
		// (get) Token: 0x060080B5 RID: 32949 RVA: 0x003A2393 File Offset: 0x003A0593
		// (set) Token: 0x060080B6 RID: 32950 RVA: 0x003A239B File Offset: 0x003A059B
		public DateTime FeedbackTime
		{
			get
			{
				return this.m_FeedbackTime;
			}
			set
			{
				this.m_FeedbackTime = value;
			}
		}

		// Token: 0x170025CD RID: 9677
		// (get) Token: 0x060080B7 RID: 32951 RVA: 0x003A23A4 File Offset: 0x003A05A4
		// (set) Token: 0x060080B8 RID: 32952 RVA: 0x003A23AC File Offset: 0x003A05AC
		public bool? IsUserSatisfactionAnswer
		{
			get
			{
				return this.m_IsUserSatisfactionAnswer;
			}
			set
			{
				this.m_IsUserSatisfactionAnswer = value;
			}
		}

		// Token: 0x170025CE RID: 9678
		// (get) Token: 0x060080B9 RID: 32953 RVA: 0x003A23B5 File Offset: 0x003A05B5
		// (set) Token: 0x060080BA RID: 32954 RVA: 0x003A23BD File Offset: 0x003A05BD
		public Guid? QueryId
		{
			get
			{
				return this.m_QueryId;
			}
			set
			{
				this.m_QueryId = value;
			}
		}

		// Token: 0x170025CF RID: 9679
		// (get) Token: 0x060080BB RID: 32955 RVA: 0x003A23C6 File Offset: 0x003A05C6
		// (set) Token: 0x060080BC RID: 32956 RVA: 0x003A23CE File Offset: 0x003A05CE
		public string RatedAssetId
		{
			get
			{
				return this.m_RatedAssetId;
			}
			set
			{
				this.m_RatedAssetId = value;
			}
		}

		// Token: 0x170025D0 RID: 9680
		// (get) Token: 0x060080BD RID: 32957 RVA: 0x003A23D7 File Offset: 0x003A05D7
		// (set) Token: 0x060080BE RID: 32958 RVA: 0x003A23DF File Offset: 0x003A05DF
		public Guid RatedAssetWebId
		{
			get
			{
				return this.m_RatedAssetWebId;
			}
			set
			{
				this.m_RatedAssetWebId = value;
			}
		}

		// Token: 0x170025D1 RID: 9681
		// (get) Token: 0x060080BF RID: 32959 RVA: 0x003A23E8 File Offset: 0x003A05E8
		// (set) Token: 0x060080C0 RID: 32960 RVA: 0x003A23F0 File Offset: 0x003A05F0
		public string RatedAssetTitle
		{
			get
			{
				return this.m_RatedAssetTitle;
			}
			set
			{
				this.m_RatedAssetTitle = value;
			}
		}

		// Token: 0x170025D2 RID: 9682
		// (get) Token: 0x060080C1 RID: 32961 RVA: 0x003A23F9 File Offset: 0x003A05F9
		// (set) Token: 0x060080C2 RID: 32962 RVA: 0x003A2401 File Offset: 0x003A0601
		public byte? SampleRate
		{
			get
			{
				return this.m_SampleRate;
			}
			set
			{
				this.m_SampleRate = value;
			}
		}

		// Token: 0x170025D3 RID: 9683
		// (get) Token: 0x060080C3 RID: 32963 RVA: 0x003A240A File Offset: 0x003A060A
		// (set) Token: 0x060080C4 RID: 32964 RVA: 0x003A2412 File Offset: 0x003A0612
		public Guid SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x170025D4 RID: 9684
		// (get) Token: 0x060080C5 RID: 32965 RVA: 0x003A241B File Offset: 0x003A061B
		// (set) Token: 0x060080C6 RID: 32966 RVA: 0x003A2423 File Offset: 0x003A0623
		public string UserDepartment
		{
			get
			{
				return this.m_UserDepartment;
			}
			set
			{
				this.m_UserDepartment = value;
			}
		}

		// Token: 0x170025D5 RID: 9685
		// (get) Token: 0x060080C7 RID: 32967 RVA: 0x003A242C File Offset: 0x003A062C
		// (set) Token: 0x060080C8 RID: 32968 RVA: 0x003A2434 File Offset: 0x003A0634
		public string UserId
		{
			get
			{
				return this.m_UserId;
			}
			set
			{
				this.m_UserId = value;
			}
		}

		// Token: 0x170025D6 RID: 9686
		// (get) Token: 0x060080C9 RID: 32969 RVA: 0x003A243D File Offset: 0x003A063D
		// (set) Token: 0x060080CA RID: 32970 RVA: 0x003A2445 File Offset: 0x003A0645
		public string UserTitle
		{
			get
			{
				return this.m_UserTitle;
			}
			set
			{
				this.m_UserTitle = value;
			}
		}

		// Token: 0x170025D7 RID: 9687
		// (get) Token: 0x060080CB RID: 32971 RVA: 0x003A244E File Offset: 0x003A064E
		// (set) Token: 0x060080CC RID: 32972 RVA: 0x003A2456 File Offset: 0x003A0656
		public string UserVerbatim
		{
			get
			{
				return this.m_UserVerbatim;
			}
			set
			{
				this.m_UserVerbatim = value;
			}
		}

		// Token: 0x060080CD RID: 32973 RVA: 0x003A2460 File Offset: 0x003A0660
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("browserSessionId", this.m_BrowserSessionId);
			info.AddValue("customData", this.m_CustomData);
			info.AddValue("feedbackAnswerId", this.m_FeedbackAnswerId);
			info.AddValue("feedbackAnswerNumericEquivalent", this.m_FeedbackAnswerNumericEquivalent);
			info.AddValue("feedbackAnswerText", this.m_FeedbackAnswerText);
			info.AddValue("feedbackControlCulture", this.m_FeedbackControlCulture);
			info.AddValue("feedbackIdentifier", this.m_FeedbackIdentifier);
			info.AddValue("feedbackQuestionId", this.m_FeedbackQuestionId);
			info.AddValue("feedbackQuestionText", this.m_FeedbackQuestionText);
			info.AddValue("feedbackTime", this.m_FeedbackTime);
			info.AddValue("isUserSatisfactionAnswer", this.m_IsUserSatisfactionAnswer);
			info.AddValue("queryId", this.m_QueryId);
			info.AddValue("ratedAssetId", this.m_RatedAssetId);
			info.AddValue("ratedAssetWebId", this.m_RatedAssetWebId);
			info.AddValue("ratedAssetTitle", this.m_RatedAssetTitle);
			info.AddValue("sampleRate", this.m_SampleRate);
			info.AddValue("siteId", this.m_SiteId);
			info.AddValue("userDepartment", this.m_UserDepartment);
			info.AddValue("userId", this.m_UserId);
			info.AddValue("userTitle", this.m_UserTitle);
			info.AddValue("userVerbatim", this.m_UserVerbatim);
		}

		// Token: 0x0400487B RID: 18555
		private string m_BrowserSessionId;

		// Token: 0x0400487C RID: 18556
		private object m_CustomData;

		// Token: 0x0400487D RID: 18557
		private Guid? m_FeedbackAnswerId;

		// Token: 0x0400487E RID: 18558
		private int? m_FeedbackAnswerNumericEquivalent;

		// Token: 0x0400487F RID: 18559
		private string m_FeedbackAnswerText;

		// Token: 0x04004880 RID: 18560
		private string m_FeedbackControlCulture;

		// Token: 0x04004881 RID: 18561
		private Guid m_FeedbackIdentifier;

		// Token: 0x04004882 RID: 18562
		private Guid m_FeedbackQuestionId;

		// Token: 0x04004883 RID: 18563
		private string m_FeedbackQuestionText;

		// Token: 0x04004884 RID: 18564
		private DateTime m_FeedbackTime;

		// Token: 0x04004885 RID: 18565
		private bool? m_IsUserSatisfactionAnswer;

		// Token: 0x04004886 RID: 18566
		private Guid? m_QueryId;

		// Token: 0x04004887 RID: 18567
		private string m_RatedAssetId;

		// Token: 0x04004888 RID: 18568
		private Guid m_RatedAssetWebId;

		// Token: 0x04004889 RID: 18569
		private string m_RatedAssetTitle;

		// Token: 0x0400488A RID: 18570
		private byte? m_SampleRate;

		// Token: 0x0400488B RID: 18571
		private Guid m_SiteId;

		// Token: 0x0400488C RID: 18572
		private string m_UserDepartment;

		// Token: 0x0400488D RID: 18573
		private string m_UserId;

		// Token: 0x0400488E RID: 18574
		private string m_UserTitle;

		// Token: 0x0400488F RID: 18575
		private string m_UserVerbatim;
	}
}

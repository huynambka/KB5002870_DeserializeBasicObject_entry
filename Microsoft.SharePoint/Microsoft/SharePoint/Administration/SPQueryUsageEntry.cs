using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BCD RID: 3021
	[Obsolete("Query usage collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPQueryUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600805E RID: 32862 RVA: 0x003A15C9 File Offset: 0x0039F7C9
		public SPQueryUsageEntry()
		{
		}

		// Token: 0x0600805F RID: 32863 RVA: 0x003A15D4 File Offset: 0x0039F7D4
		internal SPQueryUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<string>("browserCulture", out this.m_BrowserCulture);
			info.TryGetValue<string>("browserSessionId", out this.m_BrowserSessionId);
			info.TryGetValue<string>("contextualScopeName", out this.m_ContextualScopeName);
			info.TryGetValue<string>("contextualScopeUrl", out this.m_ContextualScopeUrl);
			info.TryGetValue<object>("customData", out this.m_CustomData);
			info.TryGetValue<bool?>("didYouMeanInvoked", out this.m_DidYouMeanInvoked);
			info.TryGetValue<int?>("numBestBets", out this.m_NumBestBets);
			info.TryGetValue<string>("originUrl", out this.m_Origin);
			info.TryGetValue<Guid>("queryId", out this.m_QueryId);
			info.TryGetValue<string>("queryStringLanguage", out this.m_QueryStringLanguage);
			info.TryGetValue<DateTime>("queryTime", out this.m_QueryTime);
			info.TryGetValue<string>("queryType", out this.m_QueryType);
			info.TryGetValue<byte?>("sampleRate", out this.m_SampleRate);
			info.TryGetValue<Guid?>("searchSvcAppId", out this.m_SearchSvcAppId);
			info.TryGetValue<Guid?>("searchSvcFarmId", out this.m_SearchSvcFarmId);
			info.TryGetValue<string>("scopeName", out this.m_ScopeName);
			info.TryGetValue<Guid>("siteId", out this.m_SiteId);
			info.TryGetValue<int?>("totalResults", out this.m_TotalResults);
			info.TryGetValue<int>("totalPages", out this.m_TotalPages);
			info.TryGetValue<string>("userDepartment", out this.m_UserDepartment);
			info.TryGetValue<string>("userId", out this.m_UserId);
			info.TryGetValue<string>("userTitle", out this.m_UserTitle);
			info.TryGetValue<Guid>("webId", out this.m_WebId);
		}

		// Token: 0x06008060 RID: 32864 RVA: 0x003A1788 File Offset: 0x0039F988
		public SPQueryUsageEntry(object[] value)
			: base(value)
		{
			this.m_BrowserCulture = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_BrowserSessionId = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_ContextualScopeName = (string)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_ContextualScopeUrl = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_CustomData = value[SPUsageEntry.CommonColumnCount + 4];
			this.m_DidYouMeanInvoked = new bool?((bool)value[SPUsageEntry.CommonColumnCount + 5]);
			this.m_NumBestBets = new int?((int)value[SPUsageEntry.CommonColumnCount + 6]);
			this.m_Origin = (string)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_QueryId = (Guid)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_QueryStringLanguage = (string)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_QueryTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_QueryType = (string)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_SampleRate = new byte?((byte)value[SPUsageEntry.CommonColumnCount + 12]);
			this.m_SearchSvcAppId = new Guid?((Guid)value[SPUsageEntry.CommonColumnCount + 13]);
			this.m_SearchSvcFarmId = new Guid?((Guid)value[SPUsageEntry.CommonColumnCount + 14]);
			this.m_ScopeName = (string)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_TotalResults = new int?((int)value[SPUsageEntry.CommonColumnCount + 17]);
			this.m_TotalPages = (int)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_UserDepartment = (string)value[SPUsageEntry.CommonColumnCount + 19];
			this.m_UserId = (string)value[SPUsageEntry.CommonColumnCount + 20];
			this.m_UserTitle = (string)value[SPUsageEntry.CommonColumnCount + 21];
			this.m_WebId = (Guid)value[SPUsageEntry.CommonColumnCount + 22];
		}

		// Token: 0x170025A2 RID: 9634
		// (get) Token: 0x06008061 RID: 32865 RVA: 0x003A198D File Offset: 0x0039FB8D
		public override Type ParentType
		{
			get
			{
				return typeof(SPQueryUsageDefinition);
			}
		}

		// Token: 0x170025A3 RID: 9635
		// (get) Token: 0x06008062 RID: 32866 RVA: 0x003A1999 File Offset: 0x0039FB99
		// (set) Token: 0x06008063 RID: 32867 RVA: 0x003A19A1 File Offset: 0x0039FBA1
		public string BrowserCulture
		{
			get
			{
				return this.m_BrowserCulture;
			}
			set
			{
				this.m_BrowserCulture = value;
			}
		}

		// Token: 0x170025A4 RID: 9636
		// (get) Token: 0x06008064 RID: 32868 RVA: 0x003A19AA File Offset: 0x0039FBAA
		// (set) Token: 0x06008065 RID: 32869 RVA: 0x003A19B2 File Offset: 0x0039FBB2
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

		// Token: 0x170025A5 RID: 9637
		// (get) Token: 0x06008066 RID: 32870 RVA: 0x003A19BB File Offset: 0x0039FBBB
		// (set) Token: 0x06008067 RID: 32871 RVA: 0x003A19C3 File Offset: 0x0039FBC3
		public string ContextualScopeName
		{
			get
			{
				return this.m_ContextualScopeName;
			}
			set
			{
				this.m_ContextualScopeName = value;
			}
		}

		// Token: 0x170025A6 RID: 9638
		// (get) Token: 0x06008068 RID: 32872 RVA: 0x003A19CC File Offset: 0x0039FBCC
		// (set) Token: 0x06008069 RID: 32873 RVA: 0x003A19D4 File Offset: 0x0039FBD4
		public string ContextualScopeUrl
		{
			get
			{
				return this.m_ContextualScopeUrl;
			}
			set
			{
				this.m_ContextualScopeUrl = value;
			}
		}

		// Token: 0x170025A7 RID: 9639
		// (get) Token: 0x0600806A RID: 32874 RVA: 0x003A19DD File Offset: 0x0039FBDD
		// (set) Token: 0x0600806B RID: 32875 RVA: 0x003A19E5 File Offset: 0x0039FBE5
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

		// Token: 0x170025A8 RID: 9640
		// (get) Token: 0x0600806C RID: 32876 RVA: 0x003A19EE File Offset: 0x0039FBEE
		// (set) Token: 0x0600806D RID: 32877 RVA: 0x003A19F6 File Offset: 0x0039FBF6
		public bool? DidYouMeanInvoked
		{
			get
			{
				return this.m_DidYouMeanInvoked;
			}
			set
			{
				this.m_DidYouMeanInvoked = value;
			}
		}

		// Token: 0x170025A9 RID: 9641
		// (get) Token: 0x0600806E RID: 32878 RVA: 0x003A19FF File Offset: 0x0039FBFF
		// (set) Token: 0x0600806F RID: 32879 RVA: 0x003A1A07 File Offset: 0x0039FC07
		public int? NumBestBets
		{
			get
			{
				return this.m_NumBestBets;
			}
			set
			{
				this.m_NumBestBets = value;
			}
		}

		// Token: 0x170025AA RID: 9642
		// (get) Token: 0x06008070 RID: 32880 RVA: 0x003A1A10 File Offset: 0x0039FC10
		// (set) Token: 0x06008071 RID: 32881 RVA: 0x003A1A18 File Offset: 0x0039FC18
		public string Origin
		{
			get
			{
				return this.m_Origin;
			}
			set
			{
				this.m_Origin = value;
			}
		}

		// Token: 0x170025AB RID: 9643
		// (get) Token: 0x06008072 RID: 32882 RVA: 0x003A1A21 File Offset: 0x0039FC21
		// (set) Token: 0x06008073 RID: 32883 RVA: 0x003A1A29 File Offset: 0x0039FC29
		public Guid QueryId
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

		// Token: 0x170025AC RID: 9644
		// (get) Token: 0x06008074 RID: 32884 RVA: 0x003A1A32 File Offset: 0x0039FC32
		// (set) Token: 0x06008075 RID: 32885 RVA: 0x003A1A3A File Offset: 0x0039FC3A
		public string QueryString
		{
			get
			{
				return this.m_QueryString;
			}
			set
			{
				this.m_QueryString = value;
			}
		}

		// Token: 0x170025AD RID: 9645
		// (get) Token: 0x06008076 RID: 32886 RVA: 0x003A1A43 File Offset: 0x0039FC43
		// (set) Token: 0x06008077 RID: 32887 RVA: 0x003A1A4B File Offset: 0x0039FC4B
		public string QueryStringLanguage
		{
			get
			{
				return this.m_QueryStringLanguage;
			}
			set
			{
				this.m_QueryStringLanguage = value;
			}
		}

		// Token: 0x170025AE RID: 9646
		// (get) Token: 0x06008078 RID: 32888 RVA: 0x003A1A54 File Offset: 0x0039FC54
		// (set) Token: 0x06008079 RID: 32889 RVA: 0x003A1A5C File Offset: 0x0039FC5C
		public DateTime QueryTime
		{
			get
			{
				return this.m_QueryTime;
			}
			set
			{
				this.m_QueryTime = value;
			}
		}

		// Token: 0x170025AF RID: 9647
		// (get) Token: 0x0600807A RID: 32890 RVA: 0x003A1A65 File Offset: 0x0039FC65
		// (set) Token: 0x0600807B RID: 32891 RVA: 0x003A1A6D File Offset: 0x0039FC6D
		public string QueryType
		{
			get
			{
				return this.m_QueryType;
			}
			set
			{
				this.m_QueryType = value;
			}
		}

		// Token: 0x170025B0 RID: 9648
		// (get) Token: 0x0600807C RID: 32892 RVA: 0x003A1A76 File Offset: 0x0039FC76
		// (set) Token: 0x0600807D RID: 32893 RVA: 0x003A1A7E File Offset: 0x0039FC7E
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

		// Token: 0x170025B1 RID: 9649
		// (get) Token: 0x0600807E RID: 32894 RVA: 0x003A1A87 File Offset: 0x0039FC87
		// (set) Token: 0x0600807F RID: 32895 RVA: 0x003A1A8F File Offset: 0x0039FC8F
		public Guid? SearchSvcAppId
		{
			get
			{
				return this.m_SearchSvcAppId;
			}
			set
			{
				this.m_SearchSvcAppId = value;
			}
		}

		// Token: 0x170025B2 RID: 9650
		// (get) Token: 0x06008080 RID: 32896 RVA: 0x003A1A98 File Offset: 0x0039FC98
		// (set) Token: 0x06008081 RID: 32897 RVA: 0x003A1AA0 File Offset: 0x0039FCA0
		public Guid? SearchSvcFarmId
		{
			get
			{
				return this.m_SearchSvcFarmId;
			}
			set
			{
				this.m_SearchSvcFarmId = value;
			}
		}

		// Token: 0x170025B3 RID: 9651
		// (get) Token: 0x06008082 RID: 32898 RVA: 0x003A1AA9 File Offset: 0x0039FCA9
		// (set) Token: 0x06008083 RID: 32899 RVA: 0x003A1AB1 File Offset: 0x0039FCB1
		public string ScopeName
		{
			get
			{
				return this.m_ScopeName;
			}
			set
			{
				this.m_ScopeName = value;
			}
		}

		// Token: 0x170025B4 RID: 9652
		// (get) Token: 0x06008084 RID: 32900 RVA: 0x003A1ABA File Offset: 0x0039FCBA
		// (set) Token: 0x06008085 RID: 32901 RVA: 0x003A1AC2 File Offset: 0x0039FCC2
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

		// Token: 0x170025B5 RID: 9653
		// (get) Token: 0x06008086 RID: 32902 RVA: 0x003A1ACB File Offset: 0x0039FCCB
		// (set) Token: 0x06008087 RID: 32903 RVA: 0x003A1AD3 File Offset: 0x0039FCD3
		public int? TotalResults
		{
			get
			{
				return this.m_TotalResults;
			}
			set
			{
				this.m_TotalResults = value;
			}
		}

		// Token: 0x170025B6 RID: 9654
		// (get) Token: 0x06008088 RID: 32904 RVA: 0x003A1ADC File Offset: 0x0039FCDC
		// (set) Token: 0x06008089 RID: 32905 RVA: 0x003A1AE4 File Offset: 0x0039FCE4
		public int TotalPages
		{
			get
			{
				return this.m_TotalPages;
			}
			set
			{
				this.m_TotalPages = value;
			}
		}

		// Token: 0x170025B7 RID: 9655
		// (get) Token: 0x0600808A RID: 32906 RVA: 0x003A1AED File Offset: 0x0039FCED
		// (set) Token: 0x0600808B RID: 32907 RVA: 0x003A1AF5 File Offset: 0x0039FCF5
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

		// Token: 0x170025B8 RID: 9656
		// (get) Token: 0x0600808C RID: 32908 RVA: 0x003A1AFE File Offset: 0x0039FCFE
		// (set) Token: 0x0600808D RID: 32909 RVA: 0x003A1B06 File Offset: 0x0039FD06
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

		// Token: 0x170025B9 RID: 9657
		// (get) Token: 0x0600808E RID: 32910 RVA: 0x003A1B0F File Offset: 0x0039FD0F
		// (set) Token: 0x0600808F RID: 32911 RVA: 0x003A1B17 File Offset: 0x0039FD17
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

		// Token: 0x170025BA RID: 9658
		// (get) Token: 0x06008090 RID: 32912 RVA: 0x003A1B20 File Offset: 0x0039FD20
		// (set) Token: 0x06008091 RID: 32913 RVA: 0x003A1B28 File Offset: 0x0039FD28
		public Guid WebId
		{
			get
			{
				return this.m_WebId;
			}
			set
			{
				this.m_WebId = value;
			}
		}

		// Token: 0x06008092 RID: 32914 RVA: 0x003A1B34 File Offset: 0x0039FD34
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("browserCulture", this.m_BrowserCulture);
			info.AddValue("browserSessionId", this.m_BrowserSessionId);
			info.AddValue("contextualScopeName", this.m_ContextualScopeName);
			info.AddValue("contextualScopeUrl", this.m_ContextualScopeUrl);
			info.AddValue("customData", this.m_CustomData);
			info.AddValue("didYouMeanInvoked", this.m_DidYouMeanInvoked);
			info.AddValue("numBestBets", this.m_NumBestBets);
			info.AddValue("origin", this.m_Origin);
			info.AddValue("queryId", this.m_QueryId);
			info.AddValue("queryStringLanguage", this.m_QueryStringLanguage);
			info.AddValue("queryTime", this.m_QueryTime);
			info.AddValue("queryType", this.m_QueryType);
			info.AddValue("sampleRate", this.m_SampleRate);
			info.AddValue("searchSvcAppId", this.m_SearchSvcAppId);
			info.AddValue("searchSvcFarmId", this.m_SearchSvcFarmId);
			info.AddValue("scopeName", this.m_ScopeName);
			info.AddValue("siteId", this.m_SiteId);
			info.AddValue("totalResults", this.m_TotalResults);
			info.AddValue("totalPages", this.m_TotalPages);
			info.AddValue("userDepartment", this.m_UserDepartment);
			info.AddValue("userId", this.m_UserId);
			info.AddValue("userTitle", this.m_UserTitle);
			info.AddValue("webId", this.m_WebId);
		}

		// Token: 0x04004863 RID: 18531
		private string m_BrowserCulture;

		// Token: 0x04004864 RID: 18532
		private string m_BrowserSessionId;

		// Token: 0x04004865 RID: 18533
		private string m_ContextualScopeName;

		// Token: 0x04004866 RID: 18534
		private string m_ContextualScopeUrl;

		// Token: 0x04004867 RID: 18535
		private object m_CustomData;

		// Token: 0x04004868 RID: 18536
		private bool? m_DidYouMeanInvoked;

		// Token: 0x04004869 RID: 18537
		private int? m_NumBestBets;

		// Token: 0x0400486A RID: 18538
		private string m_Origin;

		// Token: 0x0400486B RID: 18539
		private Guid m_QueryId;

		// Token: 0x0400486C RID: 18540
		private string m_QueryString;

		// Token: 0x0400486D RID: 18541
		private string m_QueryStringLanguage;

		// Token: 0x0400486E RID: 18542
		private DateTime m_QueryTime;

		// Token: 0x0400486F RID: 18543
		private string m_QueryType;

		// Token: 0x04004870 RID: 18544
		private byte? m_SampleRate;

		// Token: 0x04004871 RID: 18545
		private Guid? m_SearchSvcAppId;

		// Token: 0x04004872 RID: 18546
		private Guid? m_SearchSvcFarmId;

		// Token: 0x04004873 RID: 18547
		private string m_ScopeName;

		// Token: 0x04004874 RID: 18548
		private Guid m_SiteId;

		// Token: 0x04004875 RID: 18549
		private int? m_TotalResults;

		// Token: 0x04004876 RID: 18550
		private int m_TotalPages;

		// Token: 0x04004877 RID: 18551
		private string m_UserDepartment;

		// Token: 0x04004878 RID: 18552
		private string m_UserId;

		// Token: 0x04004879 RID: 18553
		private string m_UserTitle;

		// Token: 0x0400487A RID: 18554
		private Guid m_WebId;
	}
}

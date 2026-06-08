using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C0C RID: 3084
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPClientServiceRequestUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060084DA RID: 34010 RVA: 0x003B465A File Offset: 0x003B285A
		internal SPClientServiceRequestUsageEntry()
		{
			this.m_StartTime = DateTime.UtcNow;
		}

		// Token: 0x060084DB RID: 34011 RVA: 0x003B4670 File Offset: 0x003B2870
		internal SPClientServiceRequestUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("ClientTag", out this.m_ClientTag);
			info.TryGetValue<string>("UserAgent", out this.m_UserAgent);
			info.TryGetValue<Guid>("RequestId", out this.m_RequestId);
			info.TryGetValue<string>("AppId", out this.m_AppId);
			info.TryGetValue<bool>("IsRestRequest", out this.m_IsRestRequest);
			info.TryGetValue<DateTime>("StartTime", out this.m_StartTime);
			info.TryGetValue<long>("Duration", out this.m_Duration);
			info.TryGetValue<long>("ActionCount", out this.m_ActionCount);
			info.TryGetValue<string>("ExceptionDetails", out this.m_ExceptionDetails);
			info.TryGetValue<string>("RequestUrl", out this.m_RequestUrl);
			info.TryGetValue<int>("ErrorCode", out this.m_ErrorCode);
			info.TryGetValue<string>("AppTitle", out this.m_AppTitle);
			info.TryGetValue<Guid>("ProductId", out this.m_ProductId);
			info.TryGetValue<string>("AssetId", out this.m_AssetId);
			info.TryGetValue<string>("ContentMarket", out this.m_ContentMarket);
			info.TryGetValue<byte>("AppSource", out this.m_AppSource);
			info.TryGetValue<string>("ApplicationName", out this.m_ApplicationName);
			info.TryGetValue<string>("IfMatchHeader", out this.m_IfMatchHeader);
			info.TryGetValue<string>("ContentTypeHeader", out this.m_ContentTypeHeader);
			info.TryGetValue<string>("AcceptHeader", out this.m_AcceptHeader);
			info.TryGetValue<string>("HttpMethod", out this.m_HttpMethod);
		}

		// Token: 0x060084DC RID: 34012 RVA: 0x003B47FE File Offset: 0x003B29FE
		internal static SPClientServiceRequestUsageEntry FromDataRecord(IDataRecord dataRecord)
		{
			return new SPClientServiceRequestUsageEntry(SPDiagnosticsEntry.GetKeyValuePairFromDataRecord(dataRecord));
		}

		// Token: 0x060084DD RID: 34013 RVA: 0x003B480C File Offset: 0x003B2A0C
		public SPClientServiceRequestUsageEntry(object[] value)
			: base(value)
		{
			this.m_ClientTag = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_UserAgent = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_RequestId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_AppId = (string)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_IsRestRequest = (bool)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_StartTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_Duration = (long)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_ActionCount = (long)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_ExceptionDetails = (string)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_RequestUrl = (string)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_ErrorCode = (int)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_AppTitle = (string)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_ProductId = (Guid)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_AssetId = (string)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_ContentMarket = (string)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_AppSource = (byte)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_ApplicationName = (string)value[SPUsageEntry.CommonColumnCount + 16];
			this.m_IfMatchHeader = (string)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_ContentTypeHeader = (string)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_AcceptHeader = (string)value[SPUsageEntry.CommonColumnCount + 19];
			this.m_HttpMethod = (string)value[SPUsageEntry.CommonColumnCount + 20];
		}

		// Token: 0x17002784 RID: 10116
		// (get) Token: 0x060084DE RID: 34014 RVA: 0x003B49CE File Offset: 0x003B2BCE
		public override Type ParentType
		{
			get
			{
				return typeof(SPClientServiceRequestUsageDefinition);
			}
		}

		// Token: 0x17002785 RID: 10117
		// (get) Token: 0x060084DF RID: 34015 RVA: 0x003B49DA File Offset: 0x003B2BDA
		// (set) Token: 0x060084E0 RID: 34016 RVA: 0x003B49E2 File Offset: 0x003B2BE2
		public string ClientTag
		{
			get
			{
				return this.m_ClientTag;
			}
			set
			{
				this.m_ClientTag = value;
			}
		}

		// Token: 0x17002786 RID: 10118
		// (get) Token: 0x060084E1 RID: 34017 RVA: 0x003B49EB File Offset: 0x003B2BEB
		// (set) Token: 0x060084E2 RID: 34018 RVA: 0x003B49F3 File Offset: 0x003B2BF3
		public string UserAgent
		{
			get
			{
				return this.m_UserAgent;
			}
			set
			{
				this.m_UserAgent = value;
			}
		}

		// Token: 0x17002787 RID: 10119
		// (get) Token: 0x060084E3 RID: 34019 RVA: 0x003B49FC File Offset: 0x003B2BFC
		// (set) Token: 0x060084E4 RID: 34020 RVA: 0x003B4A04 File Offset: 0x003B2C04
		public Guid RequestId
		{
			get
			{
				return this.m_RequestId;
			}
			set
			{
				this.m_RequestId = value;
			}
		}

		// Token: 0x17002788 RID: 10120
		// (get) Token: 0x060084E5 RID: 34021 RVA: 0x003B4A0D File Offset: 0x003B2C0D
		// (set) Token: 0x060084E6 RID: 34022 RVA: 0x003B4A15 File Offset: 0x003B2C15
		public string AppId
		{
			get
			{
				return this.m_AppId;
			}
			set
			{
				this.m_AppId = value;
			}
		}

		// Token: 0x17002789 RID: 10121
		// (get) Token: 0x060084E7 RID: 34023 RVA: 0x003B4A1E File Offset: 0x003B2C1E
		// (set) Token: 0x060084E8 RID: 34024 RVA: 0x003B4A26 File Offset: 0x003B2C26
		public string AppTitle
		{
			get
			{
				return this.m_AppTitle;
			}
			set
			{
				this.m_AppTitle = value;
			}
		}

		// Token: 0x1700278A RID: 10122
		// (get) Token: 0x060084E9 RID: 34025 RVA: 0x003B4A2F File Offset: 0x003B2C2F
		// (set) Token: 0x060084EA RID: 34026 RVA: 0x003B4A37 File Offset: 0x003B2C37
		public Guid ProductId
		{
			get
			{
				return this.m_ProductId;
			}
			set
			{
				this.m_ProductId = value;
			}
		}

		// Token: 0x1700278B RID: 10123
		// (get) Token: 0x060084EB RID: 34027 RVA: 0x003B4A40 File Offset: 0x003B2C40
		// (set) Token: 0x060084EC RID: 34028 RVA: 0x003B4A48 File Offset: 0x003B2C48
		public string AssetId
		{
			get
			{
				return this.m_AssetId;
			}
			set
			{
				this.m_AssetId = value;
			}
		}

		// Token: 0x1700278C RID: 10124
		// (get) Token: 0x060084ED RID: 34029 RVA: 0x003B4A51 File Offset: 0x003B2C51
		// (set) Token: 0x060084EE RID: 34030 RVA: 0x003B4A59 File Offset: 0x003B2C59
		public string ContentMarket
		{
			get
			{
				return this.m_ContentMarket;
			}
			set
			{
				this.m_ContentMarket = value;
			}
		}

		// Token: 0x1700278D RID: 10125
		// (get) Token: 0x060084EF RID: 34031 RVA: 0x003B4A62 File Offset: 0x003B2C62
		// (set) Token: 0x060084F0 RID: 34032 RVA: 0x003B4A6A File Offset: 0x003B2C6A
		public byte AppSource
		{
			get
			{
				return this.m_AppSource;
			}
			set
			{
				this.m_AppSource = value;
			}
		}

		// Token: 0x1700278E RID: 10126
		// (get) Token: 0x060084F1 RID: 34033 RVA: 0x003B4A73 File Offset: 0x003B2C73
		// (set) Token: 0x060084F2 RID: 34034 RVA: 0x003B4A7B File Offset: 0x003B2C7B
		public string ApplicationName
		{
			get
			{
				return this.m_ApplicationName;
			}
			set
			{
				this.m_ApplicationName = value;
			}
		}

		// Token: 0x1700278F RID: 10127
		// (get) Token: 0x060084F3 RID: 34035 RVA: 0x003B4A84 File Offset: 0x003B2C84
		// (set) Token: 0x060084F4 RID: 34036 RVA: 0x003B4A8C File Offset: 0x003B2C8C
		public bool IsRestRequest
		{
			get
			{
				return this.m_IsRestRequest;
			}
			set
			{
				this.m_IsRestRequest = value;
			}
		}

		// Token: 0x17002790 RID: 10128
		// (get) Token: 0x060084F5 RID: 34037 RVA: 0x003B4A95 File Offset: 0x003B2C95
		// (set) Token: 0x060084F6 RID: 34038 RVA: 0x003B4A9D File Offset: 0x003B2C9D
		public DateTime StartTime
		{
			get
			{
				return this.m_StartTime;
			}
			set
			{
				this.m_StartTime = value.ToUniversalTime();
			}
		}

		// Token: 0x17002791 RID: 10129
		// (get) Token: 0x060084F7 RID: 34039 RVA: 0x003B4AAC File Offset: 0x003B2CAC
		// (set) Token: 0x060084F8 RID: 34040 RVA: 0x003B4AB4 File Offset: 0x003B2CB4
		public long Duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x17002792 RID: 10130
		// (get) Token: 0x060084F9 RID: 34041 RVA: 0x003B4ABD File Offset: 0x003B2CBD
		// (set) Token: 0x060084FA RID: 34042 RVA: 0x003B4AC5 File Offset: 0x003B2CC5
		public long ActionCount
		{
			get
			{
				return this.m_ActionCount;
			}
			set
			{
				this.m_ActionCount = value;
			}
		}

		// Token: 0x17002793 RID: 10131
		// (get) Token: 0x060084FB RID: 34043 RVA: 0x003B4ACE File Offset: 0x003B2CCE
		// (set) Token: 0x060084FC RID: 34044 RVA: 0x003B4AD6 File Offset: 0x003B2CD6
		public string ExceptionDetails
		{
			get
			{
				return this.m_ExceptionDetails;
			}
			set
			{
				this.m_ExceptionDetails = value;
			}
		}

		// Token: 0x17002794 RID: 10132
		// (get) Token: 0x060084FD RID: 34045 RVA: 0x003B4ADF File Offset: 0x003B2CDF
		// (set) Token: 0x060084FE RID: 34046 RVA: 0x003B4AE7 File Offset: 0x003B2CE7
		public string RequestUrl
		{
			get
			{
				return this.m_RequestUrl;
			}
			set
			{
				this.m_RequestUrl = value;
			}
		}

		// Token: 0x17002795 RID: 10133
		// (get) Token: 0x060084FF RID: 34047 RVA: 0x003B4AF0 File Offset: 0x003B2CF0
		// (set) Token: 0x06008500 RID: 34048 RVA: 0x003B4AF8 File Offset: 0x003B2CF8
		public int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x17002796 RID: 10134
		// (get) Token: 0x06008501 RID: 34049 RVA: 0x003B4B01 File Offset: 0x003B2D01
		// (set) Token: 0x06008502 RID: 34050 RVA: 0x003B4B09 File Offset: 0x003B2D09
		public string IfMatchHeader
		{
			get
			{
				return this.m_IfMatchHeader;
			}
			set
			{
				this.m_IfMatchHeader = value;
			}
		}

		// Token: 0x17002797 RID: 10135
		// (get) Token: 0x06008503 RID: 34051 RVA: 0x003B4B12 File Offset: 0x003B2D12
		// (set) Token: 0x06008504 RID: 34052 RVA: 0x003B4B1A File Offset: 0x003B2D1A
		public string ContentTypeHeader
		{
			get
			{
				return this.m_ContentTypeHeader;
			}
			set
			{
				this.m_ContentTypeHeader = value;
			}
		}

		// Token: 0x17002798 RID: 10136
		// (get) Token: 0x06008505 RID: 34053 RVA: 0x003B4B23 File Offset: 0x003B2D23
		// (set) Token: 0x06008506 RID: 34054 RVA: 0x003B4B2B File Offset: 0x003B2D2B
		public string AcceptHeader
		{
			get
			{
				return this.m_AcceptHeader;
			}
			set
			{
				this.m_AcceptHeader = value;
			}
		}

		// Token: 0x17002799 RID: 10137
		// (get) Token: 0x06008507 RID: 34055 RVA: 0x003B4B34 File Offset: 0x003B2D34
		// (set) Token: 0x06008508 RID: 34056 RVA: 0x003B4B3C File Offset: 0x003B2D3C
		public string HttpMethod
		{
			get
			{
				return this.m_HttpMethod;
			}
			set
			{
				this.m_HttpMethod = value;
			}
		}

		// Token: 0x06008509 RID: 34057 RVA: 0x003B4B48 File Offset: 0x003B2D48
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("ClientTag", this.m_ClientTag);
			info.AddValue("UserAgent", this.m_UserAgent);
			info.AddValue("RequestId", this.m_RequestId);
			info.AddValue("AppId", this.m_AppId);
			info.AddValue("IsRestRequest", this.m_IsRestRequest);
			info.AddValue("StartTime", this.m_StartTime);
			info.AddValue("Duration", this.m_Duration);
			info.AddValue("ActionCount", this.m_ActionCount);
			info.AddValue("ExceptionDetails", this.m_ExceptionDetails);
			info.AddValue("RequestUrl", this.m_RequestUrl);
			info.AddValue("ErrorCode", this.m_ErrorCode);
			info.AddValue("AppTitle", this.m_AppTitle);
			info.AddValue("ProductId", this.m_ProductId);
			info.AddValue("AssetId", this.m_AssetId);
			info.AddValue("ContentMarket", this.m_ContentMarket);
			info.AddValue("AppSource", this.m_AppSource);
			info.AddValue("ApplicationName", this.m_ApplicationName);
			info.AddValue("IfMatchHeader", this.m_IfMatchHeader);
			info.AddValue("ContentTypeHeader", this.m_ContentTypeHeader);
			info.AddValue("AcceptHeader", this.m_AcceptHeader);
			info.AddValue("HttpMethod", this.m_HttpMethod);
		}

		// Token: 0x04004A94 RID: 19092
		private string m_ClientTag;

		// Token: 0x04004A95 RID: 19093
		private string m_UserAgent;

		// Token: 0x04004A96 RID: 19094
		private Guid m_RequestId;

		// Token: 0x04004A97 RID: 19095
		private string m_AppId;

		// Token: 0x04004A98 RID: 19096
		private bool m_IsRestRequest;

		// Token: 0x04004A99 RID: 19097
		private DateTime m_StartTime;

		// Token: 0x04004A9A RID: 19098
		private long m_Duration;

		// Token: 0x04004A9B RID: 19099
		private long m_ActionCount;

		// Token: 0x04004A9C RID: 19100
		private string m_ExceptionDetails;

		// Token: 0x04004A9D RID: 19101
		private string m_RequestUrl;

		// Token: 0x04004A9E RID: 19102
		private int m_ErrorCode;

		// Token: 0x04004A9F RID: 19103
		private string m_AppTitle;

		// Token: 0x04004AA0 RID: 19104
		private Guid m_ProductId;

		// Token: 0x04004AA1 RID: 19105
		private string m_AssetId;

		// Token: 0x04004AA2 RID: 19106
		private string m_ContentMarket;

		// Token: 0x04004AA3 RID: 19107
		private byte m_AppSource;

		// Token: 0x04004AA4 RID: 19108
		private string m_ApplicationName;

		// Token: 0x04004AA5 RID: 19109
		private string m_IfMatchHeader;

		// Token: 0x04004AA6 RID: 19110
		private string m_ContentTypeHeader;

		// Token: 0x04004AA7 RID: 19111
		private string m_AcceptHeader;

		// Token: 0x04004AA8 RID: 19112
		private string m_HttpMethod;
	}
}

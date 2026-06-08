using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000693 RID: 1683
	internal class SPAppStatisticsEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x0600426C RID: 17004 RVA: 0x0020F292 File Offset: 0x0020D492
		public SPAppStatisticsEntry()
		{
		}

		// Token: 0x0600426D RID: 17005 RVA: 0x0020F29A File Offset: 0x0020D49A
		public SPAppStatisticsEntry(List<object> values)
		{
			this.Initialize(values);
		}

		// Token: 0x0600426E RID: 17006 RVA: 0x0020F2A9 File Offset: 0x0020D4A9
		public SPAppStatisticsEntry(object[] values)
			: base(values)
		{
			this.Initialize(values, SPUsageEntry.CommonColumnCount);
		}

		// Token: 0x0600426F RID: 17007 RVA: 0x0020F2BE File Offset: 0x0020D4BE
		private void Initialize(IList<object> values)
		{
			this.Initialize(values, 0);
		}

		// Token: 0x06004270 RID: 17008 RVA: 0x0020F2C8 File Offset: 0x0020D4C8
		private void Initialize(IList<object> values, int index)
		{
			this.SubscriptionId = SPAppStatisticsEntry.Cast<byte[]>(values, index);
			this.DatabaseId = SPAppStatisticsEntry.Cast<string>(values, index + 1);
			this.InstanceId = SPAppStatisticsEntry.Cast<Guid>(values, index + 2);
			this.ServerId = SPAppStatisticsEntry.Cast<string>(values, index + 3);
			this.PackageSource = SPAppStatisticsEntry.Cast<byte>(values, index + 4);
			this.TemplateId = SPAppStatisticsEntry.Cast<int>(values, index + 5);
			this.Url = SPAppStatisticsEntry.Cast<string>(values, index + 6);
			this.ServerName = SPAppStatisticsEntry.Cast<string>(values, index + 7);
			this.WebId = SPAppStatisticsEntry.Cast<Guid>(values, index + 8);
			this.LastAccessedDate = SPAppStatisticsEntry.Cast<DateTime>(values, index + 9, SqlDateTime.MinValue.Value);
			this.StorageState = SPAppStatisticsEntry.Cast<string>(values, index + 10);
			this.Status = SPAppStatisticsEntry.Cast<string>(values, index + 11);
			this.CreationTime = SPAppStatisticsEntry.Cast<DateTime>(values, index + 12, SqlDateTime.MinValue.Value);
			this.InError = SPAppStatisticsEntry.Cast<bool>(values, index + 13);
			this.SiteId = SPAppStatisticsEntry.Cast<Guid>(values, index + 14);
			this.HostHeader = SPAppStatisticsEntry.Cast<string>(values, index + 15);
			this.AppTitle = SPAppStatisticsEntry.Cast<string>(values, index + 16);
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06004271 RID: 17009 RVA: 0x0020F3F4 File Offset: 0x0020D5F4
		public override Type ParentType
		{
			get
			{
				return typeof(SPAppStatisticsProvider);
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x06004272 RID: 17010 RVA: 0x0020F400 File Offset: 0x0020D600
		// (set) Token: 0x06004273 RID: 17011 RVA: 0x0020F408 File Offset: 0x0020D608
		public byte[] SubscriptionId { get; set; }

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x06004274 RID: 17012 RVA: 0x0020F411 File Offset: 0x0020D611
		// (set) Token: 0x06004275 RID: 17013 RVA: 0x0020F419 File Offset: 0x0020D619
		public int TemplateId { get; set; }

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06004276 RID: 17014 RVA: 0x0020F422 File Offset: 0x0020D622
		// (set) Token: 0x06004277 RID: 17015 RVA: 0x0020F42A File Offset: 0x0020D62A
		public string DatabaseId { get; set; }

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06004278 RID: 17016 RVA: 0x0020F433 File Offset: 0x0020D633
		// (set) Token: 0x06004279 RID: 17017 RVA: 0x0020F43B File Offset: 0x0020D63B
		public byte PackageSource { get; set; }

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x0600427A RID: 17018 RVA: 0x0020F444 File Offset: 0x0020D644
		// (set) Token: 0x0600427B RID: 17019 RVA: 0x0020F44C File Offset: 0x0020D64C
		public string ServerId { get; set; }

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x0600427C RID: 17020 RVA: 0x0020F455 File Offset: 0x0020D655
		// (set) Token: 0x0600427D RID: 17021 RVA: 0x0020F45D File Offset: 0x0020D65D
		public Guid InstanceId { get; set; }

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x0020F466 File Offset: 0x0020D666
		// (set) Token: 0x0600427F RID: 17023 RVA: 0x0020F46E File Offset: 0x0020D66E
		public string Url { get; set; }

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x0020F477 File Offset: 0x0020D677
		// (set) Token: 0x06004281 RID: 17025 RVA: 0x0020F47F File Offset: 0x0020D67F
		public string ServerName { get; set; }

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x0020F488 File Offset: 0x0020D688
		// (set) Token: 0x06004283 RID: 17027 RVA: 0x0020F490 File Offset: 0x0020D690
		public Guid WebId { get; set; }

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x0020F499 File Offset: 0x0020D699
		// (set) Token: 0x06004285 RID: 17029 RVA: 0x0020F4A1 File Offset: 0x0020D6A1
		public DateTime LastAccessedDate { get; set; }

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06004286 RID: 17030 RVA: 0x0020F4AA File Offset: 0x0020D6AA
		// (set) Token: 0x06004287 RID: 17031 RVA: 0x0020F4B2 File Offset: 0x0020D6B2
		public string StorageState { get; set; }

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x0020F4BB File Offset: 0x0020D6BB
		// (set) Token: 0x06004289 RID: 17033 RVA: 0x0020F4C3 File Offset: 0x0020D6C3
		public string Status { get; set; }

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x0020F4CC File Offset: 0x0020D6CC
		// (set) Token: 0x0600428B RID: 17035 RVA: 0x0020F4D4 File Offset: 0x0020D6D4
		public DateTime CreationTime { get; set; }

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x0020F4DD File Offset: 0x0020D6DD
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x0020F4E5 File Offset: 0x0020D6E5
		public bool InError { get; set; }

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x0600428E RID: 17038 RVA: 0x0020F4EE File Offset: 0x0020D6EE
		// (set) Token: 0x0600428F RID: 17039 RVA: 0x0020F4F6 File Offset: 0x0020D6F6
		public Guid SiteId { get; set; }

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06004290 RID: 17040 RVA: 0x0020F4FF File Offset: 0x0020D6FF
		// (set) Token: 0x06004291 RID: 17041 RVA: 0x0020F507 File Offset: 0x0020D707
		public string HostHeader { get; set; }

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06004292 RID: 17042 RVA: 0x0020F510 File Offset: 0x0020D710
		// (set) Token: 0x06004293 RID: 17043 RVA: 0x0020F518 File Offset: 0x0020D718
		public string AppTitle { get; set; }

		// Token: 0x06004294 RID: 17044 RVA: 0x0020F524 File Offset: 0x0020D724
		public void GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SubscriptionId", this.SubscriptionId);
			info.AddValue("DatabaseId", this.DatabaseId);
			info.AddValue("InstanceId", this.InstanceId);
			info.AddValue("ServerId", this.ServerId);
			info.AddValue("PackageSource", this.PackageSource);
			info.AddValue("AppTemplateId", this.TemplateId);
			info.AddValue("Url", this.Url);
			info.AddValue("ServerName", this.ServerName);
			info.AddValue("WebId", this.WebId);
			info.AddValue("LastAccessedDate", this.LastAccessedDate);
			info.AddValue("StorageState", this.StorageState);
			info.AddValue("Status", this.Status);
			info.AddValue("CreationTime", this.CreationTime);
			info.AddValue("InError", this.InError);
			info.AddValue("SiteId", this.SiteId);
			info.AddValue("HostHeader", this.HostHeader);
			info.AddValue("AppTitle", this.AppTitle);
		}

		// Token: 0x06004295 RID: 17045 RVA: 0x0020F67C File Offset: 0x0020D87C
		private static T Cast<T>(IList<object> list, int index)
		{
			return SPAppStatisticsEntry.Cast<T>(list, index, default(T));
		}

		// Token: 0x06004296 RID: 17046 RVA: 0x0020F69C File Offset: 0x0020D89C
		private static T Cast<T>(IList<object> list, int index, T defaultValue)
		{
			object obj = list[index];
			if (obj == null || Convert.IsDBNull(obj))
			{
				return defaultValue;
			}
			return (T)((object)obj);
		}
	}
}

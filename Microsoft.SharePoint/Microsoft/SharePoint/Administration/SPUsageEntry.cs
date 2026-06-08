using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000691 RID: 1681
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SPUsageEntry
	{
		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x0600424E RID: 16974 RVA: 0x0020EFCD File Offset: 0x0020D1CD
		public static int CommonColumnCount
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x0600424F RID: 16975 RVA: 0x0020EFD0 File Offset: 0x0020D1D0
		// (set) Token: 0x06004250 RID: 16976 RVA: 0x0020EFD7 File Offset: 0x0020D1D7
		public static string ComputerName { get; set; }

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06004251 RID: 16977 RVA: 0x0020EFDF File Offset: 0x0020D1DF
		// (set) Token: 0x06004252 RID: 16978 RVA: 0x0020EFE7 File Offset: 0x0020D1E7
		public virtual Guid FarmId
		{
			get
			{
				return this._FarmId;
			}
			set
			{
				this._FarmId = value;
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06004253 RID: 16979 RVA: 0x0020EFF0 File Offset: 0x0020D1F0
		// (set) Token: 0x06004254 RID: 16980 RVA: 0x0020EFF8 File Offset: 0x0020D1F8
		public virtual string User
		{
			get
			{
				return this._User;
			}
			set
			{
				this._User = value;
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06004255 RID: 16981 RVA: 0x0020F001 File Offset: 0x0020D201
		// (set) Token: 0x06004256 RID: 16982 RVA: 0x0020F009 File Offset: 0x0020D209
		public virtual Guid SiteSubscriptionId
		{
			get
			{
				return this._SiteSubscriptionId;
			}
			set
			{
				this._SiteSubscriptionId = value;
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x06004257 RID: 16983 RVA: 0x0020F014 File Offset: 0x0020D214
		// (set) Token: 0x06004258 RID: 16984 RVA: 0x0020F02F File Offset: 0x0020D22F
		public virtual DateTime Timestamp
		{
			get
			{
				return this.TimestampUtc.ToLocalTime();
			}
			set
			{
				this.TimestampUtc = value.ToUniversalTime();
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x06004259 RID: 16985 RVA: 0x0020F03E File Offset: 0x0020D23E
		// (set) Token: 0x0600425A RID: 16986 RVA: 0x0020F046 File Offset: 0x0020D246
		public virtual DateTime TimestampUtc
		{
			get
			{
				return this._TimestampUtc;
			}
			set
			{
				this._TimestampUtc = value;
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x0600425B RID: 16987
		public abstract Type ParentType { get; }

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x0020F04F File Offset: 0x0020D24F
		public virtual Guid ParentTypeGuid
		{
			get
			{
				if (!(this.ParentType == null))
				{
					return this.ParentType.GUID;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x0600425D RID: 16989 RVA: 0x0020F070 File Offset: 0x0020D270
		// (set) Token: 0x0600425E RID: 16990 RVA: 0x0020F078 File Offset: 0x0020D278
		public virtual Guid CorrelationId
		{
			get
			{
				return this._CorrelationId;
			}
			set
			{
				this._CorrelationId = value;
			}
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x0600425F RID: 16991 RVA: 0x0020F081 File Offset: 0x0020D281
		// (set) Token: 0x06004260 RID: 16992 RVA: 0x0020F089 File Offset: 0x0020D289
		public virtual string MachineName
		{
			get
			{
				return this._MachineName;
			}
			set
			{
				this._MachineName = value;
			}
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06004261 RID: 16993 RVA: 0x0020F092 File Offset: 0x0020D292
		// (set) Token: 0x06004262 RID: 16994 RVA: 0x0020F09A File Offset: 0x0020D29A
		internal bool PersistEmptyCorrelationId { get; set; }

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x06004263 RID: 16995 RVA: 0x0020F0A3 File Offset: 0x0020D2A3
		// (set) Token: 0x06004264 RID: 16996 RVA: 0x0020F0AB File Offset: 0x0020D2AB
		internal bool PersistEmptySiteSubscriptionId { get; set; }

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06004265 RID: 16997 RVA: 0x0020F0B4 File Offset: 0x0020D2B4
		// (set) Token: 0x06004266 RID: 16998 RVA: 0x0020F0BC File Offset: 0x0020D2BC
		public virtual string ParentInstanceName
		{
			get
			{
				return this.parentInstanceName;
			}
			set
			{
				this.parentInstanceName = value;
			}
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x0020F0C5 File Offset: 0x0020D2C5
		public SPUsageEntry()
		{
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x0020F0D8 File Offset: 0x0020D2D8
		protected internal SPUsageEntry(SPKeyValuePairSerializationInfo info)
		{
			if (info != null)
			{
				info.TryGetValue<Guid>("FarmId", out this._FarmId);
				info.TryGetValue<string>("UserLogin", out this._User);
				info.TryGetValue<Guid>("SiteSubscriptionId", out this._SiteSubscriptionId);
				info.TryGetValue<DateTime>("LogTime", out this._TimestampUtc);
				info.TryGetValue<Guid>("CorrelationId", out this._CorrelationId);
				info.TryGetValue<string>("MachineName", out this._MachineName);
			}
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x0020F168 File Offset: 0x0020D368
		public SPUsageEntry(object[] data)
		{
			if (data == null)
			{
				ULS.SendTraceTag(2229218U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "SPUsageEntry: input argument object[] data == NULL");
				return;
			}
			this._FarmId = (Guid)data[0];
			this._User = (string)data[1];
			this._SiteSubscriptionId = (Guid)data[2];
			this._TimestampUtc = (DateTime)data[3];
			this._CorrelationId = (Guid)data[4];
			if (string.IsNullOrEmpty(SPUsageEntry.ComputerName))
			{
				SPUsageEntry.ComputerName = Environment.MachineName;
			}
			this._MachineName = SPUsageEntry.ComputerName;
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x0020F208 File Offset: 0x0020D408
		protected void GetBaseObjectData(SPKeyValuePairSerializationInfo info)
		{
			if (info != null)
			{
				info.AddValue("FarmId", this._FarmId);
				info.AddValue("UserLogin", this._User);
				info.AddValue("SiteSubscriptionId", this._SiteSubscriptionId);
				info.AddValue("LogTime", this._TimestampUtc);
				info.AddValue("CorrelationId", this._CorrelationId);
				info.AddValue("MachineName", this._MachineName);
			}
		}

		// Token: 0x04002A7B RID: 10875
		private Guid _FarmId;

		// Token: 0x04002A7C RID: 10876
		private string _User;

		// Token: 0x04002A7D RID: 10877
		private Guid _SiteSubscriptionId;

		// Token: 0x04002A7E RID: 10878
		private DateTime _TimestampUtc;

		// Token: 0x04002A7F RID: 10879
		private Guid _CorrelationId;

		// Token: 0x04002A80 RID: 10880
		private string _MachineName;

		// Token: 0x04002A81 RID: 10881
		private string parentInstanceName = string.Empty;
	}
}

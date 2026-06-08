using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200068C RID: 1676
	[Guid("D4747E3A-0347-412f-B6D3-28066AF203A9")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPUsageDefinition : SPPersistedObject
	{
		// Token: 0x060041F7 RID: 16887 RVA: 0x0020E0E0 File Offset: 0x0020C2E0
		public SPUsageDefinition()
		{
		}

		// Token: 0x060041F8 RID: 16888 RVA: 0x0020E111 File Offset: 0x0020C311
		protected SPUsageDefinition(SPFarm farm)
			: base("", farm)
		{
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x0020E148 File Offset: 0x0020C348
		protected SPUsageDefinition(SPFarm farm, string instance)
			: base(instance, farm)
		{
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x060041FA RID: 16890 RVA: 0x0020E17B File Offset: 0x0020C37B
		// (set) Token: 0x060041FB RID: 16891 RVA: 0x0020E19C File Offset: 0x0020C39C
		internal SPUsageApplication UsageApplication
		{
			get
			{
				if (this.m_UsageApplication == null)
				{
					this.m_UsageApplication = SPUsageApplication.DefaultApplication;
				}
				return this.m_UsageApplication;
			}
			set
			{
				this.m_UsageApplication = value;
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x060041FC RID: 16892 RVA: 0x0020E1A5 File Offset: 0x0020C3A5
		// (set) Token: 0x060041FD RID: 16893 RVA: 0x0020E1AD File Offset: 0x0020C3AD
		public bool CILLoggingEnabled
		{
			get
			{
				return this._CILLoggingEnabled;
			}
			set
			{
				this._CILLoggingEnabled = value;
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x060041FE RID: 16894 RVA: 0x0020E1B6 File Offset: 0x0020C3B6
		// (set) Token: 0x060041FF RID: 16895 RVA: 0x0020E1B9 File Offset: 0x0020C3B9
		internal bool SqlAzureTableAllowed
		{
			get
			{
				return true;
			}
			set
			{
				this._SqlAzureTableAllowed = value;
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x06004200 RID: 16896 RVA: 0x0020E1C2 File Offset: 0x0020C3C2
		public virtual Type UsageEntryType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x06004201 RID: 16897 RVA: 0x0020E1C5 File Offset: 0x0020C3C5
		public virtual string Description
		{
			get
			{
				return this.TypeName;
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x06004202 RID: 16898 RVA: 0x0020E1CD File Offset: 0x0020C3CD
		// (set) Token: 0x06004203 RID: 16899 RVA: 0x0020E1D5 File Offset: 0x0020C3D5
		public virtual bool Enabled
		{
			get
			{
				return this._Enabled;
			}
			set
			{
				this._Enabled = value;
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06004204 RID: 16900 RVA: 0x0020E1DE File Offset: 0x0020C3DE
		// (set) Token: 0x06004205 RID: 16901 RVA: 0x0020E1E6 File Offset: 0x0020C3E6
		public virtual uint DaysToKeepDetailedData
		{
			get
			{
				return this._DaysToKeepDetailedData;
			}
			set
			{
				this._DaysToKeepDetailedData = value;
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x0020E1EF File Offset: 0x0020C3EF
		// (set) Token: 0x06004207 RID: 16903 RVA: 0x0020E1F7 File Offset: 0x0020C3F7
		public virtual uint DaysToKeepData
		{
			get
			{
				return this._DaysToKeepData;
			}
			set
			{
				this._DaysToKeepData = value;
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06004208 RID: 16904 RVA: 0x0020E200 File Offset: 0x0020C400
		// (set) Token: 0x06004209 RID: 16905 RVA: 0x0020E208 File Offset: 0x0020C408
		public virtual uint DaysToKeepUsageFiles
		{
			get
			{
				return this._DaysToKeepUsageFiles;
			}
			set
			{
				this._DaysToKeepUsageFiles = value;
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x0020E211 File Offset: 0x0020C411
		// (set) Token: 0x0600420B RID: 16907 RVA: 0x0020E219 File Offset: 0x0020C419
		public virtual long MaxTotalSizeInBytes
		{
			get
			{
				return this._MaxTotalSize;
			}
			set
			{
				this._MaxTotalSize = value;
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x0020E222 File Offset: 0x0020C422
		// (set) Token: 0x0600420D RID: 16909 RVA: 0x0020E22A File Offset: 0x0020C42A
		public virtual bool EnableReceivers
		{
			get
			{
				return this._ReceiversEnabled;
			}
			set
			{
				this._ReceiversEnabled = value;
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x0600420E RID: 16910 RVA: 0x0020E233 File Offset: 0x0020C433
		public SPUsageReceiverDefinitionCollection Receivers
		{
			get
			{
				if (this.m_UsageReceiverCollection == null)
				{
					this.m_UsageReceiverCollection = new SPUsageReceiverDefinitionCollection(this);
				}
				return this.m_UsageReceiverCollection;
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x0020E24F File Offset: 0x0020C44F
		public virtual bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06004210 RID: 16912 RVA: 0x0020E252 File Offset: 0x0020C452
		public static int TableColumnsMaxSize
		{
			get
			{
				return 3800;
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06004211 RID: 16913 RVA: 0x0020E259 File Offset: 0x0020C459
		// (set) Token: 0x06004212 RID: 16914 RVA: 0x0020E261 File Offset: 0x0020C461
		public virtual bool UsageDatabaseEnabled
		{
			get
			{
				return this._UsageDatabaseEnabled;
			}
			set
			{
				this._UsageDatabaseEnabled = value;
			}
		}

		// Token: 0x06004213 RID: 16915 RVA: 0x0020E26C File Offset: 0x0020C46C
		protected override void Validate()
		{
			if (this._DaysToKeepData < this._DaysToKeepDetailedData)
			{
				ULS.SendTraceTag(943010159U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to update usage definition '{0}' because DaysToKeepData should be greater than DaysToKeepDetailedData.", new object[] { base.GetType().Name });
				throw new InvalidOperationException(SPResource.GetString("InvalidUsageDataRetentionPolicyExceptionMessage", new object[0]));
			}
			if (this._DaysToKeepDetailedData < this._DaysToKeepUsageFiles)
			{
				ULS.SendTraceTag(1922702U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to update usage definition '{0}' because DaysToKeepDetailedData should be greater than DaysToKeepUsageFiles.", new object[] { base.GetType().Name });
				throw new InvalidOperationException(SPResource.GetString("InvalidUsageDataRetentionPolicyExceptionMessage", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x0020E31F File Offset: 0x0020C51F
		public virtual void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
		{
		}

		// Token: 0x06004215 RID: 16917 RVA: 0x0020E321 File Offset: 0x0020C521
		public virtual void ProcessData()
		{
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x0020E323 File Offset: 0x0020C523
		public virtual void TruncateData()
		{
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x0020E328 File Offset: 0x0020C528
		public static T GetLocal<T>() where T : SPUsageDefinition, new()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				return default(T);
			}
			T t = local.GetChild<T>();
			if (t == null)
			{
				t = (T)((object)Activator.CreateInstance(typeof(T), new object[] { local }));
				t.Update(true);
			}
			return t;
		}

		// Token: 0x04002A6C RID: 10860
		[Persisted]
		private bool _Enabled;

		// Token: 0x04002A6D RID: 10861
		[Persisted]
		private uint _DaysToKeepDetailedData = 30U;

		// Token: 0x04002A6E RID: 10862
		[Persisted]
		private uint _DaysToKeepData = 365U;

		// Token: 0x04002A6F RID: 10863
		[Persisted]
		private uint _DaysToKeepUsageFiles;

		// Token: 0x04002A70 RID: 10864
		[Persisted]
		private bool _ReceiversEnabled;

		// Token: 0x04002A71 RID: 10865
		[Persisted]
		private long _MaxTotalSize = 10000000000000L;

		// Token: 0x04002A72 RID: 10866
		[Persisted]
		private bool _UsageDatabaseEnabled = true;

		// Token: 0x04002A73 RID: 10867
		[Persisted]
		private bool _CILLoggingEnabled;

		// Token: 0x04002A74 RID: 10868
		[Persisted]
		private bool _SqlAzureTableAllowed;

		// Token: 0x04002A75 RID: 10869
		private SPUsageReceiverDefinitionCollection m_UsageReceiverCollection;

		// Token: 0x04002A76 RID: 10870
		private SPUsageApplication m_UsageApplication;
	}
}

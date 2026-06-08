using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A4D RID: 6733
	[Guid("5508DA2A-3B8A-4D00-B824-35A83769E614")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheHostInfo : SPPersistedObject
	{
		// Token: 0x06010DD9 RID: 69081 RVA: 0x00684F09 File Offset: 0x00683109
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPDistributedCacheHostInfo()
		{
		}

		// Token: 0x06010DDA RID: 69082 RVA: 0x00684F20 File Offset: 0x00683120
		public SPDistributedCacheHostInfo(string hostName, int cachePort, int clusterPort, int arbitrationPort, int replicationPort, string serviceAccount, SPDistributedCacheHostStatus status, SPDistributedCacheClusterInfo parent)
			: base(hostName.ToUpperInvariant(), parent)
		{
			this._hostName = hostName.ToUpperInvariant();
			this._cachePort = cachePort;
			this._clusterPort = clusterPort;
			this._arbitrationPort = arbitrationPort;
			this._replicationPort = replicationPort;
			this._serviceAccount = serviceAccount;
			this._status = status;
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPFarmInitializationSettings initializationSettings = local.InitializationSettings;
				if (initializationSettings != null)
				{
					string valueOrDefault = initializationSettings.GetValueOrDefault<string>("Deployment_TargetEnvironment", null);
					if (valueOrDefault != null && string.Equals(valueOrDefault, "DataCenter", StringComparison.OrdinalIgnoreCase))
					{
						this._cacheSizeInPercentageMultiplier = 40.0;
					}
				}
				if (SPServerRoleManager.IsMinRoleFeatureEnabled() && SPServer.Local.Role == SPServerRole.DistributedCache)
				{
					this._cacheSizeInPercentageMultiplier = 40.0;
				}
			}
			if (!SPKernel32.TotalPhysicalMemory(out this._totalPhysicalMemoryInBytes))
			{
				ULS.SendTraceTag(19804554U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Cannot get physical memory size. Setting TotalPhysicalMemory to default 16 GB");
				this._totalPhysicalMemoryInBytes = 17179869184UL;
			}
		}

		// Token: 0x06010DDB RID: 69083 RVA: 0x00685024 File Offset: 0x00683224
		public SPDistributedCacheHostInfo(string hostName, int cachePort, int clusterPort, int arbitrationPort, int replicationPort, string serviceAccount, SPDistributedCacheHostStatus status, SPDistributedCacheClusterInfo parent, int cacheHostSizeInMB)
			: this(hostName, cachePort, clusterPort, arbitrationPort, replicationPort, serviceAccount, status, parent)
		{
			if (cacheHostSizeInMB < 0)
			{
				throw new ArgumentException(SPResource.GetString("SPDistributedCacheHostInfoInvalidCacheSizeExceptionMessage", new object[0]), "cacheHostSiteInMB");
			}
			this._cacheSizeInMB = Convert.ToUInt32(cacheHostSizeInMB);
		}

		// Token: 0x1700535A RID: 21338
		// (get) Token: 0x06010DDC RID: 69084 RVA: 0x00685071 File Offset: 0x00683271
		// (set) Token: 0x06010DDD RID: 69085 RVA: 0x00685079 File Offset: 0x00683279
		public string HostName
		{
			get
			{
				return this._hostName;
			}
			internal set
			{
				this._hostName = value;
			}
		}

		// Token: 0x1700535B RID: 21339
		// (get) Token: 0x06010DDE RID: 69086 RVA: 0x00685082 File Offset: 0x00683282
		// (set) Token: 0x06010DDF RID: 69087 RVA: 0x0068508A File Offset: 0x0068328A
		public int CachePort
		{
			get
			{
				return this._cachePort;
			}
			internal set
			{
				this._cachePort = value;
			}
		}

		// Token: 0x1700535C RID: 21340
		// (get) Token: 0x06010DE0 RID: 69088 RVA: 0x00685093 File Offset: 0x00683293
		// (set) Token: 0x06010DE1 RID: 69089 RVA: 0x0068509B File Offset: 0x0068329B
		internal int ClusterPort
		{
			get
			{
				return this._clusterPort;
			}
			set
			{
				this._clusterPort = value;
			}
		}

		// Token: 0x1700535D RID: 21341
		// (get) Token: 0x06010DE2 RID: 69090 RVA: 0x006850A4 File Offset: 0x006832A4
		// (set) Token: 0x06010DE3 RID: 69091 RVA: 0x006850AC File Offset: 0x006832AC
		internal int ArbitrationPort
		{
			get
			{
				return this._arbitrationPort;
			}
			set
			{
				this._arbitrationPort = value;
			}
		}

		// Token: 0x1700535E RID: 21342
		// (get) Token: 0x06010DE4 RID: 69092 RVA: 0x006850B5 File Offset: 0x006832B5
		// (set) Token: 0x06010DE5 RID: 69093 RVA: 0x006850BD File Offset: 0x006832BD
		internal int ReplicationPort
		{
			get
			{
				return this._replicationPort;
			}
			set
			{
				this._replicationPort = value;
			}
		}

		// Token: 0x1700535F RID: 21343
		// (get) Token: 0x06010DE6 RID: 69094 RVA: 0x006850C6 File Offset: 0x006832C6
		// (set) Token: 0x06010DE7 RID: 69095 RVA: 0x006850CE File Offset: 0x006832CE
		internal string ServiceAccount
		{
			get
			{
				return this._serviceAccount;
			}
			set
			{
				this._serviceAccount = value;
			}
		}

		// Token: 0x17005360 RID: 21344
		// (get) Token: 0x06010DE8 RID: 69096 RVA: 0x006850D7 File Offset: 0x006832D7
		// (set) Token: 0x06010DE9 RID: 69097 RVA: 0x006850DF File Offset: 0x006832DF
		public SPDistributedCacheHostStatus CacheHostStatus
		{
			get
			{
				return this._status;
			}
			internal set
			{
				this._status = value;
			}
		}

		// Token: 0x17005361 RID: 21345
		// (get) Token: 0x06010DEA RID: 69098 RVA: 0x006850E8 File Offset: 0x006832E8
		// (set) Token: 0x06010DEB RID: 69099 RVA: 0x00685147 File Offset: 0x00683347
		internal uint CacheSizeInMB
		{
			get
			{
				if (this._cacheSizeInMB == 0U)
				{
					if (this.TotalPhysicalMemoryInBytes != 0UL)
					{
						ulong totalPhysicalMemoryInBytes = this.TotalPhysicalMemoryInBytes;
						this._cacheSizeInMB = Convert.ToUInt32(totalPhysicalMemoryInBytes / 1048576UL * (this.CacheSizeInPercentageMultiplier / 100.0));
					}
					else
					{
						this._cacheSizeInMB = 256U;
					}
				}
				return this._cacheSizeInMB;
			}
			set
			{
				this._cacheSizeInMB = value;
			}
		}

		// Token: 0x17005362 RID: 21346
		// (get) Token: 0x06010DEC RID: 69100 RVA: 0x00685150 File Offset: 0x00683350
		// (set) Token: 0x06010DED RID: 69101 RVA: 0x00685158 File Offset: 0x00683358
		internal double CacheSizeInPercentageMultiplier
		{
			get
			{
				return this._cacheSizeInPercentageMultiplier;
			}
			set
			{
				if (value < 1.0 || value > 50.0)
				{
					throw new ArgumentException("value should be between 1 and 50");
				}
				this._cacheSizeInPercentageMultiplier = value;
			}
		}

		// Token: 0x17005363 RID: 21347
		// (get) Token: 0x06010DEE RID: 69102 RVA: 0x00685184 File Offset: 0x00683384
		// (set) Token: 0x06010DEF RID: 69103 RVA: 0x0068518C File Offset: 0x0068338C
		internal ulong TotalPhysicalMemoryInBytes
		{
			get
			{
				return this._totalPhysicalMemoryInBytes;
			}
			set
			{
				this._totalPhysicalMemoryInBytes = value;
			}
		}

		// Token: 0x0400AD59 RID: 44377
		[Persisted]
		private string _hostName;

		// Token: 0x0400AD5A RID: 44378
		[Persisted]
		private int _cachePort;

		// Token: 0x0400AD5B RID: 44379
		[Persisted]
		private int _clusterPort;

		// Token: 0x0400AD5C RID: 44380
		[Persisted]
		private int _arbitrationPort;

		// Token: 0x0400AD5D RID: 44381
		[Persisted]
		private int _replicationPort;

		// Token: 0x0400AD5E RID: 44382
		[Persisted]
		private string _serviceAccount;

		// Token: 0x0400AD5F RID: 44383
		[Persisted]
		private SPDistributedCacheHostStatus _status;

		// Token: 0x0400AD60 RID: 44384
		[Persisted]
		private uint _cacheSizeInMB;

		// Token: 0x0400AD61 RID: 44385
		[Persisted]
		private double _cacheSizeInPercentageMultiplier = 5.0;

		// Token: 0x0400AD62 RID: 44386
		[Persisted]
		private ulong _totalPhysicalMemoryInBytes;
	}
}

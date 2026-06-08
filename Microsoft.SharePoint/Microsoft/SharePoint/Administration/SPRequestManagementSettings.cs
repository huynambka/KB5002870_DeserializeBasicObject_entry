using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AFF RID: 2815
	[Guid("9DDEE949-7F86-487F-8AD6-541ED96F4EEF")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRequestManagementSettings : SPPersistedObject
	{
		// Token: 0x17002345 RID: 9029
		// (get) Token: 0x06007910 RID: 30992 RVA: 0x0037FC26 File Offset: 0x0037DE26
		// (set) Token: 0x06007911 RID: 30993 RVA: 0x0037FC2D File Offset: 0x0037DE2D
		public new string Name
		{
			get
			{
				return string.Empty;
			}
			internal set
			{
				base.Name = value;
			}
		}

		// Token: 0x17002346 RID: 9030
		// (get) Token: 0x06007912 RID: 30994 RVA: 0x0037FC36 File Offset: 0x0037DE36
		// (set) Token: 0x06007913 RID: 30995 RVA: 0x0037FC3E File Offset: 0x0037DE3E
		public TimeSpan MinimumCacheRefreshTime
		{
			get
			{
				return this.m_MinimumCacheRefreshTime;
			}
			set
			{
				if (value < TimeSpan.FromSeconds(5.0))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MinimumCacheRefreshTime = value;
			}
		}

		// Token: 0x17002347 RID: 9031
		// (get) Token: 0x06007914 RID: 30996 RVA: 0x0037FC68 File Offset: 0x0037DE68
		// (set) Token: 0x06007915 RID: 30997 RVA: 0x0037FC70 File Offset: 0x0037DE70
		public bool RoutingEnabled
		{
			get
			{
				return this.m_RoutingEnabled;
			}
			set
			{
				this.m_RoutingEnabled = value;
			}
		}

		// Token: 0x17002348 RID: 9032
		// (get) Token: 0x06007916 RID: 30998 RVA: 0x0037FC79 File Offset: 0x0037DE79
		// (set) Token: 0x06007917 RID: 30999 RVA: 0x0037FC81 File Offset: 0x0037DE81
		internal bool DisableDynamicCompression
		{
			get
			{
				return this.m_DisableDynamicCompression;
			}
			set
			{
				this.m_DisableDynamicCompression = value;
			}
		}

		// Token: 0x17002349 RID: 9033
		// (get) Token: 0x06007918 RID: 31000 RVA: 0x0037FC8A File Offset: 0x0037DE8A
		// (set) Token: 0x06007919 RID: 31001 RVA: 0x0037FC92 File Offset: 0x0037DE92
		internal bool MapQueryParameters
		{
			get
			{
				return this.m_MapQueryParameters;
			}
			set
			{
				this.m_MapQueryParameters = value;
			}
		}

		// Token: 0x1700234A RID: 9034
		// (get) Token: 0x0600791A RID: 31002 RVA: 0x0037FC9B File Offset: 0x0037DE9B
		// (set) Token: 0x0600791B RID: 31003 RVA: 0x0037FCA3 File Offset: 0x0037DEA3
		public SPRoutingScheme RoutingScheme
		{
			get
			{
				return this.m_RoutingScheme;
			}
			set
			{
				this.m_RoutingScheme = value;
			}
		}

		// Token: 0x1700234B RID: 9035
		// (get) Token: 0x0600791C RID: 31004 RVA: 0x0037FCAC File Offset: 0x0037DEAC
		// (set) Token: 0x0600791D RID: 31005 RVA: 0x0037FCB4 File Offset: 0x0037DEB4
		public int RequestBufferLength
		{
			get
			{
				return this.m_RequestBufferLength;
			}
			set
			{
				if (value < 1024)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_RequestBufferLength = value;
			}
		}

		// Token: 0x1700234C RID: 9036
		// (get) Token: 0x0600791E RID: 31006 RVA: 0x0037FCD0 File Offset: 0x0037DED0
		// (set) Token: 0x0600791F RID: 31007 RVA: 0x0037FCD8 File Offset: 0x0037DED8
		public int MaxRequestBufferCount
		{
			get
			{
				return this.m_MaxRequestBufferCount;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaxRequestBufferCount = value;
			}
		}

		// Token: 0x1700234D RID: 9037
		// (get) Token: 0x06007920 RID: 31008 RVA: 0x0037FCF0 File Offset: 0x0037DEF0
		// (set) Token: 0x06007921 RID: 31009 RVA: 0x0037FCF8 File Offset: 0x0037DEF8
		public int MaxCobaltNoninteractiveHealthScore
		{
			get
			{
				return this.m_MaxCobaltNoninteractiveHealthScore;
			}
			set
			{
				if (value < 0 || value > 10)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaxCobaltNoninteractiveHealthScore = value;
			}
		}

		// Token: 0x1700234E RID: 9038
		// (get) Token: 0x06007922 RID: 31010 RVA: 0x0037FD15 File Offset: 0x0037DF15
		// (set) Token: 0x06007923 RID: 31011 RVA: 0x0037FD1D File Offset: 0x0037DF1D
		public double MaxCobaltNoninteractiveDatabasePercent
		{
			get
			{
				return this.m_MaxCobaltNoninteractiveDatabasePercent;
			}
			set
			{
				if (value < 0.0 || value > 100.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_MaxCobaltNoninteractiveDatabasePercent = value;
			}
		}

		// Token: 0x1700234F RID: 9039
		// (get) Token: 0x06007924 RID: 31012 RVA: 0x0037FD49 File Offset: 0x0037DF49
		// (set) Token: 0x06007925 RID: 31013 RVA: 0x0037FD51 File Offset: 0x0037DF51
		public TimeSpan RequestTimeout
		{
			get
			{
				return this.m_RequestTimeout;
			}
			set
			{
				if (value <= TimeSpan.Zero)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_RequestTimeout = value;
			}
		}

		// Token: 0x17002350 RID: 9040
		// (get) Token: 0x06007926 RID: 31014 RVA: 0x0037FD72 File Offset: 0x0037DF72
		// (set) Token: 0x06007927 RID: 31015 RVA: 0x0037FD7A File Offset: 0x0037DF7A
		public TimeSpan RequestExecutionTimeout
		{
			get
			{
				return this.m_RequestExecutionTimeout;
			}
			set
			{
				if (value <= TimeSpan.Zero)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_RequestExecutionTimeout = value;
			}
		}

		// Token: 0x17002351 RID: 9041
		// (get) Token: 0x06007928 RID: 31016 RVA: 0x0037FD9B File Offset: 0x0037DF9B
		// (set) Token: 0x06007929 RID: 31017 RVA: 0x0037FDA3 File Offset: 0x0037DFA3
		public TimeSpan RoutingHealthScoreDepreciationTime
		{
			get
			{
				return this.m_RoutingHealthScoreDepreciationTime;
			}
			set
			{
				if (value < TimeSpan.Zero)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_RoutingHealthScoreDepreciationTime = value;
			}
		}

		// Token: 0x17002352 RID: 9042
		// (get) Token: 0x0600792A RID: 31018 RVA: 0x0037FDC4 File Offset: 0x0037DFC4
		// (set) Token: 0x0600792B RID: 31019 RVA: 0x0037FDCC File Offset: 0x0037DFCC
		public TimeSpan PingInterval
		{
			get
			{
				return this.m_PingInterval;
			}
			set
			{
				if (value < TimeSpan.FromMilliseconds(250.0))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_PingInterval = value;
			}
		}

		// Token: 0x17002353 RID: 9043
		// (get) Token: 0x0600792C RID: 31020 RVA: 0x0037FDF6 File Offset: 0x0037DFF6
		// (set) Token: 0x0600792D RID: 31021 RVA: 0x0037FDFE File Offset: 0x0037DFFE
		public double PingAvailabilityThreshold
		{
			get
			{
				return this.m_PingAvailabilityThreshold;
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_PingAvailabilityThreshold = value;
			}
		}

		// Token: 0x17002354 RID: 9044
		// (get) Token: 0x0600792E RID: 31022 RVA: 0x0037FE2A File Offset: 0x0037E02A
		// (set) Token: 0x0600792F RID: 31023 RVA: 0x0037FE32 File Offset: 0x0037E032
		public int PingFailureLimit
		{
			get
			{
				return this.m_PingFailureLimit;
			}
			set
			{
				if (value < 1 || value > 1000)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_PingFailureLimit = value;
			}
		}

		// Token: 0x17002355 RID: 9045
		// (get) Token: 0x06007930 RID: 31024 RVA: 0x0037FE52 File Offset: 0x0037E052
		// (set) Token: 0x06007931 RID: 31025 RVA: 0x0037FE5A File Offset: 0x0037E05A
		public int PingPassLimit
		{
			get
			{
				return this.m_PingPassLimit;
			}
			set
			{
				if (value < 1 || value > 1000)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_PingPassLimit = value;
			}
		}

		// Token: 0x17002356 RID: 9046
		// (get) Token: 0x06007932 RID: 31026 RVA: 0x0037FE7A File Offset: 0x0037E07A
		// (set) Token: 0x06007933 RID: 31027 RVA: 0x0037FE82 File Offset: 0x0037E082
		public bool ThrottlingEnabled
		{
			get
			{
				return this.m_ThrottlingEnabled;
			}
			set
			{
				this.m_ThrottlingEnabled = value;
			}
		}

		// Token: 0x17002357 RID: 9047
		// (get) Token: 0x06007934 RID: 31028 RVA: 0x0037FE8B File Offset: 0x0037E08B
		internal SPRoutingMachineHealth RoutingMachineHealth
		{
			get
			{
				return this.m_RoutingMachineHealth;
			}
		}

		// Token: 0x17002358 RID: 9048
		// (get) Token: 0x06007935 RID: 31029 RVA: 0x0037FE94 File Offset: 0x0037E094
		public SPRoutingRuleCollection RoutingRules
		{
			get
			{
				SPRoutingRuleCollection sproutingRuleCollection = base.GetChild<SPRoutingRuleCollection>();
				if (sproutingRuleCollection == null)
				{
					sproutingRuleCollection = new SPRoutingRuleCollection(this);
				}
				return sproutingRuleCollection;
			}
		}

		// Token: 0x17002359 RID: 9049
		// (get) Token: 0x06007936 RID: 31030 RVA: 0x0037FEB9 File Offset: 0x0037E0B9
		internal SPRoutingRuleCollectionEvaluator RoutingRuleEvaluator
		{
			get
			{
				return this.m_RoutingRuleEvaluator;
			}
		}

		// Token: 0x1700235A RID: 9050
		// (get) Token: 0x06007937 RID: 31031 RVA: 0x0037FEC4 File Offset: 0x0037E0C4
		public SPThrottlingRuleCollection ThrottlingRules
		{
			get
			{
				SPThrottlingRuleCollection spthrottlingRuleCollection = base.GetChild<SPThrottlingRuleCollection>();
				if (spthrottlingRuleCollection == null)
				{
					spthrottlingRuleCollection = new SPThrottlingRuleCollection(this);
				}
				return spthrottlingRuleCollection;
			}
		}

		// Token: 0x1700235B RID: 9051
		// (get) Token: 0x06007938 RID: 31032 RVA: 0x0037FEE9 File Offset: 0x0037E0E9
		internal SPThrottlingRuleCollectionEvaluator ThrottlingRuleEvaluator
		{
			get
			{
				return this.m_ThrottlingRuleEvaluator;
			}
		}

		// Token: 0x1700235C RID: 9052
		// (get) Token: 0x06007939 RID: 31033 RVA: 0x0037FEF1 File Offset: 0x0037E0F1
		// (set) Token: 0x0600793A RID: 31034 RVA: 0x0037FF26 File Offset: 0x0037E126
		public SPRoutingMachinePoolCollection MachinePools
		{
			get
			{
				if (this.m_MachinePools == null)
				{
					ULS.SendTraceTag(1120160U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Creating new SPRoutingMachinePoolCollection");
					this.m_MachinePools = new SPRoutingMachinePoolCollection(this);
				}
				return this.m_MachinePools;
			}
			internal set
			{
				this.m_MachinePools = value;
			}
		}

		// Token: 0x1700235D RID: 9053
		// (get) Token: 0x0600793B RID: 31035 RVA: 0x003800B8 File Offset: 0x0037E2B8
		public IEnumerable<SPRoutingMachineInfo> RoutingTargets
		{
			get
			{
				foreach (SPRoutingMachineInfo i in this.RoutingTargetsInternal)
				{
					yield return i;
				}
				yield break;
			}
		}

		// Token: 0x1700235E RID: 9054
		// (get) Token: 0x0600793C RID: 31036 RVA: 0x003800D8 File Offset: 0x0037E2D8
		internal SPRoutingTargetCollection RoutingTargetsInternal
		{
			get
			{
				SPRoutingTargetCollection sproutingTargetCollection = new SPRoutingTargetCollection();
				foreach (SPServer spserver in SPFarm.LocalOrThrow.Servers)
				{
					if (spserver.Status == SPObjectStatus.Online)
					{
						bool flag = false;
						foreach (SPServiceInstance spserviceInstance in spserver.ServiceInstances)
						{
							SPWebServiceInstance spwebServiceInstance = spserviceInstance as SPWebServiceInstance;
							if (spwebServiceInstance != null && spwebServiceInstance.Status == SPObjectStatus.Online)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							if (this.FarmRoutingMachineSettings[spserver.Address] != null)
							{
								sproutingTargetCollection.Ensure(this.FarmRoutingMachineSettings[spserver.Address]);
							}
							else if (this.CustomRoutingMachineSettings[spserver.Address] == null)
							{
								sproutingTargetCollection.Ensure(new SPRoutingFarmMachineInfo(spserver.Address, this)
								{
									Availability = SPRoutingMachineAvailability.Available
								});
							}
						}
					}
				}
				foreach (SPRoutingMachineInfo sproutingMachineInfo in this.CustomRoutingMachineSettings)
				{
					if (!sproutingTargetCollection.Contains(sproutingMachineInfo.Name))
					{
						sproutingTargetCollection.Ensure(sproutingMachineInfo);
					}
				}
				return sproutingTargetCollection;
			}
		}

		// Token: 0x1700235F RID: 9055
		// (get) Token: 0x0600793D RID: 31037 RVA: 0x00380258 File Offset: 0x0037E458
		// (set) Token: 0x0600793E RID: 31038 RVA: 0x0038028D File Offset: 0x0037E48D
		internal SPRoutingFarmMachineInfoCollection FarmRoutingMachineSettings
		{
			get
			{
				if (this.m_FarmRoutingMachineSettings == null)
				{
					ULS.SendTraceTag(104648U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Creating new farm routing machines collection");
					this.m_FarmRoutingMachineSettings = new SPRoutingFarmMachineInfoCollection(this);
				}
				return this.m_FarmRoutingMachineSettings;
			}
			set
			{
				this.m_FarmRoutingMachineSettings = value;
			}
		}

		// Token: 0x17002360 RID: 9056
		// (get) Token: 0x0600793F RID: 31039 RVA: 0x00380296 File Offset: 0x0037E496
		// (set) Token: 0x06007940 RID: 31040 RVA: 0x003802CB File Offset: 0x0037E4CB
		internal SPRoutingCustomMachineInfoCollection CustomRoutingMachineSettings
		{
			get
			{
				if (this.m_CustomRoutingMachineSettings == null)
				{
					ULS.SendTraceTag(104649U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Creating new custom routing machines collection");
					this.m_CustomRoutingMachineSettings = new SPRoutingCustomMachineInfoCollection(this);
				}
				return this.m_CustomRoutingMachineSettings;
			}
			set
			{
				this.m_CustomRoutingMachineSettings = value;
			}
		}

		// Token: 0x17002361 RID: 9057
		// (get) Token: 0x06007941 RID: 31041 RVA: 0x003802D4 File Offset: 0x0037E4D4
		public bool IsInitialized
		{
			get
			{
				SPRoutingTargetCollection routingTargetsInternal = this.RoutingTargetsInternal;
				ULS.SendTraceTag(2229783U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "IsInitialized routing target count: '{0}'", new object[] { routingTargetsInternal.Count });
				bool isInitialized = this.RoutingRuleEvaluator.IsInitialized;
				ULS.SendTraceTag(2229784U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "IsInitialized routing initialized: '{0}'", new object[] { isInitialized });
				bool isInitialized2 = this.ThrottlingRuleEvaluator.IsInitialized;
				ULS.SendTraceTag(2229785U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "IsInitialized throttling initialized: '{0}'", new object[] { isInitialized2 });
				return isInitialized && isInitialized2;
			}
		}

		// Token: 0x06007942 RID: 31042 RVA: 0x00380390 File Offset: 0x0037E590
		public SPRequestManagementSettings()
		{
			this.m_RoutingMachineHealth = new SPRoutingMachineHealth(this);
			this.m_RoutingRuleEvaluator = new SPRoutingRuleCollectionEvaluator(this);
			this.m_ThrottlingRuleEvaluator = new SPThrottlingRuleCollectionEvaluator(this);
		}

		// Token: 0x06007943 RID: 31043 RVA: 0x00380494 File Offset: 0x0037E694
		internal SPRequestManagementSettings(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
			this.m_RoutingMachineHealth = new SPRoutingMachineHealth(this);
			this.m_RoutingRuleEvaluator = new SPRoutingRuleCollectionEvaluator(this);
			this.m_ThrottlingRuleEvaluator = new SPThrottlingRuleCollectionEvaluator(this);
		}

		// Token: 0x06007944 RID: 31044 RVA: 0x003805A0 File Offset: 0x0037E7A0
		protected override void OnPostCreate()
		{
			if (SPGlobal.IsSPO)
			{
				base.OnPostCreate();
				this.RoutingEnabled = false;
				this.ThrottlingEnabled = false;
				ULS.SendTraceTag(5645568U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Disabled the routing in the RM");
				SPRoutingMachinePool sproutingMachinePool = new SPRoutingMachinePool("Search", this);
				this.MachinePools.Ensure(sproutingMachinePool);
				SPRoutingMachinePool sproutingMachinePool2 = new SPRoutingMachinePool("Content", this);
				this.MachinePools.Ensure(sproutingMachinePool2);
				this.MachinePools.Ensure(new SPRoutingMachinePool("Upgrade", this));
				ULS.SendTraceTag(5645569U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Added MachinePools");
				SPRequestManagementRuleCriteria sprequestManagementRuleCriteria = new SPRequestManagementRuleCriteria();
				sprequestManagementRuleCriteria.PropertyType = SPRequestManagementRulePropertyType.UserAgent;
				sprequestManagementRuleCriteria.Value = "Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)";
				sprequestManagementRuleCriteria.MatchType = SPRequestManagementRuleMatchType.Equals;
				List<SPRequestManagementRuleCriteria> list = new List<SPRequestManagementRuleCriteria>();
				list.Add(sprequestManagementRuleCriteria);
				SPRoutingRuleCollection routingRules = this.RoutingRules;
				routingRules.Add(new SPRoutingRule("SearchRule")
				{
					Criteria = list,
					MachinePool = sproutingMachinePool,
					ExecutionGroup = 2
				});
				SPRequestManagementRuleCriteria sprequestManagementRuleCriteria2 = new SPRequestManagementRuleCriteria();
				sprequestManagementRuleCriteria2.PropertyType = SPRequestManagementRulePropertyType.Host;
				sprequestManagementRuleCriteria2.Value = ".*";
				sprequestManagementRuleCriteria2.MatchType = SPRequestManagementRuleMatchType.Regex;
				List<SPRequestManagementRuleCriteria> list2 = new List<SPRequestManagementRuleCriteria>();
				list2.Add(sprequestManagementRuleCriteria2);
				routingRules.Add(new SPRoutingRule("DefaultRule")
				{
					Criteria = list2,
					MachinePool = sproutingMachinePool2,
					ExecutionGroup = 3
				});
				ULS.SendTraceTag(5645570U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Added default rule to content machine pool");
				this.Update();
				routingRules.Update();
			}
		}

		// Token: 0x06007945 RID: 31045 RVA: 0x00380728 File Offset: 0x0037E928
		public void EnsureRoutingTarget(SPRoutingMachineInfo machine)
		{
			if (machine == null)
			{
				throw new ArgumentNullException("machine");
			}
			SPRoutingFarmMachineInfo sproutingFarmMachineInfo = machine as SPRoutingFarmMachineInfo;
			if (this.FarmRoutingMachineSettings[machine.Name] != null || this.CustomRoutingMachineSettings[machine.Name] != null)
			{
				machine.Update();
				return;
			}
			if (sproutingFarmMachineInfo != null)
			{
				this.FarmRoutingMachineSettings.Add(sproutingFarmMachineInfo);
			}
		}

		// Token: 0x06007946 RID: 31046 RVA: 0x003807A0 File Offset: 0x0037E9A0
		internal static void CheckThrottlingRules(HttpContext context, int healthScore, Guid requestManagementSettingsId, bool allowCompleteRequest = false)
		{
			try
			{
				SPRequestManagementSettings sprequestManagementSettings = (SPRequestManagementSettings)SPFarm.LocalOrThrow.GetObject(requestManagementSettingsId);
				if (sprequestManagementSettings != null && ((context != null) & sprequestManagementSettings.IsRequestManagementEnabledForRequest(context.Request)))
				{
					int requestThreshold = sprequestManagementSettings.GetRequestThreshold(context);
					SPFarm local = SPFarm.Local;
					bool flag;
					if (null != local && local.ServerDebugFlags != null && local.ServerDebugFlags.Contains(57009))
					{
						flag = requestThreshold != int.MaxValue;
					}
					else
					{
						flag = sprequestManagementSettings.IsThrottledByRules(context, healthScore);
					}
					if (flag)
					{
						ULS.SendTraceTag(36811666U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "SPRequestManagementSettings:CheckThrottlingRules - Request was throttled. Threshold: {0}, HealthScore: {1}", new object[] { requestThreshold, healthScore });
						int retryAfterInSeconds = SPRetryAfterArray.GetRetryAfterInSeconds(requestThreshold);
						SPUtilityInternal.SendResourceThrottledResponse(context, retryAfterInSeconds, allowCompleteRequest);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25262041U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Request management failed. {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06007947 RID: 31047 RVA: 0x003808B4 File Offset: 0x0037EAB4
		internal int GetRequestThreshold(HttpContext context)
		{
			int num = int.MaxValue;
			if (this.ThrottlingEnabled)
			{
				ULS.SendTraceTag(36811668U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "SPRequestManagementSettings:GetRequestThreshold Obtain threshold after Running the request against throttling rules.");
				bool flag = false;
				try
				{
					num = this.ThrottlingRuleEvaluator.GetThreshold(context.Request, ref flag);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36811669U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "SPRequestManagementSettings:GetRequestThreshold Cannot Obtain Threshold : {0}", new object[] { ex.Message });
				}
			}
			return num;
		}

		// Token: 0x06007948 RID: 31048 RVA: 0x00380938 File Offset: 0x0037EB38
		internal bool IsThrottledByRules(HttpContext context, int healthScore)
		{
			if (this.ThrottlingEnabled)
			{
				ULS.SendTraceTag(25262042U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Run the request against throttling rules.");
				if (this.ThrottlingRuleEvaluator.ShouldTrottleHelper(context.Request, healthScore))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06007949 RID: 31049 RVA: 0x00380970 File Offset: 0x0037EB70
		internal SPRequestManagementProcessResult ProcessRequest(HttpContext context)
		{
			SPRequestManagementProcessResult sprequestManagementProcessResult = new SPRequestManagementProcessResult();
			if (context == null || !this.IsRequestManagementEnabledForRequest(context.Request))
			{
				return sprequestManagementProcessResult;
			}
			HttpRequest request = context.Request;
			using (new SPMonitoredScope("RequestManagement Processing", 100U, new ISPScopedPerformanceMonitor[0]))
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				string requiredAuthAffinityMachine = SPRoutingAffinity.GetRequiredAuthAffinityMachine(request);
				if (!string.IsNullOrEmpty(requiredAuthAffinityMachine))
				{
					SPRoutingMachineInfo sproutingMachineInfo = this.FarmRoutingMachineSettings[requiredAuthAffinityMachine];
					if (sproutingMachineInfo == null)
					{
						sproutingMachineInfo = this.CustomRoutingMachineSettings[requiredAuthAffinityMachine];
					}
					if (sproutingMachineInfo != null)
					{
						sprequestManagementProcessResult.RouteTarget = sproutingMachineInfo;
					}
					else
					{
						sprequestManagementProcessResult.RouteTarget = new SPRoutingFarmMachineInfo(requiredAuthAffinityMachine, this);
						sprequestManagementProcessResult.RouteTarget.Availability = SPRoutingMachineAvailability.Available;
					}
				}
				else
				{
					SPRoutingTargetCollection sproutingTargetCollection = this.GetRoutingTargetsForRequest(request);
					if (sproutingTargetCollection.Count == 0)
					{
						sprequestManagementProcessResult.IsThrottled = true;
					}
					else
					{
						sproutingTargetCollection = this.GetNonThrottledTargetsForRequest(request, sproutingTargetCollection);
						if (sproutingTargetCollection.Count == 0)
						{
							ULS.SendTraceTag(104654U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "The request has been throttled by the throttling rules");
							sprequestManagementProcessResult.IsThrottled = true;
							SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ThrottledRequestsPerSec, 1L);
						}
						else if (sproutingTargetCollection.Contains(SPServer.LocalOrThrow.Address))
						{
							ULS.SendTraceTag(3547679U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Request can be served locally, routing will by bypassed.");
							sprequestManagementProcessResult.RouteTarget = null;
							sprequestManagementProcessResult.IsThrottled = false;
						}
						else if (this.RoutingEnabled)
						{
							sprequestManagementProcessResult.RouteTarget = this.GetFinalRoutingTargetForRequest(request, sproutingTargetCollection);
						}
					}
				}
				stopwatch.Stop();
				SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonSet(PCID.AverageProcessingTime, stopwatch.ElapsedMilliseconds);
			}
			ULS.SendTraceTag(104656U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Final target for request: {0}", new object[] { (sprequestManagementProcessResult.RouteTarget != null) ? sprequestManagementProcessResult.RouteTarget.Name : "(null)" });
			if (sprequestManagementProcessResult.RouteTarget != null && this.RoutingEnabled)
			{
				context.Items["SPRequestManagementRouted"] = sprequestManagementProcessResult.RouteTarget;
				SPRoutingReverseProxyState sproutingReverseProxyState = this.RouteRequest(context, sprequestManagementProcessResult.RouteTarget);
				if (sproutingReverseProxyState != null)
				{
					if (sproutingReverseProxyState.ProxyUploadDuration != null)
					{
						sprequestManagementProcessResult.UploadDuration = new long?(sproutingReverseProxyState.ProxyUploadDuration.ElapsedMilliseconds);
					}
					if (sproutingReverseProxyState.ProxyResponseDuration != null)
					{
						sprequestManagementProcessResult.ResponseDuration = new long?(sproutingReverseProxyState.ProxyResponseDuration.ElapsedMilliseconds);
					}
					if (sproutingReverseProxyState.ProxyDownloadDuration != null)
					{
						sprequestManagementProcessResult.DownloadDuration = new long?(sproutingReverseProxyState.ProxyDownloadDuration.ElapsedMilliseconds);
					}
				}
				else
				{
					sprequestManagementProcessResult.IsFailedRequest = true;
				}
			}
			return sprequestManagementProcessResult;
		}

		// Token: 0x0600794A RID: 31050 RVA: 0x00380C20 File Offset: 0x0037EE20
		internal bool IsRequestManagementEnabledForRequest(HttpRequest request)
		{
			bool flag = false;
			if ((this.RoutingEnabled || this.ThrottlingEnabled) && this.IsRequestManagementServiceOnline() && !SPRoutingReverseProxy.IsAlreadyRouted(request))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600794B RID: 31051 RVA: 0x00380C54 File Offset: 0x0037EE54
		internal bool IsRequestManagementServiceOnline()
		{
			bool flag = false;
			SPRequestManagementServiceInstance value = SPServer.LocalOrThrow.ServiceInstances.GetValue<SPRequestManagementServiceInstance>();
			if (value != null && value.Status == SPObjectStatus.Online)
			{
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(2176153U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "The Request Management Service is offline or unprovisioned. Request Management is disabled. Status = {0}", new object[] { (value != null) ? value.Status.ToString() : "(null)" });
			}
			return flag;
		}

		// Token: 0x0600794C RID: 31052 RVA: 0x00380CCA File Offset: 0x0037EECA
		internal static SPRequestManagementSettings GetRequestManagementSettings(SPPersistedObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (parent is SPAdministrationWebApplication)
			{
				return null;
			}
			return parent.GetChild<SPRequestManagementSettings>();
		}

		// Token: 0x0600794D RID: 31053 RVA: 0x00380CF0 File Offset: 0x0037EEF0
		internal static SPRequestManagementSettings EnsureRequestManagementSettings(SPPersistedObject parent)
		{
			if (parent != null)
			{
				SPRequestManagementSettings sprequestManagementSettings = parent.GetChild<SPRequestManagementSettings>();
				if (sprequestManagementSettings == null)
				{
					sprequestManagementSettings = new SPRequestManagementSettings(parent);
					sprequestManagementSettings.Update();
					SPRequestManagementSettings.EnsureDefaultPersistedSettings(sprequestManagementSettings);
					ULS.SendTraceTag(104658U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Creating manager object.");
				}
				return sprequestManagementSettings;
			}
			return null;
		}

		// Token: 0x0600794E RID: 31054 RVA: 0x00380D44 File Offset: 0x0037EF44
		private static void EnsureDefaultPersistedSettings(SPRequestManagementSettings settings)
		{
			if (settings != null)
			{
				SPThrottlingRuleCollection throttlingRules = settings.ThrottlingRules;
				throttlingRules.Update();
			}
		}

		// Token: 0x0600794F RID: 31055 RVA: 0x00380D68 File Offset: 0x0037EF68
		private SPRoutingReverseProxyState RouteRequest(HttpContext context, SPRoutingMachineInfo finalTarget)
		{
			HttpRequest request = context.Request;
			HttpResponse response = context.Response;
			SPRoutingReverseProxyState sproutingReverseProxyState = null;
			string text = SPRoutingAffinity.GetAffinityIdentifier(request);
			if (text == null && !finalTarget.DisableConnectionGrouping)
			{
				text = Guid.NewGuid().ToString();
			}
			bool flag = false;
			SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.RoutedRequestsPerSec, 1L);
			SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.RoutedRequestsCurrent, 1L);
			if (!string.IsNullOrEmpty(text))
			{
				SPRoutingAffinity.TrySetAffinityTimeout(text, DateTime.MaxValue);
			}
			try
			{
				context.Server.ScriptTimeout = (int)this.RequestExecutionTimeout.TotalSeconds;
				sproutingReverseProxyState = SPRoutingReverseProxy.Execute(this, context, finalTarget, text);
			}
			catch (Exception ex)
			{
				if (!response.IsClientConnected)
				{
					ULS.SendTraceTag(873753U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Client disconnected before request finished processing");
				}
				else
				{
					ULS.SendTraceTag(796753U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Exception while routing request: '{0}', StackTrace '{1}'", new object[] { ex.Message, ex.StackTrace });
				}
				flag = true;
			}
			if (sproutingReverseProxyState != null && !string.IsNullOrEmpty(sproutingReverseProxyState.ConnectionId))
			{
				SPRoutingAffinity.TrySetAffinityTimeout(sproutingReverseProxyState.ConnectionId, DateTime.Now);
			}
			SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.RoutedRequestsCurrent, -1L);
			if (flag)
			{
				SPRequestManagementPerformanceCounters.GetInstance(finalTarget.Name).PerfmonIncrement(PCID.FailedRequestsPerSec, 1L);
				sproutingReverseProxyState = null;
			}
			return sproutingReverseProxyState;
		}

		// Token: 0x06007950 RID: 31056 RVA: 0x00380EDC File Offset: 0x0037F0DC
		private SPRoutingTargetCollection GetDefaultMachineTargets()
		{
			SPRoutingTargetCollection sproutingTargetCollection;
			if (this.RoutingEnabled)
			{
				ULS.SendTraceTag(2176154U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing enabled, using all available machines as starting set");
				IEnumerable<SPRoutingMachineInfo> routingTargetsInternal = this.RoutingTargetsInternal;
				SPRoutingMachineAvailability[] array = new SPRoutingMachineAvailability[1];
				sproutingTargetCollection = new SPRoutingTargetCollection(routingTargetsInternal, array);
			}
			else
			{
				sproutingTargetCollection = new SPRoutingTargetCollection();
				string address = SPServer.LocalOrThrow.Address;
				ULS.SendTraceTag(104660U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing not enabled, using '{0}' as starting set", new object[] { address });
				sproutingTargetCollection.Ensure(new SPRoutingFarmMachineInfo(address, this)
				{
					Availability = SPRoutingMachineAvailability.Available
				});
			}
			return sproutingTargetCollection;
		}

		// Token: 0x06007951 RID: 31057 RVA: 0x00380F74 File Offset: 0x0037F174
		private SPRoutingTargetCollection GetRoutingTargetsForRequest(HttpRequest request)
		{
			SPRoutingTargetPoolCollection sproutingTargetPoolCollection = null;
			SPRoutingTargetCollection sproutingTargetCollection = null;
			bool flag = false;
			using (new SPMonitoredScope("SPRequestManagement.GetRoutingTargets"))
			{
				if (this.RoutingEnabled)
				{
					ULS.SendTraceTag(104662U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Routing enabled, finding targets");
					sproutingTargetPoolCollection = this.RoutingRuleEvaluator.EvaluateRoutingRules(request);
					ULS.SendTraceTag(104663U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Target pool count based on routing rules: {0}", new object[] { sproutingTargetPoolCollection.Count });
				}
				if (sproutingTargetPoolCollection == null || sproutingTargetPoolCollection.Count == 0)
				{
					if (this.PingAvailabilityThreshold == 0.0)
					{
						flag = true;
					}
					sproutingTargetCollection = this.GetTargetsWithPingAvailability(this.GetDefaultMachineTargets(), this.PingAvailabilityThreshold);
				}
				else
				{
					sproutingTargetCollection = new SPRoutingTargetCollection();
					foreach (SPRoutingMachinePool sproutingMachinePool in sproutingTargetPoolCollection)
					{
						if (sproutingMachinePool.PingAvailabilityThreshold == 0.0)
						{
							flag = true;
						}
						IEnumerable<SPRoutingMachineInfo> machineTargets = sproutingMachinePool.MachineTargets;
						SPRoutingMachineAvailability[] array = new SPRoutingMachineAvailability[1];
						SPRoutingTargetCollection targetsWithPingAvailability = this.GetTargetsWithPingAvailability(new SPRoutingTargetCollection(machineTargets, array), sproutingMachinePool.PingAvailabilityThreshold);
						foreach (SPRoutingMachineInfo sproutingMachineInfo in targetsWithPingAvailability)
						{
							sproutingTargetCollection.Ensure(sproutingMachineInfo);
						}
					}
				}
				ULS.SendTraceTag(104651U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Initial routing target count: {0}", new object[] { sproutingTargetCollection.Count });
				if (sproutingTargetCollection.Count == 0 && !flag)
				{
					ULS.SendTraceTag(1642889U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Request Management failed to find any initial targets");
				}
			}
			return sproutingTargetCollection;
		}

		// Token: 0x06007952 RID: 31058 RVA: 0x0038116C File Offset: 0x0037F36C
		private SPRoutingTargetCollection GetTargetsWithPingAvailability(SPRoutingTargetCollection routingTargets, double availability)
		{
			SPRoutingTargetCollection sproutingTargetCollection = new SPRoutingTargetCollection(routingTargets);
			List<SPRoutingMachinePingData> list = new List<SPRoutingMachinePingData>();
			List<string> list2 = new List<string>();
			foreach (SPRoutingMachineInfo sproutingMachineInfo in sproutingTargetCollection)
			{
				SPRoutingMachinePingData pingFailure = this.RoutingMachineHealth.GetPingFailure(sproutingMachineInfo);
				if (pingFailure != null && !list.Contains(pingFailure))
				{
					list.Add(pingFailure);
				}
			}
			list.Sort();
			foreach (SPRoutingMachinePingData sproutingMachinePingData in list)
			{
				double num = (double)(sproutingTargetCollection.Count - 1) / (double)routingTargets.Count;
				if (num < availability)
				{
					ULS.SendTraceTag(2212893U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Reached maximum number of failed machines based on ping results for this routing group");
					break;
				}
				ULS.SendTraceTag(1622679U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Target '{0}' is not being routed to because it is not available according to ping and minimum availability will still be met", new object[] { sproutingMachinePingData.MachineName });
				sproutingTargetCollection.Remove(sproutingMachinePingData.MachineName);
				list2.Add(sproutingMachinePingData.MachineName);
			}
			if (list2.Count > 0)
			{
				ULS.SendTraceTag(2212894U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Unavailable machines based on ping results: {0}", new object[] { string.Join(", ", list2) });
			}
			return sproutingTargetCollection;
		}

		// Token: 0x06007953 RID: 31059 RVA: 0x003812E0 File Offset: 0x0037F4E0
		private SPRoutingTargetCollection GetNonThrottledTargetsForRequest(HttpRequest request, SPRoutingTargetCollection targets)
		{
			SPRoutingTargetCollection sproutingTargetCollection = targets;
			ULS.SendTraceTag(104664U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Target count before throttling: {0}", new object[] { targets.Count });
			if (this.ThrottlingEnabled)
			{
				ULS.SendTraceTag(104665U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Throttling enabled, finding available targets");
				using (new SPMonitoredScope("SPRequestManagement.EvaluateThrottlingRules"))
				{
					sproutingTargetCollection = this.ThrottlingRuleEvaluator.EvaluateThrottlingRules(request, targets);
				}
				ULS.SendTraceTag(104666U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Available target count based on throttling rules: {0}", new object[] { sproutingTargetCollection.Count });
			}
			ULS.SendTraceTag(104653U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Unthrottled routing target count: {0}", new object[] { sproutingTargetCollection.Count });
			return sproutingTargetCollection;
		}

		// Token: 0x06007954 RID: 31060 RVA: 0x003813CC File Offset: 0x0037F5CC
		private SPRoutingMachineInfo GetFinalRoutingTargetForRequest(HttpRequest request, SPRoutingTargetCollection targets)
		{
			ULS.SendTraceTag(104667U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Target count to load balance for this request: {0}", new object[] { targets.Count });
			if (targets.Count == 0)
			{
				return null;
			}
			if (targets.Count == 1)
			{
				ULS.SendTraceTag(104668U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Target count was 1, returning target");
				return targets[0];
			}
			int num = this.m_Random.Next(targets.Count);
			if (targets[num] == null)
			{
				ULS.SendTraceTag(104669U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Randomly load balanced machine returned null", new object[] { targets[num].Name });
				return null;
			}
			ULS.SendTraceTag(104670U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Preliminary default random target '{0}'", new object[] { targets[num].Name });
			if (this.RoutingScheme != SPRoutingScheme.Default)
			{
				double num2 = 0.0;
				List<double> list = new List<double>();
				foreach (SPRoutingMachineInfo sproutingMachineInfo in targets)
				{
					foreach (object obj in Enum.GetValues(typeof(SPRoutingScheme)))
					{
						SPRoutingScheme sproutingScheme = (SPRoutingScheme)obj;
						if (sproutingScheme != SPRoutingScheme.Default && (this.RoutingScheme & sproutingScheme) != SPRoutingScheme.Default)
						{
							double routingWeight = SPRoutingSchemeFactory.GetHandler(sproutingScheme).GetRoutingWeight(request, this, sproutingMachineInfo);
							ULS.SendTraceTag(104671U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Weight scheme '{0}' enabled with weight '{1}'", new object[]
							{
								Enum.GetName(typeof(SPRoutingScheme), sproutingScheme),
								routingWeight
							});
							num2 += routingWeight;
						}
					}
					list.Add(num2);
				}
				if (!object.Equals(num2, 0.0))
				{
					double num3 = this.m_Random.NextDouble() * num2;
					ULS.SendTraceTag(104672U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Random number '{0}' with total of '{1}'", new object[] { num3, num2 });
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i] > num3 && targets[num] != null)
						{
							num = i;
							ULS.SendTraceTag(104673U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Found weighted machine target '{0}'", new object[] { targets[num].Name });
							break;
						}
					}
				}
			}
			SPRoutingMachineInfo sproutingMachineInfo2 = targets[num];
			if (sproutingMachineInfo2 == null)
			{
				ULS.SendTraceTag(104655U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "Failed to find the load balanced target, using first available");
				sproutingMachineInfo2 = targets[0];
			}
			if (this.RoutingEnabled)
			{
				foreach (string text in SPRoutingAffinity.GetAffinityMachines(request))
				{
					if (!string.IsNullOrEmpty(text) && targets[text] != null)
					{
						ULS.SendTraceTag(1914884U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Using found affinity to machine '{0}'", new object[] { targets[text].Name });
						sproutingMachineInfo2 = targets[text];
						break;
					}
				}
			}
			return sproutingMachineInfo2;
		}

		// Token: 0x040044CD RID: 17613
		internal const string RequestManagementRouted = "SPRequestManagementRouted";

		// Token: 0x040044CE RID: 17614
		internal const double PingAvailabilityThresholdDefault = 0.3333333333333333;

		// Token: 0x040044CF RID: 17615
		private const int MaxThresholdValue = 2147483647;

		// Token: 0x040044D0 RID: 17616
		private SPRoutingFarmMachineInfoCollection m_FarmRoutingMachineSettings;

		// Token: 0x040044D1 RID: 17617
		private SPRoutingCustomMachineInfoCollection m_CustomRoutingMachineSettings;

		// Token: 0x040044D2 RID: 17618
		private SPRoutingRuleCollectionEvaluator m_RoutingRuleEvaluator;

		// Token: 0x040044D3 RID: 17619
		private SPThrottlingRuleCollectionEvaluator m_ThrottlingRuleEvaluator;

		// Token: 0x040044D4 RID: 17620
		private SPRoutingMachinePoolCollection m_MachinePools;

		// Token: 0x040044D5 RID: 17621
		[Persisted]
		private bool m_RoutingEnabled = true;

		// Token: 0x040044D6 RID: 17622
		[Persisted]
		private bool m_ThrottlingEnabled = true;

		// Token: 0x040044D7 RID: 17623
		[Persisted]
		private bool m_DisableDynamicCompression = true;

		// Token: 0x040044D8 RID: 17624
		[Persisted]
		private bool m_MapQueryParameters;

		// Token: 0x040044D9 RID: 17625
		[Persisted]
		private SPRoutingScheme m_RoutingScheme;

		// Token: 0x040044DA RID: 17626
		[Persisted]
		private int m_RequestBufferLength = 524288;

		// Token: 0x040044DB RID: 17627
		[Persisted]
		private int m_MaxRequestBufferCount = 1000;

		// Token: 0x040044DC RID: 17628
		[Persisted]
		private int m_MaxCobaltNoninteractiveHealthScore = 5;

		// Token: 0x040044DD RID: 17629
		[Persisted]
		private double m_MaxCobaltNoninteractiveDatabasePercent = 75.0;

		// Token: 0x040044DE RID: 17630
		[Persisted]
		private double m_PingAvailabilityThreshold = 0.3333333333333333;

		// Token: 0x040044DF RID: 17631
		[Persisted]
		private int m_PingFailureLimit = 3;

		// Token: 0x040044E0 RID: 17632
		[Persisted]
		private int m_PingPassLimit = 1;

		// Token: 0x040044E1 RID: 17633
		[Persisted]
		private TimeSpan m_MinimumCacheRefreshTime = TimeSpan.FromSeconds(15.0);

		// Token: 0x040044E2 RID: 17634
		[Persisted]
		private TimeSpan m_RequestTimeout = TimeSpan.FromSeconds(100.0);

		// Token: 0x040044E3 RID: 17635
		[Persisted]
		private TimeSpan m_RequestExecutionTimeout = TimeSpan.FromSeconds(3600.0);

		// Token: 0x040044E4 RID: 17636
		[Persisted]
		private TimeSpan m_RoutingHealthScoreDepreciationTime = TimeSpan.FromSeconds(2.0);

		// Token: 0x040044E5 RID: 17637
		[Persisted]
		private TimeSpan m_PingInterval = TimeSpan.FromSeconds(2.0);

		// Token: 0x040044E6 RID: 17638
		private SPRoutingMachineHealth m_RoutingMachineHealth;

		// Token: 0x040044E7 RID: 17639
		private Random m_Random = new Random();

		// Token: 0x040044E8 RID: 17640
		private static readonly Guid SPRetryAfterKillSwitch = new Guid("80b4c7a8-5529-429d-8673-642103a315ec");
	}
}

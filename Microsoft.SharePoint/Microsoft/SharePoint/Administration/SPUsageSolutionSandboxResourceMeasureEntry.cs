using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C3C RID: 3132
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPUsageSolutionSandboxResourceMeasureEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008697 RID: 34455 RVA: 0x003BEA0E File Offset: 0x003BCC0E
		public SPUsageSolutionSandboxResourceMeasureEntry()
		{
		}

		// Token: 0x06008698 RID: 34456 RVA: 0x003BEA18 File Offset: 0x003BCC18
		public SPUsageSolutionSandboxResourceMeasureEntry(object[] value)
			: base(value)
		{
			this.m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["SiteId"].Position];
			this.m_solutionId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["SolutionId"].Position];
			this.m_maxResourceMeasureName = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasureName"].Position];
			this.m_maxResourceMeasure = (double)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasure"].Position];
			this.m_recentInvocationCount = (int)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["RecentInvocationCount"].Position];
			this.m_onActivation = (bool)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["OnActivation"].Position];
		}

		// Token: 0x06008699 RID: 34457 RVA: 0x003BEB18 File Offset: 0x003BCD18
		public SPUsageSolutionSandboxResourceMeasureEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.m_siteId);
			info.TryGetValue<Guid>("SolutionId", out this.m_solutionId);
			info.TryGetValue<string>("MaxResourceMeasureName", out this.m_maxResourceMeasureName);
			info.TryGetValue<double>("MaxResourceMeasure", out this.m_maxResourceMeasure);
			info.TryGetValue<int>("RecentInvocationCount", out this.m_recentInvocationCount);
			info.TryGetValue<bool>("OnActivation", out this.m_onActivation);
		}

		// Token: 0x17002802 RID: 10242
		// (get) Token: 0x0600869A RID: 34458 RVA: 0x003BEB98 File Offset: 0x003BCD98
		public override Type ParentType
		{
			get
			{
				return typeof(SPUsageSolutionSandboxResourceMeasureProvider);
			}
		}

		// Token: 0x17002803 RID: 10243
		// (get) Token: 0x0600869B RID: 34459 RVA: 0x003BEBA4 File Offset: 0x003BCDA4
		// (set) Token: 0x0600869C RID: 34460 RVA: 0x003BEBAC File Offset: 0x003BCDAC
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x17002804 RID: 10244
		// (get) Token: 0x0600869D RID: 34461 RVA: 0x003BEBB5 File Offset: 0x003BCDB5
		// (set) Token: 0x0600869E RID: 34462 RVA: 0x003BEBBD File Offset: 0x003BCDBD
		public Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
			set
			{
				this.m_solutionId = value;
			}
		}

		// Token: 0x17002805 RID: 10245
		// (get) Token: 0x0600869F RID: 34463 RVA: 0x003BEBC6 File Offset: 0x003BCDC6
		// (set) Token: 0x060086A0 RID: 34464 RVA: 0x003BEBCE File Offset: 0x003BCDCE
		public string MaxResourceMeasureName
		{
			get
			{
				return this.m_maxResourceMeasureName;
			}
			set
			{
				this.m_maxResourceMeasureName = value;
			}
		}

		// Token: 0x17002806 RID: 10246
		// (get) Token: 0x060086A1 RID: 34465 RVA: 0x003BEBD7 File Offset: 0x003BCDD7
		// (set) Token: 0x060086A2 RID: 34466 RVA: 0x003BEBDF File Offset: 0x003BCDDF
		public double MaxResourceMeasure
		{
			get
			{
				return this.m_maxResourceMeasure;
			}
			set
			{
				this.m_maxResourceMeasure = value;
			}
		}

		// Token: 0x17002807 RID: 10247
		// (get) Token: 0x060086A3 RID: 34467 RVA: 0x003BEBE8 File Offset: 0x003BCDE8
		// (set) Token: 0x060086A4 RID: 34468 RVA: 0x003BEBF0 File Offset: 0x003BCDF0
		public int RecentInvocationCount
		{
			get
			{
				return this.m_recentInvocationCount;
			}
			set
			{
				this.m_recentInvocationCount = value;
			}
		}

		// Token: 0x17002808 RID: 10248
		// (get) Token: 0x060086A5 RID: 34469 RVA: 0x003BEBF9 File Offset: 0x003BCDF9
		// (set) Token: 0x060086A6 RID: 34470 RVA: 0x003BEC01 File Offset: 0x003BCE01
		public bool OnActivation
		{
			get
			{
				return this.m_onActivation;
			}
			set
			{
				this.m_onActivation = value;
			}
		}

		// Token: 0x060086A7 RID: 34471 RVA: 0x003BEC0C File Offset: 0x003BCE0C
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.m_siteId);
			info.AddValue("SolutionId", this.m_solutionId);
			info.AddValue("MaxResourceMeasureName", this.m_maxResourceMeasureName);
			info.AddValue("MaxResourceMeasure", this.m_maxResourceMeasure);
			info.AddValue("RecentInvocationCount", this.m_recentInvocationCount);
			info.AddValue("OnActivation", this.m_onActivation);
		}

		// Token: 0x060086A8 RID: 34472 RVA: 0x003BEC98 File Offset: 0x003BCE98
		internal static void LogSolutionSandboxResourceMeasureEntry(Guid siteId, Guid solutionId, string maxResourceMeasureName, double maxResourceMeasure, int recentInvocationCount, bool onActivation)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null == local)
				{
					ULS.SendTraceTag(7648268U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSolutionSandboxResourceMeasureEntry to the usage db because the SPUsageManager does not exist.");
				}
				else if (!local.LoggingEnabled)
				{
					ULS.SendTraceTag(7648269U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSolutionSandboxResourceMeasureEntry to the usage db logging is disabled.");
				}
				else
				{
					SPUsageDefinition spusageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(SPConstants.DefaultLocalObjectName, SPFarm.Local.Id, typeof(SPUsageSolutionSandboxResourceMeasureProvider));
					if (null == spusageDefinition || !spusageDefinition.Enabled)
					{
						ULS.SendTraceTag(7648270U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUsageDefinition for SPUsageSolutionSandboxResourceMeasureProvider cannot be found in the config db or is disabled. Sandbox request logging is disabled");
					}
					else if (!local.LogUsage(new SPUsageSolutionSandboxResourceMeasureEntry
					{
						SiteSubscriptionId = SPUtility.TryGetSiteSubscriptionIdFromSiteId(siteId),
						SiteId = siteId,
						SolutionId = solutionId,
						MaxResourceMeasureName = maxResourceMeasureName,
						MaxResourceMeasure = maxResourceMeasure,
						RecentInvocationCount = recentInvocationCount,
						OnActivation = onActivation
					}))
					{
						ULS.SendTraceTag(7648271U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Logging the SPUsageSolutionSandboxResourceMeasureEntry to the usage db failed.");
					}
					else
					{
						ULS.SendTraceTag(7648272U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully logged SPUsageSolutionSandboxResourceMeasureEntry to the usage db.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7648273U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to log the SPUsageSolutionSandboxResourceMeasureEntry to the usage db. Exception will be ignored. Exception is: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x04004BAD RID: 19373
		private Guid m_siteId;

		// Token: 0x04004BAE RID: 19374
		private Guid m_solutionId;

		// Token: 0x04004BAF RID: 19375
		private string m_maxResourceMeasureName;

		// Token: 0x04004BB0 RID: 19376
		private double m_maxResourceMeasure;

		// Token: 0x04004BB1 RID: 19377
		private int m_recentInvocationCount;

		// Token: 0x04004BB2 RID: 19378
		private bool m_onActivation;
	}
}

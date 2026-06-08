using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C37 RID: 3127
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPUsageSiteSandboxResourceMeasureEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008642 RID: 34370 RVA: 0x003BC59E File Offset: 0x003BA79E
		public SPUsageSiteSandboxResourceMeasureEntry()
		{
		}

		// Token: 0x06008643 RID: 34371 RVA: 0x003BC5A8 File Offset: 0x003BA7A8
		public SPUsageSiteSandboxResourceMeasureEntry(object[] value)
			: base(value)
		{
			this.m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["SiteId"].Position];
			this.m_maxResourceMeasureName = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasureName"].Position];
			this.m_maxResourceMeasure = (double)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasure"].Position];
			this.m_avgResourceMeasureName = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["AvgResourceMeasureName"].Position];
			this.m_avgResourceMeasure = (double)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["AvgResourceMeasure"].Position];
		}

		// Token: 0x06008644 RID: 34372 RVA: 0x003BC680 File Offset: 0x003BA880
		public SPUsageSiteSandboxResourceMeasureEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.m_siteId);
			info.TryGetValue<string>("MaxResourceMeasureName", out this.m_maxResourceMeasureName);
			info.TryGetValue<double>("MaxResourceMeasure", out this.m_maxResourceMeasure);
			info.TryGetValue<string>("AvgResourceMeasureName", out this.m_avgResourceMeasureName);
			info.TryGetValue<double>("AvgResourceMeasure", out this.m_avgResourceMeasure);
		}

		// Token: 0x170027EB RID: 10219
		// (get) Token: 0x06008645 RID: 34373 RVA: 0x003BC6EE File Offset: 0x003BA8EE
		public override Type ParentType
		{
			get
			{
				return typeof(SPUsageSiteSandboxResourceMeasureProvider);
			}
		}

		// Token: 0x170027EC RID: 10220
		// (get) Token: 0x06008646 RID: 34374 RVA: 0x003BC6FA File Offset: 0x003BA8FA
		// (set) Token: 0x06008647 RID: 34375 RVA: 0x003BC702 File Offset: 0x003BA902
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

		// Token: 0x170027ED RID: 10221
		// (get) Token: 0x06008648 RID: 34376 RVA: 0x003BC70B File Offset: 0x003BA90B
		// (set) Token: 0x06008649 RID: 34377 RVA: 0x003BC713 File Offset: 0x003BA913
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

		// Token: 0x170027EE RID: 10222
		// (get) Token: 0x0600864A RID: 34378 RVA: 0x003BC71C File Offset: 0x003BA91C
		// (set) Token: 0x0600864B RID: 34379 RVA: 0x003BC724 File Offset: 0x003BA924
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

		// Token: 0x170027EF RID: 10223
		// (get) Token: 0x0600864C RID: 34380 RVA: 0x003BC72D File Offset: 0x003BA92D
		// (set) Token: 0x0600864D RID: 34381 RVA: 0x003BC735 File Offset: 0x003BA935
		public string AvgResourceMeasureName
		{
			get
			{
				return this.m_avgResourceMeasureName;
			}
			set
			{
				this.m_avgResourceMeasureName = value;
			}
		}

		// Token: 0x170027F0 RID: 10224
		// (get) Token: 0x0600864E RID: 34382 RVA: 0x003BC73E File Offset: 0x003BA93E
		// (set) Token: 0x0600864F RID: 34383 RVA: 0x003BC746 File Offset: 0x003BA946
		public double AvgResourceMeasure
		{
			get
			{
				return this.m_avgResourceMeasure;
			}
			set
			{
				this.m_avgResourceMeasure = value;
			}
		}

		// Token: 0x06008650 RID: 34384 RVA: 0x003BC750 File Offset: 0x003BA950
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.m_siteId);
			info.AddValue("MaxResourceMeasureName", this.m_maxResourceMeasureName);
			info.AddValue("MaxResourceMeasure", this.m_maxResourceMeasure);
			info.AddValue("AvgResourceMeasureName", this.m_avgResourceMeasureName);
			info.AddValue("AvgResourceMeasure", this.m_avgResourceMeasure);
		}

		// Token: 0x06008651 RID: 34385 RVA: 0x003BC7C4 File Offset: 0x003BA9C4
		internal static void LogSiteSandboxResourceMeasureEntry(Guid siteId, string maxResourceMeasureName, double maxResourceMeasure, string avgResourceMeasureName, double avgResourceMeasure)
		{
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (null == local)
				{
					ULS.SendTraceTag(7648262U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSiteSandboxResourceMeasureEntry to the usage db because the SPUsageManager does not exist.");
				}
				else if (!local.LoggingEnabled)
				{
					ULS.SendTraceTag(7648263U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSiteSandboxResourceMeasureEntry to the usage db logging is disabled.");
				}
				else
				{
					SPUsageDefinition spusageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(SPConstants.DefaultLocalObjectName, SPFarm.Local.Id, typeof(SPUsageSiteSandboxResourceMeasureProvider));
					if (null == spusageDefinition || !spusageDefinition.Enabled)
					{
						ULS.SendTraceTag(7648264U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUsageDefinition for SPUsageSiteSandboxResourceMeasureProvider cannot be found in the config db or is disabled. Sandbox request logging is disabled");
					}
					else if (!local.LogUsage(new SPUsageSiteSandboxResourceMeasureEntry
					{
						SiteSubscriptionId = SPUtility.TryGetSiteSubscriptionIdFromSiteId(siteId),
						SiteId = siteId,
						MaxResourceMeasureName = maxResourceMeasureName,
						MaxResourceMeasure = maxResourceMeasure,
						AvgResourceMeasureName = avgResourceMeasureName,
						AvgResourceMeasure = avgResourceMeasure
					}))
					{
						ULS.SendTraceTag(7648265U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Logging the SPUsageSiteSandboxResourceMeasureEntry to the usage db failed.");
					}
					else
					{
						ULS.SendTraceTag(7648266U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully logged SPUsageSiteSandboxResourceMeasureEntry to the usage db.");
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7648267U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to log the SPUsageSiteSandboxResourceMeasureEntry to the usage db. Exception will be ignored. Exception is: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x04004B9B RID: 19355
		private Guid m_siteId;

		// Token: 0x04004B9C RID: 19356
		private string m_maxResourceMeasureName;

		// Token: 0x04004B9D RID: 19357
		private double m_maxResourceMeasure;

		// Token: 0x04004B9E RID: 19358
		private string m_avgResourceMeasureName;

		// Token: 0x04004B9F RID: 19359
		private double m_avgResourceMeasure;
	}
}

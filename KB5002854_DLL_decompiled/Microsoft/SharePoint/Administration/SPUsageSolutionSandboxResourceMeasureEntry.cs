using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageSolutionSandboxResourceMeasureEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_siteId;

	private Guid m_solutionId;

	private string m_maxResourceMeasureName;

	private double m_maxResourceMeasure;

	private int m_recentInvocationCount;

	private bool m_onActivation;

	public override Type ParentType => typeof(SPUsageSolutionSandboxResourceMeasureProvider);

	public Guid SiteId
	{
		get
		{
			return m_siteId;
		}
		set
		{
			m_siteId = value;
		}
	}

	public Guid SolutionId
	{
		get
		{
			return m_solutionId;
		}
		set
		{
			m_solutionId = value;
		}
	}

	public string MaxResourceMeasureName
	{
		get
		{
			return m_maxResourceMeasureName;
		}
		set
		{
			m_maxResourceMeasureName = value;
		}
	}

	public double MaxResourceMeasure
	{
		get
		{
			return m_maxResourceMeasure;
		}
		set
		{
			m_maxResourceMeasure = value;
		}
	}

	public int RecentInvocationCount
	{
		get
		{
			return m_recentInvocationCount;
		}
		set
		{
			m_recentInvocationCount = value;
		}
	}

	public bool OnActivation
	{
		get
		{
			return m_onActivation;
		}
		set
		{
			m_onActivation = value;
		}
	}

	public SPUsageSolutionSandboxResourceMeasureEntry()
	{
	}

	public SPUsageSolutionSandboxResourceMeasureEntry(object[] value)
		: base(value)
	{
		m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["SiteId"].Position];
		m_solutionId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["SolutionId"].Position];
		m_maxResourceMeasureName = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasureName"].Position];
		m_maxResourceMeasure = (double)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasure"].Position];
		m_recentInvocationCount = (int)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["RecentInvocationCount"].Position];
		m_onActivation = (bool)value[SPUsageEntry.CommonColumnCount + SPUsageSolutionSandboxResourceMeasureProvider.TableDefinition["OnActivation"].Position];
	}

	public SPUsageSolutionSandboxResourceMeasureEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out m_siteId);
		info.TryGetValue<Guid>("SolutionId", out m_solutionId);
		info.TryGetValue<string>("MaxResourceMeasureName", out m_maxResourceMeasureName);
		info.TryGetValue<double>("MaxResourceMeasure", out m_maxResourceMeasure);
		info.TryGetValue<int>("RecentInvocationCount", out m_recentInvocationCount);
		info.TryGetValue<bool>("OnActivation", out m_onActivation);
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", m_siteId);
		info.AddValue("SolutionId", m_solutionId);
		info.AddValue("MaxResourceMeasureName", m_maxResourceMeasureName);
		info.AddValue("MaxResourceMeasure", m_maxResourceMeasure);
		info.AddValue("RecentInvocationCount", m_recentInvocationCount);
		info.AddValue("OnActivation", m_onActivation);
	}

	internal static void LogSolutionSandboxResourceMeasureEntry(Guid siteId, Guid solutionId, string maxResourceMeasureName, double maxResourceMeasure, int recentInvocationCount, bool onActivation)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(7648268u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSolutionSandboxResourceMeasureEntry to the usage db because the SPUsageManager does not exist.");
				return;
			}
			if (!local.LoggingEnabled)
			{
				ULS.SendTraceTag(7648269u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSolutionSandboxResourceMeasureEntry to the usage db logging is disabled.");
				return;
			}
			SPUsageDefinition sPUsageDefinition = null;
			sPUsageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(SPConstants.DefaultLocalObjectName, SPFarm.Local.Id, typeof(SPUsageSolutionSandboxResourceMeasureProvider));
			if (null == sPUsageDefinition || !sPUsageDefinition.Enabled)
			{
				ULS.SendTraceTag(7648270u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUsageDefinition for SPUsageSolutionSandboxResourceMeasureProvider cannot be found in the config db or is disabled. Sandbox request logging is disabled");
				return;
			}
			SPUsageSolutionSandboxResourceMeasureEntry sPUsageSolutionSandboxResourceMeasureEntry = new SPUsageSolutionSandboxResourceMeasureEntry();
			sPUsageSolutionSandboxResourceMeasureEntry.SiteSubscriptionId = SPUtility.TryGetSiteSubscriptionIdFromSiteId(siteId);
			sPUsageSolutionSandboxResourceMeasureEntry.SiteId = siteId;
			sPUsageSolutionSandboxResourceMeasureEntry.SolutionId = solutionId;
			sPUsageSolutionSandboxResourceMeasureEntry.MaxResourceMeasureName = maxResourceMeasureName;
			sPUsageSolutionSandboxResourceMeasureEntry.MaxResourceMeasure = maxResourceMeasure;
			sPUsageSolutionSandboxResourceMeasureEntry.RecentInvocationCount = recentInvocationCount;
			sPUsageSolutionSandboxResourceMeasureEntry.OnActivation = onActivation;
			if (!local.LogUsage(sPUsageSolutionSandboxResourceMeasureEntry))
			{
				ULS.SendTraceTag(7648271u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Logging the SPUsageSolutionSandboxResourceMeasureEntry to the usage db failed.");
			}
			else
			{
				ULS.SendTraceTag(7648272u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully logged SPUsageSolutionSandboxResourceMeasureEntry to the usage db.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7648273u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to log the SPUsageSolutionSandboxResourceMeasureEntry to the usage db. Exception will be ignored. Exception is: {0}", ex.ToString());
		}
	}
}

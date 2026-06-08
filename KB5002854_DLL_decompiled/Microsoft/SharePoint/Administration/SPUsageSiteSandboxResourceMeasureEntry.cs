using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageSiteSandboxResourceMeasureEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid m_siteId;

	private string m_maxResourceMeasureName;

	private double m_maxResourceMeasure;

	private string m_avgResourceMeasureName;

	private double m_avgResourceMeasure;

	public override Type ParentType => typeof(SPUsageSiteSandboxResourceMeasureProvider);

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

	public string AvgResourceMeasureName
	{
		get
		{
			return m_avgResourceMeasureName;
		}
		set
		{
			m_avgResourceMeasureName = value;
		}
	}

	public double AvgResourceMeasure
	{
		get
		{
			return m_avgResourceMeasure;
		}
		set
		{
			m_avgResourceMeasure = value;
		}
	}

	public SPUsageSiteSandboxResourceMeasureEntry()
	{
	}

	public SPUsageSiteSandboxResourceMeasureEntry(object[] value)
		: base(value)
	{
		m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["SiteId"].Position];
		m_maxResourceMeasureName = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasureName"].Position];
		m_maxResourceMeasure = (double)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["MaxResourceMeasure"].Position];
		m_avgResourceMeasureName = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["AvgResourceMeasureName"].Position];
		m_avgResourceMeasure = (double)value[SPUsageEntry.CommonColumnCount + SPUsageSiteSandboxResourceMeasureProvider.TableDefinition["AvgResourceMeasure"].Position];
	}

	public SPUsageSiteSandboxResourceMeasureEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<Guid>("SiteId", out m_siteId);
		info.TryGetValue<string>("MaxResourceMeasureName", out m_maxResourceMeasureName);
		info.TryGetValue<double>("MaxResourceMeasure", out m_maxResourceMeasure);
		info.TryGetValue<string>("AvgResourceMeasureName", out m_avgResourceMeasureName);
		info.TryGetValue<double>("AvgResourceMeasure", out m_avgResourceMeasure);
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("SiteId", m_siteId);
		info.AddValue("MaxResourceMeasureName", m_maxResourceMeasureName);
		info.AddValue("MaxResourceMeasure", m_maxResourceMeasure);
		info.AddValue("AvgResourceMeasureName", m_avgResourceMeasureName);
		info.AddValue("AvgResourceMeasure", m_avgResourceMeasure);
	}

	internal static void LogSiteSandboxResourceMeasureEntry(Guid siteId, string maxResourceMeasureName, double maxResourceMeasure, string avgResourceMeasureName, double avgResourceMeasure)
	{
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (null == local)
			{
				ULS.SendTraceTag(7648262u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSiteSandboxResourceMeasureEntry to the usage db because the SPUsageManager does not exist.");
				return;
			}
			if (!local.LoggingEnabled)
			{
				ULS.SendTraceTag(7648263u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Not logging the SPUsageSiteSandboxResourceMeasureEntry to the usage db logging is disabled.");
				return;
			}
			SPUsageDefinition sPUsageDefinition = null;
			sPUsageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(SPConstants.DefaultLocalObjectName, SPFarm.Local.Id, typeof(SPUsageSiteSandboxResourceMeasureProvider));
			if (null == sPUsageDefinition || !sPUsageDefinition.Enabled)
			{
				ULS.SendTraceTag(7648264u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "SPUsageDefinition for SPUsageSiteSandboxResourceMeasureProvider cannot be found in the config db or is disabled. Sandbox request logging is disabled");
				return;
			}
			SPUsageSiteSandboxResourceMeasureEntry sPUsageSiteSandboxResourceMeasureEntry = new SPUsageSiteSandboxResourceMeasureEntry();
			sPUsageSiteSandboxResourceMeasureEntry.SiteSubscriptionId = SPUtility.TryGetSiteSubscriptionIdFromSiteId(siteId);
			sPUsageSiteSandboxResourceMeasureEntry.SiteId = siteId;
			sPUsageSiteSandboxResourceMeasureEntry.MaxResourceMeasureName = maxResourceMeasureName;
			sPUsageSiteSandboxResourceMeasureEntry.MaxResourceMeasure = maxResourceMeasure;
			sPUsageSiteSandboxResourceMeasureEntry.AvgResourceMeasureName = avgResourceMeasureName;
			sPUsageSiteSandboxResourceMeasureEntry.AvgResourceMeasure = avgResourceMeasure;
			if (!local.LogUsage(sPUsageSiteSandboxResourceMeasureEntry))
			{
				ULS.SendTraceTag(7648265u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Logging the SPUsageSiteSandboxResourceMeasureEntry to the usage db failed.");
			}
			else
			{
				ULS.SendTraceTag(7648266u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Successfully logged SPUsageSiteSandboxResourceMeasureEntry to the usage db.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7648267u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to log the SPUsageSiteSandboxResourceMeasureEntry to the usage db. Exception will be ignored. Exception is: {0}", ex.ToString());
		}
	}
}

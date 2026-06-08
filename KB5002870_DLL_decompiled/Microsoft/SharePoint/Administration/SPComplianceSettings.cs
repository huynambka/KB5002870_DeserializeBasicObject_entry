using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("A398393A-6CA7-47E4-A89F-9F9D76F28CE4")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class SPComplianceSettings : SPPersistedObject
{
	[Persisted]
	private Uri m_DlpExpressLaneFrontEndUri;

	[Persisted]
	private string m_DlpExpressLaneCertThumbprint;

	[Persisted]
	private int m_HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold = 3;

	[Persisted]
	private int m_HighPriorityPolicyProcessingChangeCheckWindowInSeconds = 7200;

	[Persisted]
	private int m_HighPriorityPolicyPatrolProcessingIntervalInMinutes = 720;

	[Persisted]
	private bool m_AllowDisableComplianceTimerJobs;

	[Persisted]
	private Uri m_UnifiedPolicySyncServiceUri;

	[Persisted]
	private int m_PolicyFileSyncSlaInMinutes = 1440;

	public Uri DlpExpressLaneFrontEndUri
	{
		get
		{
			return m_DlpExpressLaneFrontEndUri;
		}
		set
		{
			ULS.SendTraceTag(17917969u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set Express Lane Front End service URL as {0}", value);
			m_DlpExpressLaneFrontEndUri = value;
		}
	}

	public string DlpExpressLaneCertThumbprint
	{
		get
		{
			return m_DlpExpressLaneCertThumbprint;
		}
		set
		{
			ULS.SendTraceTag(18110680u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set Express Lane certificate thumbprint as {0}", value);
			m_DlpExpressLaneCertThumbprint = value;
		}
	}

	public int HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold
	{
		get
		{
			return m_HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("Invalid threshold value.", "value");
			}
			ULS.SendTraceTag(18474904u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set high priority policy processing change check database count threshold as {0}.", value);
			m_HighPriorityPolicyProcessingChangeCheckDatabaseCountThreshold = value;
		}
	}

	public int HighPriorityPolicyProcessingChangeCheckWindowInSeconds
	{
		get
		{
			return m_HighPriorityPolicyProcessingChangeCheckWindowInSeconds;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("Invalid time window.", "value");
			}
			ULS.SendTraceTag(18474905u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set high priority policy processing change check time window in seconds as {0}.", value);
			m_HighPriorityPolicyProcessingChangeCheckWindowInSeconds = value;
		}
	}

	public int HighPriorityPolicyPatrolProcessingIntervalInMinutes
	{
		get
		{
			return m_HighPriorityPolicyPatrolProcessingIntervalInMinutes;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("Invalid interval value.", "value");
			}
			ULS.SendTraceTag(18474906u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set high priority policy patrol mode processing interval in minutes as {0}.", value);
			m_HighPriorityPolicyPatrolProcessingIntervalInMinutes = value;
		}
	}

	public bool AllowDisableComplianceTimerJobs
	{
		get
		{
			return m_AllowDisableComplianceTimerJobs;
		}
		set
		{
			ULS.SendTraceTag(18961873u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set allow disable compliance timer jobs as {0}.", value);
			m_AllowDisableComplianceTimerJobs = value;
		}
	}

	public Uri UnifiedPolicySyncServiceUri
	{
		get
		{
			return m_UnifiedPolicySyncServiceUri;
		}
		set
		{
			ULS.SendTraceTag(19498912u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set UnifiedPolicySyncServiceUri as {0}.", value);
			m_UnifiedPolicySyncServiceUri = value;
		}
	}

	public int PolicyFileSyncSlaInMinutes
	{
		get
		{
			return m_PolicyFileSyncSlaInMinutes;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentException("Invalid interval value.", "value");
			}
			ULS.SendTraceTag(19724438u, ULSCat.msoulscat_WSS_ComplianceSettings, ULSTraceLevel.Medium, "Set policy file sync SLA in minutes as {0}.", value);
			m_PolicyFileSyncSlaInMinutes = value;
		}
	}

	public SPComplianceSettings()
	{
	}

	public SPComplianceSettings(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
	}
}

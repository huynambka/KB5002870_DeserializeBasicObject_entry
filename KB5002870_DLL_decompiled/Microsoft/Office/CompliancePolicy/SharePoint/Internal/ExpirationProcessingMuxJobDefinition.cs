using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("92ECBF38-5172-4388-AA10-359756A81F63")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ExpirationProcessingMuxJobDefinition : UnifiedRetentionMuxJobDefinition<ExpirationProcessingMuxJobDefinition>
{
	internal const int MaxRunningTimeThresholdInMinutes = 1200;

	public static string DefaultName => "RetentionPolicyProcessingMuxJob";

	public static int MaxJobCount
	{
		get
		{
			if (!SPGlobal.IsSPO)
			{
				return 1;
			}
			return 5;
		}
	}

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.ExpirationProcessingMuxJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.ExpirationProcessingMuxJobDescription);

	public ExpirationProcessingMuxJobDefinition()
		: base(DefaultName, MaxJobCount)
	{
	}

	public ExpirationProcessingMuxJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, DefaultName, MaxJobCount)
	{
	}

	protected override void Process(SPContentDatabase contentDatabase, SPJobState jobState, DateTime startTime)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExpirationProcessingMuxJob", TaggingUtilities.ReserveTag(20771420u), TaggingUtilities.ReserveTag(20771421u), TaggingUtilities.ReserveTag(20771422u), (SPLogType)1);
		ULS.SendTraceTag(18953408u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RetentionPolicyProcessingMuxJob] Retention policy processing multiplexer job has started in content DB {0}:{1}.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
		bool flag = false;
		try
		{
			IEnumerable<SPSiteInfo> policySites = SPComplianceUtility.GetPolicySites(contentDatabase);
			SPComplianceUtility.ProcessPolicySites(policySites, "RetentionPolicyProcessingMuxJob", ExpireData);
			if (DateTime.UtcNow.Subtract(startTime).TotalMinutes > 1200.0)
			{
				flag = true;
				ULS.SendTraceTag(20771423u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "[RetentionPolicyProcessingMuxJob] Retention policy processing multiplexer job has finished and taken more than max threshold time amout of {0} minutes in contentDB: {1}:{2}.", 1200, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
			}
		}
		catch (Exception ex)
		{
			flag = true;
			ULS.SendTraceTag(20771424u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[RetentionPolicyProcessingMuxJob] Retention policy processing multiplexer job has failed on contentDB: {0}. Exception: {1}.", ((SPPersistedObject)contentDatabase).Name, ex.ToString());
		}
		if (!flag)
		{
			sPReliabilityMonitor.Success();
		}
		else
		{
			sPReliabilityMonitor.UnexpectedFailure(new Exception($"Retention policy processing multiplexer job has failed or been running longer than the thread hold of {1200} minutes"));
		}
		ULS.SendTraceTag(18953409u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RetentionPolicyProcessingMuxJob] Retention policy processing multiplexer job has finished on contentDB {0}. Time Spent: {1}.", ((SPPersistedObject)contentDatabase).Name, DateTime.UtcNow.Subtract(startTime).ToString());
	}

	private static bool ShouldSetCorrelationIdPerTenant()
	{
		Guid guid = new Guid("FB5D1150-97AC-4225-996D-AB3A2454FBBE");
		return !SPKillSwitch.IsActivated(guid, "01/04/2018", "ShouldSetCorrelationIdPerTenant");
	}

	private void ExpireData(SPSite policySite)
	{
		if (!SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(policySite))
		{
			ULS.SendTraceTag(18953410u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RetentionPolicyProcessingMuxJob] Unified retention flight is not enabled on site {0}.", policySite.Url);
			return;
		}
		RetentionService retentionService = new RetentionService(policySite.Url);
		if (SPComplianceUtility.IsAppAuthSearchFlightEnabled(policySite))
		{
			ICredentials appAuthCredentials = SPComplianceUtility.GetAppAuthCredentials(policySite);
			retentionService.Credentials = appAuthCredentials;
		}
		if (ShouldSetCorrelationIdPerTenant())
		{
			Guid guid = SPMonitoredScope.CreateUlsCorrelationId(false);
			try
			{
				ULS.CorrelationStart(guid);
				retentionService.Execute();
				return;
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}
		retentionService.Execute();
	}
}

using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health;

internal class RequestFilteringSettingsAreIncorrect : SPRepairableHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_RequestFilteringSettingsAreIncorrect", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_RequestFilteringSettingsAreIncorrect", new object[1] { int.MaxValue });

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_RequestFilteringSettingsAreIncorrect", new object[1] { int.MaxValue });

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPWebService);
			val.RepairAutomatically = false;
			return val;
		}
	}

	public override long KnowledgeBaseArticleId => 163442L;

	public override SPHealthCheckStatus Check()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (WebConfigInfo localWebConfigFile in ViewStateKeysAreOutOfSync.GetLocalWebConfigFiles())
		{
			if (!SPAspConfigurationFile.ValidateRequestFilteringSettings(localWebConfigFile.Document))
			{
				return (SPHealthCheckStatus)1;
			}
		}
		return (SPHealthCheckStatus)0;
	}

	public override SPHealthRepairStatus Repair()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		SPHealthRepairStatus result = (SPHealthRepairStatus)0;
		foreach (WebConfigInfo localWebConfigFile in ViewStateKeysAreOutOfSync.GetLocalWebConfigFiles())
		{
			try
			{
				if (SPAspConfigurationFile.EnsureRequestFilteringSettings(localWebConfigFile.Document, true))
				{
					if (SPAspConfigurationFile.ValidateRequestFilteringSettings(localWebConfigFile.Document))
					{
						localWebConfigFile.Document.Save(localWebConfigFile.Path);
						continue;
					}
					ULS.SendTraceTag(1651980662u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "Appropriate settings could not be configured for {0}.", new object[1] { localWebConfigFile.Path });
					result = (SPHealthRepairStatus)1;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651980663u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)20, "An unexpected exception occured while attempting to parse a web.config file at {0}.  The exception contained the following additional information: {1}.", new object[2] { localWebConfigFile.Path, ex.Message });
				result = (SPHealthRepairStatus)1;
			}
		}
		return result;
	}
}

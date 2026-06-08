using System;
using System.Collections.Generic;
using System.ServiceProcess;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

internal class SPDlpPeriodicPolicyTask : DlpPeriodicPolicyTask
{
	private const string ULSCorrelationId = "ULSCorrelationId";

	protected override Func<PolicyRule, Condition> CreateConditionForAllActionsAppliedFunc
	{
		protected internal get
		{
			return (PolicyRule rule) => GenerateCondition(rule, RuleHashType.AllActions);
		}
	}

	protected override Func<PolicyRule, Condition> CreateConditionForNoActionAppliedFunc
	{
		protected internal get
		{
			return (PolicyRule rule) => GenerateCondition(rule, RuleHashType.NoActions);
		}
	}

	protected override Func<PolicyRule, Condition> CreateConditionForIsOverridenFunc
	{
		protected internal get
		{
			return (PolicyRule rule) => GenerateCondition(rule, RuleHashType.Override);
		}
	}

	protected override Func<PolicyRule, Condition> CreateConditionForRuleAppliedFunc
	{
		protected internal get
		{
			return (PolicyRule rule) => GenerateCondition(rule, RuleHashType.Rule);
		}
	}

	protected override IClassificationRuleStoreFactory ClassificationRuleStoreFactory
	{
		protected internal get
		{
			return new SPClassificationRuleStoreFactory(base.Logger);
		}
	}

	public SPDlpPeriodicPolicyTask()
	{
		AppendDiagnosticsInfo("ULSCorrelationId", ULS.CorrelationGetVisibleID().ToString());
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		//IL_013d: Expected O, but got Unknown
		//IL_0154: Expected O, but got Unknown
		Guid result = Guid.Empty;
		Guid.TryParse(base.TenantId, out result);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExecuteSpDlpPeriodicPolicyTask", TaggingUtilities.ReserveTag(9011404u), TaggingUtilities.ReserveTag(9011405u), TaggingUtilities.ReserveTag(9011406u), string.Empty, result, null, null, (SPLogType)1);
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			DarTaskExecutionResult darTaskExecutionResult = base.Execute(darTaskManager);
			DateTime utcNow2 = DateTime.UtcNow;
			switch (darTaskExecutionResult)
			{
			case DarTaskExecutionResult.Completed:
				sPReliabilityMonitor.Success();
				RecordDarTaskTimes(result, utcNow, utcNow2);
				break;
			case DarTaskExecutionResult.Yielded:
			case DarTaskExecutionResult.TransientError:
			case DarTaskExecutionResult.Cancelled:
			case DarTaskExecutionResult.Paused:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9011407u), "SPDlpPeriodicPolicyTask is not complete.", new Dictionary<string, object>
				{
					{ "SpSiteSubscription", base.TenantId },
					{ "TaskId", base.Id }
				});
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9011408u), "SPDlpPeriodicPolicyTask is failed.", new Dictionary<string, object>
				{
					{ "SpSiteSubscription", base.TenantId },
					{ "TaskId", base.Id }
				});
				break;
			}
			return darTaskExecutionResult;
		}
		catch (System.ServiceProcess.TimeoutException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9242075u), ex);
			throw;
		}
		catch (SearchQueryException ex2)
		{
			SearchQueryException ex3 = ex2;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9242076u), (Exception)(object)ex3);
			throw;
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			if (SPComplianceUtility.IsFileNotFoundException((Exception)(object)ex5))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9242077u), (Exception)(object)ex5);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9242078u), (Exception)(object)ex5);
			}
			throw;
		}
		catch (Exception ex6)
		{
			if (SPComplianceUtility.IsFileNotFoundException(ex6))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9242079u), ex6);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9011409u), ex6);
			}
			throw;
		}
	}

	protected override ComplianceItemPagedReader GetComplianceItemPagedReader(ComplianceItemContainer container, IEnumerable<ComplianceItemContainer> exclusiveContainers, bool filterResults)
	{
		SPSearchComplianceItemPagedReader sPSearchComplianceItemPagedReader = (SPSearchComplianceItemPagedReader)base.GetComplianceItemPagedReader(container, exclusiveContainers, filterResults);
		sPSearchComplianceItemPagedReader.Credentials = SPComplianceUtility.GetAppAuthCredentials(((SPComplianceItemContainer)container).SearchContextWeb.Site);
		return sPSearchComplianceItemPagedReader;
	}

	protected override void AddOrUpdateDiagnosticInfo(DarTaskManager darTaskManager)
	{
		AppendDiagnosticsInfo("ULSCorrelationId", ULS.CorrelationGetVisibleID().ToString());
		base.AddOrUpdateDiagnosticInfo(darTaskManager);
	}

	private static Condition GenerateCondition(PolicyRule rule, RuleHashType hashType)
	{
		long num = RuleHashUtility.ComputeHashFromRuleDefinition(rule, hashType);
		return new TextQueryPredicate("PolicyTags:\"" + num + "\"");
	}

	private void RecordDarTaskTimes(Guid siteSubsId, DateTime darTaskStartTime, DateTime darTaskEndTime)
	{
		try
		{
			SPSiteSubscription val = SPSiteSubscription.Create(siteSubsId);
			if (SPComplianceUtility.IsRestrictAccessUntilScannedbyDlpEnabled(val))
			{
				SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
				SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(val);
				properties.SetValue("LastDlpDarTaskStartTimeUtc", darTaskStartTime.ToString("o"));
				properties.SetValue("LastDlpDarTaskEndTimeUtc", darTaskEndTime.ToString("o"));
				((SPSiteSubscriptionSettingsObject)properties).Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36312007u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Recording state information for dar task failed. Exception: {0}", ex);
		}
	}
}

using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal sealed class SPTypeRegistration : ITypeRegistration
{
	private static readonly SPTypeRegistration instance = new SPTypeRegistration();

	public static SPTypeRegistration Instance => instance;

	private IDictionary<string, CreateConditionFn> PredicateFactories { get; set; }

	private IDictionary<string, CreateActionFn> ActionFactories { get; set; }

	private SPTypeRegistration()
	{
		PredicateFactories = new Dictionary<string, CreateConditionFn>
		{
			{
				"is",
				SPIsPredicate.Create
			},
			{
				"isMemberOf",
				SPIsMemberOfPredicate.Create
			},
			{
				"equal",
				SPEqualPredicate.Create
			},
			{
				"SPHasPendingInvitation",
				SPHasPendingInvitationPredicate.Create
			},
			{
				"containsClassification",
				(ConditionData data, CreationContext context, Loader loader) => new ContainsClassificationPredicate(data, context)
			}
		};
		ActionFactories = new Dictionary<string, CreateActionFn>
		{
			{
				"RetentionExpire",
				SPDeleteAction.Create
			},
			{
				"RetentionRecycle",
				SPRecycleAction.Create
			},
			{
				"Hold",
				SPHoldAction.Create
			},
			{
				"BlockAccess",
				SPBlockAccessAction.Create
			},
			{
				"GenerateAlert",
				SPGenerateAlertAction.Create
			},
			{
				"GenerateIncidentReport",
				SPGenerateIncidentReportAction.Create
			},
			{
				"NotifyUser",
				SPNotifyUserAction.Create
			},
			{
				"Encrypt",
				SPEncryptAction.Create
			},
			{
				"SPAccessTimeControl",
				SPRuntimeAccessControlAction.Create
			},
			{
				"ApplyTag",
				SPApplyTagAction.Create
			},
			{
				"SPSharingGenerateIncidentReport",
				SPBlockSharingGenerateIncidentReportAction.Create
			},
			{
				"SPSharingNotifyUser",
				SPBlockSharingNotifyUserAction.Create
			},
			{
				"SPSetUserNotificationFlags",
				SPSetUserNotificationOptionsAction.Create
			},
			{
				"ApplyLabel",
				(ActionData data, CreationContext context) => new ApplyLabelAction(data, context)
			}
		};
	}

	public bool TryGetConditionFactory(string conditionName, out CreateConditionFn createFn)
	{
		if (string.IsNullOrWhiteSpace(conditionName))
		{
			throw new ArgumentNullException("conditionName");
		}
		return PredicateFactories.TryGetValue(conditionName, out createFn);
	}

	public bool TryGetActionFactory(string actionName, out CreateActionFn createFn)
	{
		if (string.IsNullOrWhiteSpace(actionName))
		{
			throw new ArgumentNullException("actionName");
		}
		return ActionFactories.TryGetValue(actionName, out createFn);
	}

	public bool TryGetTextExtractorFactory(string textExtractorName, out CreateTextExtractorFn createFn)
	{
		createFn = null;
		return false;
	}

	public bool TryGetNumericExtractorFactory(string numericExtractorName, out CreateNumericExtractorFn createFn)
	{
		createFn = null;
		return false;
	}

	public bool TryGetFunctionalProcessorFactory(string functionalProcessorName, out CreateFunctionalProcessorFn createFn)
	{
		createFn = null;
		return false;
	}

	public bool TryGetTextScanProcessorFactory(string textScanProcessorName, out CreateTextScanProcessorFn createFn)
	{
		createFn = null;
		return false;
	}
}

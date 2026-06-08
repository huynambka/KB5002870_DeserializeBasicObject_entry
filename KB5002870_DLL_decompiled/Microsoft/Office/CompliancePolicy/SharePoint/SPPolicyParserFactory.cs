using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyParserFactory : IPolicyParserFactory
{
	public static readonly Version HighestHonoredVersion = new Version("1.00.0007.000");

	private static HashSet<string> noOpUndoActionsNames = new HashSet<string> { "NotifyUser", "GenerateAlert", "GenerateIncidentReport" };

	public IEnumerable<string> GetSupportedActions()
	{
		List<string> list = new List<string>();
		list.Add("Hold");
		list.Add("RetentionExpire");
		list.Add("RetentionRecycle");
		list.Add("BlockAccess");
		list.Add("GenerateAlert");
		list.Add("GenerateIncidentReport");
		list.Add("NotifyUser");
		list.Add("Encrypt");
		list.Add("SPAccessTimeControl");
		list.Add("ApplyTag");
		list.Add("SPSharingGenerateIncidentReport");
		list.Add("SPSharingNotifyUser");
		return list;
	}

	public PredicateCondition CreatePredicate(string predicateName, Property property, List<List<KeyValuePair<string, string>>> valueEntries)
	{
		return null;
	}

	public PredicateCondition CreatePredicate(string predicateName, Property property, List<string> valueEntries)
	{
		return predicateName switch
		{
			"is" => new SPIsPredicate(property, valueEntries), 
			"isMemberOf" => new SPIsMemberOfPredicate(property, valueEntries), 
			"SPHasPendingInvitation" => new SPHasPendingInvitationPredicate(property, valueEntries), 
			"equal" => new SPEqualPredicate(property, valueEntries), 
			_ => null, 
		};
	}

	public Microsoft.Office.CompliancePolicy.PolicyEvaluation.Action CreateAction(string actionName, List<Argument> arguments, string externalName)
	{
		switch (actionName)
		{
		case "RetentionExpire":
		{
			SPDeleteAction sPDeleteAction = new SPDeleteAction();
			sPDeleteAction.ExternalName = externalName;
			return sPDeleteAction;
		}
		case "RetentionRecycle":
		{
			SPRecycleAction sPRecycleAction = new SPRecycleAction();
			sPRecycleAction.ExternalName = externalName;
			return sPRecycleAction;
		}
		case "Hold":
			return new SPHoldAction(arguments, externalName);
		case "BlockAccess":
			return new SPBlockAccessAction(arguments, externalName);
		case "GenerateAlert":
			if (IsUndoAction(actionName, arguments))
			{
				return new SPUndoNoOpAction(actionName);
			}
			return new SPGenerateAlertAction(arguments, externalName);
		case "GenerateIncidentReport":
			if (IsUndoAction(actionName, arguments))
			{
				return new SPUndoNoOpAction(actionName);
			}
			return new SPGenerateIncidentReportAction(arguments, externalName);
		case "NotifyUser":
			if (IsUndoAction(actionName, arguments))
			{
				return new SPUndoNoOpAction(actionName);
			}
			return new SPNotifyUserAction(arguments, externalName);
		case "Encrypt":
			return new SPEncryptAction(arguments, externalName);
		case "SPAccessTimeControl":
			return new SPRuntimeAccessControlAction(arguments, externalName);
		case "ApplyTag":
			return new SPApplyTagAction(arguments, externalName);
		case "SPSharingGenerateIncidentReport":
			return new SPBlockSharingGenerateIncidentReportAction(arguments, externalName);
		case "SPSharingNotifyUser":
			return new SPBlockSharingNotifyUserAction(arguments, externalName);
		case "SPSetUserNotificationFlags":
			return new SPSetUserNotificationOptionsAction(arguments, externalName);
		case "ApplyLabel":
			return new ApplyLabelAction(arguments, externalName);
		default:
			return null;
		}
	}

	public Property CreateProperty(string propertyName, string typeName)
	{
		return null;
	}

	internal static bool IsUndoAction<T>(string actionName, List<T> arguments)
	{
		if (arguments.Count == 0)
		{
			return noOpUndoActionsNames.Contains(actionName);
		}
		return false;
	}
}

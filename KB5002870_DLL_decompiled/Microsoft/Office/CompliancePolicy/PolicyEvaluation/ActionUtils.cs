using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class ActionUtils
{
	public static Action CreateAction(PolicyEvaluationContext context, ComplianceItemActionInfo actionInfo)
	{
		Action result = null;
		if (context.PolicyParserFactory != null)
		{
			if (context.PolicyParserFactory.GetSupportedActions().Contains(actionInfo.ActionName))
			{
				result = context.PolicyParserFactory.CreateAction(actionInfo.ActionName, new List<Argument>(0), null);
			}
		}
		else if (context.TypeRegistration != null)
		{
			CreateActionFn createFn = null;
			if (context.TypeRegistration.TryGetActionFactory(actionInfo.ActionName, out createFn))
			{
				result = createFn(new ActionData
				{
					Name = actionInfo.ActionName,
					Properties = (actionInfo.Properties ?? new Dictionary<string, string>(0)),
					Arguments = new List<ArgumentData>(0)
				}, context.CreationContext);
			}
		}
		return result;
	}

	private static string ContextStringHelper(RuleActionType action, string log, Dictionary<string, string> contextInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"{action.ToString()}: {log}");
		if (contextInfo != null)
		{
			int num = 0;
			foreach (KeyValuePair<string, string> item in contextInfo)
			{
				if (num++ != 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append($"{item.Key}: {item.Value}");
			}
		}
		return stringBuilder.ToString();
	}

	public static string GenerateMailContextString(RuleActionType action, string log, string tenantId, string siteId, string complianceItemId, string ruleId, string emailSubject, string resolvedRecipient, string recipient)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["tenantId"] = tenantId;
		dictionary["siteId"] = siteId;
		dictionary["complianceItemId"] = complianceItemId;
		dictionary["ruleId"] = ruleId;
		dictionary["emailSubject"] = emailSubject;
		dictionary["resolvedRecipient"] = resolvedRecipient;
		dictionary["recipient"] = recipient;
		return ContextStringHelper(action, log, dictionary);
	}
}

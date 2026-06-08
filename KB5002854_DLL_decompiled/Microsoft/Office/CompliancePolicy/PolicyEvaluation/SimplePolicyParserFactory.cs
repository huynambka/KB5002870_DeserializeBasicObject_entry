using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class SimplePolicyParserFactory : IPolicyParserFactory
{
	private static IEnumerable<string> supportedActions = UpeConstants.UnifiedActions.AllActions;

	public IEnumerable<string> GetSupportedActions()
	{
		return supportedActions;
	}

	public PredicateCondition CreatePredicate(string predicateName, Property property, List<List<KeyValuePair<string, string>>> valueEntries)
	{
		return null;
	}

	public PredicateCondition CreatePredicate(string predicateName, Property property, List<string> valueEntries)
	{
		return null;
	}

	public Action CreateAction(string actionName, List<Argument> arguments, string externalName)
	{
		return actionName switch
		{
			"Hold" => new HoldAction(arguments, externalName), 
			"RetentionExpire" => new RetentionExpireAction(arguments, externalName), 
			"RetentionRecycle" => new RetentionRecycleAction(arguments, externalName), 
			"BlockAccess" => new BlockAccessAction(arguments, externalName), 
			"GenerateAlert" => new GenerateAlertAction(arguments, externalName), 
			"GenerateIncidentReport" => new GenerateIncidentReportAction(arguments, externalName), 
			"NotifyUser" => new NotifyUserAction(arguments, externalName), 
			"Encrypt" => new EncryptAction(arguments, externalName), 
			"Halt" => new HaltAction(arguments, externalName), 
			"ApplyTag" => new ApplyTagAction(arguments, externalName), 
			"ApplyLabel" => new ApplyLabelAction(arguments, externalName), 
			_ => null, 
		};
	}

	public Property CreateProperty(string propertyName, string typeName)
	{
		return null;
	}
}

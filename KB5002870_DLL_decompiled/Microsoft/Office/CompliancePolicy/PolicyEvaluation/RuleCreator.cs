using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public class RuleCreator
{
	private static IList<PolicyRule> emptyPolicyRule = new PolicyRule[0];

	private IWorkloadExtensibility workloadExtensibility;

	private Loader loader;

	public RuleCreator(IWorkloadExtensibility workloadExtensibility)
	{
		ArgumentValidator.ThrowIfNull("workloadExtensibility", workloadExtensibility);
		this.workloadExtensibility = workloadExtensibility;
		loader = new Loader(workloadExtensibility.TypeRegistration);
	}

	public IList<PolicyRule> ConstructRules(RuleCreatorContext ruleCreatorContext, IEnumerable<Policy> policies)
	{
		ArgumentValidator.ThrowIfNull("ruleCreatorContext", ruleCreatorContext);
		ArgumentValidator.ThrowIfNull("policies", policies);
		List<PolicyPackageData> list = ParsePolicies(ruleCreatorContext, policies);
		if (list.Count == 0)
		{
			return emptyPolicyRule;
		}
		ProcessorTable processorTable = new ProcessorTable();
		LinkingContext linkingContext = new LinkingContext(processorTable, workloadExtensibility.ProcessorFactory);
		List<PolicyRule> list2 = new List<PolicyRule>();
		foreach (PolicyPackageData item in list)
		{
			List<PolicyRule> list3 = new List<PolicyRule>();
			bool flag = true;
			foreach (RulePackageData rule in item.Rules)
			{
				try
				{
					PolicyRule policyRule = loader.CreateRule(rule.Rule, workloadExtensibility.CreationContext);
					if (policyRule.IsCompatibleVersion)
					{
						ConstructProperties(ruleCreatorContext, rule.PropertiesData, processorTable);
						policyRule.Link(linkingContext);
					}
					list3.Add(policyRule);
				}
				catch (CompliancePolicyException exception)
				{
					LogError(ruleCreatorContext, exception, $"Skipping policy '{item.PolicyId}' since rule '{rule.Rule.Name ?? string.Empty}' couldn't be constructed.");
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list2.AddRange(list3);
			}
		}
		LinkProcessors(ruleCreatorContext, processorTable, linkingContext);
		return list2;
	}

	protected virtual void OnError(RuleCreatorContext context, Exception exception)
	{
	}

	private List<PolicyPackageData> ParsePolicies(RuleCreatorContext ruleCreatorContext, IEnumerable<Policy> policies)
	{
		List<PolicyPackageData> list = new List<PolicyPackageData>();
		RuleDataParser ruleDataParser = new RuleDataParser(workloadExtensibility.Version);
		foreach (Policy policy in policies)
		{
			try
			{
				list.Add(ParsePolicy(ruleDataParser, policy));
			}
			catch (CompliancePolicyParserException exception)
			{
				LogError(ruleCreatorContext, exception, $"Skipping policy '{policy.PolicyId}' since policy rules couldn't be parsed.");
			}
		}
		return list;
	}

	private PolicyPackageData ParsePolicy(RuleDataParser ruleDataParser, Policy policy)
	{
		ArgumentValidator.ThrowIfNull("ruleDataParser", ruleDataParser);
		ArgumentValidator.ThrowIfNull("policy", policy);
		PolicyPackageData policyPackageData = new PolicyPackageData();
		policyPackageData.PolicyId = policy.PolicyId;
		policyPackageData.Rules = new List<RulePackageData>();
		PolicyPackageData policyPackageData2 = policyPackageData;
		foreach (Rule rule in policy.Rules)
		{
			RulePackageData rulePackage = ruleDataParser.GetRulePackage(rule.RuleXmlBlob);
			rulePackage.Rule.StorageId = rule.StorageId;
			policyPackageData2.Rules.Add(rulePackage);
		}
		return policyPackageData2;
	}

	private void ConstructProperties(RuleCreatorContext ruleCreatorContext, PropertiesPackageData properties, ProcessorTable processorTable)
	{
		if (properties != null)
		{
			Dictionary<string, TextFeatureExtractor> dictionary = CreateUniqueProperties(properties.TextPropertiesData, processorTable.TextExtractors, loader.CreateTextExtractor);
			Dictionary<string, NumericFeatureExtractor> dictionary2 = CreateUniqueProperties(properties.NumericPropertiesData, processorTable.NumericExtractors, loader.CreateNumericExtractor);
			Dictionary<string, FunctionalProcessor> dictionary3 = CreateUniqueProperties(properties.FunctionalPropertiesData, processorTable.FunctionalProcessors, loader.CreateFunctionalProcessor);
			Dictionary<string, TextScanProcessor> dictionary4 = CreateUniqueProperties(properties.TextScanPropertiesData, processorTable.TextScanProcessors, loader.CreateTextScanProcessor);
			processorTable.AddExtractor(dictionary.Values);
			processorTable.AddExtractor(dictionary2.Values);
			processorTable.AddProcessor(dictionary3.Values);
			processorTable.AddProcessor(dictionary4.Values);
		}
	}

	private Dictionary<string, P_Type> CreateUniqueProperties<PData_Type, P_Type>(List<PData_Type> propertiesToCreate, Dictionary<string, P_Type> propertiesAlreadyCreated, Func<PData_Type, CreationContext, P_Type> createFn) where PData_Type : PropertyData where P_Type : PropertyBase
	{
		Dictionary<string, P_Type> newProperties = new Dictionary<string, P_Type>();
		propertiesToCreate.ForEach(delegate(PData_Type p)
		{
			if (!propertiesAlreadyCreated.ContainsKey(p.Id) && !newProperties.ContainsKey(p.Id))
			{
				newProperties[p.Id] = createFn(p, workloadExtensibility.CreationContext);
			}
		});
		return newProperties;
	}

	private void LinkProcessors(RuleCreatorContext policyCreationContext, ProcessorTable processorTable, LinkingContext linkingContext)
	{
		foreach (FunctionalProcessor value in processorTable.FunctionalProcessors.Values)
		{
			LinkPropertyAndReportError(policyCreationContext, value, linkingContext);
		}
		foreach (TextFeatureExtractor value2 in processorTable.TextExtractors.Values)
		{
			LinkPropertyAndReportError(policyCreationContext, value2, linkingContext);
		}
		foreach (NumericFeatureExtractor value3 in processorTable.NumericExtractors.Values)
		{
			LinkPropertyAndReportError(policyCreationContext, value3, linkingContext);
		}
		foreach (TextScanProcessor value4 in processorTable.TextScanProcessors.Values)
		{
			LinkPropertyAndReportError(policyCreationContext, value4, linkingContext);
		}
	}

	private void LinkPropertyAndReportError(RuleCreatorContext ruleCreatorContext, PropertyBase property, LinkingContext context)
	{
		try
		{
			property.Link(context);
		}
		catch (CompliancePolicyException exception)
		{
			LogError(ruleCreatorContext, exception, $"Property '{property.Id}' failed to be linked.");
		}
	}

	private void LogError(RuleCreatorContext ruleCreatorContext, Exception exception, string contextData)
	{
		if (workloadExtensibility.ExecutionLog != null)
		{
			workloadExtensibility.ExecutionLog.LogError("UPE_RuleCreator", ruleCreatorContext.PolicyOwner ?? string.Empty, string.Empty, exception, contextData);
		}
		OnError(ruleCreatorContext, exception);
	}
}

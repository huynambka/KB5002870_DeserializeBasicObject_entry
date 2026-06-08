namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public sealed class Loader
{
	private ITypeRegistration externalTypeRegistration;

	public Loader()
	{
	}

	public Loader(ITypeRegistration externalTypeRegistration)
	{
		this.externalTypeRegistration = externalTypeRegistration;
	}

	public PolicyRule CreateRule(PolicyRuleData data, CreationContext creationContext)
	{
		return PolicyRule.Create(data, creationContext, this);
	}

	public Condition CreateCondition(ConditionData data, CreationContext creationContext)
	{
		CreateConditionFn createFn = null;
		if ((externalTypeRegistration == null || !TypeRegistration.Instance.IsWorkloadOverridableCondition(data.Name) || !externalTypeRegistration.TryGetConditionFactory(data.Name, out createFn)) && !TypeRegistration.Instance.TryGetConditionFactory(data.Name, out createFn))
		{
			throw new UnsupportedConditionException("Invalid condition " + data.Name);
		}
		return createFn(data, creationContext, this);
	}

	public Action CreateAction(ActionData data, CreationContext creationContext)
	{
		CreateActionFn createFn = null;
		if ((externalTypeRegistration == null || !externalTypeRegistration.TryGetActionFactory(data.Name, out createFn)) && !TypeRegistration.Instance.TryGetActionFactory(data.Name, out createFn))
		{
			createFn = NoOpAction.Create;
		}
		return createFn(data, creationContext);
	}

	public TextFeatureExtractor CreateTextExtractor(TextFeatureExtractorData data, CreationContext creationContext)
	{
		CreateTextExtractorFn createFn = null;
		if ((externalTypeRegistration == null || !externalTypeRegistration.TryGetTextExtractorFactory(data.Name, out createFn)) && !TypeRegistration.Instance.TryGetTextExtractorFactory(data.Name, out createFn))
		{
			return new NullTextExtractor(data, creationContext);
		}
		return createFn(data, creationContext);
	}

	public NumericFeatureExtractor CreateNumericExtractor(NumericFeatureExtractorData data, CreationContext creationContext)
	{
		CreateNumericExtractorFn createFn = null;
		if ((externalTypeRegistration == null || !externalTypeRegistration.TryGetNumericExtractorFactory(data.Name, out createFn)) && !TypeRegistration.Instance.TryGetNumericExtractorFactory(data.Name, out createFn))
		{
			return new NullNumericExtractor(data, creationContext);
		}
		return createFn(data, creationContext);
	}

	public FunctionalProcessor CreateFunctionalProcessor(FunctionalProcessorData data, CreationContext creationContext)
	{
		CreateFunctionalProcessorFn createFn = null;
		if ((externalTypeRegistration == null || !externalTypeRegistration.TryGetFunctionalProcessorFactory(data.Name, out createFn)) && !TypeRegistration.Instance.TryGetFunctionalProcessorFactory(data.Name, out createFn))
		{
			return new NullFunctionalProcessor(data, creationContext);
		}
		return createFn(data, creationContext);
	}

	public TextScanProcessor CreateTextScanProcessor(TextScanProcessorData data, CreationContext creationContext)
	{
		CreateTextScanProcessorFn createFn = null;
		if ((externalTypeRegistration == null || !externalTypeRegistration.TryGetTextScanProcessorFactory(data.Name, out createFn)) && !TypeRegistration.Instance.TryGetTextScanProcessorFactory(data.Name, out createFn))
		{
			return new NullTextScanProcessor(data, creationContext);
		}
		return createFn(data, creationContext);
	}
}

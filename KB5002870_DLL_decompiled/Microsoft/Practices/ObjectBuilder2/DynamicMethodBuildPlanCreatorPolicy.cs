namespace Microsoft.Practices.ObjectBuilder2;

public class DynamicMethodBuildPlanCreatorPolicy : IBuildPlanCreatorPolicy, IBuilderPolicy
{
	private IStagedStrategyChain strategies;

	public DynamicMethodBuildPlanCreatorPolicy(IStagedStrategyChain strategies)
	{
		this.strategies = strategies;
	}

	public IBuildPlanPolicy CreatePlan(IBuilderContext context, NamedTypeBuildKey buildKey)
	{
		IDynamicBuilderMethodCreatorPolicy builderMethodCreator = context.Policies.Get<IDynamicBuilderMethodCreatorPolicy>(context.BuildKey);
		DynamicBuildPlanGenerationContext dynamicBuildPlanGenerationContext = new DynamicBuildPlanGenerationContext(buildKey.Type, builderMethodCreator);
		IBuilderContext context2 = GetContext(context, buildKey, dynamicBuildPlanGenerationContext);
		context2.Strategies.ExecuteBuildUp(context2);
		return new DynamicMethodBuildPlan(dynamicBuildPlanGenerationContext.GetBuildMethod());
	}

	private IBuilderContext GetContext(IBuilderContext originalContext, NamedTypeBuildKey buildKey, DynamicBuildPlanGenerationContext ilContext)
	{
		return new BuilderContext(strategies.MakeStrategyChain(), originalContext.Lifetime, originalContext.PersistentPolicies, originalContext.Policies, buildKey, ilContext);
	}
}

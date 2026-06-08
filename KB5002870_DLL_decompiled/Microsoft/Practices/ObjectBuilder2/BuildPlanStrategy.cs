namespace Microsoft.Practices.ObjectBuilder2;

public class BuildPlanStrategy : BuilderStrategy
{
	public override void PreBuildUp(IBuilderContext context)
	{
		IPolicyList containingPolicyList;
		IBuildPlanPolicy buildPlanPolicy = context.Policies.Get<IBuildPlanPolicy>(context.BuildKey, out containingPolicyList);
		if (buildPlanPolicy == null || buildPlanPolicy is OverriddenBuildPlanMarkerPolicy)
		{
			IPolicyList containingPolicyList2;
			IBuildPlanCreatorPolicy buildPlanCreatorPolicy = context.Policies.Get<IBuildPlanCreatorPolicy>(context.BuildKey, out containingPolicyList2);
			if (buildPlanCreatorPolicy != null)
			{
				buildPlanPolicy = buildPlanCreatorPolicy.CreatePlan(context, context.BuildKey);
				(containingPolicyList ?? containingPolicyList2).Set(buildPlanPolicy, context.BuildKey);
			}
		}
		buildPlanPolicy?.BuildUp(context);
	}
}

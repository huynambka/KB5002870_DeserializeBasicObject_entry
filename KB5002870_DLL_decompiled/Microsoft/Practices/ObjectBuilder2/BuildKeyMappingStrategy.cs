namespace Microsoft.Practices.ObjectBuilder2;

public class BuildKeyMappingStrategy : BuilderStrategy
{
	public override void PreBuildUp(IBuilderContext context)
	{
		IBuildKeyMappingPolicy buildKeyMappingPolicy = context.Policies.Get<IBuildKeyMappingPolicy>(context.BuildKey);
		if (buildKeyMappingPolicy != null)
		{
			context.BuildKey = buildKeyMappingPolicy.Map(context.BuildKey, context);
		}
	}
}

using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2;

public class BuilderAwareStrategy : BuilderStrategy
{
	public override void PreBuildUp(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		if (context.Existing is IBuilderAware builderAware)
		{
			builderAware.OnBuiltUp(context.BuildKey);
		}
	}

	public override void PreTearDown(IBuilderContext context)
	{
		Guard.ArgumentNotNull(context, "context");
		if (context.Existing is IBuilderAware builderAware)
		{
			builderAware.OnTearingDown();
		}
	}
}

using Microsoft.Practices.Unity;

namespace Microsoft.Practices.ObjectBuilder2;

public static class BuilderContextExtensions
{
	public static TResult NewBuildUp<TResult>(this IBuilderContext context)
	{
		return context.NewBuildUp<TResult>(null);
	}

	public static TResult NewBuildUp<TResult>(this IBuilderContext context, string name)
	{
		return (TResult)context.NewBuildUp(NamedTypeBuildKey.Make<TResult>(name));
	}

	public static void AddResolverOverrides(this IBuilderContext context, params ResolverOverride[] overrides)
	{
		context.AddResolverOverrides(overrides);
	}
}

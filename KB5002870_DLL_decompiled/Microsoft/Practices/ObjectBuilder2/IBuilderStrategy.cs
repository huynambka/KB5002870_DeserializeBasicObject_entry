namespace Microsoft.Practices.ObjectBuilder2;

public interface IBuilderStrategy
{
	void PreBuildUp(IBuilderContext context);

	void PostBuildUp(IBuilderContext context);

	void PreTearDown(IBuilderContext context);

	void PostTearDown(IBuilderContext context);
}

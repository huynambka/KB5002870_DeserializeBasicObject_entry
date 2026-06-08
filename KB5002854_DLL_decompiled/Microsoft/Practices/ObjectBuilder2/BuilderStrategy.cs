namespace Microsoft.Practices.ObjectBuilder2;

public abstract class BuilderStrategy : IBuilderStrategy
{
	public virtual void PreBuildUp(IBuilderContext context)
	{
	}

	public virtual void PostBuildUp(IBuilderContext context)
	{
	}

	public virtual void PreTearDown(IBuilderContext context)
	{
	}

	public virtual void PostTearDown(IBuilderContext context)
	{
	}
}

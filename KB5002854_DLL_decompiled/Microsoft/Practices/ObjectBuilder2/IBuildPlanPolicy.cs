namespace Microsoft.Practices.ObjectBuilder2;

public interface IBuildPlanPolicy : IBuilderPolicy
{
	void BuildUp(IBuilderContext context);
}

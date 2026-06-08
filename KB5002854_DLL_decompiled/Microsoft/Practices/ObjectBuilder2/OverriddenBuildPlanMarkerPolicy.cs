using System;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

internal class OverriddenBuildPlanMarkerPolicy : IBuildPlanPolicy, IBuilderPolicy
{
	public void BuildUp(IBuilderContext context)
	{
		throw new InvalidOperationException(Resources.MarkerBuildPlanInvoked);
	}
}

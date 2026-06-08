using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public interface IMethodSelectorPolicy : IBuilderPolicy
{
	IEnumerable<SelectedMethod> SelectMethods(IBuilderContext context, IPolicyList resolverPolicyDestination);
}

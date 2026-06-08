using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public interface IPropertySelectorPolicy : IBuilderPolicy
{
	IEnumerable<SelectedProperty> SelectProperties(IBuilderContext context, IPolicyList resolverPolicyDestination);
}

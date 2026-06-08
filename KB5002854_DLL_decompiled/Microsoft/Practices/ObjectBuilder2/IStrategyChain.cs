using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public interface IStrategyChain : IEnumerable<IBuilderStrategy>, IEnumerable
{
	IStrategyChain Reverse();

	object ExecuteBuildUp(IBuilderContext context);

	void ExecuteTearDown(IBuilderContext context);
}

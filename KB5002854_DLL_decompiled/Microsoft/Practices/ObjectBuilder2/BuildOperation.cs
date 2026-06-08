using System;

namespace Microsoft.Practices.ObjectBuilder2;

public abstract class BuildOperation
{
	public Type TypeBeingConstructed { get; private set; }

	protected BuildOperation(Type typeBeingConstructed)
	{
		TypeBeingConstructed = typeBeingConstructed;
	}
}

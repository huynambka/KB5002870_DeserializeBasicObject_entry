using System;

namespace Microsoft.Practices.ObjectBuilder2;

public interface ILifetimeFactoryPolicy : IBuilderPolicy
{
	Type LifetimeType { get; }

	ILifetimePolicy CreateLifetimePolicy();
}

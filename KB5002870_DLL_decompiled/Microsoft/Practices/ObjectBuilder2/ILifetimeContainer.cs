using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2;

public interface ILifetimeContainer : IEnumerable<object>, IEnumerable, IDisposable
{
	int Count { get; }

	void Add(object item);

	bool Contains(object item);

	void Remove(object item);
}

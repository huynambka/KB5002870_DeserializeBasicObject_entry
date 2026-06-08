using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.ProjectServer;

internal interface ICollectionDataProvider<TCollectionContainedType> : IQueryable<TCollectionContainedType>, IEnumerable<TCollectionContainedType>, IQueryable, IEnumerable where TCollectionContainedType : IClientCallable
{
	TCollectionContainedType GetByGuid(Guid uid);

	void Add(Guid id, TCollectionContainedType obj);

	bool Remove(TCollectionContainedType obj);
}

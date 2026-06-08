using System;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

[Serializable]
public sealed class EntityInstanceCollection : List<IEntityInstance>
{
	public EntityInstanceCollection()
	{
	}

	public EntityInstanceCollection(int capacity)
		: base(capacity)
	{
	}
}

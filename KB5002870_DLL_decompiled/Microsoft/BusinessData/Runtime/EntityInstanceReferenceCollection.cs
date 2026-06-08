using System.Collections.Generic;

namespace Microsoft.BusinessData.Runtime;

public sealed class EntityInstanceReferenceCollection : List<EntityInstanceReference>
{
	public EntityInstanceReferenceCollection()
	{
	}

	public EntityInstanceReferenceCollection(int capacity)
		: base(capacity)
	{
	}
}

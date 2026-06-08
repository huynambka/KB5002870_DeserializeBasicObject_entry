using System.Collections.Generic;

namespace Microsoft.SharePoint.Linq;

internal interface IBaseEntitySet
{
	bool Loaded { get; }

	IEnumerable<object> GetUntypedEntities();

	void SetUntypedEntities(IEnumerable<object> entities, bool fireEvents);

	bool RemoveUntypedEntity(object entity, bool fireEvents);

	void AddUntypedEntity(object entity, bool fireEvents);
}

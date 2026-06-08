using System;

namespace Microsoft.SharePoint.Linq;

internal class EntityId : IEquatable<EntityId>
{
	private object id;

	private string listName;

	public EntityId(object id, string listName)
	{
		this.id = id;
		this.listName = listName;
	}

	public bool Equals(EntityId eid)
	{
		if (eid == null)
		{
			return false;
		}
		if (eid.id.Equals(id))
		{
			return eid.listName.Equals(listName);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return id.GetHashCode() ^ listName.GetHashCode();
	}

	public object Value()
	{
		return id;
	}

	public bool HasValue()
	{
		return null != id;
	}
}

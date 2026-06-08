using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;

public class RoleTimeKey : IEquatable<RoleTimeKey>
{
	internal Guid roleUID;

	internal int timeframe;

	public RoleTimeKey(Guid aRoleUID, int aTimeframe)
	{
		roleUID = aRoleUID;
		timeframe = aTimeframe;
	}

	public bool Equals(RoleTimeKey other)
	{
		if (other == null)
		{
			return false;
		}
		if (roleUID == other.roleUID)
		{
			return timeframe == other.timeframe;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return roleUID.GetHashCode() ^ timeframe;
	}
}

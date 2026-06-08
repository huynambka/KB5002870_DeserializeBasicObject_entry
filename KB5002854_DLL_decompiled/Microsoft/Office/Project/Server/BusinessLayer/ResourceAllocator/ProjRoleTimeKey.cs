using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;

public class ProjRoleTimeKey : IEquatable<ProjRoleTimeKey>
{
	internal Guid projectUID;

	internal Guid roleUID;

	internal int timeframe;

	public ProjRoleTimeKey(Guid aProjUID, Guid aRoleUID, int aTimeframe)
	{
		projectUID = aProjUID;
		roleUID = aRoleUID;
		timeframe = aTimeframe;
	}

	public bool Equals(ProjRoleTimeKey other)
	{
		if (other == null)
		{
			return false;
		}
		if (projectUID == other.projectUID && roleUID == other.roleUID)
		{
			return timeframe == other.timeframe;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return projectUID.GetHashCode() ^ roleUID.GetHashCode() ^ timeframe;
	}
}

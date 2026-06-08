using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;

public class ProjRoleHireData : IComparable<ProjRoleHireData>
{
	internal Guid projectUID;

	internal Guid roleUID;

	internal int start;

	internal int duration;

	internal int fte;

	internal double work;

	internal double cost;

	public ProjRoleHireData(Guid aProjectUID, Guid aRoleUID, int aStart, int aDuration, double aWORK, double aCost, int aFte)
	{
		projectUID = aProjectUID;
		roleUID = aRoleUID;
		start = aStart;
		duration = aDuration;
		work = aWORK;
		cost = aCost;
		fte = aFte;
	}

	public int CompareTo(ProjRoleHireData other)
	{
		if (other == null)
		{
			return 1;
		}
		int num = projectUID.CompareTo(other.projectUID);
		if (num != 0)
		{
			return num;
		}
		num = roleUID.CompareTo(other.roleUID);
		if (num != 0)
		{
			return num;
		}
		if (start < other.start)
		{
			return -1;
		}
		if (start > other.start)
		{
			return 1;
		}
		if (duration < other.duration)
		{
			return -1;
		}
		if (duration == other.duration)
		{
			return 0;
		}
		return 1;
	}

	public bool Equals(ProjRoleHireData other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (object.Equals(other.roleUID, roleUID) && object.Equals(other.projectUID, projectUID) && object.Equals(other.start, start))
		{
			return object.Equals(other.duration, duration);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != typeof(ProjRoleHireData))
		{
			return false;
		}
		return Equals((ProjRoleHireData)obj);
	}

	public override int GetHashCode()
	{
		return roleUID.GetHashCode() ^ projectUID.GetHashCode() ^ start ^ duration;
	}

	public static bool operator ==(ProjRoleHireData left, ProjRoleHireData right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(ProjRoleHireData left, ProjRoleHireData right)
	{
		return !object.Equals(left, right);
	}

	public static bool operator >(ProjRoleHireData left, ProjRoleHireData right)
	{
		if (left.CompareTo(right) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool operator <(ProjRoleHireData left, ProjRoleHireData right)
	{
		if (left.CompareTo(right) < 0)
		{
			return true;
		}
		return false;
	}
}

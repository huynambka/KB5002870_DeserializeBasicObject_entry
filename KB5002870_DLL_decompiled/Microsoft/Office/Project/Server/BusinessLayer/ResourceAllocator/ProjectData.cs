using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;

public class ProjectData : IComparable<ProjectData>
{
	public enum ForceStatus
	{
		ForceIn,
		ForceOut,
		Auto
	}

	internal Guid UID;

	internal int start;

	internal int duration;

	private double priority;

	internal ForceStatus forceStatus = ForceStatus.Auto;

	public Guid ProjectUid => UID;

	public ForceStatus ProjectForceStatus
	{
		get
		{
			return forceStatus;
		}
		set
		{
			forceStatus = value;
		}
	}

	public double Priority => priority;

	public ProjectData(Guid projectUID, int aStart, int aDuration, double aPriority)
	{
		UID = projectUID;
		start = aStart;
		duration = aDuration;
		priority = aPriority;
		forceStatus = ForceStatus.Auto;
	}

	public ProjectData(Guid projectUID, int aStart, int aDuration, double aPriority, ForceStatus aForceStatus)
	{
		UID = projectUID;
		start = aStart;
		duration = aDuration;
		priority = aPriority;
		forceStatus = aForceStatus;
	}

	public int CompareTo(ProjectData other)
	{
		if (other == null)
		{
			return 1;
		}
		int num = 0;
		switch (forceStatus)
		{
		case ForceStatus.ForceIn:
			if (other.forceStatus != ForceStatus.ForceIn)
			{
				return 1;
			}
			num = priority.CompareTo(other.priority);
			break;
		case ForceStatus.ForceOut:
			if (other.forceStatus == ForceStatus.ForceOut)
			{
				num = priority.CompareTo(other.priority);
				break;
			}
			return -1;
		default:
			switch (other.forceStatus)
			{
			case ForceStatus.ForceOut:
				return 1;
			case ForceStatus.ForceIn:
				return -1;
			}
			num = priority.CompareTo(other.priority);
			break;
		}
		if (num != 0)
		{
			return num;
		}
		num = start.CompareTo(other.start);
		if (num != 0)
		{
			return num;
		}
		return UID.CompareTo(other.UID);
	}

	public bool Equals(ProjectData other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (object.Equals(other.priority, priority) && object.Equals(other.start, start))
		{
			return object.Equals(other.UID, UID);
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
		if (obj.GetType() != typeof(ProjectData))
		{
			return false;
		}
		return Equals((ProjectData)obj);
	}

	public override int GetHashCode()
	{
		return UID.GetHashCode() ^ start ^ priority.GetHashCode();
	}

	public static bool operator ==(ProjectData left, ProjectData right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(ProjectData left, ProjectData right)
	{
		return !object.Equals(left, right);
	}

	public static bool operator >(ProjectData left, ProjectData right)
	{
		if (left.CompareTo(right) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool operator <(ProjectData left, ProjectData right)
	{
		if (left.CompareTo(right) < 0)
		{
			return true;
		}
		return false;
	}
}

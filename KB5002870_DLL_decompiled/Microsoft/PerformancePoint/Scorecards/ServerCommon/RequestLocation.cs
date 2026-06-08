using System;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public struct RequestLocation
{
	public TrustedFileType TrustType { get; set; }

	public RepositoryLocation Location { get; set; }

	public string FcoType { get; set; }

	public RequestLocation(RepositoryLocation location, TrustedFileType trustType, string fcoType)
	{
		this = default(RequestLocation);
		Location = location;
		TrustType = trustType;
		FcoType = fcoType;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj.GetType() != typeof(RequestLocation))
		{
			return false;
		}
		return Equals((RequestLocation)obj);
	}

	public bool Equals(RequestLocation obj)
	{
		if (object.Equals(obj.TrustType, TrustType) && object.Equals(obj.Location, Location))
		{
			return object.Equals(obj.FcoType, FcoType);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = TrustType.GetHashCode();
		hashCode = (hashCode * 397) ^ ((Location != null) ? ((object)Location).GetHashCode() : 0);
		return (hashCode * 397) ^ ((FcoType != null) ? FcoType.GetHashCode() : 0);
	}

	public static bool operator ==(RequestLocation left, RequestLocation right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(RequestLocation left, RequestLocation right)
	{
		return !left.Equals(right);
	}
}

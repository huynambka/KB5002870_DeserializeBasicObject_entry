using System;
using System.Data.SqlTypes;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicyConfiguration;

[DataContract]
[Serializable]
public sealed class PolicyVersion : IComparable
{
	public static readonly PolicyVersion Empty = Create(Guid.Empty);

	[DataMember]
	private Guid internalStorage;

	internal Guid InternalStorage => internalStorage;

	private PolicyVersion()
	{
	}

	public static bool operator ==(PolicyVersion lhs, PolicyVersion rhs)
	{
		if (object.ReferenceEquals(lhs, rhs))
		{
			return true;
		}
		if ((object)lhs == null || (object)rhs == null)
		{
			return false;
		}
		return lhs.Equals(rhs);
	}

	public static bool operator !=(PolicyVersion lhs, PolicyVersion rhs)
	{
		return !(lhs == rhs);
	}

	public static implicit operator Guid(PolicyVersion version)
	{
		if (version == null)
		{
			return Guid.Empty;
		}
		return version.InternalStorage;
	}

	public static implicit operator PolicyVersion(Guid version)
	{
		return Create(version);
	}

	public int CompareTo(object obj)
	{
		PolicyVersion policyVersion = obj as PolicyVersion;
		if (policyVersion == null)
		{
			throw new ArgumentNullException("obj");
		}
		return new SqlGuid(internalStorage).CompareTo(new SqlGuid(policyVersion.InternalStorage));
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		PolicyVersion policyVersion = obj as PolicyVersion;
		if (policyVersion == null)
		{
			return false;
		}
		return internalStorage.Equals(policyVersion.internalStorage);
	}

	public override int GetHashCode()
	{
		return internalStorage.GetHashCode();
	}

	public override string ToString()
	{
		return internalStorage.ToString();
	}

	internal static PolicyVersion Create(Guid combGuid)
	{
		PolicyVersion policyVersion = new PolicyVersion();
		policyVersion.internalStorage = combGuid;
		return policyVersion;
	}
}
